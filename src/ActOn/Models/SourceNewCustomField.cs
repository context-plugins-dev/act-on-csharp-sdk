using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record SourceNewCustomField
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldId")]
    public int? FieldId { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columnIndex")]
    public int? ColumnIndex { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standardFieldMapping")]
    public JsonElement? StandardFieldMapping { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("required")]
    public bool? Required { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readonly")]
    public bool? Readonly { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hidden")]
    public bool? Hidden { get; init; } = true;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceNewCustomField? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldId.ValueEquals(other.FieldId)
            && ColumnIndex.ValueEquals(other.ColumnIndex)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && StandardFieldMapping.ValueEquals(other.StandardFieldMapping)
            && Required.ValueEquals(other.Required)
            && Readonly.ValueEquals(other.Readonly)
            && Hidden.ValueEquals(other.Hidden)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldId);
        hash.AddValue(ColumnIndex);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(StandardFieldMapping);
        hash.AddValue(Required);
        hash.AddValue(Readonly);
        hash.AddValue(Hidden);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
