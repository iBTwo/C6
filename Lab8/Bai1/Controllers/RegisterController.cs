using Bai1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bai1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegisterController : ControllerBase
{
    [HttpPost]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new { message = "Validation failed.", errors });
        }

        return Ok(new
        {
            message = "Registration successful!",
            data = new
            {
                request.Name,
                request.Email,
                request.Age
            }
        });
    }
}
