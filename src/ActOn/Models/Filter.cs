using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

public record Filter
{
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("expressionEvaluationType")]
    public required ExpressionEvaluationType ExpressionEvaluationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customBooleanExpression")]
    public string? CustomBooleanExpression { get; init; } = "NULL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expressions")]
    public IReadOnlyList<Expression>? Expressions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Filter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && ExpressionEvaluationType.ValueEquals(other.ExpressionEvaluationType)
            && CustomBooleanExpression.ValueEquals(other.CustomBooleanExpression)
            && Expressions.ValueEquals(other.Expressions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(ExpressionEvaluationType);
        hash.AddValue(CustomBooleanExpression);
        hash.AddValue(Expressions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
