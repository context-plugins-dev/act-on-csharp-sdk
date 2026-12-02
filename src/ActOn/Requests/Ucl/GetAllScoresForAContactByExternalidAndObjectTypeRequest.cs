namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetAllScoresForAContactByExternalidAndObjectType operation.
/// </summary>
public sealed record GetAllScoresForAContactByExternalidAndObjectTypeRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The externalId of the contact to retrieve the score cards
    /// </summary>
    public required string ExternalId { get; init; }

    /// <summary>
    /// The objectType of the contact to retrieve the score cards
    /// </summary>
    public required string ObjectType { get; init; }
}
