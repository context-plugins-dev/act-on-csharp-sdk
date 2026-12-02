namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetSchema operation.
/// </summary>
public sealed record GetSchemaOperationRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// If hidden columns should be included in the response
    /// </summary>
    public bool SkipHidden { get; init; } = true;

    /// <summary>
    /// If read-only columns should be included in the response
    /// </summary>
    public bool SkipReadOnly { get; init; } = true;
}
