using Commerce.Application.DTOs;

namespace Commerce.Application.Interfaces;

public interface IAuthService
{
    Task<object> RegisterAsync(RegisterRequest request);
    Task<object?> LoginAsync(LoginRequest request);
}
