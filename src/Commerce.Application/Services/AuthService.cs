using Commerce.Application.DTOs;
using Commerce.Application.Interfaces;
using Commerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Commerce.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly IJwtService _jwt;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(IUserRepository repo, IJwtService jwt)
    {
        _repo = repo;
        _jwt = jwt;
    }

    public Task<object> RegisterAsync(RegisterRequest req)
    {
        var existing = _repo.GetByEmail(req.Email);
        if (existing != null)
            throw new ApplicationException("Email already exists");

        var user = new User
        {
            Email = req.Email,
            Role = req.Role
        };

        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        _repo.Add(user);

        return Task.FromResult((object)new
        {
            user.Id,
            user.Email,
            user.Role,
            user.CreatedAt
        });
    }

    public Task<object?> LoginAsync(LoginRequest req)
    {
        var user = _repo.GetByEmail(req.Email);
        if (user == null)
            return Task.FromResult<object?>(null);

        var result = _hasher.VerifyHashedPassword(
            user, user.PasswordHash, req.Password);

        if (result == PasswordVerificationResult.Failed)
            return Task.FromResult<object?>(null);

        var token = _jwt.GenerateToken(user);

        return Task.FromResult<object?>(new
        {
            token,
            user.Email,
            user.Role,
            expiresAt = DateTime.UtcNow.AddHours(1)
        });
    }
}
