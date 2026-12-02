namespace ActOn.Requests.Seokeywords;

/// <summary>
/// The inputs of the GetSeoKeywords operation.
/// </summary>
public sealed record GetSeoKeywordsRequest
{
    /// <summary>
    /// Specify a URL encoded URL
    /// </summary>
    public string? Url { get; init; }
}
