using ActOn.Models;

namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the CreateANewList operation.
/// </summary>
public sealed record CreateANewListRequest
{
    public Api1ListRequest? Body { get; init; }
}
