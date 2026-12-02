using ActOn.Models;

namespace ActOn.Requests.Footer;

/// <summary>
/// The inputs of the AddANewFooter operation.
/// </summary>
public sealed record AddANewFooterRequest
{
    public Api1FooterRequest1? Body { get; init; }
}
