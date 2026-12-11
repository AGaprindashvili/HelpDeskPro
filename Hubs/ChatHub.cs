using HelpDeskPro.Data;
using HelpDeskPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HelpDeskPro.Hubs;

[Authorize]
public class ChatHub(ApplicationDbContext db) : Hub
{
    public async Task JoinTicket(int ticketId)
    {
        if (!await CanAccess(ticketId))
            throw new HubException("You cannot access this ticket.");
        await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }

    public async Task SendMessage(int ticketId, string message)
    {
        message = (message ?? "").Trim();
        if (message.Length is 0 or > 5000)
            throw new HubException("Message must be 1–5000 characters.");
        if (!await CanAccess(ticketId))
            throw new HubException("You cannot access this ticket.");
        var senderId = Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var senderName = Context.User.Identity?.Name ?? "User";
        var entity = new TicketMessage { TicketId = ticketId, SenderId = senderId, Message = message, SentAt = DateTime.UtcNow };
        db.TicketMessages.Add(entity);
        await db.SaveChangesAsync();
        await Clients.Group($"ticket-{ticketId}").SendAsync("ReceiveMessage", senderName, message, entity.SentAt.ToString("HH:mm"));
    }

    private async Task<bool> CanAccess(int id)
    {
        if (Context.User!.IsInRole("Admin"))
            return await db.Tickets.AnyAsync(t => t.Id == id);
        var userId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await db.Tickets.AnyAsync(t => t.Id == id && (t.CreatedByUserId == userId || t.AssignedToUserId == userId));
    }
}