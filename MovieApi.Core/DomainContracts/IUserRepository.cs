using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
    }
}