namespace ActOn.Requests.CustomDataSchemaApi;

/// <summary>
/// The inputs of the GetAllSchemas operation.
/// </summary>
public sealed record GetAllSchemasRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }
}
