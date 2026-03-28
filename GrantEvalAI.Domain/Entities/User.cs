using GrantEvalAI.Domain.Common;
using GrantEvalAI.Domain.Enums;

namespace GrantEvalAI.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Applicant;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<GrantApplication> GrantApplications { get; set; } = new List<GrantApplication>();
}
