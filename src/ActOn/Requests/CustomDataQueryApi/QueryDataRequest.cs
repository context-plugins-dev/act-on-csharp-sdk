using ActOn.Models;

namespace ActOn.Requests.CustomDataQueryApi;

/// <summary>
/// The inputs of the QueryData operation.
/// </summary>
public sealed record QueryDataRequest
{
    /// <summary>
    /// Account ID
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Data Schema Id for this request
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The Custom Data Dataset Id for this request
    /// </summary>
    public required string DatasetId { get; init; }

    public required DataQueryRequestDto Body { get; init; }
}
