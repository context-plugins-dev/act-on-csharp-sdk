using ActOn.Models;
using ActOn.Models.Enums;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the AddASingleContactToTheActOnContactsList operation.
/// </summary>
public sealed record AddASingleContactToTheActOnContactsListRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The method used for creating a new contact
    /// </summary>
    public required CreateContactMethod CreateContactMethod { get; init; }

    public UclV2ContactRequest? Body { get; init; }
}
