using HelpDeskPro.Data;
using HelpDeskPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Controllers;

[Authorize]
public class TasksController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var query = db.TicketTasks.Include(t => t.Ticket).Include(t => t.AssignedTo).AsQueryable();
        if (!User.IsInRole("Admin"))
            query = query.Where(t => t.AssignedToUserId == userId);
        return View(await query.OrderBy(t => t.DueDate).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int ticketId, string title, string desc, DateTime? dueDate, string toId)
    {
        var ticket = await db.Tickets.FindAsync(ticketId);
        if (ticket is null || string.IsNullOrWhiteSpace(title))
            return BadRequest();
        db.TicketTasks.Add(new TicketTask { TicketId = ticketId, Title = title.Trim(), Description = desc,
            DueDate = dueDate, AssignedToUserId = toId, CreatedByUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value });
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "Tickets", new { id = ticketId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, string status)
    {
        if (!new[] { "Todo", "InProgress", "Done" }.Contains(status))
            return BadRequest();
        var task = await db.TicketTasks.FindAsync(id);
        if (task is null)
            return NotFound();
        task.Status = status;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}