using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MIDTERM_A1_BasicAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasicAuthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("You have accessed a protected resource!");
        }

        [HttpGet("(id)")]
        public IActionResult GetById(int id)
        {
            return Ok($"You have accessed a protected resource with ID: {id}");
        }

        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            return Ok($"You have posted: {value}");
        }
    }
}
