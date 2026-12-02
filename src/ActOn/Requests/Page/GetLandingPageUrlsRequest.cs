namespace ActOn.Requests.Page;

/// <summary>
/// The inputs of the GetLandingPageUrls operation.
/// </summary>
public sealed record GetLandingPageUrlsRequest
{
    /// <summary>
    /// Specify the ID of the landing page.
    /// </summary>
    public required string Id { get; init; }
}
