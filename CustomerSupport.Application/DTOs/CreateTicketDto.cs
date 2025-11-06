using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupport.Application.DTOs
{
    public class CreateTicketDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }
}
