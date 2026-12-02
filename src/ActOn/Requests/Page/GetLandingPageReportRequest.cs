namespace ActOn.Requests.Page;

/// <summary>
/// The inputs of the GetLandingPageReport operation.
/// </summary>
public sealed record GetLandingPageReportRequest
{
    /// <summary>
    /// Specify the ID of the landing page
    /// </summary>
    public required string Id { get; init; }
}
