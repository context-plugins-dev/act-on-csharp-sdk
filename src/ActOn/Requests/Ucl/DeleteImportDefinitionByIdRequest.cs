namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the DeleteImportDefinitionById operation.
/// </summary>
public sealed record DeleteImportDefinitionByIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Id of the import definition to delete
    /// </summary>
    public required string ImportDefinitionId { get; init; }
}
