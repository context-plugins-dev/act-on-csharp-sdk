using ActOn.Models;

namespace ActOn.Requests.Logo;

/// <summary>
/// The inputs of the AddALogo operation.
/// </summary>
public sealed record AddALogoRequest
{
    public Api1LogoRequest? Body { get; init; }
}
