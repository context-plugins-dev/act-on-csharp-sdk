using System.Collections.Generic;
using ActOn.Models;

namespace ActOn.Requests.CustomDataSchemaApi;

/// <summary>
/// The inputs of the AddFields operation.
/// </summary>
public sealed record AddFieldsRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom Data schema Id for this request
    /// </summary>
    public required string ObjectId { get; init; }

    public required IReadOnlyList<FieldDefinitionDto> Body { get; init; }
}
