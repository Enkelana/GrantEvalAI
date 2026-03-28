namespace GrantEvalAI.Application.DTOs.Evaluations;

public class AiEvaluationResponseDto
{
    public string Summary { get; set; } = string.Empty;
    public string Strengths { get; set; } = string.Empty;
    public string Weaknesses { get; set; } = string.Empty;
    public string MissingElements { get; set; } = string.Empty;
    public string Suggestions { get; set; } = string.Empty;
    public string CategoryPrediction { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = string.Empty;
    public string ReadinessLevel { get; set; } = string.Empty;
}
