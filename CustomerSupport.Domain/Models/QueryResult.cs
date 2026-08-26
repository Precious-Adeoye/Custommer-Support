using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupport.Domain.Models
{
    public class QueryResult
    {
        public string QueryText { get; set; }
        public string Action { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public string IntentDisplayName { get; set; }
    }
}
