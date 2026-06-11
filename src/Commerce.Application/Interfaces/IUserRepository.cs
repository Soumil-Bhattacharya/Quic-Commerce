using Commerce.Domain.Entities;

namespace Commerce.Application.Interfaces;

public interface IUserRepository
{
    User? GetByEmail(string email);
    void Add(User user);
}
