using System.Text.Json.Serialization;

namespace DonutPos.Infrastructure.Models;

public class CompanyLoginDetails
{
    [JsonPropertyName("businessNamer")]
    public string? BusinessName { get; set; }

    [JsonPropertyName("contactNO")]
    public string? ContactNo { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("expiresAT")]
    public DateTimeOffset ExpiresAt { get; set; }
}