namespace DonutPos.Application.Models;

public class CompanyLoginResult
{
    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }

    public string? BusinessName { get; set; }

    public string? ContactNo { get; set; }

    public string? Address { get; set; }

    public string? Token { get; set; }

    public DateTime? ExpireAt { get; set; }
}