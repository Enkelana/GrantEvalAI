namespace GrantEvalAI.Application.DTOs.Criteria;

public class CreateCriterionDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MaxScore { get; set; }
    public decimal Weight { get; set; }
    public bool IsActive { get; set; } = true;
}
