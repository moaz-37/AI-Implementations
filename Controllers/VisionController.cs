using AIIntegeration.Services;
using Microsoft.AspNetCore.Mvc;
using OpenAI;

namespace AIIntegeration.Controllers
{
    public class VisionController : Controller
    {
        private readonly VisionService _visionService;

        public VisionController(VisionService visionService)
        {
            _visionService = visionService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Analyze(IFormFile image, string question)
        {
            if (image == null || image.Length == 0) return BadRequest("no image");

            using var ms = new MemoryStream();
            await image.CopyToAsync(ms);

            var description = await _visionService.AnalyzeAsync(
                ms.ToArray(),
                image.ContentType,
                string.IsNullOrWhiteSpace(question) ? "what is in this image" : question
                );

            return Json(new { description });
        }
    }
}
