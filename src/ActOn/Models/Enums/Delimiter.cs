using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// An optional attribute to specify CSV delimiter (acknowledging that if you use something other than a comma, the file is no longer a CSV...)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Delimiter>))]
public sealed record Delimiter : OpenStringEnum<Delimiter>
{
    private Delimiter(string value) : base(value)
    {
    }

    public static readonly Delimiter Comma = new("COMMA");

    public static readonly Delimiter SemiColon = new("SEMI_COLON");

    public static readonly Delimiter Tab = new("TAB");

    public TResult Match<TResult>(Func<TResult> onComma,
        Func<TResult> onSemiColon,
        Func<TResult> onTab,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comma => onComma(),
            _ when this == SemiColon => onSemiColon(),
            _ when this == Tab => onTab(),
            _ => otherwise(Value)
        };

    public void Match(Action onComma, Action onSemiColon, Action onTab, Action<string> otherwise)
    {
        if (this == Comma) onComma();
        else if (this == SemiColon) onSemiColon();
        else if (this == Tab) onTab();
        else otherwise(Value);
    }
}
