namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetAllSegmentsThatTheContactBelongByEmailAddress operation.
/// </summary>
public sealed record GetAllSegmentsThatTheContactBelongByEmailAddressRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The email address of the contact to find the segments it belongs
    /// </summary>
    public required string EmailAddress { get; init; }
}
