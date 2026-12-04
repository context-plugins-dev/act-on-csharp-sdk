using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeExpression>))]
public sealed class TypeExpression : OpenStringEnum<TypeExpression>
{
    private TypeExpression(string value) : base(value)
    {
    }

    public static readonly TypeExpression Profile = new("profile");

    public static readonly TypeExpression System = new("system");

    public TResult Match<TResult>(Func<TResult> onProfile, Func<TResult> onSystem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Profile => onProfile(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfile, Action onSystem, Action<string> otherwise)
    {
        if (this == Profile) onProfile();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
