using AIIntegeration.Agents;
using Microsoft.AspNetCore.Mvc;

namespace AIIntegeration.Controllers
{
    public class EmailAgentController : Controller
    {
        private readonly SmartEmailAgent _agent;

        public EmailAgentController(SmartEmailAgent smartEmailAgent)
        {
            _agent = smartEmailAgent;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Send([FromBody] UserPrompt task)
        {
            var result = await _agent.RunAsync(task.Prompt);
            return Json(new { result });
        }
        public record UserPrompt(string Prompt);
    }
}
