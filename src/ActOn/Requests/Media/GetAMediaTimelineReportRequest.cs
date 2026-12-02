namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the GetAMediaTimelineReport operation.
/// </summary>
public sealed record GetAMediaTimelineReportRequest
{
    /// <summary>
    /// Specify the ID of the media object
    /// </summary>
    public required string Id { get; init; }
}
