namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactHistoryByExternalidAndObjectType operation.
/// </summary>
public sealed record GetContactHistoryByExternalidAndObjectTypeRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The externalId of the contact to retrieve the timeline data
    /// </summary>
    public required string ExternalId { get; init; }

    /// <summary>
    /// The objectType of the contact to retrieve the timeline data
    /// </summary>
    public required string ObjectType { get; init; }

    /// <summary>
    /// The number of past months of data to retrieve the activities
    /// </summary>
    public string? MonthsOfPastData { get; init; }
}
