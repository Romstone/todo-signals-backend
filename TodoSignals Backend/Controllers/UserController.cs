using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoSignals_Backend.Repositories;

namespace TodoSignals_Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserRepository userRepository) : ControllerBase
    {
        [HttpGet("")]
        public async Task<IActionResult> GetUserName()
        {
            var email = User.Identity?.Name;
            var userName = email != null ? await userRepository.GetUserNameByEmail(email) : null;
            if (userName == null)
                return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Your account no longer exists.");

            return Ok(userName);
        }
    }
}
