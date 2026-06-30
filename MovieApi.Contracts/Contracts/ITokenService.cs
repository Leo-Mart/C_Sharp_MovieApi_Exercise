using MovieApi.Core.Models;

namespace MovieApi.Contracts.Contracts
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}