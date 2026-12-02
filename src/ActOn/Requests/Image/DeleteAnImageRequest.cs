namespace ActOn.Requests.Image;

/// <summary>
/// The inputs of the DeleteAnImage operation.
/// </summary>
public sealed record DeleteAnImageRequest
{
    /// <summary>
    /// Specify the ID of the image
    /// </summary>
    public required string Id { get; init; }
}
