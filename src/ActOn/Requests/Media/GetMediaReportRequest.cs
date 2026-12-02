namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the GetMediaReport operation.
/// </summary>
public sealed record GetMediaReportRequest
{
    /// <summary>
    /// Specify the ID of the media object
    /// </summary>
    public required string Id { get; init; }
}
