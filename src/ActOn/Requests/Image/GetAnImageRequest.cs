namespace ActOn.Requests.Image;

/// <summary>
/// The inputs of the GetAnImage operation.
/// </summary>
public sealed record GetAnImageRequest
{
    /// <summary>
    /// Specify the ID of the image
    /// </summary>
    public required string Id { get; init; }
}
