namespace GrantEvalAI.Application.DTOs.Criteria;

public class CriterionResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MaxScore { get; set; }
    public decimal Weight { get; set; }
    public bool IsActive { get; set; }
}
