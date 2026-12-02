namespace ActOn.Requests.Footer;

/// <summary>
/// The inputs of the DeleteAFooter operation.
/// </summary>
public sealed record DeleteAFooterRequest
{
    /// <summary>
    /// Specify the ID of the footer to be deleted
    /// </summary>
    public required string Id { get; init; }
}
