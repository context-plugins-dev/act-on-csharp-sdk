using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

public record Filter
{
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("expressionEvaluationType")]
    public required ExpressionEvaluationType ExpressionEvaluationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customBooleanExpression")]
    public string? CustomBooleanExpression { get; init; } = "NULL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expressions")]
    public IReadOnlyList<Expression>? Expressions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
