using AIIntegeration.Models;
using AIIntegeration.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIIntegeration.Controllers
{
    public class ChatController : Controller
    {
        private readonly ChatService _chat;

        public ChatController(ChatService chat)
        {
            _chat = chat;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Send([FromBody] ChatRequest request)
        {
            var result = await _chat.SendAsync(request);
            return Json(new { result });
        }
    }
}
