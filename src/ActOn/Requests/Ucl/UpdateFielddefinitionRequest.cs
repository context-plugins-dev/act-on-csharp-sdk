using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the UpdateFielddefinition operation.
/// </summary>
public sealed record UpdateFielddefinitionRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The fieldId of the field to update
    /// </summary>
    public required string FieldId { get; init; }

    public UclV2SchemaFieldRequestUpdateFielddefinition? Body { get; init; }
}
