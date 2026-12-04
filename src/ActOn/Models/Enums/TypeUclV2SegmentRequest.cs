using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// See "What's Next" for information on segmentation types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeUclV2SegmentRequest>))]
public sealed class TypeUclV2SegmentRequest : OpenStringEnum<TypeUclV2SegmentRequest>
{
    private TypeUclV2SegmentRequest(string value) : base(value)
    {
    }

    public static readonly TypeUclV2SegmentRequest DirectSelect = new("DIRECT_SELECT");

    public static readonly TypeUclV2SegmentRequest Query = new("QUERY");

    public static readonly TypeUclV2SegmentRequest Search = new("SEARCH");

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
