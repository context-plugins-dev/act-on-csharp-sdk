namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the IngestJsonStream operation.
/// </summary>
public sealed record IngestJsonStreamRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom ObjectId for this request
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The dataset ID or name
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The ingest mode (upsert, replace, or delete)
    /// </summary>
    public required string IngestMode { get; init; }

    /// <summary>
    /// Whether to abort processing on invalid data
    /// </summary>
    public required bool AbortOnInvalidRow { get; init; }

    /// <summary>
    /// Optional description for the dataset
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Whether to create a new dataset
    /// </summary>
    public bool CreateNewDataset { get; init; } = false;
}
