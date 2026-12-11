using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.Models;

public class TicketMessage
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    public string SenderId { get; set; } = "";
    public ApplicationUser? Sender { get; set; }
    [Required, StringLength(5000)]
    public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}