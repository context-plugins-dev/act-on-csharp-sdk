namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetImportDefinitions operation.
/// </summary>
public sealed record GetImportDefinitionsRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }
}
