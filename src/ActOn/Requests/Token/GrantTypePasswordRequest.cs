namespace ActOn.Requests.Token;

/// <summary>
/// The inputs of the GrantTypePassword operation.
/// </summary>
public sealed record GrantTypePasswordRequest
{
    /// <summary>
    /// Act-On username (email) for the account
    /// </summary>
    public required string Username { get; init; }

    /// <summary>
    /// Act-On password for the username
    /// </summary>
    public required string Password { get; init; }

    /// <summary>
    /// Client ID
    /// </summary>
    public required string ClientId { get; init; }

    /// <summary>
    /// Client Secret
    /// </summary>
    public required string ClientSecret { get; init; }
}
