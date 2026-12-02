namespace ActOn.Requests.Seoreport;

/// <summary>
/// The inputs of the GetANewSeoReport operation.
/// </summary>
public sealed record GetANewSeoReportRequest
{
    /// <summary>
    /// Specify a keyword for the SEO report
    /// </summary>
    public string? Keyword { get; init; }

    /// <summary>
    /// Specify a URL encoded URL
    /// </summary>
    public string? Url { get; init; }
}
