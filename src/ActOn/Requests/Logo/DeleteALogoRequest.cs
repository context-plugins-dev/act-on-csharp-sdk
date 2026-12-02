namespace ActOn.Requests.Logo;

/// <summary>
/// The inputs of the DeleteALogo operation.
/// </summary>
public sealed record DeleteALogoRequest
{
    /// <summary>
    /// Specify the ID of the logo
    /// </summary>
    public required string Id { get; init; }
}
