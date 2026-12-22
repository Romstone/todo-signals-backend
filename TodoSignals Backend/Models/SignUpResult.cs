using Microsoft.AspNetCore.Identity;

namespace TodoSignals_Backend.Models
{
    /// <summary>
    /// Outcome of a sign-up: either a token (success) or the reasons it failed.
    /// </summary>
    public record SignUpResult(string? Token, IReadOnlyList<IdentityError> Errors)
    {
        public static SignUpResult Success(string token) => new(token, []);
        public static SignUpResult Failure(IEnumerable<IdentityError> errors) => new(null, errors.ToList());
    }
}
