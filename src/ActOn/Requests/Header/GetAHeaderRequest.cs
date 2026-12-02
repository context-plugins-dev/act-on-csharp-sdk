namespace ActOn.Requests.Header;

/// <summary>
/// The inputs of the GetAHeader operation.
/// </summary>
public sealed record GetAHeaderRequest
{
    /// <summary>
    /// Specify the ID of the header
    /// </summary>
    public required string Id { get; init; }
}
