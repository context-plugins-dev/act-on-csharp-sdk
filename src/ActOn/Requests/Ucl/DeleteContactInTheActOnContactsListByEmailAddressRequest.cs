namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the DeleteContactInTheActOnContactsListByEmailAddress operation.
/// </summary>
public sealed record DeleteContactInTheActOnContactsListByEmailAddressRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The email address of the contact to delete
    /// </summary>
    public required string EmailAddress { get; init; }

    /// <summary>
    /// The policy to delete the contact
    /// </summary>
    public string DeleteContactPolicy { get; init; } = "OLDEST_CONTACT";
}
