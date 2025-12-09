using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KhoaCNTT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthInfoController : ControllerBase
    {
        // API để xem Role hiện tại khi đã Authorize
        [HttpGet("role")]
        [Authorize]
        public IActionResult GetMyRole()
        {
            var roles = User.Claims
                .Where(c => c.Type == "role")
                .Select(c => c.Value)
                .ToList();

            return Ok(new
            {
                UserName = User.Identity?.Name,
                Roles = roles
            });
        }
    }
}
