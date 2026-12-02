namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the GetJobStatus operation.
/// </summary>
public sealed record GetJobStatusRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The custom object job Id for this request
    /// </summary>
    public required string JobId { get; init; }
}
