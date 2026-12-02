namespace ActOn.Requests.Ete;

/// <summary>
/// The inputs of the EteRequest operation.
/// </summary>
public sealed record EteRequest
{
    public required string Accountid { get; init; }

    public required string Templateid { get; init; }
}
