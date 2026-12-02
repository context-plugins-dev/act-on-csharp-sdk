using ActOn.Models;

namespace ActOn.Requests.Medialink;

/// <summary>
/// The inputs of the AddAMediaLink operation.
/// </summary>
public sealed record AddAMediaLinkRequest
{
    public Api1MedialinkRequest? Body { get; init; }
}
