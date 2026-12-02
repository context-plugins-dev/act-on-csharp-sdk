using System.Text.Json.Serialization;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

/// <summary>
/// Pagination information for data query requests
/// </summary>
public record PaginationDto
{
    /// <summary>
    /// Page number (0-based) for offset-based pagination
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page")]
    public int? Page { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size")]
    public int? Size { get; init; }

    /// <summary>
    /// Token for cursor-based pagination. Use null or omit for the first page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextPageToken")]
    public string? NextPageToken { get; init; }

    /// <summary>
    /// Pagination strategy to use. Defaults to OFFSET if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pageStrategy")]
    public PageStrategy? PageStrategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
