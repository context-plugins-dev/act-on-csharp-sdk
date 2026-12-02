namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetImportDefinitionById operation.
/// </summary>
public sealed record GetImportDefinitionByIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Id of the import definition to retrieve
    /// </summary>
    public required string ImportDefinitionId { get; init; }
}
