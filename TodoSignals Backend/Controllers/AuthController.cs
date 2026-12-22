using Microsoft.AspNetCore.Identity;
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
            var result = await authRepository.SignUp(signUpModel);
            if (result.Token != null)
                return Ok(result.Token);

            // Same shape as the automatic [ApiController] validation errors:
            // { "errors": { "Password": ["..."], "Email": ["..."] } }
            foreach (var error in result.Errors)
            {
                var field = FieldFor(error.Code);
                var message = MessageFor(error);
                if (ModelState[field]?.Errors.Any(e => e.ErrorMessage == message) != true)
                    ModelState.AddModelError(field, message);
            }

            return ValidationProblem(ModelState);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            var res = await authRepository.Login(loginModel);
            if (string.IsNullOrEmpty(res))
                // One message for both "no such email" and "wrong password",
                // so the response doesn't reveal which emails have accounts.
                return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Wrong email or password.");

            return Ok(res);
        }

        /// <summary>Which form field an Identity error belongs to.</summary>
        private static string FieldFor(string code) => code switch
        {
            _ when code.StartsWith("Password") => nameof(SignUpModel.Password),
            "DuplicateUserName" or "DuplicateEmail" or "InvalidUserName" or "InvalidEmail" => nameof(SignUpModel.Email),
            _ => string.Empty,
        };

        /// <summary>
        /// Identity's own text, except for duplicates: the user name is the email here,
        /// so "Username 'x' is already taken" would be confusing.
        /// </summary>
        private static string MessageFor(IdentityError error) => error.Code switch
        {
            "DuplicateUserName" or "DuplicateEmail" => "An account with this email already exists.",
            _ => error.Description,
        };
    }
}
