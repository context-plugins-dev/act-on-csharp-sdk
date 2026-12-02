namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetAllSegmentsThatTheContactBelongByExternalidAndObjectType operation.
/// </summary>
public sealed record GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The externalId of the contact to find the segments it belongs
    /// </summary>
    public required string ExternalId { get; init; }

    /// <summary>
    /// The objectType of the contact to find the segments it belongs
    /// </summary>
    public required string ObjectType { get; init; }
}
