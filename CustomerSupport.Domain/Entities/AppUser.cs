using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;


namespace CustomerSupport.Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
        public ICollection<Message>? Messages { get; set; }
    }
}
