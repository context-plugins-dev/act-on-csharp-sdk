namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the DescribeDataset operation.
/// </summary>
public sealed record DescribeDatasetRequest
{
    /// <summary>
    /// The Act-On account Id
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Object Id
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The dataset ID or name
    /// </summary>
    public required string Identifier { get; init; }
}
