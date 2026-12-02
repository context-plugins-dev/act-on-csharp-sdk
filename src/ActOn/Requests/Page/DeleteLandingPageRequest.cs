namespace ActOn.Requests.Page;

/// <summary>
/// The inputs of the DeleteLandingPage operation.
/// </summary>
public sealed record DeleteLandingPageRequest
{
    /// <summary>
    /// Specify the ID of the landing page
    /// </summary>
    public required string Id { get; init; }
}
