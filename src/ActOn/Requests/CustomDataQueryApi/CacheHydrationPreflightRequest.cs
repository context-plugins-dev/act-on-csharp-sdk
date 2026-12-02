namespace ActOn.Requests.CustomDataQueryApi;

/// <summary>
/// The inputs of the CacheHydrationPreflight operation.
/// </summary>
public sealed record CacheHydrationPreflightRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required string AccountId { get; init; }
}
