using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// Selection strategy for the base data when duplicates exist. If not provided, defaults to 'last'
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BaseSelector>))]
public sealed record BaseSelector : OpenStringEnum<BaseSelector>
{
    private BaseSelector(string value) : base(value)
    {
    }

    public static readonly BaseSelector First = new("first");

    public static readonly BaseSelector Last = new("last");

    public TResult Match<TResult>(Func<TResult> onFirst, Func<TResult> onLast, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == First => onFirst(),
            _ when this == Last => onLast(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirst, Action onLast, Action<string> otherwise)
    {
        if (this == First) onFirst();
        else if (this == Last) onLast();
        else otherwise(Value);
    }
}
