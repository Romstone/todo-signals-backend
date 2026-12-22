using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public interface IAuthRepository
    {
        Task<string?> Login(LoginModel loginModel);
        Task<SignUpResult> SignUp(SignUpModel signUpModel);
    }
}