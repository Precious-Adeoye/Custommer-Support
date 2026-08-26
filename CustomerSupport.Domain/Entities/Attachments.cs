using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupport.Domain.Entities
{
    public class Attachments : BaseEntity
    {
        public string FileName { get; set; } = null!;
        public string Url { get; set; } = null!;
        public int MessageId { get; set; }
        public Message? Message { get; set; }
    }
}
