namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the GetMessageHtmlContents operation.
/// </summary>
public sealed record GetMessageHtmlContentsRequest
{
    /// <summary>
    /// Specify the ID of the message
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// To see the personalization of a specific record specify a recipient ID
    /// </summary>
    public required string Recid { get; init; }
}
