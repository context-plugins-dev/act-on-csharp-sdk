using ActOn.Models;

namespace ActOn.Requests.Header;

/// <summary>
/// The inputs of the AddAHeader operation.
/// </summary>
public sealed record AddAHeaderRequest
{
    public Api1HeaderRequestAddAHeader? Body { get; init; }
}
