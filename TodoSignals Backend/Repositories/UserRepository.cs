using Microsoft.AspNetCore.Identity;
using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public class UserRepository(UserManager<UserModel> userManager) : IUserRepository
    {
        public async Task<string?> GetUserIdByEmail(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            return user?.Id;
        }

        public async Task<string?> GetUserNameByEmail(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            return user?.Name;
        }
    }
}
