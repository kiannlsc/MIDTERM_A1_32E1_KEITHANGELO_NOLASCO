using Auth_Level1_Basic.Models;
using Microsoft.AspNetCore.Mvc;

namespace Auth_Level1_Basic.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SecureDataController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var user = HttpContext.Items["User"] as User;

        if (user == null)
            return Unauthorized();

        return Ok($"Welcome {user.Username}! You have accessed the Secure Data.");
    }
}
