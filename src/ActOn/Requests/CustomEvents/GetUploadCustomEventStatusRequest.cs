namespace ActOn.Requests.CustomEvents;

/// <summary>
/// The inputs of the GetUploadCustomEventStatus operation.
/// </summary>
public sealed record GetUploadCustomEventStatusRequest
{
    /// <summary>
    /// The jobId returned from the "Upload Custom Event" request.
    /// </summary>
    public required string Id { get; init; }
}
