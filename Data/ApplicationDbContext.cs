using HelpDeskPro.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();
    public DbSet<TicketTask> TicketTasks => Set<TicketTask>();
    public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();
    public DbSet<Documentation> Documentations { get; set; }

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Ticket>().HasOne(x => x.CreatedBy).WithMany(x => x.CreatedTickets)
            .HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Ticket>().HasOne(x => x.AssignedTo).WithMany(x => x.AssignedTickets)
            .HasForeignKey(x => x.AssignedToUserId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Ticket>().HasOne(x => x.Category).WithMany(x => x.Tickets)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<TicketMessage>().HasOne(x => x.Ticket).WithMany(x => x.Messages)
            .HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<TicketMessage>().HasOne(x => x.Sender).WithMany()
            .HasForeignKey(x => x.SenderId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TicketTask>().HasOne(x => x.Ticket).WithMany(x => x.Tasks)
            .HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<TicketTask>().HasOne(x => x.AssignedTo).WithMany()
            .HasForeignKey(x => x.AssignedToUserId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<TicketAttachment>().HasOne(x => x.Ticket).WithMany(x => x.Attachments)
            .HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Ticket>().HasIndex(x => x.Status);
        b.Entity<Ticket>().HasIndex(x => x.CreatedAt);
        b.Entity<TicketMessage>().HasIndex(x => new { x.TicketId, x.SentAt });
    }
}