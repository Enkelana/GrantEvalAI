using GrantEvalAI.Domain.Common;

namespace GrantEvalAI.Domain.Entities;

public class ApplicationScore : BaseEntity
{
    public int ApplicationId { get; set; }
    public int CriterionId { get; set; }
    public decimal Score { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;

    public GrantApplication? Application { get; set; }
    public EvaluationCriterion? Criterion { get; set; }
}
