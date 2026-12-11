using CampusEvents.Controllers;
using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class LifecycleAndAdminTests
{
	private static FakeTimeProvider FixedClock()
	{
		var clock = new FakeTimeProvider(
			new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
		clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone(
			"LifecycleUtcMinus4",
			TimeSpan.FromHours(-4),
			"CEMS lifecycle UTC-04",
			"CEMS lifecycle UTC-04"));
		return clock;
	}

	private static async Task<(int EventId, int CategoryId, string OrganizerId)> SeedEventAsync(
		IsolatedSqlServerDatabase database,
		EventStatus status,
		DateTime start,
		int capacity = 10)
	{
		await using var db = database.CreateContext();
		var organizer = new ApplicationUser
		{
			Id = Guid.NewGuid().ToString("N"),
			UserName = "owner@test.local",
			Email = "owner@test.local",
			DisplayName = "Owner"
		};
		var category = new Category { Name = "Lifecycle Category" };
		db.Users.Add(organizer);
		db.Categories.Add(category);
		await db.SaveChangesAsync();

		var item = new Event
		{
			Title = "Lifecycle Event",
			Description = "Lifecycle test",
			Location = "Campus",
			StartDateTime = start,
			EndDateTime = start.AddHours(2),
			Capacity = capacity,
			Status = status,
			CreatedAt = start.AddDays(-7),
			CategoryId = category.Id,
			OrganizerId = organizer.Id
		};
		db.Events.Add(item);
		await db.SaveChangesAsync();
		return (item.Id, category.Id, organizer.Id);
	}

	private static void ConfigureTempData(Controller controller)
	{
		controller.TempData = new TempDataDictionary(
			new DefaultHttpContext(),
			new DictionaryTempDataProvider());
	}

	private sealed class DictionaryTempDataProvider : ITempDataProvider
	{
		private readonly Dictionary<string, object> _values = new();

		public IDictionary<string, object> LoadTempData(HttpContext context) =>
			new Dictionary<string, object>(_values);

		public void SaveTempData(
			HttpContext context,
			IDictionary<string, object> values)
		{
			_values.Clear();
			foreach (var value in values)
			{
				_values[value.Key] = value.Value;
			}
		}
	}

	[Fact]
	public async Task Category_Name_IsCaseInsensitiveUnique()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		await using var arrange = database.CreateContext();
		arrange.Categories.Add(new Category { Name = "Technology" });
		await arrange.SaveChangesAsync();

		await using var duplicateContext = database.CreateContext();
		duplicateContext.Categories.Add(
			new Category { Name = "technology" });

		await Assert.ThrowsAsync<DbUpdateException>(
			async () => await duplicateContext.SaveChangesAsync());
	}

	[Fact]
	public async Task Category_Delete_RejectsCategoryInUse()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		var now = FixedClock().GetLocalNow().DateTime;
		var seed = await SeedEventAsync(
			database,
			EventStatus.Published,
			now.AddDays(1));

		await using var context = database.CreateContext();
		var controller = new AdminCategoriesController(context);
		ConfigureTempData(controller);

		var result = await controller.DeleteConfirmed(seed.CategoryId);
		var redirect =
			Assert.IsType<RedirectToActionResult>(result);
		Assert.Equal(nameof(AdminCategoriesController.Index),
			redirect.ActionName);
		Assert.Equal(
			"This Category is in use and cannot be deleted.",
			controller.TempData["ErrorMessage"]);
		Assert.True(await context.Events
			.AnyAsync(item => item.CategoryId == seed.CategoryId));
	}

	[Fact]
	public async Task Category_Create_RejectsCaseInsensitiveDuplicate()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		await using var context = database.CreateContext();
		context.Categories.Add(new Category { Name = "Technology" });
		await context.SaveChangesAsync();

		var controller = new AdminCategoriesController(context);
		var model = new CategoryInputModel { Name = "technology" };

		var result = await controller.Create(model);
		var view = Assert.IsType<ViewResult>(result);
		Assert.False(controller.ModelState.IsValid);
		Assert.Equal(model, view.Model);
	}

	[Fact]
	public async Task Category_Edit_RejectsDuplicateName()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		await using var context = database.CreateContext();
		context.Categories.AddRange(
			new Category { Name = "Technology" },
			new Category { Name = "Arts" });
		await context.SaveChangesAsync();
		var arts = await context.Categories
			.SingleAsync(category => category.Name == "Arts");
		var controller = new AdminCategoriesController(context);
		var model = new CategoryInputModel { Name = " TECHNOLOGY " };

		var result = await controller.Edit(arts.Id, model);

		Assert.IsType<ViewResult>(result);
		Assert.False(controller.ModelState.IsValid);
		Assert.Contains(
			"already exists",
			controller.ModelState
				[nameof(CategoryInputModel.Name)]!
				.Errors
				.Single()
				.ErrorMessage);
	}

	[Fact]
	public async Task Administrator_Cancel_CancelsFuturePublishedEvent()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var seed = await SeedEventAsync(
			database,
			EventStatus.Published,
			clock.GetLocalNow().DateTime.AddDays(1));

		await using var context = database.CreateContext();
		var controller = new AdminController(context, clock);
		ConfigureTempData(controller);

		var result = await controller.CancelEvent(seed.EventId);

		Assert.IsType<RedirectToActionResult>(result);
		var eventItem = await context.Events
			.SingleAsync(item => item.Id == seed.EventId);
		Assert.Equal(EventStatus.Cancelled, eventItem.Status);
		Assert.Equal(
			"Lifecycle Event was cancelled by an Administrator.",
			controller.TempData["StatusMessage"]);
	}

	[Fact]
	public async Task Administrator_Cancel_RefusesStartedEvent()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var seed = await SeedEventAsync(
			database,
			EventStatus.Published,
			clock.GetLocalNow().DateTime.AddMinutes(-1));

		await using var context = database.CreateContext();
		var controller = new AdminController(context, clock);
		ConfigureTempData(controller);

		var result = await controller.CancelEvent(seed.EventId);

		Assert.IsType<RedirectToActionResult>(result);
		var eventItem = await context.Events
			.SingleAsync(item => item.Id == seed.EventId);
		Assert.Equal(EventStatus.Published, eventItem.Status);
		Assert.Equal(
			"A Published Event can be cancelled only before it starts.",
			controller.TempData["ErrorMessage"]);
	}

	[Fact]
	public async Task Administrator_Cancel_RefusesDraftEvent()
	{
		await using var database =
			await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var seed = await SeedEventAsync(
			database,
			EventStatus.Draft,
			clock.GetLocalNow().DateTime.AddDays(1));

		await using var context = database.CreateContext();
		var controller = new AdminController(context, clock);
		ConfigureTempData(controller);

		await controller.CancelEvent(seed.EventId);

		var eventItem = await context.Events
			.SingleAsync(item => item.Id == seed.EventId);
		Assert.Equal(EventStatus.Draft, eventItem.Status);
		Assert.Equal(
			"Only a Published Event can be cancelled.",
			controller.TempData["ErrorMessage"]);
	}


	[Fact]
	public async Task Administrator_Cancel_AtExactStart_RefusesMutation()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var seed = await SeedEventAsync(database, EventStatus.Published,
			clock.GetLocalNow().DateTime);
		await using (var context = database.CreateContext())
		{
			var controller = new AdminController(context, clock);
			ConfigureTempData(controller);
			Assert.IsType<RedirectToActionResult>(await controller.CancelEvent(seed.EventId));
			Assert.Equal("A Published Event can be cancelled only before it starts.",
				controller.TempData["ErrorMessage"]);
		}
		await using var verify = database.CreateContext();
		Assert.Equal(EventStatus.Published,
			(await verify.Events.AsNoTracking().SingleAsync(e => e.Id == seed.EventId)).Status);
	}

	[Fact]
	public async Task Administrator_Cancel_AlreadyCancelledEvent_RemainsCancelled()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var seed = await SeedEventAsync(database, EventStatus.Cancelled,
			clock.GetLocalNow().DateTime.AddDays(1));
		await using (var context = database.CreateContext())
		{
			var controller = new AdminController(context, clock);
			ConfigureTempData(controller);
			await controller.CancelEvent(seed.EventId);
			Assert.Equal("Only a Published Event can be cancelled.",
				controller.TempData["ErrorMessage"]);
		}
		await using var verify = database.CreateContext();
		Assert.Equal(EventStatus.Cancelled,
			(await verify.Events.AsNoTracking().SingleAsync(e => e.Id == seed.EventId)).Status);
	}

	[Fact]
	public async Task Category_RejectedRename_DoesNotChangePersistedName()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		int categoryId;
		await using (var seed = database.CreateContext())
		{
			var category = new Category { Name = "Arts" };
			seed.Categories.AddRange(category, new Category { Name = "Technology" });
			await seed.SaveChangesAsync();
			categoryId = category.Id;
		}
		await using (var context = database.CreateContext())
		{
			var controller = new AdminCategoriesController(context);
			var result = await controller.Edit(categoryId,
				new CategoryInputModel { Name = " TECHNOLOGY " });
			Assert.IsType<ViewResult>(result);
			Assert.False(controller.ModelState.IsValid);
		}
		await using var verify = database.CreateContext();
		Assert.Equal("Arts", (await verify.Categories.AsNoTracking()
			.SingleAsync(c => c.Id == categoryId)).Name);
	}
}
