using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// Pagination strategy to use. Defaults to OFFSET if not specified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PageStrategy>))]
public sealed record PageStrategy : OpenStringEnum<PageStrategy>
{
    private PageStrategy(string value) : base(value)
    {
    }

    public static readonly PageStrategy Offset = new("OFFSET");

    public static readonly PageStrategy Cursor = new("CURSOR");

    public TResult Match<TResult>(Func<TResult> onOffset, Func<TResult> onCursor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Offset => onOffset(),
            _ when this == Cursor => onCursor(),
            _ => otherwise(Value)
        };

    public void Match(Action onOffset, Action onCursor, Action<string> otherwise)
    {
        if (this == Offset) onOffset();
        else if (this == Cursor) onCursor();
        else otherwise(Value);
    }
}
