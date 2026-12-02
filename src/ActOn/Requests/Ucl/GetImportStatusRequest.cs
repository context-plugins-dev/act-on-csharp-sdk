namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetImportStatus operation.
/// </summary>
public sealed record GetImportStatusRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Id of the import to retrieve
    /// </summary>
    public required string ImportId { get; init; }
}
