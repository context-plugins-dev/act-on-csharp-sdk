using ActOn.Models;

namespace ActOn.Requests.CustomDataSchemaApi;

/// <summary>
/// The inputs of the CreateSchema operation.
/// </summary>
public sealed record CreateSchemaRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// When true, validates the request without creating the schema
    /// </summary>
    public bool DryRun { get; init; } = false;

    public required CreateSchemaRequestDto Body { get; init; }
}
