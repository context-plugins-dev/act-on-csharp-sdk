namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the DeleteDataset operation.
/// </summary>
public sealed record DeleteDatasetRequest
{
    /// <summary>
    /// The Act-On account Id for the deletion request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Object Id for the deletion request
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The custom object dataset Id or dataset name for the deletion request
    /// </summary>
    public required string Identifier { get; init; }
}
