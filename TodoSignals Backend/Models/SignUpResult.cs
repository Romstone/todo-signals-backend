using Microsoft.AspNetCore.Identity;

namespace TodoSignals_Backend.Models
{
    public record SignUpResult(string? Token, IReadOnlyList<IdentityError> Errors)
    {
        public static SignUpResult Success(string token) => new(token, []);
        public static SignUpResult Failure(IEnumerable<IdentityError> errors) => new(null, errors.ToList());
    }
}
