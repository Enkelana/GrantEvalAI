namespace GrantEvalAI.Application.DTOs.Evaluations;

public class EvaluationReportDto
{
    public int ApplicationId { get; set; }
    public decimal TotalScore { get; set; }
    public string FinalComment { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
}
