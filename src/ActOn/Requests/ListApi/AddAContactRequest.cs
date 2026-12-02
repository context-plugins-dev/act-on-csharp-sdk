namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the AddAContact operation.
/// </summary>
public sealed record AddAContactRequest
{
    /// <summary>
    /// Specify the list id
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Use Example Value &lt;p&gt;"{\n    \"EMAIL\": \"name@domain.com\",\n    \"FIRSTNAME\": \"John\",\n    \"LASTNAME\": \"Smith\"\n}"&lt;/p&gt;
    /// </summary>
    public string? RawBody { get; init; }
}
