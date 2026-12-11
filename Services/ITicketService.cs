using HelpDeskPro.Models;

namespace HelpDeskPro.Services;

public interface ITicketService
{
    Task<List<Ticket>> GetVisibleTicketsAsync(string userId, bool elevated);
}