namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetSpamComplaintList operation.
/// </summary>
public sealed record GetSpamComplaintListRequest
{
    /// <summary>
    /// Specify the number of elements to fetch. (Maximum=1000)
    /// </summary>
    public int? Count { get; init; }

    /// <summary>
    /// Specify the element offset to begin the fetch.
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Filter records created before the specified date. UNIX timestamp
    /// </summary>
    public string? Createdbefore { get; init; }

    /// <summary>
    /// Filter records created after the specified date. UNIX timestamp
    /// </summary>
    public string? Createdafter { get; init; }
}
