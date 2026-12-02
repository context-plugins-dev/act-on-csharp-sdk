using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CreateContactMethod>))]
public sealed record CreateContactMethod : OpenStringEnum<CreateContactMethod>
{
    private CreateContactMethod(string value) : base(value)
    {
    }

    public static readonly CreateContactMethod Email = new("EMAIL");

    public static readonly CreateContactMethod ExternalId = new("EXTERNAL_ID");

    public TResult Match<TResult>(Func<TResult> onEmail, Func<TResult> onExternalId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == ExternalId => onExternalId(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action onExternalId, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == ExternalId) onExternalId();
        else otherwise(Value);
    }
}
