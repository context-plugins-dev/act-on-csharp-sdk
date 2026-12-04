using ActOn.Models;

namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the UpdateTemplateOrDraftMessage operation.
/// </summary>
public sealed record UpdateTemplateOrDraftMessageRequest
{
    /// <summary>
    /// Specify the ID of the template or draft message
    /// </summary>
    public required string Id { get; init; }

    public Api1MessageRequestUpdateTemplateOrDraftMessage? Body { get; init; }
}
