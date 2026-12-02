using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IngestMode>))]
public sealed record IngestMode : OpenStringEnum<IngestMode>
{
    private IngestMode(string value) : base(value)
    {
    }

    public static readonly IngestMode Upsert = new("UPSERT");

    public static readonly IngestMode Replace = new("REPLACE");

    public static readonly IngestMode Delete = new("DELETE");

    public static readonly IngestMode DeleteDataset = new("DELETE_DATASET");

    public TResult Match<TResult>(Func<TResult> onUpsert,
        Func<TResult> onReplace,
        Func<TResult> onDelete,
        Func<TResult> onDeleteDataset,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Upsert => onUpsert(),
            _ when this == Replace => onReplace(),
            _ when this == Delete => onDelete(),
            _ when this == DeleteDataset => onDeleteDataset(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpsert,
        Action onReplace,
        Action onDelete,
        Action onDeleteDataset,
        Action<string> otherwise)
    {
        if (this == Upsert) onUpsert();
        else if (this == Replace) onReplace();
        else if (this == Delete) onDelete();
        else if (this == DeleteDataset) onDeleteDataset();
        else otherwise(Value);
    }
}
