using Commerce.Application.Interfaces;
using Commerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Commerce.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private static List<User> _users = new();

    public User? GetByEmail(string email) =>
        _users.FirstOrDefault(x => x.Email == email);

    public void Add(User user) => _users.Add(user);

    public List<User> GetAll() => _users;

    public UserRepository()
    {

        var hasher = new PasswordHasher<User>();

        var admin = new User
        {
            Email = "admin@store.com",
            Role = "Admin"
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

        var user = new User
        {
            Email = "user@store.com",
            Role = "User"
        };
        user.PasswordHash = hasher.HashPassword(user, "User@123");

        _users.Add(admin);
        _users.Add(user);

    }
}
