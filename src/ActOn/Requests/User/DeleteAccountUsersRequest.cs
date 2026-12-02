namespace ActOn.Requests.User;

/// <summary>
/// The inputs of the DeleteAccountUsers operation.
/// </summary>
public sealed record DeleteAccountUsersRequest
{
    /// <summary>
    /// "[{\"email\":\"name3@act-on.net\"}]"
    /// </summary>
    public string? RawBody { get; init; }
}
