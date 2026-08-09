using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUserService _currentUser;

    public AuthController(
        UserManager<User> userManager,
        ITokenService tokenService,
        ICurrentUserService currentUser)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _currentUser = currentUser;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(new { detail = string.Join(", ", errors), errors });
        }

        var (accessToken, refreshToken) = _tokenService.GenerateTokens(user);

        return Ok(new TokenResponse(accessToken, refreshToken, DateTime.UtcNow.AddMinutes(15)));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            return Unauthorized("Invalid email or password.");

        var (accessToken, refreshToken) = _tokenService.GenerateTokens(user);

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        return Ok(new TokenResponse(accessToken, refreshToken, DateTime.UtcNow.AddMinutes(15)));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await _userManager.FindByIdAsync(_currentUser.UserId?.ToString()!);
        
        if (user == null)
            return NotFound();

        return Ok(new UserDto(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            "User"
        ));
    }
}
