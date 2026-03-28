using GrantEvalAI.Application.DTOs.Auth;
using GrantEvalAI.Application.Interfaces;
using GrantEvalAI.Domain.Entities;
using GrantEvalAI.Domain.Enums;
using GrantEvalAI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GrantEvalAI.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly GrantEvalAIDbContext _dbContext;
    private readonly ITokenService _tokenService;

    public AuthService(GrantEvalAIDbContext dbContext, ITokenService tokenService)
    {
        _dbContext = dbContext;
        _tokenService = tokenService;
    }

    public async Task<RegisterResultDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var userExists = await _dbContext.Users
            .AnyAsync(x => x.Email.ToLower() == normalizedEmail, cancellationToken);

        if (userExists)
        {
            return new RegisterResultDto
            {
                Success = false,
                Message = "A user with this email already exists."
            };
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Applicant,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var authResponse = BuildAuthResponse(user);

        return new RegisterResultDto
        {
            Success = true,
            Message = "Registration completed successfully.",
            Data = authResponse
        };
    }

    public async Task<LoginResultDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(x => x.Email.ToLower() == normalizedEmail, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return new LoginResultDto
            {
                Success = false,
                Message = "Invalid email or password."
            };
        }

        var authResponse = BuildAuthResponse(user);

        return new LoginResultDto
        {
            Success = true,
            Message = "Login completed successfully.",
            Data = authResponse
        };
    }

    private AuthResponseDto BuildAuthResponse(User user)
    {
        return new AuthResponseDto
        {
            Token = _tokenService.GenerateToken(user),
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}
