using CustomerSupport.Application.Interfaces;
using CustomerSupport.Domain.Model;
using CustomerSupport.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustommerSupportAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DialogflowWebhookController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public DialogflowWebhookController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] DialogflowRequest request)
        {
            if (request?.QueryResult == null)
                return BadRequest("Invalid request format.");

            var intent = request.QueryResult.IntentDisplayName?.ToLower();

            if (intent != null && intent.Contains("create ticket"))
            {
                var title = request.QueryResult.Parameters.ContainsKey("title")
                    ? request.QueryResult.Parameters["title"].ToString()
                    : "Untitled Ticket";

                var description = request.QueryResult.Parameters.ContainsKey("description")
                    ? request.QueryResult.Parameters["description"].ToString()
                    : "No description provided";

                await _ticketService.CreateTicketAsync(title, description);

                var response = new DialogflowResponse($"Thanks! Your ticket '{title}' has been created. Our support team will reach out soon.");
                return Ok(response);
            }

            var defaultResponse = new DialogflowResponse("I'm not sure how to handle that yet.");
            return Ok(defaultResponse);
        }

    }
}
