using MovieApi.Contracts.Contracts;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Exceptions;

namespace MovieApi.Services.Services
{
    public class AuthService(IUnitOfWork uow, ITokenService tokenService) : IAuthService
    {
        public readonly IUnitOfWork _uow = uow;
        private readonly ITokenService _tokenService = tokenService;
        public async Task<string> Login(LoginDto loginDto)
        {
            var user = await _uow.Users.GetUserByEmailAsync(loginDto.Email);
            if (user == null)
            {
                return null;
            }

            if(user.Password != loginDto.Password)
            {
                throw new RuleException("Incorrect password or email", 400);
            }

            var token =  _tokenService.CreateToken(user);
            return token;
        }
    }
}