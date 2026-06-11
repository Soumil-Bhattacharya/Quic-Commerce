using Commerce.Application.DTOs;
using Commerce.Domain.Entities;

namespace Commerce.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<Product>> GetAllAsync(int page, int pageSize);
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product> CreateAsync(Product product);
    Task<Product?> UpdateAsync(Guid id, Product product);
    Task<bool> DeleteAsync(Guid id);
}
