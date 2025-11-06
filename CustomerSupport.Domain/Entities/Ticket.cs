using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerSupport.Domain.Enums;

namespace CustomerSupport.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Relations
        public string? CreatedById { get; set; }
        public AppUser? CreatedBy { get; set; }
        public ICollection<Message>? Messages { get; set; }
    }
}
