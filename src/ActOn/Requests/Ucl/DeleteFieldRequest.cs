namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the DeleteField operation.
/// </summary>
public sealed record DeleteFieldRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The fieldId of the field to delete
    /// </summary>
    public required string FieldId { get; init; }
}
