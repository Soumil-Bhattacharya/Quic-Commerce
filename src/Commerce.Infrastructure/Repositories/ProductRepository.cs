using Commerce.Application.Interfaces;
using Commerce.Domain.Entities;

namespace Commerce.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public List<Product> GetAll() => _products;

    public Product? GetById(Guid id) => _products.FirstOrDefault(x => x.Id == id);

    public void Add(Product product) => _products.Add(product);

    public void Remove(Product product) => _products.Remove(product);
}
