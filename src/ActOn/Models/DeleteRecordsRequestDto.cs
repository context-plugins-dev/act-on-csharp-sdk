using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

/// <summary>
/// The record deletion details
/// </summary>
public record DeleteRecordsRequestDto
{
    /// <summary>
    /// One or more unique identifiers for the records to delete separated by comas
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ids")]
    public string? Ids { get; init; }

    /// <summary>
    /// The first unique identifier for a range of records to delete
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstId")]
    public string? FirstId { get; init; }

    /// <summary>
    /// The last unique identifier for a range of records to delete
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastId")]
    public string? LastId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
