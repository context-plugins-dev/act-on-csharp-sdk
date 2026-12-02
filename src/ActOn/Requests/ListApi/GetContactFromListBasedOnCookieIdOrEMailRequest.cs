namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetContactFromListBasedOnCookieIdOrEMail operation.
/// </summary>
public sealed record GetContactFromListBasedOnCookieIdOrEMailRequest
{
    /// <summary>
    /// Specify the List ID that contains the record
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Specify the email address of the record
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Specify the Cookie id
    /// </summary>
    public string? Cookieid { get; init; }
}
