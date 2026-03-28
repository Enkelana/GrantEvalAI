using GrantEvalAI.Domain.Common;

namespace GrantEvalAI.Domain.Entities;

public class EvaluationReport : BaseEntity
{
    public int ApplicationId { get; set; }
    public decimal TotalScore { get; set; }
    public string FinalComment { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    public GrantApplication? Application { get; set; }
}
