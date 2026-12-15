

using System.Text.Json.Serialization;

namespace DonutPos.Infrastructure.Models;

public class CompanyLoginApiResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("details")]
    public CompanyLoginDetails? Details { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}