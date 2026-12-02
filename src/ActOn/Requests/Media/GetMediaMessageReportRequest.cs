namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the GetMediaMessageReport operation.
/// </summary>
public sealed record GetMediaMessageReportRequest
{
    /// <summary>
    /// Specify the ID of the media object
    /// </summary>
    public required string Id { get; init; }
}
