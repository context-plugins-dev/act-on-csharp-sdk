namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the DeleteAList operation.
/// </summary>
public sealed record DeleteAListRequest
{
    /// <summary>
    /// Specify the list ID
    /// </summary>
    public required string Listid { get; init; }
}
