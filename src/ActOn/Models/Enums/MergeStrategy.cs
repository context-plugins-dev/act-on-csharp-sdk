using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// The merge strategy to use for the import
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MergeStrategy>))]
public sealed record MergeStrategy : OpenStringEnum<MergeStrategy>
{
    private MergeStrategy(string value) : base(value)
    {
    }

    public static readonly MergeStrategy Email = new("EMAIL");

    public static readonly MergeStrategy ExternalId = new("EXTERNAL_ID");

    public TResult Match<TResult>(Func<TResult> onEmail, Func<TResult> onExternalId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == ExternalId => onExternalId(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action onExternalId, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == ExternalId) onExternalId();
        else otherwise(Value);
    }
}
