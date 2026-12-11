using HelpDeskPro.Data;
using HelpDeskPro.Models;
using HelpDeskPro.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Controllers;

[Authorize]
public class TicketsController(ApplicationDbContext db, ITicketService ticketService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var id = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var elevated = User.IsInRole("Admin");
        return View(await ticketService.GetVisibleTicketsAsync(id, elevated));
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        await LoadUsers();
        return View(new Ticket());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket model)
    {
        ModelState.Remove(nameof(model.CreatedByUserId));
        ModelState.Remove(nameof(model.CreatedBy));
        ModelState.Remove(nameof(model.Category));
        ModelState.Remove(nameof(model.AssignedTo));
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            await LoadUsers();
            return View(model);
        }
        model.CreatedByUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        model.Status = "Open";
        model.CreatedAt = DateTime.UtcNow;
        db.Tickets.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await db.Tickets.Include(t => t.Category).Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo).Include(t => t.Messages).ThenInclude(m => m.Sender)
            .Include(t => t.Tasks).FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null)
            return NotFound();
        if (!CanAccess(ticket))
            return Forbid();
        return View(ticket);
    }

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        if (!new[] { "Open", "InProgress", "Resolved", "Closed" }.Contains(status))
            return BadRequest();
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
            return NotFound();
        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;
        ticket.ClosedAt = status == "Closed" ? DateTime.UtcNow : null;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    private bool CanAccess(Ticket t) => User.IsInRole("Admin") ||
        t.CreatedByUserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value ||
        t.AssignedToUserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;

    private async Task LoadCategories() =>
        ViewBag.Categories = new SelectList(await db.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Name");

    private async Task LoadUsers()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        if (User.IsInRole("Admin"))
            ViewBag.Users = new SelectList(await db.Users.Where(u => u.IsActive).OrderBy(u => u.FullName).ToListAsync(), "Id", "FullName");
        else
            ViewBag.Users = new SelectList(await db.Users.Where(u => u.Id == userId).ToListAsync(), "Id", "FullName");
    }
}