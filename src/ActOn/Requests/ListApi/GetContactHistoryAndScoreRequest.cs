namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetContactHistoryAndScore operation.
/// </summary>
public sealed record GetContactHistoryAndScoreRequest
{
    /// <summary>
    /// Specify the list id
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Specify the record id. ("{listid}:{recordid}")
    /// </summary>
    public required string Recordid { get; init; }
}
