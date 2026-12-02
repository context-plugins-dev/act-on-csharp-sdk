using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// See "What's Next" for information on segmentation types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type2>))]
public sealed record Type2 : OpenStringEnum<Type2>
{
    private Type2(string value) : base(value)
    {
    }

    public static readonly Type2 DirectSelect = new("DIRECT_SELECT");

    public static readonly Type2 Query = new("QUERY");

    public static readonly Type2 Search = new("SEARCH");

    public TResult Match<TResult>(Func<TResult> onDirectSelect,
        Func<TResult> onQuery,
        Func<TResult> onSearch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectSelect => onDirectSelect(),
            _ when this == Query => onQuery(),
            _ when this == Search => onSearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectSelect, Action onQuery, Action onSearch, Action<string> otherwise)
    {
        if (this == DirectSelect) onDirectSelect();
        else if (this == Query) onQuery();
        else if (this == Search) onSearch();
        else otherwise(Value);
    }
}
