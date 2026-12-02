using ActOn.Models;

namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the DeleteIds operation.
/// </summary>
public sealed record DeleteIdsRequest
{
    /// <summary>
    /// The Act-On account Id for the deletion request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The custom object schema Id for the deletion request
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The custom object dataset Id or name for the deletion request
    /// </summary>
    public required string Identifier { get; init; }

    public required DeleteRecordsRequestDto Body { get; init; }
}
