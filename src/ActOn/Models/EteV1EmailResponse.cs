using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record EteV1EmailResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressedRecipients")]
    public IReadOnlyList<JsonElement>? SuppressedRecipients { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EteV1EmailResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Message.ValueEquals(other.Message)
            && SuppressedRecipients.ValueEquals(other.SuppressedRecipients)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Message);
        hash.AddValue(SuppressedRecipients);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
