namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the DeleteSegment operation.
/// </summary>
public sealed record DeleteSegmentRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Act-On segment Id for this request
    /// </summary>
    public required string SegmentId { get; init; }
}
