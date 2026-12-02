using ActOn.Models;

namespace ActOn.Requests.Subscription;

/// <summary>
/// The inputs of the UpdateSubscriptionByEmail operation.
/// </summary>
public sealed record UpdateSubscriptionByEmailRequest
{
    public Api1SubscriptionOptoutRequest? Body { get; init; }
}
