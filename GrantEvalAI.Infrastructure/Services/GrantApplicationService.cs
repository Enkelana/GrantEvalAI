using GrantEvalAI.Application.DTOs.Applications;
using GrantEvalAI.Application.Interfaces;
using GrantEvalAI.Domain.Entities;
using GrantEvalAI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GrantEvalAI.Infrastructure.Services;

public class GrantApplicationService : IGrantApplicationService
{
    private readonly GrantEvalAIDbContext _dbContext;

    public GrantApplicationService(GrantEvalAIDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<GrantApplicationResponseDto>> GetAllAsync(int userId, string role, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.GrantApplications.AsQueryable();

        if (!CanAccessAll(role))
        {
            query = query.Where(x => x.SubmittedByUserId == userId);
        }

        var applications = await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return applications.Select(MapToResponse).ToList();
    }

    public async Task<GrantApplicationResponseDto?> GetByIdAsync(int id, int userId, string role, CancellationToken cancellationToken = default)
    {
        var application = await FindAccessibleApplicationAsync(id, userId, role, cancellationToken);
        return application is null ? null : MapToResponse(application);
    }

    public async Task<GrantApplicationResponseDto> CreateAsync(CreateGrantApplicationDto request, int userId, CancellationToken cancellationToken = default)
    {
        var application = new GrantApplication
        {
            Title = request.Title.Trim(),
            ProblemStatement = request.ProblemStatement.Trim(),
            Objectives = request.Objectives.Trim(),
            TargetBeneficiaries = request.TargetBeneficiaries.Trim(),
            ProposedActivities = request.ProposedActivities.Trim(),
            ExpectedImpact = request.ExpectedImpact.Trim(),
            BudgetSummary = request.BudgetSummary.Trim(),
            Timeline = request.Timeline.Trim(),
            Sector = request.Sector.Trim(),
            SubmittedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.GrantApplications.Add(application);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(application);
    }

    public async Task<GrantApplicationResponseDto?> UpdateAsync(int id, UpdateGrantApplicationDto request, int userId, string role, CancellationToken cancellationToken = default)
    {
        var application = await FindAccessibleApplicationAsync(id, userId, role, cancellationToken);
        if (application is null)
        {
            return null;
        }

        application.Title = request.Title.Trim();
        application.ProblemStatement = request.ProblemStatement.Trim();
        application.Objectives = request.Objectives.Trim();
        application.TargetBeneficiaries = request.TargetBeneficiaries.Trim();
        application.ProposedActivities = request.ProposedActivities.Trim();
        application.ExpectedImpact = request.ExpectedImpact.Trim();
        application.BudgetSummary = request.BudgetSummary.Trim();
        application.Timeline = request.Timeline.Trim();
        application.Sector = request.Sector.Trim();
        application.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapToResponse(application);
    }

    public async Task<bool> DeleteAsync(int id, int userId, string role, CancellationToken cancellationToken = default)
    {
        var application = await FindAccessibleApplicationAsync(id, userId, role, cancellationToken);
        if (application is null)
        {
            return false;
        }

        _dbContext.GrantApplications.Remove(application);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<GrantApplication?> FindAccessibleApplicationAsync(int id, int userId, string role, CancellationToken cancellationToken)
    {
        var query = _dbContext.GrantApplications.Where(x => x.Id == id);

        if (!CanAccessAll(role))
        {
            query = query.Where(x => x.SubmittedByUserId == userId);
        }

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    private static bool CanAccessAll(string role)
    {
        return role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
            || role.Equals("Evaluator", StringComparison.OrdinalIgnoreCase);
    }

    private static GrantApplicationResponseDto MapToResponse(GrantApplication application)
    {
        return new GrantApplicationResponseDto
        {
            Id = application.Id,
            Title = application.Title,
            ProblemStatement = application.ProblemStatement,
            Objectives = application.Objectives,
            TargetBeneficiaries = application.TargetBeneficiaries,
            ProposedActivities = application.ProposedActivities,
            ExpectedImpact = application.ExpectedImpact,
            BudgetSummary = application.BudgetSummary,
            Timeline = application.Timeline,
            Sector = application.Sector,
            Status = application.Status.ToString(),
            SubmittedByUserId = application.SubmittedByUserId,
            CreatedAt = application.CreatedAt,
            UpdatedAt = application.UpdatedAt
        };
    }
}
