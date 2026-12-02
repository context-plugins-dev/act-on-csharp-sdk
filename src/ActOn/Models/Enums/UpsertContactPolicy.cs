using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UpsertContactPolicy>))]
public sealed record UpsertContactPolicy : OpenStringEnum<UpsertContactPolicy>
{
    private UpsertContactPolicy(string value) : base(value)
    {
    }

    public static readonly UpsertContactPolicy OldestContact = new("OLDEST_CONTACT");

    public static readonly UpsertContactPolicy NewestContact = new("NEWEST_CONTACT");

    public static readonly UpsertContactPolicy AddNewContact = new("ADD_NEW_CONTACT");

    public static readonly UpsertContactPolicy AllContacts = new("ALL_CONTACTS");

    public static readonly UpsertContactPolicy SkipExistingContact = new("SKIP_EXISTING_CONTACT");

    public static readonly UpsertContactPolicy SkipNewContact = new("SKIP_NEW_CONTACT");

    public TResult Match<TResult>(Func<TResult> onOldestContact,
        Func<TResult> onNewestContact,
        Func<TResult> onAddNewContact,
        Func<TResult> onAllContacts,
        Func<TResult> onSkipExistingContact,
        Func<TResult> onSkipNewContact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OldestContact => onOldestContact(),
            _ when this == NewestContact => onNewestContact(),
            _ when this == AddNewContact => onAddNewContact(),
            _ when this == AllContacts => onAllContacts(),
            _ when this == SkipExistingContact => onSkipExistingContact(),
            _ when this == SkipNewContact => onSkipNewContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onOldestContact,
        Action onNewestContact,
        Action onAddNewContact,
        Action onAllContacts,
        Action onSkipExistingContact,
        Action onSkipNewContact,
        Action<string> otherwise)
    {
        if (this == OldestContact) onOldestContact();
        else if (this == NewestContact) onNewestContact();
        else if (this == AddNewContact) onAddNewContact();
        else if (this == AllContacts) onAllContacts();
        else if (this == SkipExistingContact) onSkipExistingContact();
        else if (this == SkipNewContact) onSkipNewContact();
        else otherwise(Value);
    }
}
