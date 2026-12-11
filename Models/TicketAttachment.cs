namespace HelpDeskPro.Models;

public class TicketAttachment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    public string FileName { get; set; } = "";
    public string StoragePath { get; set; } = "";
    public string UploadedById { get; set; } = "";
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}