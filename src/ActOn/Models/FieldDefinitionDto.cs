using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

/// <summary>
/// A custom object field definition
/// </summary>
public record FieldDefinitionDto
{
    /// <summary>
    /// ID of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Name of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Data type of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Description of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Display name of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Field specific set of properties. Supported properties vary by field type:
    /// JSON: 'format' (json|base64)
    /// ENUM: 'enumName' (string), 'enumValues' (string), 'enumValuesCaseSensitive' (true|false)
    /// STRING_ARRAY: 'CSVSeparator' (comma, semicolon, pipe, or tab)
    /// DATE: 'format' (date format pattern), 'formatHint' (hint string)
    /// DATETIME: 'format' (datetime format pattern), 'formatHint' (hint string), 'timezone' (timezone identifier)
    /// CURRENCY: 'currencyCode' (ISO currency code like USD, EUR, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, string>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Extra data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extraData")]
    public string? ExtraData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldDefinitionDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && DisplayName.ValueEquals(other.DisplayName)
            && Properties.ValueEquals(other.Properties)
            && ExtraData.ValueEquals(other.ExtraData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(DisplayName);
        hash.AddValue(Properties);
        hash.AddValue(ExtraData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
