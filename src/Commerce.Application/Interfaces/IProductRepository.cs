using Commerce.Domain.Entities;

namespace Commerce.Application.Interfaces;

public interface IProductRepository
{
    List<Product> GetAll();
    Product? GetById(Guid id);
    void Add(Product product);
    void Remove(Product product);
}
