using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSupport.Domain.Models
{
    public class DialogflowResponse
    {
        public List<FulfillmentMessage> FulfillmentMessages { get; set; }

        public DialogflowResponse(string message)
        {
            FulfillmentMessages = new List<FulfillmentMessage>
            {
                new FulfillmentMessage
                {
                    Text = new TextContent { Text = new List<string> { message } }
                }
            };
        }
    }

    public class FulfillmentMessage
    {
        public TextContent Text { get; set; }
    }

    public class TextContent
    {
        public List<string> Text { get; set; }
    }
}
