using Microsoft.EntityFrameworkCore;
using SupportTicketingSystem.Models;

namespace SupportTicketingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<User>(entity =>
    {
        entity.HasKey(e => e.Id);

        entity.HasMany(e => e.CreatedTickets)
              .WithOne(t => t.CreatedByUser)
              .HasForeignKey(t => t.CreatedByUserId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.AssignedTickets)
              .WithOne(t => t.AssignedToUser)
              .HasForeignKey(t => t.AssignedToUserId)
              .OnDelete(DeleteBehavior.Restrict);  // Important: disable cascade here

        entity.HasMany(e => e.Comments)
              .WithOne(c => c.User)
              .HasForeignKey(c => c.UserId)
              .OnDelete(DeleteBehavior.Restrict);  // Disable cascade here to prevent cycle
    });

    modelBuilder.Entity<Ticket>(entity =>
    {
        entity.HasKey(e => e.Id);

        entity.HasMany(e => e.Comments)
              .WithOne(c => c.Ticket)
              .HasForeignKey(c => c.TicketId)
              .OnDelete(DeleteBehavior.Cascade);
    });

    modelBuilder.Entity<TicketComment>(entity =>
    {
        entity.HasKey(e => e.Id);
    });
}
    }
}