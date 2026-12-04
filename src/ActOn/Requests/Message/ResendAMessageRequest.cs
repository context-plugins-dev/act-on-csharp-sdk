using ActOn.Models;

namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the ResendAMessage operation.
/// </summary>
public sealed record ResendAMessageRequest
{
    /// <summary>
    /// Specify the ID of the previously sent message.
    /// </summary>
    public required string Msgid { get; init; }

    public Api1MessageSendRequestResendAMessage? Body { get; init; }
}
