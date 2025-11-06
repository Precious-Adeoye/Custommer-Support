using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupport.Domain.Entities
{
    public class Message :BaseEntity
    {
        public string Content { get; set; } = null!;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public string? SenderId { get; set; }
        public AppUser? Sender { get; set; }

        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }
    }
}
