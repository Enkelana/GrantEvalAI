namespace GrantEvalAI.Application.DTOs.Auth;

public class RegisterResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public AuthResponseDto? Data { get; set; }
}
