using ActOn.Models;

namespace ActOn.Requests.Header;

/// <summary>
/// The inputs of the UpdateAHeader operation.
/// </summary>
public sealed record UpdateAHeaderRequest
{
    /// <summary>
    /// Specify the ID of the header
    /// </summary>
    public required string Id { get; init; }

    public Api1HeaderRequest? Body { get; init; }
}
