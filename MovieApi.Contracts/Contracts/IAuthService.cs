using MovieApi.Core.DTOs;

namespace MovieApi.Contracts.Contracts
{
    public interface IAuthService
    {
        Task<string> Login(LoginDto loginDto);
    }
}