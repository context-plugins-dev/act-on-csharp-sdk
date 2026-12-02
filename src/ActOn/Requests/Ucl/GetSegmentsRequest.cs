namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetSegments operation.
/// </summary>
public sealed record GetSegmentsRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The page number to retrieve
    /// </summary>
    public int Page { get; init; } = 0;

    /// <summary>
    /// The number of results to return per page
    /// </summary>
    public int PageSize { get; init; } = 50;
}
