namespace ActOn.Requests.CustomDataSchemaApi;

/// <summary>
/// The inputs of the DeleteSchema operation.
/// </summary>
public sealed record DeleteSchemaRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Data schema Id to delete
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// Whether to perform a hard delete
    /// </summary>
    public bool? Hard { get; init; }
}
