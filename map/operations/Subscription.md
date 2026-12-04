<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscription — operations

Accessor: `client.Subscription` · Source: `src/ActOn/Api/Subscription.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSubscriptionCategories

- **Auth**: `options.Sec0`
- **Signature**: `GetSubscriptionCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

### GetSubscriptionOptOutsByCategory

- **Auth**: `options.Sec0`
- **Signature**: `GetSubscriptionOptOutsByCategory(GetSubscriptionOptOutsByCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `category` ← `Category`, `count` ← `Count`, `offset` ← `Offset`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSubscriptionOptOutsByCategoryRequest` | `src/ActOn/Requests/Subscription/GetSubscriptionOptOutsByCategoryRequest.cs` |

### SetMultipleSubscriptionsByEmailAddress

- **Auth**: `options.Sec0`
- **Signature**: `SetMultipleSubscriptionsByEmailAddress(SetMultipleSubscriptionsByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SetMultipleSubscriptionsByEmailAddressRequest` | `src/ActOn/Requests/Subscription/SetMultipleSubscriptionsByEmailAddressRequest.cs` |
| `Api1SubscriptionSetcategoriesRequest` | `src/ActOn/Models/Api1SubscriptionSetcategoriesRequest.cs` |

### UpdateSubscriptionByEmail

- **Auth**: `options.Sec0`
- **Signature**: `UpdateSubscriptionByEmail(UpdateSubscriptionByEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSubscriptionByEmailRequest` | `src/ActOn/Requests/Subscription/UpdateSubscriptionByEmailRequest.cs` |
| `Api1SubscriptionOptoutRequest` | `src/ActOn/Models/Api1SubscriptionOptoutRequest.cs` |

