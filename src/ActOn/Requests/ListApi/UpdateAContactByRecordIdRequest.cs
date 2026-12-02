namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the UpdateAContactByRecordId operation.
/// </summary>
public sealed record UpdateAContactByRecordIdRequest
{
    /// <summary>
    /// Specify the list id
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Specify the record id ("{listid}:{recordid}")
    /// </summary>
    public required string Recordid { get; init; }

    /// <summary>
    /// Return the data of the updated contact in the response? &lt;p&gt;("Y"/"N")&lt;/p&gt;
    /// </summary>
    public string? Returncontact { get; init; }

    /// <summary>
    /// Use Example Value : &lt;p&gt;"{\"EMAIL\":\"name@domain.com\",\"FIRSTNAME\":\"Joe\",\"LASTNAME\":\"Joe\"}"&lt;/p&gt;
    /// </summary>
    public string? RawBody { get; init; }
}
