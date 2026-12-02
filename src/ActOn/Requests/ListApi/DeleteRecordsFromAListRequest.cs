namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the DeleteRecordsFromAList operation.
/// </summary>
public sealed record DeleteRecordsFromAListRequest
{
    /// <summary>
    /// Specift the list ID
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Up to 100 record ids in the format of l-0001:1,l-0001:2,l-0001:a
    /// </summary>
    public string? Contactids { get; init; }
}
