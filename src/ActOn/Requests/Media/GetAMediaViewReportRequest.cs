namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the GetAMediaViewReport operation.
/// </summary>
public sealed record GetAMediaViewReportRequest
{
    /// <summary>
    /// Specify the ID of the media object
    /// </summary>
    public required string Id { get; init; }
}
