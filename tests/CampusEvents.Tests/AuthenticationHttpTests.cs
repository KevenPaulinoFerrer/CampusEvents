using System.Net;
using System.Globalization;
using System.Text.RegularExpressions;
using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class AuthenticationHttpTests
{
	private const string ParticipantEmail = "student@example.test";
	private const string ParticipantPassword = "CampusTestPassword1!";

	private static FakeTimeProvider FixedClock()
	{
		var clock = new FakeTimeProvider(
			new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
		clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone(
			"CemsFixedUtcMinus4",
			TimeSpan.FromHours(-4),
			"CEMS fixed UTC-04 test zone",
			"CEMS fixed UTC-04 test zone"));
		return clock;
	}

	private static WebApplicationFactory<Program> CreateHost(
		IsolatedSqlServerDatabase database,
		FakeTimeProvider clock)
	{
		return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
		{
			builder.UseEnvironment("Testing");
			builder.UseSetting(
				"ConnectionStrings:DefaultConnection",
				database.ConnectionString);

			var solutionRoot = Path.GetFullPath(
				Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
			builder.UseContentRoot(
				Path.Combine(solutionRoot, "src", "CampusEvents"));

			builder.ConfigureAppConfiguration((_, configuration) =>
				configuration.AddInMemoryCollection(
					new Dictionary<string, string?>
					{
						["ConnectionStrings:DefaultConnection"] =
							database.ConnectionString
					}));

			builder.ConfigureTestServices(services =>
			{
				services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
				services.RemoveAll<ApplicationDbContext>();
				services.AddDbContext<ApplicationDbContext>(options =>
					options.UseSqlServer(database.ConnectionString));
				services.RemoveAll<TimeProvider>();
				services.AddSingleton<TimeProvider>(clock);
				services.AddControllersWithViews()
					.AddApplicationPart(
						typeof(TestOnlyOrganizerController).Assembly);
			});
		});
	}

	private static HttpClient CreateBrowserClient(
		WebApplicationFactory<Program> host)
	{
		return host.CreateClient(new WebApplicationFactoryClientOptions
		{
			AllowAutoRedirect = false,
			HandleCookies = true,
			BaseAddress = new Uri("https://localhost")
		});
	}

	private static Uri RedirectLocation(HttpResponseMessage response)
	{
		Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
		var location = Assert.IsType<Uri>(response.Headers.Location);
		return location.IsAbsoluteUri
			? location
			: new Uri(new Uri("https://localhost"), location);
	}

	private static async Task CreateParticipantAsync(
		WebApplicationFactory<Program> host)
	{
		using var scope = host.Services.CreateScope();
		var users =
			scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
		var user = new ApplicationUser
		{
			UserName = ParticipantEmail,
			Email = ParticipantEmail,
			DisplayName = "Student Tester"
		};
		var result = await users.CreateAsync(user, ParticipantPassword);
		Assert.True(
			result.Succeeded,
			string.Join("; ", result.Errors.Select(error => error.Description)));
	}

	private static async Task<string> CreateRoleUserAsync(
		WebApplicationFactory<Program> host,
		string email,
		string displayName,
		params string[] roles)
	{
		using var scope = host.Services.CreateScope();
		var services = scope.ServiceProvider;
		var users = services.GetRequiredService<UserManager<ApplicationUser>>();
		var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
		var user = new ApplicationUser
		{
			UserName = email,
			Email = email,
			DisplayName = displayName
		};
		var createResult = await users.CreateAsync(user, ParticipantPassword);
		Assert.True(
			createResult.Succeeded,
			string.Join("; ", createResult.Errors.Select(error => error.Description)));

		foreach (var role in roles)
		{
			if (!await roleManager.RoleExistsAsync(role))
			{
				var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
				Assert.True(
					roleResult.Succeeded,
					string.Join("; ", roleResult.Errors.Select(error => error.Description)));
			}

			var addRoleResult = await users.AddToRoleAsync(user, role);
			Assert.True(
				addRoleResult.Succeeded,
				string.Join("; ", addRoleResult.Errors.Select(error => error.Description)));
		}

		return user.Id;
	}

	private static async Task<(int EventId, int CategoryId)> CreateOwnedEventAsync(
		WebApplicationFactory<Program> host,
		string organizerId,
		EventStatus status = EventStatus.Draft,
		string title = "HTTP Lifecycle Event",
		string? participantId = null)
	{
		using var scope = host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		var category = new Category { Name = $"HTTP Category {Guid.NewGuid():N}" };
		context.Categories.Add(category);
		await context.SaveChangesAsync();

		var starts = FixedClock().GetLocalNow().DateTime.AddDays(1);
		var eventItem = new Event
		{
			Title = title,
			Description = "HTTP lifecycle test",
			Location = "Campus",
			StartDateTime = starts,
			EndDateTime = starts.AddHours(2),
			Capacity = 5,
			Status = status,
			CreatedAt = FixedClock().GetLocalNow().DateTime,
			CategoryId = category.Id,
			OrganizerId = organizerId
		};
		context.Events.Add(eventItem);
		await context.SaveChangesAsync();

		if (participantId is not null)
		{
			context.Registrations.Add(new Registration
			{
				EventId = eventItem.Id,
				UserId = participantId,
				CreatedAt = FixedClock().GetLocalNow().DateTime
			});
			await context.SaveChangesAsync();
		}

		return (eventItem.Id, category.Id);
	}

	private static async Task<string> AntiforgeryTokenAsync(
		HttpClient browser,
		string getPath)
	{
		var page = await browser.GetAsync(getPath);
		Assert.Equal(HttpStatusCode.OK, page.StatusCode);
		var html = await page.Content.ReadAsStringAsync();
		foreach (Match input in Regex.Matches(
			html,
			@"<input\b[^>]*>",
			RegexOptions.IgnoreCase))
		{
			var name = Regex.Match(
				input.Value,
				@"\bname\s*=\s*['""]([^'""]+)['""]",
				RegexOptions.IgnoreCase);
			if (!name.Success ||
				name.Groups[1].Value != "__RequestVerificationToken")
			{
				continue;
			}

			var value = Regex.Match(
				input.Value,
				@"\bvalue\s*=\s*['""]([^'""]+)['""]",
				RegexOptions.IgnoreCase);
			Assert.True(value.Success);
			return WebUtility.HtmlDecode(value.Groups[1].Value);
		}

		throw new InvalidOperationException(
			$"Missing antiforgery token on {getPath}");
	}

	private static Task SignInAsync(HttpClient browser) =>
		SignInAsAsync(browser, ParticipantEmail, "/Participant");

	private static async Task SignInAsAsync(
		HttpClient browser,
		string email,
		string returnUrl = "/Events")
	{
		var token = await AntiforgeryTokenAsync(
			browser,
			"/Account/Login");
		var response = await browser.PostAsync(
			"/Account/Login",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Email"] = email,
				["Password"] = ParticipantPassword,
				["ReturnUrl"] = returnUrl,
				["__RequestVerificationToken"] = token
			}));
		Assert.Equal(returnUrl, RedirectLocation(response).AbsolutePath);
	}

	private static async Task AssertAccessDeniedAsync(
		HttpClient browser,
		string path)
	{
		var denied = await browser.GetAsync(path);

		Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);

		var location = RedirectLocation(denied);

		Assert.Equal("/Account/AccessDenied", location.AbsolutePath);

		var page = await browser.GetAsync(location);

		var responseBody = await page.Content.ReadAsStringAsync();

		Assert.True(
			page.StatusCode == HttpStatusCode.Forbidden,
			$"Expected HTTP 403 but received {(int)page.StatusCode} " +
			$"{page.StatusCode}.\n" +
			$"URL: {location}\n" +
			$"Response body:\n{responseBody}");

		Assert.Contains(
			"Access denied",
			responseBody);
	}

	private static FormUrlEncodedContent EventForm(
		string token,
		int categoryId,
		string title,
		DateTime starts,
		DateTime ends)
	{
		return new FormUrlEncodedContent(new Dictionary<string, string>
		{
			["Title"] = title,
			["Description"] = "Organizer workflow verification",
			["CategoryId"] = categoryId.ToString(CultureInfo.InvariantCulture),
			["Location"] = "Campus",
			["StartDateTime"] = starts.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
			["EndDateTime"] = ends.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
			["Capacity"] = "5",
			["__RequestVerificationToken"] = token
		});
	}

	private static async Task AssertMissingAntiforgeryRejectedAsync(
		HttpClient browser,
		string path)
	{
		using var response = await browser.PostAsync(
			path,
			new FormUrlEncodedContent(new Dictionary<string, string>()));
		Assert.True(
			response.StatusCode == HttpStatusCode.BadRequest,
			$"POST {path} returned {(int)response.StatusCode}, expected 400.");
	}

	[Fact]
	public async Task PrimaryNavigation_ShowsActionsForTheAuthenticatedRoles()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateParticipantAsync(host);
		await CreateRoleUserAsync(
			host,
			"navigation-organizer@example.test",
			"Navigation Organizer",
			RoleNames.Organizer);
		await CreateRoleUserAsync(
			host,
			"navigation-administrator@example.test",
			"Navigation Administrator",
			RoleNames.Administrator);
		await CreateRoleUserAsync(
			host,
			"navigation-dual@example.test",
			"Navigation Dual Role",
			RoleNames.Organizer,
			RoleNames.Administrator);

		using (var anonymous = CreateBrowserClient(host))
		{
			var html = await (await anonymous.GetAsync("/Events")).Content.ReadAsStringAsync();
			Assert.Contains("aria-label=\"Primary navigation\"", html);
			Assert.Contains("href=\"/Account/Register\"", html);
			Assert.Contains("href=\"/Account/Login\"", html);
			Assert.DoesNotContain("href=\"/Participant\"", html);
			Assert.DoesNotContain("href=\"/Registrations/Mine\"", html);
			Assert.DoesNotContain("href=\"/Events/Manage\"", html);
			Assert.DoesNotContain("href=\"/Admin\"", html);
		}

		using (var participant = CreateBrowserClient(host))
		{
			await SignInAsync(participant);
			var html = await (await participant.GetAsync("/Events")).Content.ReadAsStringAsync();
			Assert.Contains("href=\"/Participant\"", html);
			Assert.Contains("href=\"/Registrations/Mine\"", html);
			Assert.DoesNotContain("href=\"/Events/Manage\"", html);
			Assert.DoesNotContain("href=\"/Admin\"", html);
		}

		using (var organizer = CreateBrowserClient(host))
		{
			await SignInAsAsync(organizer, "navigation-organizer@example.test");
			var html = await (await organizer.GetAsync("/Events")).Content.ReadAsStringAsync();
			Assert.Contains("href=\"/Participant\"", html);
			Assert.Contains("href=\"/Registrations/Mine\"", html);
			Assert.Contains("href=\"/Events/Manage\"", html);
			Assert.DoesNotContain("href=\"/Admin\"", html);
		}

		using (var administrator = CreateBrowserClient(host))
		{
			await SignInAsAsync(administrator, "navigation-administrator@example.test");
			var html = await (await administrator.GetAsync("/Events")).Content.ReadAsStringAsync();
			Assert.Contains("href=\"/Participant\"", html);
			Assert.Contains("href=\"/Registrations/Mine\"", html);
			Assert.Contains("href=\"/Admin\"", html);
			Assert.DoesNotContain("href=\"/Events/Manage\"", html);
		}

		using (var dualRole = CreateBrowserClient(host))
		{
			await SignInAsAsync(dualRole, "navigation-dual@example.test");
			var html = await (await dualRole.GetAsync("/Events")).Content.ReadAsStringAsync();
			Assert.Contains("href=\"/Events/Manage\"", html);
			Assert.Contains("href=\"/Admin\"", html);
		}
	}

	[Fact]
	public async Task Anonymous_ParticipantRequest_RedirectsToLogin()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		using var browser = CreateBrowserClient(host);

		var response = await browser.GetAsync("/Participant");
		var location = RedirectLocation(response);

		Assert.Equal("/Account/Login", location.AbsolutePath);
		var query = QueryHelpers.ParseQuery(location.Query);
		Assert.Equal("/Participant", query["ReturnUrl"].ToString());
	}

	[Fact]
	public async Task AuthenticatedParticipant_CanAccessParticipantPage()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateParticipantAsync(host);
		using var browser = CreateBrowserClient(host);
		await SignInAsync(browser);

		var response = await browser.GetAsync("/Participant");

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Contains(
			"Participant Area",
			await response.Content.ReadAsStringAsync());
	}

	[Fact]
	public async Task Participant_CannotAccessOrganizerProbe()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateParticipantAsync(host);
		using var browser = CreateBrowserClient(host);
		await SignInAsync(browser);

		var response =
			await browser.GetAsync("/__test-only/organizer");

		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Fact]
	public async Task Identity_StoresPasswordHashAndAuthenticatesCorrectPassword()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateParticipantAsync(host);

		using (var scope = host.Services.CreateScope())
		{
			var users =
				scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			var user = await users.FindByEmailAsync(ParticipantEmail);

			Assert.NotNull(user);
			Assert.False(string.IsNullOrWhiteSpace(user.PasswordHash));
			Assert.NotEqual(ParticipantPassword, user.PasswordHash);
			Assert.True(await users.CheckPasswordAsync(user, ParticipantPassword));
			Assert.False(await users.CheckPasswordAsync(
				user,
				"IncorrectPassword1!"));
		}

		using var browser = CreateBrowserClient(host);
		var token = await AntiforgeryTokenAsync(browser, "/Account/Login");
		var login = await browser.PostAsync(
			"/Account/Login",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Email"] = ParticipantEmail,
				["Password"] = ParticipantPassword,
				["__RequestVerificationToken"] = token
			}));

		Assert.Equal("/Events", RedirectLocation(login).AbsolutePath);
		var participantPage = await browser.GetAsync("/Participant");
		Assert.Equal(HttpStatusCode.OK, participantPage.StatusCode);
	}

	[Fact]
	public async Task UnknownEmailAndWrongPassword_ShowSameGenericError()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateParticipantAsync(host);
		using var browser = CreateBrowserClient(host);

		var unknownToken =
			await AntiforgeryTokenAsync(browser, "/Account/Login");
		var unknown = await browser.PostAsync(
			"/Account/Login",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Email"] = "unknown@example.test",
				["Password"] = "IncorrectPassword1!",
				["__RequestVerificationToken"] = unknownToken
			}));

		var wrongToken =
			await AntiforgeryTokenAsync(browser, "/Account/Login");
		var wrong = await browser.PostAsync(
			"/Account/Login",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Email"] = ParticipantEmail,
				["Password"] = "IncorrectPassword1!",
				["__RequestVerificationToken"] = wrongToken
			}));

		Assert.Equal(HttpStatusCode.OK, unknown.StatusCode);
		Assert.Equal(HttpStatusCode.OK, wrong.StatusCode);
		var unknownHtml =
			await unknown.Content.ReadAsStringAsync();
		var wrongHtml =
			await wrong.Content.ReadAsStringAsync();
		Assert.Contains("Invalid login attempt.", unknownHtml);
		Assert.Contains("Invalid login attempt.", wrongHtml);
	}

	[Fact]
	public async Task UnhandledException_UsesGenericErrorPageWithoutLeakingDetails()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateRoleUserAsync(
			host,
			"error-test-organizer@example.test",
			"Error Test Organizer",
			RoleNames.Organizer);
		using var browser = CreateBrowserClient(host);
		await SignInAsAsync(browser, "error-test-organizer@example.test");

		var response = await browser.GetAsync(
			"/__test-only/organizer/fault");

		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		var html = await response.Content.ReadAsStringAsync();
		Assert.Contains("Something went wrong", html);
		Assert.Contains(
			"We could not complete your request. Please try again later.",
			html);
		Assert.Contains("Return to Events", html);
		Assert.DoesNotContain("TEST-ONLY-SECRET", html);
		Assert.DoesNotContain("InvalidOperationException", html);
		Assert.DoesNotContain("stack details", html);
	}

	[Fact]
	public async Task ExternalReturnUrl_FallsBackToLocalEventsPage()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateParticipantAsync(host);
		using var browser = CreateBrowserClient(host);
		var token =
			await AntiforgeryTokenAsync(browser, "/Account/Login");

		var response = await browser.PostAsync(
			"/Account/Login",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Email"] = ParticipantEmail,
				["Password"] = ParticipantPassword,
				["ReturnUrl"] = "https://attacker.example/path",
				["__RequestVerificationToken"] = token
			}));

		Assert.Equal("/Events", RedirectLocation(response).AbsolutePath);
	}

	[Fact]
	public async Task Logout_WithoutTokenIsRejectedAndValidLogoutEndsSession()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateParticipantAsync(host);
		using var browser = CreateBrowserClient(host);
		await SignInAsync(browser);

		var missingToken = await browser.PostAsync(
			"/Account/Logout",
			new FormUrlEncodedContent(
				new Dictionary<string, string>()));
		Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);

		var stillSignedIn =
			await browser.GetAsync("/Participant");
		Assert.Equal(HttpStatusCode.OK, stillSignedIn.StatusCode);

		var token =
			await AntiforgeryTokenAsync(browser, "/Participant");
		var logout = await browser.PostAsync(
			"/Account/Logout",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = token
			}));
		RedirectLocation(logout);

		var afterLogout =
			await browser.GetAsync("/Participant");
		Assert.Equal(
			"/Account/Login",
			RedirectLocation(afterLogout).AbsolutePath);
	}

	[Fact]
	public async Task Organizer_HttpLifecycle_CreatePublishEditCancelAndDeleteRequiresAntiforgery()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var organizerId = await CreateRoleUserAsync(
			host,
			"organizer-lifecycle@example.test",
			"Lifecycle Organizer",
			RoleNames.Organizer);
		using var browser = CreateBrowserClient(host);
		await SignInAsAsync(browser, "organizer-lifecycle@example.test");

		int categoryId;
		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			var category = new Category { Name = "Organizer Workflow Category" };
			context.Categories.Add(category);
			await context.SaveChangesAsync();
			categoryId = category.Id;
		}

		var starts = FixedClock().GetLocalNow().DateTime.AddDays(1);
		var invalidCreateToken = await AntiforgeryTokenAsync(browser, "/Events/Create");
		var invalidCreate = await browser.PostAsync(
			"/Events/Create",
			EventForm(
				invalidCreateToken,
				categoryId,
				"Retained validation input",
				starts,
				starts.AddMinutes(-1)));
		Assert.Equal(HttpStatusCode.OK, invalidCreate.StatusCode);
		var invalidCreateHtml = await invalidCreate.Content.ReadAsStringAsync();
		Assert.Contains("Retained validation input", invalidCreateHtml);
		Assert.Contains("End date and time must be after", invalidCreateHtml);
		Assert.Contains("role=\"alert\"", invalidCreateHtml);

		var createToken = await AntiforgeryTokenAsync(browser, "/Events/Create");
		var create = await browser.PostAsync(
			"/Events/Create",
			EventForm(createToken, categoryId, "Draft via HTTP", starts, starts.AddHours(2)));
		Assert.Equal("/Events/Manage", RedirectLocation(create).AbsolutePath);

		int eventId;
		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			var created = await context.Events.SingleAsync(item => item.Title == "Draft via HTTP");
			eventId = created.Id;
			Assert.Equal(organizerId, created.OrganizerId);
			Assert.Equal(EventStatus.Draft, created.Status);
		}

		var missingToken = await browser.PostAsync(
			$"/Events/Publish/{eventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>()));
		Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);

		var manageToken = await AntiforgeryTokenAsync(browser, "/Events/Manage");
		var publish = await browser.PostAsync(
			$"/Events/Publish/{eventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = manageToken
			}));
		Assert.Equal("/Events/Manage", RedirectLocation(publish).AbsolutePath);
		var publishedFeedback = await browser.GetAsync("/Events/Manage");
		var publishedManageHtml = await publishedFeedback.Content.ReadAsStringAsync();
		Assert.Contains("Draft via HTTP was published.", publishedManageHtml);
		Assert.Contains("role=\"status\"", publishedManageHtml);
		Assert.Contains("Cancel Event", publishedManageHtml);
		Assert.Contains("button-danger", publishedManageHtml);

		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			Assert.Equal(
				EventStatus.Published,
				(await context.Events.SingleAsync(item => item.Id == eventId)).Status);
		}

		var publicCatalog = await browser.GetAsync("/Events");
		Assert.Contains("Draft via HTTP", await publicCatalog.Content.ReadAsStringAsync());

		var editToken = await AntiforgeryTokenAsync(browser, $"/Events/Edit/{eventId}");
		var edit = await browser.PostAsync(
			$"/Events/Edit/{eventId}",
			EventForm(editToken, categoryId, "Edited via HTTP", starts, starts.AddHours(3)));
		Assert.Equal("/Events/Manage", RedirectLocation(edit).AbsolutePath);

		var cancelToken = await AntiforgeryTokenAsync(browser, "/Events/Manage");
		var cancel = await browser.PostAsync(
			$"/Events/Cancel/{eventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = cancelToken
			}));
		Assert.Equal("/Events/Manage", RedirectLocation(cancel).AbsolutePath);
		var cancelledFeedback = await browser.GetAsync("/Events/Manage");
		var cancelledManageHtml = await cancelledFeedback.Content.ReadAsStringAsync();
		Assert.Contains("Edited via HTTP was cancelled.", cancelledManageHtml);
		Assert.Contains("role=\"status\"", cancelledManageHtml);

		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			var updated = await context.Events.SingleAsync(item => item.Id == eventId);
			Assert.Equal("Edited via HTTP", updated.Title);
			Assert.Equal(EventStatus.Cancelled, updated.Status);
		}

		var secondCreateToken = await AntiforgeryTokenAsync(browser, "/Events/Create");
		var secondCreate = await browser.PostAsync(
			"/Events/Create",
			EventForm(secondCreateToken, categoryId, "Draft to delete", starts, starts.AddHours(2)));
		Assert.Equal("/Events/Manage", RedirectLocation(secondCreate).AbsolutePath);

		int draftId;
		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			draftId = (await context.Events.SingleAsync(item => item.Title == "Draft to delete")).Id;
		}

		var deleteConfirmation = await browser.GetAsync($"/Events/Delete/{draftId}");
		Assert.Equal(HttpStatusCode.OK, deleteConfirmation.StatusCode);
		var deleteConfirmationHtml = await deleteConfirmation.Content.ReadAsStringAsync();
		Assert.Contains("permanently delete this Draft Event", deleteConfirmationHtml);
		Assert.Contains("Draft to delete", deleteConfirmationHtml);
		Assert.Contains("Permanently Delete Draft", deleteConfirmationHtml);
		Assert.Contains("Keep Event", deleteConfirmationHtml);
		Assert.Contains("button-danger", deleteConfirmationHtml);
		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			Assert.True(await context.Events.AnyAsync(item => item.Id == draftId));
		}

		var deleteToken = await AntiforgeryTokenAsync(browser, $"/Events/Delete/{draftId}");
		var delete = await browser.PostAsync(
			$"/Events/DeleteConfirmed/{draftId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = deleteToken
			}));
		Assert.Equal("/Events/Manage", RedirectLocation(delete).AbsolutePath);

		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			Assert.False(await context.Events.AnyAsync(item => item.Id == draftId));
		}
	}

	[Fact]
	public async Task Organizer_RejectedPublishAndCancellation_ShowVisibleErrors()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		using var host = CreateHost(database, clock);
		var organizerId = await CreateRoleUserAsync(
			host,
			"organizer-feedback@example.test",
			"Feedback Organizer",
			RoleNames.Organizer);
		var draft = await CreateOwnedEventAsync(
			host,
			organizerId,
			EventStatus.Draft,
			"Feedback Draft");
		var published = await CreateOwnedEventAsync(
			host,
			organizerId,
			EventStatus.Published,
			"Feedback Published");

		using var browser = CreateBrowserClient(host);
		await SignInAsAsync(browser, "organizer-feedback@example.test");
		var initialManage = await browser.GetAsync("/Events/Manage");
		var initialManageHtml = await initialManage.Content.ReadAsStringAsync();
		Assert.Contains("Publish", initialManageHtml);
		Assert.Contains("Cancel Event", initialManageHtml);
		var manageToken = await AntiforgeryTokenAsync(browser, "/Events/Manage");

		clock.Advance(TimeSpan.FromDays(2));

		var rejectedPublish = await browser.PostAsync(
			$"/Events/Publish/{draft.EventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = manageToken
			}));
		Assert.Equal("/Events/Manage", RedirectLocation(rejectedPublish).AbsolutePath);
		var publishErrorPage = await browser.GetAsync("/Events/Manage");
		var publishErrorHtml = await publishErrorPage.Content.ReadAsStringAsync();
		Assert.Contains(
			"A Draft Event can be published only before its start date and time.",
			publishErrorHtml);
		Assert.Contains("role=\"alert\"", publishErrorHtml);

		var rejectedCancellation = await browser.PostAsync(
			$"/Events/Cancel/{published.EventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = manageToken
			}));
		Assert.Equal("/Events/Manage", RedirectLocation(rejectedCancellation).AbsolutePath);
		var cancellationErrorPage = await browser.GetAsync("/Events/Manage");
		var cancellationErrorHtml = await cancellationErrorPage.Content.ReadAsStringAsync();
		Assert.Contains(
			"A Published Event can be cancelled only before it starts.",
			cancellationErrorHtml);
		Assert.Contains("role=\"alert\"", cancellationErrorHtml);

		using var scope = host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		Assert.Equal(
			EventStatus.Draft,
			(await context.Events.SingleAsync(item => item.Id == draft.EventId)).Status);
		Assert.Equal(
			EventStatus.Published,
			(await context.Events.SingleAsync(item => item.Id == published.EventId)).Status);
	}

	[Fact]
	public async Task Participant_RegistrationAndCancellation_ShowSuccessAndErrorFeedback()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		using var host = CreateHost(database, clock);
		var organizerId = await CreateRoleUserAsync(
			host,
			"organizer-registration-feedback@example.test",
			"Registration Feedback Organizer",
			RoleNames.Organizer);
		await CreateParticipantAsync(host);
		var eventData = await CreateOwnedEventAsync(
			host,
			organizerId,
			EventStatus.Published,
			"Registration Feedback Event");

		using var browser = CreateBrowserClient(host);
		await SignInAsync(browser);

		var registerToken = await AntiforgeryTokenAsync(
			browser,
			$"/Events/Details/{eventData.EventId}");
		var registration = await browser.PostAsync(
			$"/Registrations/Register/{eventData.EventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = registerToken
			}));
		Assert.Equal(
			$"/Events/Details/{eventData.EventId}",
			RedirectLocation(registration).AbsolutePath);
		var registrationSuccessPage = await browser.GetAsync(
			$"/Events/Details/{eventData.EventId}");
		var registrationSuccessHtml = await registrationSuccessPage.Content.ReadAsStringAsync();
		Assert.Contains("Registration confirmed.", registrationSuccessHtml);
		Assert.Contains("role=\"status\"", registrationSuccessHtml);

		var duplicateToken = await AntiforgeryTokenAsync(
			browser,
			$"/Events/Details/{eventData.EventId}");
		var duplicate = await browser.PostAsync(
			$"/Registrations/Register/{eventData.EventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = duplicateToken
			}));
		Assert.Equal(
			$"/Events/Details/{eventData.EventId}",
			RedirectLocation(duplicate).AbsolutePath);
		var duplicateErrorPage = await browser.GetAsync(
			$"/Events/Details/{eventData.EventId}");
		var duplicateErrorHtml = await duplicateErrorPage.Content.ReadAsStringAsync();
		Assert.Contains("You are already registered for this Event.", duplicateErrorHtml);
		Assert.Contains("role=\"alert\"", duplicateErrorHtml);

		int registrationId;
		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			registrationId = (await context.Registrations.SingleAsync(
				item => item.EventId == eventData.EventId)).Id;
		}

		var cancellationToken = await AntiforgeryTokenAsync(
			browser,
			"/Registrations/Mine");
		var cancellation = await browser.PostAsync(
			$"/Registrations/Cancel/{registrationId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = cancellationToken
			}));
		Assert.Equal("/Registrations/Mine", RedirectLocation(cancellation).AbsolutePath);
		var cancellationSuccessPage = await browser.GetAsync("/Registrations/Mine");
		var cancellationSuccessHtml = await cancellationSuccessPage.Content.ReadAsStringAsync();
		Assert.Contains(
			"Your Registration was cancelled and the place is available again.",
			cancellationSuccessHtml);
		Assert.Contains("role=\"status\"", cancellationSuccessHtml);

		var secondRegisterToken = await AntiforgeryTokenAsync(
			browser,
			$"/Events/Details/{eventData.EventId}");
		var secondRegistration = await browser.PostAsync(
			$"/Registrations/Register/{eventData.EventId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = secondRegisterToken
			}));
		Assert.Equal(
			$"/Events/Details/{eventData.EventId}",
			RedirectLocation(secondRegistration).AbsolutePath);

		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			registrationId = (await context.Registrations.SingleAsync(
				item => item.EventId == eventData.EventId)).Id;
		}

		var staleCancellationToken = await AntiforgeryTokenAsync(
			browser,
			"/Registrations/Mine");
		clock.Advance(TimeSpan.FromDays(2));
		var rejectedCancellation = await browser.PostAsync(
			$"/Registrations/Cancel/{registrationId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = staleCancellationToken
			}));
		Assert.Equal(
			"/Registrations/Mine",
			RedirectLocation(rejectedCancellation).AbsolutePath);
		var cancellationErrorPage = await browser.GetAsync("/Registrations/Mine");
		var cancellationErrorHtml = await cancellationErrorPage.Content.ReadAsStringAsync();
		Assert.Contains(
			"A Registration can be cancelled only before the Event begins.",
			cancellationErrorHtml);
		Assert.Contains("role=\"alert\"", cancellationErrorHtml);

		using var finalScope = host.Services.CreateScope();
		var finalContext = finalScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		Assert.True(await finalContext.Registrations.AnyAsync(
			item => item.Id == registrationId));
	}

	[Fact]
	public async Task OrganizerRoster_IsOwnerScopedAndAllowsOrganizerAdministratorDualRole()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var ownerId = await CreateRoleUserAsync(
			host, "owner-roster@example.test", "Owner", RoleNames.Organizer);
		var foreignId = await CreateRoleUserAsync(
			host, "foreign-roster@example.test", "Foreign Organizer", RoleNames.Organizer);
		var participantId = await CreateRoleUserAsync(
			host, "participant-roster@example.test", "Roster Participant");
		var dualRoleId = await CreateRoleUserAsync(
			host,
			"dual-roster@example.test",
			"Dual Role",
			RoleNames.Organizer,
			RoleNames.Administrator);
		var adminOnlyEmail = "admin-only-roster@example.test";
		await CreateRoleUserAsync(
			host, adminOnlyEmail, "Admin Only", RoleNames.Administrator);
		var eventData = await CreateOwnedEventAsync(
			host,
			ownerId,
			EventStatus.Published,
			"Owner roster event",
			participantId);

		using (var ownerBrowser = CreateBrowserClient(host))
		{
			await SignInAsAsync(ownerBrowser, "owner-roster@example.test");
			var ownerResponse = await ownerBrowser.GetAsync(
				$"/Events/Registrations/{eventData.EventId}");
			Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);
			var html = await ownerResponse.Content.ReadAsStringAsync();
			Assert.Contains("Roster Participant", html);
			Assert.Contains("participant-roster@example.test", html);
		}

		using (var foreignBrowser = CreateBrowserClient(host))
		{
			await SignInAsAsync(foreignBrowser, "foreign-roster@example.test");
			Assert.Equal(
				HttpStatusCode.NotFound,
				(await foreignBrowser.GetAsync($"/Events/Registrations/{eventData.EventId}")).StatusCode);
			Assert.Equal(
				HttpStatusCode.NotFound,
				(await foreignBrowser.GetAsync($"/Events/Edit/{eventData.EventId}")).StatusCode);

			var manageToken = await AntiforgeryTokenAsync(foreignBrowser, "/Events/Manage");
			var publish = await foreignBrowser.PostAsync(
				$"/Events/Publish/{eventData.EventId}",
				new FormUrlEncodedContent(new Dictionary<string, string>
				{
					["__RequestVerificationToken"] = manageToken
				}));
			Assert.Equal(HttpStatusCode.NotFound, publish.StatusCode);
		}

		using (var participantBrowser = CreateBrowserClient(host))
		{
			await SignInAsAsync(participantBrowser, "participant-roster@example.test");
			await AssertAccessDeniedAsync(
				participantBrowser,
				$"/Events/Registrations/{eventData.EventId}");
		}

		using (var dualRoleBrowser = CreateBrowserClient(host))
		{
			await SignInAsAsync(dualRoleBrowser, "dual-roster@example.test");
			Assert.Equal(
				HttpStatusCode.OK,
				(await dualRoleBrowser.GetAsync($"/Events/Registrations/{eventData.EventId}")).StatusCode);
		}

		using (var adminOnlyBrowser = CreateBrowserClient(host))
		{
			await SignInAsAsync(adminOnlyBrowser, adminOnlyEmail);
			await AssertAccessDeniedAsync(
				adminOnlyBrowser,
				$"/Events/Registrations/{eventData.EventId}");
		}
	}

	[Fact]
	public async Task Administrator_HttpRoleAndCategoryWorkflowsRequireAntiforgery()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var adminEmail = "admin-workflows@example.test";
		await CreateRoleUserAsync(
			host, adminEmail, "Workflow Administrator", RoleNames.Administrator);
		await CreateRoleUserAsync(
			host, "organizer-role-bootstrap@example.test", "Organizer Role Bootstrap", RoleNames.Organizer);
		var targetEmail = "role-target@example.test";
		var targetId = await CreateRoleUserAsync(host, targetEmail, "Role Target");
		using var browser = CreateBrowserClient(host);
		await SignInAsAsync(browser, adminEmail, "/Admin/Index");

		Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync("/AdminUsers")).StatusCode);
		Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync("/AdminCategories")).StatusCode);

		var missingToken = await browser.PostAsync(
			$"/AdminUsers/GrantOrganizer/{targetId}",
			new FormUrlEncodedContent(new Dictionary<string, string>()));
		Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);

		var grantToken = await AntiforgeryTokenAsync(browser, "/AdminUsers");
		var grant = await browser.PostAsync(
			$"/AdminUsers/GrantOrganizer/{targetId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = grantToken
			}));
		Assert.Equal("/AdminUsers", RedirectLocation(grant).AbsolutePath);

		using (var scope = host.Services.CreateScope())
		{
			var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			var target = await users.FindByIdAsync(targetId);
			Assert.NotNull(target);
			Assert.True(await users.IsInRoleAsync(target!, RoleNames.Organizer));
		}

		var removeToken = await AntiforgeryTokenAsync(browser, "/AdminUsers");
		var remove = await browser.PostAsync(
			$"/AdminUsers/RemoveOrganizer/{targetId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = removeToken
			}));
		Assert.Equal("/AdminUsers", RedirectLocation(remove).AbsolutePath);

		using (var scope = host.Services.CreateScope())
		{
			var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			var target = await users.FindByIdAsync(targetId);
			Assert.NotNull(target);
			Assert.False(await users.IsInRoleAsync(target!, RoleNames.Organizer));
		}

		var categoryToken = await AntiforgeryTokenAsync(browser, "/AdminCategories/Create");
		var categoryCreate = await browser.PostAsync(
			"/AdminCategories/Create",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Name"] = "HTTP Admin Category",
				["__RequestVerificationToken"] = categoryToken
			}));
		Assert.True(
			categoryCreate.StatusCode == HttpStatusCode.Redirect,
			await categoryCreate.Content.ReadAsStringAsync());
		Assert.Equal("/AdminCategories", RedirectLocation(categoryCreate).AbsolutePath);

		int categoryId;
		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			categoryId = (await context.Categories.SingleAsync(
				category => category.Name == "HTTP Admin Category")).Id;
		}

		var editToken = await AntiforgeryTokenAsync(browser, $"/AdminCategories/Edit/{categoryId}");
		var categoryEdit = await browser.PostAsync(
			$"/AdminCategories/Edit/{categoryId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Name"] = "Updated HTTP Admin Category",
				["__RequestVerificationToken"] = editToken
			}));
		Assert.Equal("/AdminCategories", RedirectLocation(categoryEdit).AbsolutePath);

		var deleteToken = await AntiforgeryTokenAsync(browser, $"/AdminCategories/Delete/{categoryId}");
		var categoryDelete = await browser.PostAsync(
			$"/AdminCategories/DeleteConfirmed/{categoryId}",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["__RequestVerificationToken"] = deleteToken
			}));
		Assert.Equal("/AdminCategories", RedirectLocation(categoryDelete).AbsolutePath);

		using (var scope = host.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
			Assert.False(await context.Categories.AnyAsync(
				category => category.Id == categoryId));
		}

		using (var nonAdministrator = CreateBrowserClient(host))
		{
			await CreateRoleUserAsync(host, "not-admin@example.test", "Not Administrator");
			await SignInAsAsync(nonAdministrator, "not-admin@example.test");
			await AssertAccessDeniedAsync(nonAdministrator, "/AdminUsers");
			await AssertAccessDeniedAsync(nonAdministrator, "/AdminCategories");
		}
	}

	[Fact]
	public async Task Anonymous_PublicCatalog_RemainsAccessible()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		using var browser = CreateBrowserClient(host);
		using var response = await browser.GetAsync("/Events");
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Contains("text/html", response.Content.Headers.ContentType?.MediaType ?? "");
	}
	[Fact]
	public async Task Organizer_CrossOwnerPublishRefusal_DoesNotChangePersistedEvent()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var ownerId = await CreateRoleUserAsync(host, "owner-boundary@example.test", "Owner", RoleNames.Organizer);
		await CreateRoleUserAsync(host, "foreign-boundary@example.test", "Foreign", RoleNames.Organizer);
		var seeded = await CreateOwnedEventAsync(host, ownerId, EventStatus.Draft, "Protected Draft");
		using var browser = CreateBrowserClient(host);
		await SignInAsAsync(browser, "foreign-boundary@example.test");
		var token = await AntiforgeryTokenAsync(browser, "/Events/Manage");
		using var response = await browser.PostAsync($"/Events/Publish/{seeded.EventId}",
			new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = token }));
		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
		using var scope = host.Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		var persisted = await context.Events.AsNoTracking().SingleAsync(e => e.Id == seeded.EventId);
		Assert.Equal(EventStatus.Draft, persisted.Status);
		Assert.Equal(ownerId, persisted.OrganizerId);
	}
	[Fact]
	public async Task EveryStateChangingPost_RejectsMissingAntiforgeryToken()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await CreateRoleUserAsync(
			host, "organizer-csrf@example.test", "CSRF Organizer", RoleNames.Organizer);
		await CreateRoleUserAsync(
			host, "admin-csrf@example.test", "CSRF Administrator", RoleNames.Administrator);
		await CreateRoleUserAsync(host, "participant-csrf@example.test", "CSRF Participant");
		var targetId = await CreateRoleUserAsync(host, "target-csrf@example.test", "CSRF Target");

		using (var anonymous = CreateBrowserClient(host))
		{
			await AssertMissingAntiforgeryRejectedAsync(anonymous, "/Account/Register");
			await AssertMissingAntiforgeryRejectedAsync(anonymous, "/Account/Login");
		}

		using (var participant = CreateBrowserClient(host))
		{
			await SignInAsAsync(participant, "participant-csrf@example.test");
			await AssertMissingAntiforgeryRejectedAsync(participant, "/Account/Logout");
			await AssertMissingAntiforgeryRejectedAsync(participant, "/Registrations/Register/1");
			await AssertMissingAntiforgeryRejectedAsync(participant, "/Registrations/Cancel/1");
		}

		using (var organizer = CreateBrowserClient(host))
		{
			await SignInAsAsync(organizer, "organizer-csrf@example.test");
			await AssertMissingAntiforgeryRejectedAsync(organizer, "/Events/Create");
			await AssertMissingAntiforgeryRejectedAsync(organizer, "/Events/Publish/1");
			await AssertMissingAntiforgeryRejectedAsync(organizer, "/Events/Cancel/1");
			await AssertMissingAntiforgeryRejectedAsync(organizer, "/Events/Edit/1");
			await AssertMissingAntiforgeryRejectedAsync(organizer, "/Events/DeleteConfirmed/1");
		}

		using (var administrator = CreateBrowserClient(host))
		{
			await SignInAsAsync(administrator, "admin-csrf@example.test");
			await AssertMissingAntiforgeryRejectedAsync(administrator, "/Admin/CancelEvent/1");
			await AssertMissingAntiforgeryRejectedAsync(administrator, "/AdminCategories/Create");
			await AssertMissingAntiforgeryRejectedAsync(administrator, "/AdminCategories/Edit/1");
			await AssertMissingAntiforgeryRejectedAsync(administrator, "/AdminCategories/DeleteConfirmed/1");
			await AssertMissingAntiforgeryRejectedAsync(
				administrator,
				$"/AdminUsers/GrantOrganizer/{targetId}");
			await AssertMissingAntiforgeryRejectedAsync(
				administrator,
				$"/AdminUsers/RemoveOrganizer/{targetId}");
		}
	}
}
