using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDeskPro.Models;

public class Documentation
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = "";

    [Required]
    [StringLength(80)]
    public string Category { get; set; } = "";

    [Required]
    [Column(TypeName = "ntext")]
    public string Content { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public string CreatedById { get; set; } = "";

    [StringLength(120)]
    public string CreatedByName { get; set; } = "";
}