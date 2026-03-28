using GrantEvalAI.Domain.Common;
using GrantEvalAI.Domain.Enums;

namespace GrantEvalAI.Domain.Entities;

public class GrantApplication : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string ProblemStatement { get; set; } = string.Empty;
    public string Objectives { get; set; } = string.Empty;
    public string TargetBeneficiaries { get; set; } = string.Empty;
    public string ProposedActivities { get; set; } = string.Empty;
    public string ExpectedImpact { get; set; } = string.Empty;
    public string BudgetSummary { get; set; } = string.Empty;
    public string Timeline { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Draft;
    public int SubmittedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public User? SubmittedByUser { get; set; }
    public ICollection<ApplicationScore> Scores { get; set; } = new List<ApplicationScore>();
    public ICollection<AiEvaluation> AiEvaluations { get; set; } = new List<AiEvaluation>();
    public ICollection<EvaluationReport> EvaluationReports { get; set; } = new List<EvaluationReport>();
}
