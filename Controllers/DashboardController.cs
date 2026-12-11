using HelpDeskPro.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Controllers;

[Authorize]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var elevated = User.IsInRole("Admin");
        var q = db.Tickets.AsNoTracking();
        if (!elevated)
            q = q.Where(t => t.CreatedByUserId == userId || t.AssignedToUserId == userId);
        ViewBag.Total = await q.CountAsync();
        ViewBag.Open = await q.CountAsync(t => t.Status == "Open");
        ViewBag.Progress = await q.CountAsync(t => t.Status == "InProgress");
        ViewBag.Resolved = await q.CountAsync(t => t.Status == "Resolved" || t.Status == "Closed");
        ViewBag.Recent = await q.Include(t => t.Category).OrderByDescending(t => t.CreatedAt).Take(6).ToListAsync();
        return View();
    }
}