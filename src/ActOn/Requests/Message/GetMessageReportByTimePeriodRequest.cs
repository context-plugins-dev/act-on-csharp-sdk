namespace ActOn.Requests.Message;

/// <summary>
/// The inputs of the GetMessageReportByTimePeriod operation.
/// </summary>
public sealed record GetMessageReportByTimePeriodRequest
{
    /// <summary>
    /// Specify the time period for the report. (Format: YYMM, eg. "1401")
    /// </summary>
    public string? Period { get; init; }
}
