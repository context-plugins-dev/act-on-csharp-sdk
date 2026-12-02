namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetContactRecord operation.
/// </summary>
public sealed record GetContactRecordRequest
{
    /// <summary>
    /// Specify the list id
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Specify the record id ("{listid}:{recordid}")
    /// </summary>
    public required string Recordid { get; init; }
}
