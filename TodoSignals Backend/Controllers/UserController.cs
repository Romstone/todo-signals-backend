using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
            var userName = await userRepository.GetUserNameByEmail(email!);
            if (userName == null) 
                return NotFound();

            return Ok(userName);
        }
    }
}
