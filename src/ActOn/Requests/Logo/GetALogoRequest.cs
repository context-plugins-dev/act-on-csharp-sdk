namespace ActOn.Requests.Logo;

/// <summary>
/// The inputs of the GetALogo operation.
/// </summary>
public sealed record GetALogoRequest
{
    /// <summary>
    /// Specify the ID of the logo
    /// </summary>
    public required string Id { get; init; }
}
