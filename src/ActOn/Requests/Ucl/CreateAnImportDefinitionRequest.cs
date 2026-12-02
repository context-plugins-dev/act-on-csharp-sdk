using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the CreateAnImportDefinition operation.
/// </summary>
public sealed record CreateAnImportDefinitionRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required int AccountId { get; init; }

    public UclV2ImportDefinitionRequest? Body { get; init; }
}
