namespace GrantEvalAI.Application.DTOs.Evaluations;

public class ScoreResultDto
{
    public decimal TotalScore { get; set; }
    public string Recommendation { get; set; } = string.Empty;
}
