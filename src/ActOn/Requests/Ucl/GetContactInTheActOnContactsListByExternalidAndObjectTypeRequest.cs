namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactInTheActOnContactsListByExternalidAndObjectType operation.
/// </summary>
public sealed record GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The externalId of the contact to retrieve
    /// </summary>
    public required string ExternalId { get; init; }

    /// <summary>
    /// The object type of the contact to retrieve
    /// </summary>
    public required string ObjectType { get; init; }
}
