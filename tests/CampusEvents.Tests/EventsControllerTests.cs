using System.Data.Common;
using CampusEvents.Controllers;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;

namespace CampusEvents.Tests;

public class EventsControllerTests
{
	private sealed class SqlCommandCaptureInterceptor : DbCommandInterceptor
	{
		public List<string> Commands { get; } = [];

		public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
			DbCommand command,
			CommandEventData eventData,
			InterceptionResult<DbDataReader> result,
			CancellationToken cancellationToken = default)
		{
			Commands.Add(command.CommandText);
			return ValueTask.FromResult(result);
		}
	}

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

	private static Event MakeEvent(
		string title,
		EventStatus status,
		DateTime start,
		int categoryId,
		string organizerId,
		int capacity = 50)
	{
		return new Event
		{
			Title = title,
			Description = "CEMS relational regression",
			Location = "Campus Student Center",
			StartDateTime = start,
			EndDateTime = start.AddHours(2),
			Capacity = capacity,
			Status = status,
			CreatedAt = start.AddDays(-7),
			CategoryId = categoryId,
			OrganizerId = organizerId
		};
	}

	private static EventsController CreateController(
		ApplicationDbContext context,
		FakeTimeProvider clock)
	{
		var httpContext = new DefaultHttpContext();
		var actionContext = new ActionContext(
			httpContext,
			new RouteData(),
			new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor());
		var controller = new EventsController(
			NullLogger<EventsController>.Instance,
			clock,
			context,
			null!)
		{
			ControllerContext = new ControllerContext
			{
				HttpContext = httpContext
			}
		};
		controller.Url = new TestUrlHelper(actionContext);
		return controller;
	}

	private sealed class TestUrlHelper : IUrlHelper
	{
		public TestUrlHelper(ActionContext actionContext)
		{
			ActionContext = actionContext;
		}

		public ActionContext ActionContext { get; }
		public string? Action(UrlActionContext context) =>
			context.Action is null ? "/Events" : $"/Events/{context.Action}";
		public string? Content(string? contentPath) => contentPath;
		public bool IsLocalUrl(string? url) => url?.StartsWith('/') == true;
		public string? Link(string? routeName, object? values) => null;
		public string? RouteUrl(UrlRouteContext context) => null;
	}

	[Fact]
	public async Task Index_ComposesSearchCategoryAndPageInSqlBeforeMaterializing()
	{
		var clock = FixedClock();
		var now = clock.GetLocalNow().DateTime;
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();

		int selectedCategoryId;
		await using (var arrange = database.CreateContext())
		{
			var selectedCategory = new Category { Name = "Selected Category" };
			var otherCategory = new Category { Name = "Other Category" };
			var organizer = new ApplicationUser
			{
				Id = "query-organizer",
				DisplayName = "Query Organizer"
			};
			arrange.Categories.AddRange(selectedCategory, otherCategory);
			arrange.Users.Add(organizer);
			await arrange.SaveChangesAsync();
			selectedCategoryId = selectedCategory.Id;

			for (var number = 1; number <= 55; number++)
			{
				var categoryId = number <= 30
					? selectedCategory.Id
					: otherCategory.Id;
				arrange.Events.Add(MakeEvent(
					$"Workshop match {number:00}",
					EventStatus.Published,
					now.AddDays(number),
					categoryId,
					organizer.Id));
			}

			await arrange.SaveChangesAsync();
		}

		var interceptor = new SqlCommandCaptureInterceptor();
		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseSqlServer(database.ConnectionString)
			.AddInterceptors(interceptor)
			.Options;
		await using var verify = new ApplicationDbContext(options);
		var controller = CreateController(verify, clock);
		controller.Request.QueryString =
			new QueryString("?pageSize=10");

		var result = Assert.IsType<ViewResult>(
			await controller.Index("match", selectedCategoryId, 2, 10));
		var model = Assert.IsType<EventSearchViewModel>(result.Model);
		var eventQueries = interceptor.Commands
			.Where(command => command.Contains("[Events]", StringComparison.Ordinal))
			.ToArray();

		Assert.Equal(30, model.TotalCount);
		Assert.Equal(10, model.Events.Count);
		Assert.Equal(2, model.CurrentPage);
		Assert.Contains(eventQueries, command =>
			command.Contains("COUNT(", StringComparison.OrdinalIgnoreCase) &&
			command.Contains("LIKE", StringComparison.OrdinalIgnoreCase) &&
			command.Contains("[CategoryId]", StringComparison.Ordinal) &&
			command.Contains("[Status]", StringComparison.Ordinal) &&
			command.Contains("[StartDateTime]", StringComparison.Ordinal));
		Assert.Contains(eventQueries, command =>
			command.Contains("OFFSET", StringComparison.OrdinalIgnoreCase) &&
			command.Contains("FETCH NEXT", StringComparison.OrdinalIgnoreCase) &&
			command.Contains("LIKE", StringComparison.OrdinalIgnoreCase) &&
			command.Contains("[CategoryId]", StringComparison.Ordinal) &&
			command.Contains("[Status]", StringComparison.Ordinal) &&
			command.Contains("[StartDateTime]", StringComparison.Ordinal));
	}

	[Fact]
	public async Task Index_ReturnsPublishedUpcomingEventsInChronologicalOrder()
	{
		var clock = FixedClock();
		var now = clock.GetLocalNow().DateTime;
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();

		await using (var arrange = database.CreateContext())
		{
			var category = new Category { Name = "Academic" };
			var organizer = new ApplicationUser
			{
				Id = "catalog-organizer",
				DisplayName = "Campus Events Office"
			};
			arrange.Categories.Add(category);
			arrange.Users.Add(organizer);
			await arrange.SaveChangesAsync();

			arrange.Events.AddRange(
				MakeEvent("Later Workshop", EventStatus.Published, now.AddDays(10), category.Id, organizer.Id),
				MakeEvent("Earlier Seminar", EventStatus.Published, now.AddDays(2), category.Id, organizer.Id),
				MakeEvent("Draft Planning", EventStatus.Draft, now.AddDays(3), category.Id, organizer.Id),
				MakeEvent("Cancelled Mixer", EventStatus.Cancelled, now.AddDays(4), category.Id, organizer.Id),
				MakeEvent("Past Panel", EventStatus.Published, now.AddDays(-2), category.Id, organizer.Id));
			await arrange.SaveChangesAsync();
		}

		await using var verify = database.CreateContext();
		var controller = CreateController(verify, clock);
		var view = Assert.IsType<ViewResult>(
			await controller.Index(null, null, 1, 10));
		var model = Assert.IsType<EventSearchViewModel>(view.Model);

		Assert.Equal(2, model.TotalCount);
		Assert.Equal(1, model.TotalPages);
		Assert.Equal(10, model.PageSize);
		Assert.Collection(
			model.Events,
			item => Assert.Equal("Earlier Seminar", item.Title),
			item => Assert.Equal("Later Workshop", item.Title));
		Assert.All(model.Events, item => Assert.Equal(EventStatus.Published, item.Status));
	}

	[Fact]
	public async Task Details_DraftOrMissing_ReturnsEventNotFoundWith404()
	{
		var clock = FixedClock();
		var now = clock.GetLocalNow().DateTime;
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		int draftId;

		await using (var arrange = database.CreateContext())
		{
			var category = new Category { Name = "Social" };
			var organizer = new ApplicationUser
			{
				Id = "details-organizer",
				DisplayName = "Student Activities"
			};
			arrange.Categories.Add(category);
			arrange.Users.Add(organizer);
			await arrange.SaveChangesAsync();
			var draft = MakeEvent(
				"Unpublished Mixer",
				EventStatus.Draft,
				now.AddDays(5),
				category.Id,
				organizer.Id);
			arrange.Events.Add(draft);
			await arrange.SaveChangesAsync();
			draftId = draft.Id;
		}

		await using var verify = database.CreateContext();
		foreach (var requestedId in new[] { draftId, int.MaxValue })
		{
			var controller = CreateController(verify, clock);
			var result = Assert.IsType<ViewResult>(
				await controller.Details(requestedId));
			Assert.Equal("EventNotFound", result.ViewName);
			Assert.Equal(StatusCodes.Status404NotFound, controller.Response.StatusCode);
		}
	}

	[Fact]
	public async Task Index_SearchAndCategory_ReturnsOnlyMatchingPublicEvents()
	{
		var clock = FixedClock();
		var now = clock.GetLocalNow().DateTime;
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();

		await using (var arrange = database.CreateContext())
		{
			var academic = new Category { Name = "Academic" };
			var social = new Category { Name = "Social" };
			var organizer = new ApplicationUser
			{
				Id = "filter-organizer",
				DisplayName = "Learning Office"
			};
			arrange.Categories.AddRange(academic, social);
			arrange.Users.Add(organizer);
			await arrange.SaveChangesAsync();

			arrange.Events.AddRange(
				MakeEvent("Library Workshop", EventStatus.Published, now.AddDays(2), academic.Id, organizer.Id),
				MakeEvent("Study Skills", EventStatus.Published, now.AddDays(3), academic.Id, organizer.Id),
				MakeEvent("Library Mixer", EventStatus.Published, now.AddDays(4), social.Id, organizer.Id),
				MakeEvent("Library Draft", EventStatus.Draft, now.AddDays(5), academic.Id, organizer.Id),
				MakeEvent("Library Archive", EventStatus.Published, now.AddDays(-2), academic.Id, organizer.Id));
			await arrange.SaveChangesAsync();
		}

		await using var verify = database.CreateContext();
		var academicId = await verify.Categories
			.Where(category => category.Name == "Academic")
			.Select(category => category.Id)
			.SingleAsync();
		var controller = CreateController(verify, clock);
		var view = Assert.IsType<ViewResult>(
			await controller.Index("Library", academicId, 1, 10));
		var model = Assert.IsType<EventSearchViewModel>(view.Model);

		Assert.Equal(1, model.TotalCount);
		Assert.Equal("Library Workshop", Assert.Single(model.Events).Title);
		Assert.Equal("Library", model.Search);
		Assert.Equal(academicId, model.CategoryId);
	}

	[Theory]
	[InlineData(10, 6)]
	[InlineData(25, 3)]
	[InlineData(50, 2)]
	public async Task Index_Pagination_UsesAllowedSizes(
		int pageSize,
		int expectedPages)
	{
		var clock = FixedClock();
		var now = clock.GetLocalNow().DateTime;
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();

		await using (var arrange = database.CreateContext())
		{
			var category = new Category { Name = "Academic" };
			var organizer = new ApplicationUser
			{
				Id = "paging-organizer",
				DisplayName = "Campus Programs"
			};
			arrange.Categories.Add(category);
			arrange.Users.Add(organizer);
			await arrange.SaveChangesAsync();

			for (var number = 1; number <= 55; number++)
			{
				arrange.Events.Add(MakeEvent(
					$"Campus Workshop {number:00}",
					EventStatus.Published,
					now.AddDays(1 + (number - 1) / 2),
					category.Id,
					organizer.Id));
			}
			await arrange.SaveChangesAsync();
		}

		await using var verify = database.CreateContext();
		var controller = CreateController(verify, clock);
		var view = Assert.IsType<ViewResult>(
			await controller.Index(null, null, 999, pageSize));
		var model = Assert.IsType<EventSearchViewModel>(view.Model);

		Assert.Equal(55, model.TotalCount);
		Assert.Equal(expectedPages, model.TotalPages);
		Assert.Equal(expectedPages, model.CurrentPage);
		Assert.Equal(pageSize, model.PageSize);
		Assert.Equal(new[] { 10, 25, 50 }, model.PageSizeOptions);
	}

	[Theory]
	[InlineData(0, 1)]
	[InlineData(-3, 1)]
	[InlineData(999, 2)]
	public async Task Index_InvalidPageNumber_NormalizesToFirstOrLastPage(
		int requestedPage,
		int expectedPage)
	{
		var clock = FixedClock();
		var now = clock.GetLocalNow().DateTime;
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();

		await using (var arrange = database.CreateContext())
		{
			var category = new Category { Name = "Academic" };
			var organizer = new ApplicationUser
			{
				Id = "boundary-organizer",
				DisplayName = "Campus Office"
			};
			arrange.Categories.Add(category);
			arrange.Users.Add(organizer);
			await arrange.SaveChangesAsync();
			for (var number = 1; number <= 11; number++)
			{
				arrange.Events.Add(MakeEvent(
					$"Workshop {number}",
					EventStatus.Published,
					now.AddDays(number),
					category.Id,
					organizer.Id));
			}
			await arrange.SaveChangesAsync();
		}

		await using var verify = database.CreateContext();
		var controller = CreateController(verify, clock);
		var view = Assert.IsType<ViewResult>(
			await controller.Index(null, null, requestedPage, 10));
		var model = Assert.IsType<EventSearchViewModel>(view.Model);
		Assert.Equal(expectedPage, model.CurrentPage);
	}

	[Theory]
	[InlineData("1")]
	[InlineData("abc")]
	[InlineData("-10")]
	public async Task Index_UnsupportedPageSize_ReturnsBadRequest(
		string requestedSize)
	{
		var clock = FixedClock();
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		await using var verify = database.CreateContext();
		var controller = CreateController(verify, clock);
		controller.Request.QueryString =
			QueryString.Create("pageSize", requestedSize);
		int? boundValue = int.TryParse(requestedSize, out var value) ? value : null;

		var view = Assert.IsType<ViewResult>(
			await controller.Index(null, null, null, boundValue));

		Assert.Equal("BadRequest", view.ViewName);
		Assert.Equal(StatusCodes.Status400BadRequest, controller.Response.StatusCode);
		Assert.IsType<ErrorPageViewModel>(view.Model);
	}

	[Fact]
	public async Task Index_EmptyCatalog_ReturnsUsableEmptyPage()
	{
		var clock = FixedClock();
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		await using var context = database.CreateContext();
		var controller = CreateController(context, clock);
		var view = Assert.IsType<ViewResult>(await controller.Index(null, null, 1, 10));
		var model = Assert.IsType<EventSearchViewModel>(view.Model);
		Assert.Empty(model.Events);
		Assert.Equal(0, model.TotalCount);
		Assert.Equal(1, model.CurrentPage);
	}
	[Fact]
	public async Task Index_SearchWithoutMatches_DoesNotExposeDraftsOrCancelledEvents()
	{
		var clock = FixedClock();
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		await using (var seed = database.CreateContext())
		{
			var category = new Category { Name = "Hidden" };
			var owner = new ApplicationUser { Id = "hidden-owner", DisplayName = "Owner" };
			seed.Categories.Add(category);
			seed.Users.Add(owner);
			await seed.SaveChangesAsync();
			seed.Events.AddRange(
				MakeEvent("Secret Draft", EventStatus.Draft, clock.GetLocalNow().DateTime.AddDays(1), category.Id, owner.Id),
				MakeEvent("Secret Cancelled", EventStatus.Cancelled, clock.GetLocalNow().DateTime.AddDays(2), category.Id, owner.Id));
			await seed.SaveChangesAsync();
		}
		await using var context = database.CreateContext();
		var view = Assert.IsType<ViewResult>(await CreateController(context, clock).Index("Secret", null, 1, 10));
		var model = Assert.IsType<EventSearchViewModel>(view.Model);
		Assert.Empty(model.Events);
		Assert.Equal(0, model.TotalCount);
	}
	[Fact]
	public async Task Details_PublishedEvent_ProvidesCapacityModel()
	{
		var clock = FixedClock();
		var now = clock.GetLocalNow().DateTime;
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		int eventId;

		await using (var arrange = database.CreateContext())
		{
			var category = new Category { Name = "Details" };
			var organizer = new ApplicationUser
			{
				Id = "details-owner",
				DisplayName = "Events Team"
			};
			var participant = new ApplicationUser
			{
				Id = "details-participant",
				DisplayName = "Participant"
			};
			arrange.Categories.Add(category);
			arrange.Users.AddRange(organizer, participant);
			await arrange.SaveChangesAsync();

			var eventItem = MakeEvent(
				"Capacity Workshop",
				EventStatus.Published,
				now.AddDays(5),
				category.Id,
				organizer.Id,
				2);
			arrange.Events.Add(eventItem);
			await arrange.SaveChangesAsync();
			eventId = eventItem.Id;

			arrange.Registrations.Add(new Registration
			{
				UserId = participant.Id,
				EventId = eventId,
				CreatedAt = now
			});
			await arrange.SaveChangesAsync();
		}

		await using var verify = database.CreateContext();
		var controller = CreateController(verify, clock);
		var view = Assert.IsType<ViewResult>(
			await controller.Details(eventId));
		var model = Assert.IsType<EventDetailsViewModel>(view.Model);

		Assert.Equal(1, model.CurrentRegistrationCount);
		Assert.Equal(1, model.RemainingCapacity);
		Assert.False(model.IsCurrentUserRegistered);
	}
}
