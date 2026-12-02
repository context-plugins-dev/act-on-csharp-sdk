namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetAllScoresForAContactByEmailAddress operation.
/// </summary>
public sealed record GetAllScoresForAContactByEmailAddressRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The email address of the contact to retrieve the score cards
    /// </summary>
    public required string EmailAddress { get; init; }
}
