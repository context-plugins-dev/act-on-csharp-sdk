using ActOn.Models;

namespace ActOn.Requests.Footer;

/// <summary>
/// The inputs of the AddANewFooter operation.
/// </summary>
public sealed record AddANewFooterRequest
{
    public Api1FooterRequestAddANewFooter? Body { get; init; }
}
