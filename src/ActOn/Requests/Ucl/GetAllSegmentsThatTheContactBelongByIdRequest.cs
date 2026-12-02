namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetAllSegmentsThatTheContactBelongById operation.
/// </summary>
public sealed record GetAllSegmentsThatTheContactBelongByIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The id of the contact to find the segments it belongs
    /// </summary>
    public required string Id { get; init; }
}
