using ActOn.Models;

namespace ActOn.Requests.CustomDataQueryApi;

/// <summary>
/// The inputs of the InternalQueryData operation.
/// </summary>
public sealed record InternalQueryDataRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Object Schema Id for this request
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The Custom Object Dataset Id for this request
    /// </summary>
    public required string DatasetId { get; init; }

    public required DataQueryRequestDto Body { get; init; }
}
