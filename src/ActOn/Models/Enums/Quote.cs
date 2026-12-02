using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// An optional attribute to specify how text strings are identified. (QUOTE is for "double quote". SIMPLE_QUOTE is a 'single quote'.)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Quote>))]
public sealed record Quote : OpenStringEnum<Quote>
{
    private Quote(string value) : base(value)
    {
    }

    public static readonly Quote QuoteMember = new("QUOTE");

    public static readonly Quote SimpleQuote = new("SIMPLE_QUOTE");

    public TResult Match<TResult>(Func<TResult> onQuoteMember,
        Func<TResult> onSimpleQuote,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QuoteMember => onQuoteMember(),
            _ when this == SimpleQuote => onSimpleQuote(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuoteMember, Action onSimpleQuote, Action<string> otherwise)
    {
        if (this == QuoteMember) onQuoteMember();
        else if (this == SimpleQuote) onSimpleQuote();
        else otherwise(Value);
    }
}
