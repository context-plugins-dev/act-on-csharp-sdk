namespace ActOn.Requests.Subscription;

/// <summary>
/// The inputs of the GetSubscriptionOptOutsByCategory operation.
/// </summary>
public sealed record GetSubscriptionOptOutsByCategoryRequest
{
    /// <summary>
    /// Subscription Category Name
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Specify the number of elements to fetch. (Maximum=1000)
    /// </summary>
    public string? Count { get; init; }

    /// <summary>
    /// Specify the element offset to begin the fetch. (Default=0)
    /// </summary>
    public string? Offset { get; init; }
}
