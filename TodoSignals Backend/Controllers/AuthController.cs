using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoSignals_Backend.Models;
using TodoSignals_Backend.Repositories;

namespace TodoSignals_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthRepository authRepository) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> SignUp([FromBody] SignUpModel signUpModel)
        {
            var res = await authRepository.SignUp(signUpModel);
            if (string.IsNullOrEmpty(res)) 
                return BadRequest   ();

            return Ok(res);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            var res = await authRepository.Login(loginModel);
            if (string.IsNullOrEmpty(res))
                return BadRequest();

            return Ok(res);
        }
    }
}
