using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the DeleteContactsInTheActOnContactsListByEmails operation.
/// </summary>
public sealed record DeleteContactsInTheActOnContactsListByEmailsRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The policy to delete the contacts
    /// </summary>
    public string DeleteContactPolicy { get; init; } = "OLDEST_CONTACT";

    public UclV2ContactEmailsRequest? Body { get; init; }
}
