using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public class AuthRepository(UserManager<UserModel> userManager, SignInManager<UserModel> signInManager, IConfiguration config) : IAuthRepository
    {
        public async Task<SignUpResult> SignUp(SignUpModel signUpModel)
        {
            UserModel user = new()
            {
                Name = signUpModel.Name,
                Email = signUpModel.Email,
                UserName = signUpModel.Email,
            };

            var result = await userManager.CreateAsync(user, signUpModel.Password);
            if (!result.Succeeded) return SignUpResult.Failure(result.Errors);

            var token = await Login(new LoginModel() { Email = signUpModel.Email, Password = signUpModel.Password });
            return token != null
                ? SignUpResult.Success(token)
                : SignUpResult.Failure([new IdentityError { Code = "LoginFailed", Description = "The account was created, but signing in failed. Please log in." }]);
        }

        public async Task<string?> Login(LoginModel loginModel)
        {
            var user = await userManager.FindByEmailAsync(loginModel.Email);
            if (user == null) return null;

            var result = await signInManager.CheckPasswordSignInAsync(user, loginModel.Password, false);
            if (!result.Succeeded)
                return null;

            return await CreateToken(user);
        }

        private async Task<string> CreateToken(UserModel user)
        {
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var authSigninKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(config["JWT:Secret"]));

            var token = new JwtSecurityToken(
                issuer: config["JWT:ValidIssuer"],
                audience: config["JWT:ValidAudience"],
                expires: DateTime.Now.AddDays(1),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigninKey, SecurityAlgorithms.HmacSha256Signature));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
