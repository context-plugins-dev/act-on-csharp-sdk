using ActOn.Models;
using ActOn.Models.Enums;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the UpdateContactsInTheActOnContactsListByEmailAddress operation.
/// </summary>
public sealed record UpdateContactsInTheActOnContactsListByEmailAddressRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The email address of the contact to update
    /// </summary>
    public required string EmailAddress { get; init; }

    /// <summary>
    /// The policy to update the contacts
    /// </summary>
    public UpsertContactPolicy UpsertContactPolicy { get; init; } = UpsertContactPolicy.OldestContact;

    public UclV2ContactEmailRequest? Body { get; init; }
}
