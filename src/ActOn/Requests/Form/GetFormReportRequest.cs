namespace ActOn.Requests.Form;

/// <summary>
/// The inputs of the GetFormReport operation.
/// </summary>
public sealed record GetFormReportRequest
{
    /// <summary>
    /// Specify the ID of the form
    /// </summary>
    public required string Id { get; init; }
}
