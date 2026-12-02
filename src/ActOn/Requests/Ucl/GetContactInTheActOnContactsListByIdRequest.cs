namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactInTheActOnContactsListById operation.
/// </summary>
public sealed record GetContactInTheActOnContactsListByIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The id of the contact to retrieve
    /// </summary>
    public required string Id { get; init; }
}
