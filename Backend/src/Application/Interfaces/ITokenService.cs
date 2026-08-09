using System.Security.Claims;
using Domain.Entities;

namespace Application.Interfaces;

public interface ITokenService
{
    (string accessToken, string refreshToken) GenerateTokens(User user);
    ClaimsPrincipal? ValidateToken(string token);
}