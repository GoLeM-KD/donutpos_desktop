namespace DonutPos.Application.Models;

public class UserLoginResult
{
    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }

    public string? UserId { get; set; }

    public string? Username { get; set; }
}