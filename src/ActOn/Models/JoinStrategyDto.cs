using System.Text.Json.Serialization;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

/// <summary>
/// Configuration for join operations between Act-On Contacts and Custom Objects
/// </summary>
public record JoinStrategyDto
{
    /// <summary>
    /// When set to true, other parameters are ignored and the defaults are used based on the relationship type of the custom object. Defaults to false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useDefaults")]
    public bool? UseDefaults { get; init; }

    /// <summary>
    /// Enable or disable join with other data. Defaults to true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("joinEnabled")]
    public bool? JoinEnabled { get; init; }

    /// <summary>
    /// If true, only matching records will be joined. Defaults to false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onlyMatching")]
    public bool? OnlyMatching { get; init; }

    /// <summary>
    /// Strategy for handling duplicates. If not provided, defaults to 'noJoinFieldsDuplicates for Custom Objects with 'one-to-one' relationship and 'noActOnContactsJoinFieldsDuplicates' for 'one-to-many' relationship
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duplicates")]
    public Duplicates? Duplicates { get; init; }

    /// <summary>
    /// Field name to order joined data by. If not provided, defaults to 'updatedDate'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherOrderByField")]
    public string? OtherOrderByField { get; init; }

    /// <summary>
    /// Selection strategy for joined data when duplicates exist. If not provided, defaults to 'last'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherSelector")]
    public OtherSelector? OtherSelector { get; init; }

    /// <summary>
    /// Field name to order base data by. If not provided, defaults to 'sys.createdAt'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseOrderByField")]
    public string? BaseOrderByField { get; init; }

    /// <summary>
    /// Selection strategy for the base data when duplicates exist. If not provided, defaults to 'last'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseSelector")]
    public BaseSelector? BaseSelector { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
