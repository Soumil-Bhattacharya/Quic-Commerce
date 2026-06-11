using Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Commerce.Infrastructure.Database;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users  {get; set;}

    public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

}