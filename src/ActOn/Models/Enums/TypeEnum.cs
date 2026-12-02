using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// The type of the column
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Boolean = new("BOOLEAN");

    public static readonly TypeEnum Date = new("DATE");

    public static readonly TypeEnum Datetime = new("DATETIME");

    public static readonly TypeEnum Text = new("TEXT");

    public static readonly TypeEnum Number = new("NUMBER");

    public static readonly TypeEnum Score = new("SCORE");

    public static readonly TypeEnum Email = new("EMAIL");

    public static readonly TypeEnum MultiText = new("MULTI-TEXT");

    public TResult Match<TResult>(Func<TResult> onBoolean,
        Func<TResult> onDate,
        Func<TResult> onDatetime,
        Func<TResult> onText,
        Func<TResult> onNumber,
        Func<TResult> onScore,
        Func<TResult> onEmail,
        Func<TResult> onMultiText,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Boolean => onBoolean(),
            _ when this == Date => onDate(),
            _ when this == Datetime => onDatetime(),
            _ when this == Text => onText(),
            _ when this == Number => onNumber(),
            _ when this == Score => onScore(),
            _ when this == Email => onEmail(),
            _ when this == MultiText => onMultiText(),
            _ => otherwise(Value)
        };

    public void Match(Action onBoolean,
        Action onDate,
        Action onDatetime,
        Action onText,
        Action onNumber,
        Action onScore,
        Action onEmail,
        Action onMultiText,
        Action<string> otherwise)
    {
        if (this == Boolean) onBoolean();
        else if (this == Date) onDate();
        else if (this == Datetime) onDatetime();
        else if (this == Text) onText();
        else if (this == Number) onNumber();
        else if (this == Score) onScore();
        else if (this == Email) onEmail();
        else if (this == MultiText) onMultiText();
        else otherwise(Value);
    }
}
