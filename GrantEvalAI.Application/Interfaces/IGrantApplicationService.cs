namespace GrantEvalAI.Application.Interfaces;

public interface IGrantApplicationService
{
    Task<IReadOnlyList<DTOs.Applications.GrantApplicationResponseDto>> GetAllAsync(int userId, string role, CancellationToken cancellationToken = default);
    Task<DTOs.Applications.GrantApplicationResponseDto?> GetByIdAsync(int id, int userId, string role, CancellationToken cancellationToken = default);
    Task<DTOs.Applications.GrantApplicationResponseDto> CreateAsync(DTOs.Applications.CreateGrantApplicationDto request, int userId, CancellationToken cancellationToken = default);
    Task<DTOs.Applications.GrantApplicationResponseDto?> UpdateAsync(int id, DTOs.Applications.UpdateGrantApplicationDto request, int userId, string role, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, int userId, string role, CancellationToken cancellationToken = default);
}
