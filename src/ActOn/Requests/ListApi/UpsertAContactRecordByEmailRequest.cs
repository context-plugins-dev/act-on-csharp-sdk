namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the UpsertAContactRecordByEmail operation.
/// </summary>
public sealed record UpsertAContactRecordByEmailRequest
{
    /// <summary>
    /// Specify the list id
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Specify the email address
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Use Example Value: &lt;p&gt;"{\"EMAIL\":\"name@domain.com\",\"FIRSTNAME\":\"John\",\"LASTNAME\":\"Joe\"}" &lt;/p&gt;
    /// </summary>
    public string? RawBody { get; init; }
}
