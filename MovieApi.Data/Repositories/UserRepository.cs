using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Core.Models;

namespace MovieApi.Data.Repositories
{
  public class UserRepository(IMovieApiDbContext context) : IUserRepository
  {
    private readonly IMovieApiDbContext _context = context;
    public async Task<User?> GetUserByEmailAsync(string email)
    {
      return await _context.Users.Where(u => u.Email == email).FirstOrDefaultAsync();
    }
  }
}