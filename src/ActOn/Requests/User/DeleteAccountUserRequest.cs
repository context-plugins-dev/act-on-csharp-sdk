namespace ActOn.Requests.User;

/// <summary>
/// The inputs of the DeleteAccountUser operation.
/// </summary>
public sealed record DeleteAccountUserRequest
{
    /// <summary>
    /// Enter the email address of the user
    /// </summary>
    public required string Email { get; init; }
}
