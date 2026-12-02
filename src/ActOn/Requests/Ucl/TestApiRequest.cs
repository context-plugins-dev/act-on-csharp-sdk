using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the TestApi operation.
/// </summary>
public sealed record TestApiRequest
{
    public required int AccountId { get; init; }

    public required int ImportDefinitionId { get; init; }

    /// <summary>
    /// JSON object with the following required keys: userType, email, firstName, lastName, password.
    /// </summary>
    public string? RawBody { get; init; }

    public Filter? Filter { get; init; }
}
