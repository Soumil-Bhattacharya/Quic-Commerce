using Commerce.Application.DTOs;
using Commerce.Application.Interfaces;
using Commerce.Application.Services;
using Commerce.Domain.Entities;
using Commerce.Infrastructure.Database;
using Commerce.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Commerce.Tests.Services;

public class AuthServiceTests
{

    // Helper method
    private AppDbContext CreateDbContext()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Should_Throw_When_Email_Already_Exists()
    {
        using AppDbContext context = CreateDbContext();
        var jwtMock = new Mock<IJwtService>();
        var repo = new UserRepository(context);
        jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>()))
            .Returns("fake-token");

        var service = new AuthService(repo, jwtMock.Object);
        _ = await service.RegisterAsync(new RegisterRequest
        {
            Email = "duplicate@test.com",
            Password = "Test@123",
            Role = "User"
        });

        Func<Task> action = async () => await service.RegisterAsync(new RegisterRequest
        {
            Email = "duplicate@test.com",
            Password = "Test@123",
            Role = "User"
        });

        await action.Should().ThrowAsync<ApplicationException>();
    }

    [Fact]
    public async Task Should_Return_Null_For_Invalid_Email()
    {
        using AppDbContext context = CreateDbContext();
        var jwtMock = new Mock<IJwtService>();
        var repo = new UserRepository(context);
        jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>()))
            .Returns("fake-token");

        var service = new AuthService(repo, jwtMock.Object);
        LoginResponse? result = await service.LoginAsync(new()
        {
            Email = "notfound@test.com",
            Password = "Test@123"
        });

        result.Should().BeNull();
    }
    [Fact]
    public async Task Should_Generate_Token_On_Login()
    {

        var userRepoMock = new Mock<IUserRepository>();
        var jwtMock = new Mock<IJwtService>();

        var hasher = new PasswordHasher<User>();

        var user = new User
        {
            Email = "test@test.com",
            Role = "User"
        };

        user.PasswordHash = hasher.HashPassword(user, "Test@123");

        userRepoMock.Setup(r => r.GetByEmail("test@test.com"))
                    .Returns(user);

        jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>()))
               .Returns("fake-token");

        var service = new AuthService(userRepoMock.Object, jwtMock.Object);

        LoginResponse? result = await service.LoginAsync(new LoginRequest
        {
            Email = "test@test.com",
            Password = "Test@123"
        });

        result.Token.Should().NotBeNull();
        result.Token.Should().NotBeNull();
    }
}
