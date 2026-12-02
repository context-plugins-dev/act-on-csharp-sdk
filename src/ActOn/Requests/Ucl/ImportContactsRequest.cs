using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the ImportContacts operation.
/// </summary>
public sealed record ImportContactsRequest
{
    /// <summary>
    /// accountId
    /// </summary>
    public required int AccountId { get; init; }

    /// <summary>
    /// The id of the import definition
    /// </summary>
    public required int ImportDefinitionId { get; init; }

    /// <summary>
    /// Whether to delete the import definition after the import
    /// </summary>
    public bool CleanupImportDefinition { get; init; } = false;

    public UclV2ImportContactsRequest? Body { get; init; }
}
