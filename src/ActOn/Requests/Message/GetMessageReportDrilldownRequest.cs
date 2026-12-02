namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the GetMessageReportDrilldown operation.
/// </summary>
public sealed record GetMessageReportDrilldownRequest
{
    /// <summary>
    /// Specify the ID of the message
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specify the type to be returned. ("SENT", "SUPPRESSED", "OPENED", "CLICKED", "BOUNCED", "OPT_OUT", "SPAM")
    /// </summary>
    public required string Drilldown { get; init; }

    /// <summary>
    /// Specify the number of elements to fetch. (Maximum=1000)
    /// </summary>
    public string? Count { get; init; }

    /// <summary>
    /// Specify the element offset to begin the fetch. (Default=0)
    /// </summary>
    public string? Offset { get; init; }

    /// <summary>
    /// Specify the desired response format. ("JSON", "CSV")
    /// </summary>
    public string? Responseformat { get; init; }
}
