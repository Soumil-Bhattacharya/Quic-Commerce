using Commerce.Application.DTOs;
using Commerce.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Commerce.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private IValidator<RegisterRequest> _registerValidator;

    public AuthController(IAuthService auth, IValidator<RegisterRequest> registerValidator)
    {
        _registerValidator = registerValidator;
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        await _registerValidator.ValidateAndThrowAsync<RegisterRequest>(request);

        RegisterResponse result = await _auth.RegisterAsync(request);
        return Created("", result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        LoginResponse? result = await _auth.LoginAsync(request);

        if (result == null)
            return Unauthorized();

        return Ok(result);
    }
}
