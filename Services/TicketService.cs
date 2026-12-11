using HelpDeskPro.Data;
using HelpDeskPro.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Services;

public class TicketService(ApplicationDbContext db) : ITicketService
{
    public Task<List<Ticket>> GetVisibleTicketsAsync(string userId, bool elevated)
    {
        var query = db.Tickets.AsNoTracking().Include(t => t.Category)
            .Include(t => t.CreatedBy).Include(t => t.AssignedTo);
        if (!elevated)
            query = query.Where(t => t.CreatedByUserId == userId || t.AssignedToUserId == userId)
                .Include(t => t.Category).Include(t => t.CreatedBy).Include(t => t.AssignedTo);
        return query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }
}