namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactHistoryByEmailAddress operation.
/// </summary>
public sealed record GetContactHistoryByEmailAddressRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The email address of the contact to retrieve the timeline data
    /// </summary>
    public required string EmailAddress { get; init; }

    /// <summary>
    /// The number of past months of data to retrieve the activities
    /// </summary>
    public string? MonthsOfPastData { get; init; }
}
