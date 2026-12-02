using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the DeleteContactsInTheActOnContactsListByIds operation.
/// </summary>
public sealed record DeleteContactsInTheActOnContactsListByIdsRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    public UclV2ContactIdsRequest? Body { get; init; }
}
