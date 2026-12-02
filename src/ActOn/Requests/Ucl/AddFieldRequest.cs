using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the AddField operation.
/// </summary>
public sealed record AddFieldRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    public UclV2SchemaFieldRequest? Body { get; init; }
}
