using GrantEvalAI.Domain.Common;

namespace GrantEvalAI.Domain.Entities;

public class EvaluationCriterion : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MaxScore { get; set; }
    public decimal Weight { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ApplicationScore> ApplicationScores { get; set; } = new List<ApplicationScore>();
}
