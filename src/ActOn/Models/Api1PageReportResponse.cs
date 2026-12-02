using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1PageReportResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_unknown_visits")]
    public int? UniqueUnknownVisits { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_visits")]
    public int? TotalVisits { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incoming_traffic")]
    public IncomingTraffic? IncomingTraffic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
