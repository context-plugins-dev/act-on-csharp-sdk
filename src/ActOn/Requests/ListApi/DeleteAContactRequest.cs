namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the DeleteAContact operation.
/// </summary>
public sealed record DeleteAContactRequest
{
    /// <summary>
    /// Specify the list id
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Specify the id of the record ("{listid}:{recordid}")
    /// </summary>
    public required string Recordid { get; init; }
}
