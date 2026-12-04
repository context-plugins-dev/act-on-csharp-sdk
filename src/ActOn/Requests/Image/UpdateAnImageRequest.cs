using ActOn.Models;

namespace ActOn.Requests.Image;

/// <summary>
/// The inputs of the UpdateAnImage operation.
/// </summary>
public sealed record UpdateAnImageRequest
{
    /// <summary>
    /// Specify the ID of the image
    /// </summary>
    public required string Id { get; init; }

    public Api1ImageRequestUpdateAnImage? Body { get; init; }
}
