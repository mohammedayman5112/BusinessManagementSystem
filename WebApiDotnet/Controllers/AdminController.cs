using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApiDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        [HttpGet("status")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Status()
        {
            return Ok(new { message = "Admin endpoint: OK" });
        }
    }
}
