using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SupportTicketingSystem.Models
{
    [Table("cst_ticketcomment")]
    public class TicketComment
    {
        public Guid Id { get; set; }

        public Guid TicketId { get; set; }
        [ForeignKey("TicketId")]
        public Ticket Ticket { get; set; }

        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        public string CommentText { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}