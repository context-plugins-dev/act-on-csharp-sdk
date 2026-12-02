namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the DeleteAMessage operation.
/// </summary>
public sealed record DeleteAMessageRequest
{
    /// <summary>
    /// Specify the ID of the message
    /// </summary>
    public required string Id { get; init; }
}
