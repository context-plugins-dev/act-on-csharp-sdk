using ActOn.Models;

namespace ActOn.Requests.Footer;

/// <summary>
/// The inputs of the UpdateAFooter operation.
/// </summary>
public sealed record UpdateAFooterRequest
{
    /// <summary>
    /// Specify the ID of the footer
    /// </summary>
    public required string Id { get; init; }

    public Api1FooterRequest? Body { get; init; }
}
