using Commerce.Application.DTOs;
using Commerce.Application.Interfaces;
using Commerce.Domain.Entities;

namespace Commerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public Task<PagedResult<Product>> GetAllAsync(int page, int pageSize)
    {
        List<Product> all = _repo.GetAll();
        IEnumerable<Product> data = all.Skip((page - 1) * pageSize)
            .Take(pageSize);

        int totalCount = all.Count;
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return Task.FromResult(new PagedResult<Product>
        {
            Data = data,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    public Task<Product?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(_repo.GetById(id));
    }

    public Task<Product> CreateAsync(Product product)
    {
        _repo.Add(product);
        return Task.FromResult(product);
    }

    public Task<Product?> UpdateAsync(Guid id, Product updated)
    {
        Product? existing = _repo.GetById(id);
        if (existing == null) return Task.FromResult<Product?>(null);

        existing.Name = updated.Name;
        existing.Description = updated.Description;
        existing.Price = updated.Price;
        existing.Category = updated.Category;
        existing.StockQuantity = updated.StockQuantity;
        existing.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult(existing);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        Product? product = _repo.GetById(id);
        if (product == null) return Task.FromResult(false);

        _repo.Remove(product);
        return Task.FromResult(true);
    }
}
