using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the UpdateContactInTheActOnContactsListById operation.
/// </summary>
public sealed record UpdateContactInTheActOnContactsListByIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The id of the contact to update
    /// </summary>
    public required string Id { get; init; }

    public UclV2ContactIdRequest? Body { get; init; }
}
