using ActOn.Models;

namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the UpdateOptoutList operation.
/// </summary>
public sealed record UpdateOptoutListRequest
{
    public Api1ListOptoutRequest? Body { get; init; }
}
