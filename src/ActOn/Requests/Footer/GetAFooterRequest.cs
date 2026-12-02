namespace ActOn.Requests.Footer;

/// <summary>
/// The inputs of the GetAFooter operation.
/// </summary>
public sealed record GetAFooterRequest
{
    /// <summary>
    /// Specify the ID of the footer
    /// </summary>
    public required string Id { get; init; }
}
