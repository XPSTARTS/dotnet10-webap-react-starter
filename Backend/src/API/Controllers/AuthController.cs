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

        // Assign default "User" role
        await _userManager.AddToRoleAsync(user, "User");

        var (accessToken, refreshToken) = _tokenService.GenerateTokens(user);

        return Ok(new TokenResponse(accessToken, refreshToken, DateTime.UtcNow.AddMinutes(15)));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            return Unauthorized(new { detail = "Invalid email or password." });

        if (!user.IsActive)
            return Unauthorized(new { detail = "Account is deactivated." });

        var (accessToken, refreshToken) = _tokenService.GenerateTokens(user);

        user.LastLoginAt = DateTime.UtcNow;
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return Ok(new TokenResponse(accessToken, refreshToken, DateTime.UtcNow.AddMinutes(15)));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var principal = _tokenService.ValidateToken(request.AccessToken);
        if (principal == null)
            return Unauthorized(new { detail = "Invalid access token." });

        var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null || !Guid.TryParse(userId, out var userGuid))
            return Unauthorized(new { detail = "Invalid token." });

        var user = await _userManager.FindByIdAsync(userGuid.ToString());
        if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
            return Unauthorized(new { detail = "Invalid or expired refresh token." });

        var (newAccessToken, newRefreshToken) = _tokenService.GenerateTokens(user);

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return Ok(new TokenResponse(newAccessToken, newRefreshToken, DateTime.UtcNow.AddMinutes(15)));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await _userManager.FindByIdAsync(_currentUser.UserId?.ToString()!);

        if (user == null)
            return NotFound(new { detail = "User not found." });

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new UserDto(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            roles.FirstOrDefault() ?? "User"
        ));
    }
}

// Add this DTO if not exists
public record RefreshRequest(string AccessToken, string RefreshToken);