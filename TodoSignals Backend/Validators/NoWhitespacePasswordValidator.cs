using Microsoft.AspNetCore.Identity;
using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Validators
{
    public class NoWhitespacePasswordValidator : IPasswordValidator<UserModel>
    {
        public Task<IdentityResult> ValidateAsync(UserManager<UserModel> manager, UserModel user, string? password)
        {
            var hasWhitespace = password?.Any(char.IsWhiteSpace) == true;

            return Task.FromResult(hasWhitespace
                ? IdentityResult.Failed(new IdentityError
                {
                    Code = "PasswordContainsWhitespace",
                    Description = "Passwords cannot contain spaces."
                })
                : IdentityResult.Success);
        }
    }
}
