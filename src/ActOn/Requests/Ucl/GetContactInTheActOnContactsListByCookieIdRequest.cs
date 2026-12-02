namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactInTheActOnContactsListByCookieId operation.
/// </summary>
public sealed record GetContactInTheActOnContactsListByCookieIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The cookieId of the contact to retrieve
    /// </summary>
    public required string CookieId { get; init; }
}
