using Commerce.Domain.Entities;

namespace Commerce.Application.Interfaces;

public interface IUserService
{
    Task<User?> GetByEmailAsync(string email);
    Task<User> RegisterAsync(string email, string password, string role);
}
