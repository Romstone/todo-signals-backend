using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public interface IAuthRepository
    {
        Task<string?> Login(LoginModel loginModel);
        Task<string?> SignUp(SignUpModel signUpModel);
    }
}