using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.Models;

public class Ticket
{
    public int Id { get; set; }
    [Required, StringLength(200)]
    public string Title { get; set; } = "";
    [Required]
    public string Description { get; set; } = "";
    [Required]
    public string Status { get; set; } = "Open";
    [Required]
    public string Priority { get; set; } = "Medium";
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    [Required]
    public string CreatedByUserId { get; set; } = "";
    public ApplicationUser? CreatedBy { get; set; }
    public string? AssignedToUserId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public ICollection<TicketMessage> Messages { get; set; } = new List<TicketMessage>();
    public ICollection<TicketTask> Tasks { get; set; } = new List<TicketTask>();
    public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();
}