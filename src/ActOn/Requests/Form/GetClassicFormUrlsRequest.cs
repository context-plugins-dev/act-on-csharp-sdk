namespace ActOn.Requests.Form;

/// <summary>
/// The inputs of the GetClassicFormUrls operation.
/// </summary>
public sealed record GetClassicFormUrlsRequest
{
    /// <summary>
    /// Specify the ID of the classic form
    /// </summary>
    public required string Id { get; init; }
}
