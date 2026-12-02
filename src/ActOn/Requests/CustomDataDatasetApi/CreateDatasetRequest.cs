using ActOn.Models;

namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the CreateDataset operation.
/// </summary>
public sealed record CreateDatasetRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The schema ID for this request
    /// </summary>
    public required string ObjectId { get; init; }

    public required CreateDatasetRequestDto Body { get; init; }
}
