namespace ActOn.Requests.CustomDataSchemaApi;

/// <summary>
/// The inputs of the DeleteAllSchemas operation.
/// </summary>
public sealed record DeleteAllSchemasRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// Whether to perform a hard delete
    /// </summary>
    public bool? Hard { get; init; }
}
