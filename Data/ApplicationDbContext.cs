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

            // Seed Users   
             var user1Id = Guid.NewGuid();    var user2Id = Guid.NewGuid();    modelBuilder.Entity<User>().HasData(        
                new User        
             {            
                Id = user1Id,            
                UserName = "johndoe",            
                Email = "john@example.com",            
                PasswordHash = "hashedpassword", // Use real hashed password            
                Role = "Customer",            
                CreatedAt = DateTime.UtcNow        
                },        
            new User        
            {            
                Id = user2Id,            
                UserName = "agent1",            
                Email = "agent1@example.com",            
                PasswordHash = "hashedpassword",            
                Role = "Agent",            
                CreatedAt = DateTime.UtcNow        
                });    
            // Seed Tickets    
            var ticket1Id = Guid.NewGuid();    
            modelBuilder.Entity<Ticket>().HasData(        
                new Ticket        
                {            
                    Id = ticket1Id,            
                    Title = "Sample Ticket 1",            
                    Description = "Issue with logging in",            
                    Status = "Open",            
                    CreatedAt = DateTime.UtcNow,            
                    UpdatedAt = DateTime.UtcNow,            
                    CreatedByUserId = user1Id,           
                    AssignedToUserId = user2Id        
                    });    
            // Seed TicketComments    
            modelBuilder.Entity<TicketComment>().HasData(        
                new TicketComment        
                {            
                    Id = Guid.NewGuid(),            
                    TicketId = ticket1Id,            
                    UserId = user2Id,            
                    CommentText = "We are looking into this issue.",            
                    CreatedAt = DateTime.UtcNow        
                    });
        }
    }
}