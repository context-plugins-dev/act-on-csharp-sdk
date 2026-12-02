using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// Strategy for handling duplicates. If not provided, defaults to 'noJoinFieldsDuplicates for Custom Objects with 'one-to-one' relationship and 'noActOnContactsJoinFieldsDuplicates' for 'one-to-many' relationship
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Duplicates>))]
public sealed record Duplicates : OpenStringEnum<Duplicates>
{
    private Duplicates(string value) : base(value)
    {
    }

    public static readonly Duplicates Allow = new("allow");

    public static readonly Duplicates NoOtherJoinFieldsDuplicates = new("noOtherJoinFieldsDuplicates");

    public static readonly Duplicates NoBaseJoinFieldsDuplicates = new("noBaseJoinFieldsDuplicates");

    public static readonly Duplicates NoJoinFieldsDuplicates = new("noJoinFieldsDuplicates");

    public TResult Match<TResult>(Func<TResult> onAllow,
        Func<TResult> onNoOtherJoinFieldsDuplicates,
        Func<TResult> onNoBaseJoinFieldsDuplicates,
        Func<TResult> onNoJoinFieldsDuplicates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == NoOtherJoinFieldsDuplicates => onNoOtherJoinFieldsDuplicates(),
            _ when this == NoBaseJoinFieldsDuplicates => onNoBaseJoinFieldsDuplicates(),
            _ when this == NoJoinFieldsDuplicates => onNoJoinFieldsDuplicates(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow,
        Action onNoOtherJoinFieldsDuplicates,
        Action onNoBaseJoinFieldsDuplicates,
        Action onNoJoinFieldsDuplicates,
        Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == NoOtherJoinFieldsDuplicates) onNoOtherJoinFieldsDuplicates();
        else if (this == NoBaseJoinFieldsDuplicates) onNoBaseJoinFieldsDuplicates();
        else if (this == NoJoinFieldsDuplicates) onNoJoinFieldsDuplicates();
        else otherwise(Value);
    }
}
