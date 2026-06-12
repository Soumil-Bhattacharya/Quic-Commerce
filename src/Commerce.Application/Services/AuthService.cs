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

    public Task<RegisterResponse> RegisterAsync(RegisterRequest req)
    {
        User? existing = _repo.GetByEmail(req.Email);
        if (existing != null)
            throw new ApplicationException("User already exists");

        var user = new User
        {
            Email = req.Email,
            Role = req.Role
        };

        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        _repo.Add(user);

        return Task.FromResult(new RegisterResponse
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        });
    }

    public Task<LoginResponse?> LoginAsync(LoginRequest req)
    {
        User? user = _repo.GetByEmail(req.Email);
        if (user == null)
            return Task.FromResult<LoginResponse?>(null);

        PasswordVerificationResult result = _hasher.VerifyHashedPassword(
            user, user.PasswordHash, req.Password);

        if (result == PasswordVerificationResult.Failed)
            return Task.FromResult<LoginResponse?>(null);

        var token = _jwt.GenerateToken(user);

        return Task.FromResult<LoginResponse?>(new LoginResponse
        {
            Token = token,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        });
    }
}
