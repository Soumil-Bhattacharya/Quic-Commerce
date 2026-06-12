using Commerce.Application.DTOs;
using Commerce.Application.Services;
using Commerce.Domain.Entities;
using Commerce.Infrastructure.Database;
using Commerce.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Commerce.Tests.Services;

public class ProductServiceTests
{

    // Helper method
    private AppDbContext CreateDbContext()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private ProductService _service;
    private AppDbContext _context;
    public ProductServiceTests()
    {
        _context = CreateDbContext();
        var repo = new ProductRepository(_context);
        _service = new ProductService(repo);
    }
    [Fact]
    public async Task Should_Return_Empty_When_No_Products()
    {

        PagedResult<Product> result = await _service.GetAllAsync(1, 10);

        result.Data.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }
    [Fact]
    public async Task Should_Return_Correct_TotalPages()
    {

        for (int i = 0; i < 25; i++)
        {
            await _service.CreateAsync(new Product
            {
                Name = $"Item {i}",
                Price = 10,
                Category = "Electronics",
                StockQuantity = 1
            });
        }

        PagedResult<Product> result = await _service.GetAllAsync(1, 10);

        result.TotalPages.Should().Be(3);
    }
    [Fact]
    public async Task Should_Return_Product_When_Found()
    {

        Product created = await _service.CreateAsync(new Product
        {
            Name = "Test",
            Price = 10,
            Category = "Electronics"
        });

        Product? result = await _service.GetByIdAsync(created.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(created.Id);
    }
    [Fact]
    public async Task Should_Return_Null_When_Product_Not_Found()
    {
        Product? result = await _service.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

}
