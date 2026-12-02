namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the GetMediaFile operation.
/// </summary>
public sealed record GetMediaFileRequest
{
    /// <summary>
    /// Specify the ID of the media file
    /// </summary>
    public required string Id { get; init; }
}
