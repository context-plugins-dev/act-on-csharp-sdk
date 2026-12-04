using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record MappingData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("csvColumn")]
    public string? CsvColumn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actonColumn")]
    public string? ActonColumn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overwriteExistingValue")]
    public bool? OverwriteExistingValue { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataFormat")]
    public JsonElement? DataFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MappingData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CsvColumn.ValueEquals(other.CsvColumn)
            && ActonColumn.ValueEquals(other.ActonColumn)
            && OverwriteExistingValue.ValueEquals(other.OverwriteExistingValue)
            && DataFormat.ValueEquals(other.DataFormat)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CsvColumn);
        hash.AddValue(ActonColumn);
        hash.AddValue(OverwriteExistingValue);
        hash.AddValue(DataFormat);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
