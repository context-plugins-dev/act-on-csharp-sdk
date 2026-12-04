using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Models;

public record UclV2SegmentRequest
{
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// For top-level segments, set this to "l-unified-contacts"
    /// </summary>
    [JsonPropertyName("parentId")]
    public required string ParentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// See "What's Next" for information on segmentation types.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeUclV2SegmentRequest Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public IReadOnlyDictionary<string, JsonElement>? Filter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UclV2SegmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ParentId.ValueEquals(other.ParentId)
            && Type.ValueEquals(other.Type)
            && Filter.ValueEquals(other.Filter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ParentId);
        hash.AddValue(Type);
        hash.AddValue(Filter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
