namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the ListAllDatasets operation.
/// </summary>
public sealed record ListAllDatasetsRequest
{
    /// <summary>
    /// The Act-On account Id
    /// </summary>
    public required string AccountId { get; init; }
}
