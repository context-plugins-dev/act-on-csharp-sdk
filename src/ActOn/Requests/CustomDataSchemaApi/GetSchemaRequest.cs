namespace ActOn.Requests.CustomDataSchemaApi;

/// <summary>
/// The inputs of the GetSchema operation.
/// </summary>
public sealed record GetSchemaRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Data Schema Id for this request
    /// </summary>
    public required string ObjectId { get; init; }
}
