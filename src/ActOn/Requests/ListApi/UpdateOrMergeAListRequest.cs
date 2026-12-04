using ActOn.Models;

namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the UpdateOrMergeAList operation.
/// </summary>
public sealed record UpdateOrMergeAListRequest
{
    public required string Listid { get; init; }

    public Api1ListRequestUpdateOrMergeAList? Body { get; init; }
}
