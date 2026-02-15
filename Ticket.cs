using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SupportTicketingSystem.Models
{
    [Table("cst_ticket")]
    public class Ticket
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public User CreatedByUser { get; set; }

        public Guid? AssignedToUserId { get; set; }
        [ForeignKey("AssignedToUserId")]
        public User AssignedToUser { get; set; }

        // Add this property to fix the error
        public ICollection<TicketComment> Comments { get; set; }
    }
}