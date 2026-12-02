using ActOn.Models;

namespace ActOn.Requests.Subscription;

/// <summary>
/// The inputs of the SetMultipleSubscriptionsByEmailAddress operation.
/// </summary>
public sealed record SetMultipleSubscriptionsByEmailAddressRequest
{
    public Api1SubscriptionSetcategoriesRequest? Body { get; init; }
}
