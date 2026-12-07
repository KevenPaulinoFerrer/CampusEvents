using System.Net;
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

	private static async Task SignInAsync(HttpClient browser)
	{
		var token = await AntiforgeryTokenAsync(
			browser,
			"/Account/Login");
		var response = await browser.PostAsync(
			"/Account/Login",
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["Email"] = ParticipantEmail,
				["Password"] = ParticipantPassword,
				["ReturnUrl"] = "/Participant",
				["__RequestVerificationToken"] = token
			}));
		Assert.Equal("/Participant", RedirectLocation(response).AbsolutePath);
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
}
