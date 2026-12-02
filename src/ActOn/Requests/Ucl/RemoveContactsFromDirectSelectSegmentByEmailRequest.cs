namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the RemoveContactsFromDirectSelectSegmentByEmail operation.
/// </summary>
public sealed record RemoveContactsFromDirectSelectSegmentByEmailRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Act-On segment Id for this request
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// The contact email for this request
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// The policy for this request
    /// </summary>
    public string Policy { get; init; } = "OLDEST_CONTACT";
}
