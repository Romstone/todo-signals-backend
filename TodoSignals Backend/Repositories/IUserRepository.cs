namespace TodoSignals_Backend.Repositories
{
    public interface IUserRepository
    {
        Task<string?> GetUserIdByEmail(string email);
        Task<string?> GetUserNameByEmail(string email);
    }
}
