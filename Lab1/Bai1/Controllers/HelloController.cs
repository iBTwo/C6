using Microsoft.AspNetCore.Mvc;

namespace Lab1.Controllers
{
    [ApiController]
    [Route("api")]
    public class HelloController : ControllerBase
    {
        [HttpGet("hello")]
        public ActionResult<string> Hello()
        {
            return Ok("Hello, World!");
        }

        [HttpGet("greet/{name}")]
        public ActionResult<string> Greet(string name)
        {
            return Ok($"Hello, {name}!");
        }
    }
}
