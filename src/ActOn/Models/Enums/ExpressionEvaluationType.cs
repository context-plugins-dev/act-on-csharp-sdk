using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ExpressionEvaluationType>))]
public sealed record ExpressionEvaluationType : OpenStringEnum<ExpressionEvaluationType>
{
    private ExpressionEvaluationType(string value) : base(value)
    {
    }

    public static readonly ExpressionEvaluationType And = new("AND");

    public static readonly ExpressionEvaluationType Or = new("OR");

    public static readonly ExpressionEvaluationType Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onAnd,
        Func<TResult> onOr,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action onCustom, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
