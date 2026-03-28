using GrantEvalAI.Domain.Common;
using GrantEvalAI.Domain.Enums;

namespace GrantEvalAI.Domain.Entities;

public class AiEvaluation : BaseEntity
{
    public int ApplicationId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string Strengths { get; set; } = string.Empty;
    public string Weaknesses { get; set; } = string.Empty;
    public string MissingElements { get; set; } = string.Empty;
    public string Suggestions { get; set; } = string.Empty;
    public string CategoryPrediction { get; set; } = string.Empty;
    public RiskLevel RiskLevel { get; set; } = RiskLevel.Medium;
    public ReadinessLevel ReadinessLevel { get; set; } = ReadinessLevel.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public GrantApplication? Application { get; set; }
}
