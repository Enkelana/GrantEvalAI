namespace GrantEvalAI.Application.DTOs.Applications;

public class GrantApplicationResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ProblemStatement { get; set; } = string.Empty;
    public string Objectives { get; set; } = string.Empty;
    public string TargetBeneficiaries { get; set; } = string.Empty;
    public string ProposedActivities { get; set; } = string.Empty;
    public string ExpectedImpact { get; set; } = string.Empty;
    public string BudgetSummary { get; set; } = string.Empty;
    public string Timeline { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int SubmittedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
