using ActOn.Models;

namespace ActOn.Requests.Media;

/// <summary>
/// The inputs of the AddAMediaFile operation.
/// </summary>
public sealed record AddAMediaFileRequest
{
    public Api1MediaRequest1? Body { get; init; }
}
