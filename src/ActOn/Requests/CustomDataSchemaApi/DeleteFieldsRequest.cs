using System.Collections.Generic;

namespace ActOn.Requests.CustomDataSchemaApi;

/// <summary>
/// The inputs of the DeleteFields operation.
/// </summary>
public sealed record DeleteFieldsRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Data schema Id for this request
    /// </summary>
    public required string ObjectId { get; init; }

    public required IReadOnlyList<string> Body { get; init; }
}
