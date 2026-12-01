using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize(Roles = RoleNames.Administrator)]
public class AdminController : Controller
{
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;

	public AdminController(ApplicationDbContext context, TimeProvider timeProvider)
	{
		_context = context;
		_timeProvider = timeProvider;
	}

	[HttpGet]
	public IActionResult Index() => View();

	[HttpGet]
	public async Task<IActionResult> Events()
	{
		var events = await _context.Events.AsNoTracking().Include(eventItem => eventItem.Category)
			.Include(eventItem => eventItem.Organizer).OrderBy(eventItem => eventItem.StartDateTime)
			.ThenBy(eventItem => eventItem.Id).ToListAsync();
		return View(events);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CancelEvent(int id)
	{
		var eventItem = await _context.Events.FirstOrDefaultAsync(item => item.Id == id);

		if (eventItem is null)
		{
			return NotFound();
		}

		if (eventItem.Status != EventStatus.Published)
		{
			TempData["ErrorMessage"] = "Only a Published Event can be cancelled.";
			return RedirectToAction(nameof(Events));
		}

		if (eventItem.StartDateTime <= _timeProvider.GetLocalNow().DateTime)
		{
			TempData["ErrorMessage"] = "A Published Event can be cancelled only before it starts.";
			return RedirectToAction(nameof(Events));
		}

		eventItem.Status = EventStatus.Cancelled;
		await _context.SaveChangesAsync();
		TempData["StatusMessage"] = $"{eventItem.Title} was cancelled by an Administrator.";
		return RedirectToAction(nameof(Events));
	}
}
