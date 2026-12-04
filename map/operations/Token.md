<!-- Generated file — do not edit; regenerated with the SDK. -->

# Token — operations

Accessor: `client.Token` · Source: `src/ActOn/Api/Token.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GrantTypePassword

- **Signature**: `GrantTypePassword(GrantTypePasswordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Username`, `Password`, `ClientId`, `ClientSecret`
- **Returns**: `TokenGrantTypePasswordResponse`
- **Error**: `ApiException<GrantTypePasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GrantTypePasswordRequest` | `src/ActOn/Requests/Token/GrantTypePasswordRequest.cs` |
| `TokenGrantTypePasswordResponse` | `src/ActOn/Models/TokenGrantTypePasswordResponse.cs` |
| `GrantTypePasswordError` | `src/ActOn/Errors/GrantTypePasswordError.cs` |

### GrantTypePasswordScott

- **Auth**: `options.Sec0`
- **Signature**: `GrantTypePasswordScott(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GrantTypePasswordScottError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GrantTypePasswordScottError` | `src/ActOn/Errors/GrantTypePasswordScottError.cs` |

