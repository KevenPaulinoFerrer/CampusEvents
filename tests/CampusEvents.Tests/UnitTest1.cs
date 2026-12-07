using System.ComponentModel.DataAnnotations;
using CampusEvents.Models;
using CampusEvents.ViewModels;

namespace CampusEvents.Tests;

public class UnitTest1
{
	[Theory]
	[InlineData(EventStatus.Draft)]
	[InlineData(EventStatus.Published)]
	[InlineData(EventStatus.Cancelled)]
	public void EventStatus_ExposesAllLifecycleStates(EventStatus status)
	{
		Assert.True(Enum.IsDefined(status));
	}

	[Fact]
	public void ErrorViewModel_HidesEmptyRequestReference()
	{
		var model = new ErrorViewModel();

		Assert.False(model.ShowRequestId);
		Assert.Null(model.RequestId);
	}

	[Fact]
	public void RegisterViewModel_RejectsInvalidEmailAndShortPassword()
	{
		var model = new RegisterViewModel
		{
			Email = "not-an-email",
			Password = "short",
			ConfirmPassword = "different",
			DisplayName = ""
		};

		var results = new List<ValidationResult>();

		var isValid = Validator.TryValidateObject(
			model,
			new ValidationContext(model),
			results,
			validateAllProperties: true);

		Assert.False(isValid);
		Assert.NotEmpty(results);
	}

	[Fact]
	public void EventInputModel_RejectsCapacityBelowOne()
	{
		var model = new EventInputModel
		{
			Title = "Test Event",
			Description = "Test description",
			Location = "Test location",
			StartDateTime = DateTime.UtcNow.AddDays(1),
			Capacity = 0,
			CategoryId = 1
		};

		var results = new List<ValidationResult>();

		var isValid = Validator.TryValidateObject(
			model,
			new ValidationContext(model),
			results,
			validateAllProperties: true);

		Assert.False(isValid);
		Assert.Contains(results, result =>
			result.MemberNames.Contains(nameof(EventInputModel.Capacity)));
	}
}
