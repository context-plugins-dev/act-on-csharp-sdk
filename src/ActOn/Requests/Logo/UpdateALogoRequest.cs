using ActOn.Models;

namespace ActOn.Requests.Logo;

/// <summary>
/// The inputs of the UpdateALogo operation.
/// </summary>
public sealed record UpdateALogoRequest
{
    /// <summary>
    /// Specify the ID of the logo
    /// </summary>
    public required string Id { get; init; }

    public Api1LogoRequestUpdateALogo? Body { get; init; }
}
