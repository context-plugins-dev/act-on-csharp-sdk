using System;
using System.Text.Json.Serialization;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

/// <summary>
/// Sort field configuration
/// </summary>
public record SortFieldDto
{
    /// <summary>
    /// Field name to sort by. Must be prefixed with 'aoc.' for Act-On Contacts fields or 'co.' for custom object fields.
    /// </summary>
    [JsonPropertyName("field")]
    public required string Field
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sort direction
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("direction")]
    public Direction? Direction { get; init; } = Direction.Asc;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
