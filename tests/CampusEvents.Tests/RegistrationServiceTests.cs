using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class RegistrationServiceTests
{
	private static FakeTimeProvider FixedClock()
	{
		var clock = new FakeTimeProvider(
			new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
		clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone(
			"RegistrationUtcMinus4",
			TimeSpan.FromHours(-4),
			"CEMS UTC-04 test zone",
			"CEMS UTC-04 test zone"));
		return clock;
	}

	private static async Task<(int EventId, string UserA, string UserB)> ScenarioAsync(
		IsolatedSqlServerDatabase database,
		EventStatus status,
		int capacity,
		FakeTimeProvider clock)
	{
		await using var db = database.CreateContext();
		var organizer = new ApplicationUser
		{
			Id = Guid.NewGuid().ToString("N"),
			UserName = "organizer@test.local",
			Email = "organizer@test.local",
			DisplayName = "Test Organizer"
		};
		var userA = new ApplicationUser
		{
			Id = Guid.NewGuid().ToString("N"),
			UserName = "a@test.local",
			Email = "a@test.local",
			DisplayName = "Test A"
		};
		var userB = new ApplicationUser
		{
			Id = Guid.NewGuid().ToString("N"),
			UserName = "b@test.local",
			Email = "b@test.local",
			DisplayName = "Test B"
		};
		db.Users.AddRange(organizer, userA, userB);

		var category = new Category { Name = "Concurrency Test Category" };
		db.Categories.Add(category);
		await db.SaveChangesAsync();

		var start = clock.GetLocalNow().DateTime.AddDays(1);
		var item = new Event
		{
			Title = "Capacity Test Event",
			Description = "Current Registration test",
			Location = "Library Room",
			CategoryId = category.Id,
			OrganizerId = organizer.Id,
			Status = status,
			StartDateTime = start,
			EndDateTime = start.AddHours(2),
			Capacity = capacity,
			CreatedAt = clock.GetLocalNow().DateTime
		};
		db.Events.Add(item);
		await db.SaveChangesAsync();

		return (item.Id, userA.Id, userB.Id);
	}

	[Fact]
	public async Task DraftEvent_IsUnavailable()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var (eventId, userA, _) =
			await ScenarioAsync(database, EventStatus.Draft, 2, clock);
		await using var db = database.CreateContext();

		var result = await new RegistrationService(db, clock)
			.TryRegisterAsync(userA, eventId);

		Assert.Equal(RegistrationAttemptStatus.Unavailable, result);
		Assert.Equal(0, await db.Registrations.CountAsync());
	}

	[Fact]
	public async Task CancelledEvent_IsUnavailable()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var (eventId, userA, _) =
			await ScenarioAsync(database, EventStatus.Cancelled, 2, clock);
		await using var db = database.CreateContext();

		var result = await new RegistrationService(db, clock)
			.TryRegisterAsync(userA, eventId);

		Assert.Equal(RegistrationAttemptStatus.Unavailable, result);
		Assert.Equal(0, await db.Registrations.CountAsync());
	}

	[Fact]
	public async Task SameUser_CannotRegisterTwice()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var (eventId, userA, _) =
			await ScenarioAsync(database, EventStatus.Published, 2, clock);

		await using (var first = database.CreateContext())
		{
			var result = await new RegistrationService(first, clock)
				.TryRegisterAsync(userA, eventId);
			Assert.Equal(RegistrationAttemptStatus.Success, result);
		}

		await using (var second = database.CreateContext())
		{
			var result = await new RegistrationService(second, clock)
				.TryRegisterAsync(userA, eventId);
			Assert.Equal(RegistrationAttemptStatus.Duplicate, result);
		}

		await using var check = database.CreateContext();
		Assert.Equal(
			1,
			await check.Registrations
				.CountAsync(row => row.UserId == userA && row.EventId == eventId));
	}

	[Fact]
	public async Task CompetingRequests_ForLastSeat_OnlyOnePersists()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var (eventId, userA, userB) =
			await ScenarioAsync(database, EventStatus.Published, 1, clock);

		var gate = new TaskCompletionSource<bool>(
			TaskCreationOptions.RunContinuationsAsynchronously);

		async Task<RegistrationAttemptStatus> AttemptAsync(string userId)
		{
			await gate.Task;
			await using var db = database.CreateContext();
			return await new RegistrationService(db, clock)
				.TryRegisterAsync(userId, eventId);
		}

		var first = AttemptAsync(userA);
		var second = AttemptAsync(userB);
		gate.SetResult(true);
		var outcomes = await Task.WhenAll(first, second);

		Assert.Equal(
			1,
			outcomes.Count(result => result == RegistrationAttemptStatus.Success));
		Assert.Equal(
			1,
			outcomes.Count(result => result == RegistrationAttemptStatus.Full));

		await using var verify = database.CreateContext();
		var count = await verify.Registrations
			.CountAsync(row => row.EventId == eventId);
		var capacity = await verify.Events
			.Where(item => item.Id == eventId)
			.Select(item => item.Capacity)
			.SingleAsync();
		Assert.Equal(1, count);
		Assert.True(count <= capacity);
	}

	[Fact]
	public async Task StartedEvent_IsUnavailable()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var (eventId, userA, _) =
			await ScenarioAsync(database, EventStatus.Published, 2, clock);

		await using (var arrange = database.CreateContext())
		{
			var item = await arrange.Events.SingleAsync(eventItem => eventItem.Id == eventId);
			item.StartDateTime = clock.GetLocalNow().DateTime.AddMinutes(-1);
			await arrange.SaveChangesAsync();
		}

		await using var check = database.CreateContext();
		var result = await new RegistrationService(check, clock)
			.TryRegisterAsync(userA, eventId);

		Assert.Equal(RegistrationAttemptStatus.Unavailable, result);
		Assert.Equal(0, await check.Registrations.CountAsync());
	}
}
