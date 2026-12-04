using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the UpdateAnImportDefinition operation.
/// </summary>
public sealed record UpdateAnImportDefinitionRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required int AccountId { get; init; }

    /// <summary>
    /// The Id of the import definition to update
    /// </summary>
    public required string ImportDefinitionId { get; init; }

    public UclV2ImportDefinitionRequestUpdateAnImportDefinition? Body { get; init; }
}
