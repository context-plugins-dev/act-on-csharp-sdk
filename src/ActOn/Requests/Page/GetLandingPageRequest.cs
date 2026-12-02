namespace ActOn.Requests.Page;

/// <summary>
/// The inputs of the GetLandingPage operation.
/// </summary>
public sealed record GetLandingPageRequest
{
    /// <summary>
    /// Specify the ID of the landing page
    /// </summary>
    public required string Id { get; init; }
}
