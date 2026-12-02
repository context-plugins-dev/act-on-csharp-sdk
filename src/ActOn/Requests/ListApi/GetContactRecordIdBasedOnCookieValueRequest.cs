namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetContactRecordIdBasedOnCookieValue operation.
/// </summary>
public sealed record GetContactRecordIdBasedOnCookieValueRequest
{
    /// <summary>
    /// Specify the cookie id
    /// </summary>
    public string? Cookie { get; init; }
}
