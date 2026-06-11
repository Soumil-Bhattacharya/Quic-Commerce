using Commerce.Application.Services;
using Commerce.Infrastructure.Auth;
using Commerce.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using FluentAssertions;

namespace Commerce.Tests.Services;

public class AuthServiceTests
{
    private AuthService _service;

    public AuthServiceTests()
    {
        var settings = new Dictionary<string, string>
        {
            {"Jwt:Key", "SuperSuperSecretKey1234567890VerySecureKey" }
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(settings!)
            .Build();
        
        var jwt = new JwtService(config);
        var repo = new UserRepository();

        _service = new AuthService(repo, jwt);
    }
    [Fact]
    public async Task Should_Throw_When_Email_Already_Exists()
    {
        await _service.RegisterAsync(new()
        {
            Email = "duplicate@test.com",
            Password = "Test@123",
            Role = "User"
        });

        Func<Task> action = async () => await _service.RegisterAsync(new()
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
        var result = await _service.LoginAsync(new()
        {
            Email = "notfound@test.com",
            Password = "Test@123"
        });

        result.Should().BeNull();
    }
    [Fact]
    public async Task Should_Generate_Token_On_Login()
    {
        await _service.RegisterAsync(new()
        {
            Email = "token@test.com",
            Password = "Test@123",
            Role = "User"
        });

        var result = await _service.LoginAsync(new()
        {
            Email = "token@test.com",
            Password = "Test@123"
        });

        result.Should().NotBeNull();

        var tokenProp = result!.GetType().GetProperty("token");
        tokenProp.Should().NotBeNull();
    }
}
