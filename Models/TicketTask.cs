using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.Models;

public class TicketTask
{
    public int Id { get; set; }
    [Required, StringLength(180)]
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string Status { get; set; } = "Todo";
    public DateTime? DueDate { get; set; }
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    public string? AssignedToUserId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }
    public string CreatedByUserId { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}