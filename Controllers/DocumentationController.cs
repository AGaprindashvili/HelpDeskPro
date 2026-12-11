using HelpDeskPro.Data;
using HelpDeskPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace HelpDeskPro.Controllers;

[Authorize]
public class DocumentationController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = context.Documentations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x =>
                x.Title.Contains(search) ||
                x.Category.Contains(search) ||
                x.Content.Contains(search));
        }
        var documents = await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        ViewBag.Search = search;
        ViewBag.IsAdmin = User.IsInRole("Admin");
        return View(documents);
    }

    public async Task<IActionResult> Details(int id)
    {
        var document = await context.Documentations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (document == null)
            return NotFound();
        ViewBag.IsAdmin = User.IsInRole("Admin");
        return View(document);
    }

    public IActionResult Create()
    {
        return View(new DocumentationViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DocumentationViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var currentUser = await userManager.GetUserAsync(User);
        if (currentUser == null)
            return Unauthorized();
        var document = new Documentation
        {
            Title = model.Title.Trim(),
            Category = model.Category.Trim(),
            Content = model.Content.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedById = currentUser.Id,
            CreatedByName = currentUser.FullName
        };
        context.Documentations.Add(document);
        await context.SaveChangesAsync();
        TempData["Message"] = "Documentation created successfully!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var document = await context.Documentations
            .FindAsync(id);
        if (document == null)
            return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!User.IsInRole("Admin") && document.CreatedById != userId)
            return Forbid();
        var model = new DocumentationViewModel
        {
            Id = document.Id,
            Title = document.Title,
            Category = document.Category,
            Content = document.Content
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DocumentationViewModel model)
    {
        if (id != model.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View(model);
        var document = await context.Documentations
            .FindAsync(id);
        if (document == null)
            return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!User.IsInRole("Admin") && document.CreatedById != userId)
            return Forbid();
        document.Title = model.Title.Trim();
        document.Category = model.Category.Trim();
        document.Content = model.Content.Trim();
        document.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        TempData["Message"] = "Documentation updated successfully!";
        return RedirectToAction(nameof(Details), new { id = document.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var document = await context.Documentations
            .FindAsync(id);
        if (document == null)
            return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!User.IsInRole("Admin") && document.CreatedById != userId)
            return Forbid();
        context.Documentations.Remove(document);
        await context.SaveChangesAsync();
        TempData["Message"] = "Documentation deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}

public class DocumentationViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(80)]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Content is required.")]
    public string Content { get; set; } = "";
}