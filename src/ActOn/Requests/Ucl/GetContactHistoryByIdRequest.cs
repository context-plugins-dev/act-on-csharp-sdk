namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactHistoryById operation.
/// </summary>
public sealed record GetContactHistoryByIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The id of the contact to retrieve the timeline data
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The number of past months of data to retrieve the activities
    /// </summary>
    public string? MonthsOfPastData { get; init; }
}
