using Microsoft.AspNetCore.Mvc;

using NeuroInk.Shared.Models;

namespace NeuroInk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InkController : ControllerBase
    {
        [HttpPost]
        public IActionResult ReceiveStroke([FromBody] StrokeData stroke)
        {
            // Тут мы будзем лавіць твае дадзеныя
            Console.WriteLine($"Атрымана {stroke.Points.Count} пунктаў!");

            return Ok(new { message = "Дадзеныя прыняты паспяхова" });
        }
    }
}