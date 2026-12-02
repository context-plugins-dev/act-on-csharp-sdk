namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the GetMessageList operation.
/// </summary>
public sealed record GetMessageListRequest
{
    /// <summary>
    /// Specify the type of message to return. &lt;p&gt;("DRAFT", "TEMPLATE", "SENT", "TRIGGERED", "FAILED", "SCHEDULED")&lt;/p&gt;
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// Specify the number of elements to fetch. (Maximum=1000)
    /// </summary>
    public string? Count { get; init; }

    /// <summary>
    /// Specify the element offset to begin the fetch. (Default=0)
    /// </summary>
    public string? Offset { get; init; }
}
