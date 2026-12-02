using ActOn.Models;

namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the SendAMessage operation.
/// </summary>
public sealed record SendAMessageRequest
{
    /// <summary>
    /// If custom set the value to "custom" otherwise specify the ID of the Draft, Template, or Previously Sent Message.
    /// </summary>
    public required string Msgid { get; init; }

    public Api1MessageSendRequest? Body { get; init; }
}
