using ActOn.Models;

namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the UpdateMediaFile operation.
/// </summary>
public sealed record UpdateMediaFileRequest
{
    /// <summary>
    /// Specify the ID of the media file
    /// </summary>
    public required string Id { get; init; }

    public Api1MediaRequest? Body { get; init; }
}
