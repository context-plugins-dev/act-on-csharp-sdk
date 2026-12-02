namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetHardBounceList operation.
/// </summary>
public sealed record GetHardBounceListRequest
{
    /// <summary>
    /// Specify the number of elements to fetch. (Maximum=1000)
    /// </summary>
    public string? Count { get; init; }

    /// <summary>
    /// Specify the element offset to begin the fetch.
    /// </summary>
    public string Offset { get; init; } = "0";

    /// <summary>
    /// Filter records created before the specified date.
    /// </summary>
    public string? Createdbefore { get; init; }

    /// <summary>
    /// Filter records created after the specified date.
    /// </summary>
    public string? Createdafter { get; init; }
}
