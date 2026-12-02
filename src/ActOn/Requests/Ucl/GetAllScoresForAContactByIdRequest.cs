namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetAllScoresForAContactById operation.
/// </summary>
public sealed record GetAllScoresForAContactByIdRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The id of the contact to retrieve the score cards
    /// </summary>
    public required string Id { get; init; }
}
