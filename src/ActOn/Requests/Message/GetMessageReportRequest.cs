namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the GetMessageReport operation.
/// </summary>
public sealed record GetMessageReportRequest
{
    /// <summary>
    /// Specify the ID of the message
    /// </summary>
    public required string Id { get; init; }
}
