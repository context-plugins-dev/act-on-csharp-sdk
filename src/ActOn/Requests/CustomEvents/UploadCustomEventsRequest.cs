using ActOn.Models;

namespace ActOn.Requests.CustomEvents;

/// <summary>
/// The inputs of the UploadCustomEvents operation.
/// </summary>
public sealed record UploadCustomEventsRequest
{
    public Api1CustomeventsRequest? Body { get; init; }
}
