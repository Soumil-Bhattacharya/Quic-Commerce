using Commerce.Domain.Entities;

namespace Commerce.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
