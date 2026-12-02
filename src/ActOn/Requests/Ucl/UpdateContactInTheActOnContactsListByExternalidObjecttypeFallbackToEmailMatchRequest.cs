using ActOn.Models;
using ActOn.Models.Enums;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatch operation.
/// </summary>
public sealed record UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The externalId of the contact to update
    /// </summary>
    public required string ExternalId { get; init; }

    /// <summary>
    /// The object type of the contact to update
    /// </summary>
    public required string ObjectType { get; init; }

    /// <summary>
    /// The policy to update the contacts
    /// </summary>
    public UpsertContactPolicy UpsertContactPolicy { get; init; } = UpsertContactPolicy.OldestContact;

    public UclV2ContactExternalIdExternalIdRequest? Body { get; init; }
}
