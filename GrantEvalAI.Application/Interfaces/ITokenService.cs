using GrantEvalAI.Domain.Entities;

namespace GrantEvalAI.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
