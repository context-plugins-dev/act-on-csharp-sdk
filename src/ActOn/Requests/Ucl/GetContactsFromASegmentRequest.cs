namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactsFromASegment operation.
/// </summary>
public sealed record GetContactsFromASegmentRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Act-On segment Id for this request
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// The page number to return
    /// </summary>
    public int Page { get; init; } = 0;

    /// <summary>
    /// The number of results to return per page
    /// </summary>
    public int PageSize { get; init; } = 50;
}
