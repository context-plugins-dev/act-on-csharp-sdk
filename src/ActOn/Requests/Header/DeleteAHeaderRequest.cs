namespace ActOn.Requests.Header;

/// <summary>
/// The inputs of the DeleteAHeader operation.
/// </summary>
public sealed record DeleteAHeaderRequest
{
    /// <summary>
    /// Specify the ID of the header
    /// </summary>
    public required string Id { get; init; }
}
