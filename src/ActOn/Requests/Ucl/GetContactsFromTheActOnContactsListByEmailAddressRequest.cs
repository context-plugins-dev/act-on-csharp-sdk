namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactsFromTheActOnContactsListByEmailAddress operation.
/// </summary>
public sealed record GetContactsFromTheActOnContactsListByEmailAddressRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The email address of the contact to retrieve
    /// </summary>
    public required string EmailAddress { get; init; }

    /// <summary>
    /// The page number to retrieve
    /// </summary>
    public int Page { get; init; } = 0;

    /// <summary>
    /// The number of records to retrieve per page
    /// </summary>
    public int PageSize { get; init; } = 2;
}
