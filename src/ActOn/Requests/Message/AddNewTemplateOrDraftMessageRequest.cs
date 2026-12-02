using ActOn.Models;

namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the AddNewTemplateOrDraftMessage operation.
/// </summary>
public sealed record AddNewTemplateOrDraftMessageRequest
{
    public Api1MessageRequest? Body { get; init; }
}
