namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the DeleteAMediaObject operation.
/// </summary>
public sealed record DeleteAMediaObjectRequest
{
    /// <summary>
    /// The id of the media object you want to delete
    /// </summary>
    public required string Id { get; init; }
}
