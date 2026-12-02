using ActOn.Models;

namespace ActOn.Requests.Image;

/// <summary>
/// The inputs of the AddAnImage operation.
/// </summary>
public sealed record AddAnImageRequest
{
    public Api1ImageRequest? Body { get; init; }
}
