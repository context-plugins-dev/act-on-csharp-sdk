namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the ListDatasetsBySchemaId operation.
/// </summary>
public sealed record ListDatasetsBySchemaIdRequest
{
    /// <summary>
    /// The Act-On account Id
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The schema Id
    /// </summary>
    public required string ObjectId { get; init; }
}
