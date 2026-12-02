using ActOn.Models;

namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the RemoveOptOuts1 operation.
/// </summary>
public sealed record RemoveOptOuts1Request
{
    public Api1ListOptinRequest? Body { get; init; }
}
