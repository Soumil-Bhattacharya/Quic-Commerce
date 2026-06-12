using Commerce.Application.Interfaces;
using Commerce.Domain.Entities;
using Commerce.Infrastructure.Database;
using Microsoft.AspNetCore.Identity;

namespace Commerce.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private AppDbContext _context;

    public User? GetByEmail(string email) =>
        _context.Users.FirstOrDefault(x => x.Email == email);

    public void Add(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public List<User> GetAll() => _context.Users.ToList();

    public UserRepository(AppDbContext context)
    {
        _context = context;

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

        _context.Users.Add(admin);
        _context.Users.Add(user);
        _context.SaveChanges();
    }
}
