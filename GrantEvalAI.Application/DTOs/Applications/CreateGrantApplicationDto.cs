using System.ComponentModel.DataAnnotations;

namespace GrantEvalAI.Application.DTOs.Applications;

public class CreateGrantApplicationDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string ProblemStatement { get; set; } = string.Empty;

    [Required]
    public string Objectives { get; set; } = string.Empty;

    [Required]
    public string TargetBeneficiaries { get; set; } = string.Empty;

    [Required]
    public string ProposedActivities { get; set; } = string.Empty;

    [Required]
    public string ExpectedImpact { get; set; } = string.Empty;

    [Required]
    public string BudgetSummary { get; set; } = string.Empty;

    [Required]
    public string Timeline { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Sector { get; set; } = string.Empty;
}
