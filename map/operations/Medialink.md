<!-- Generated file — do not edit; regenerated with the SDK. -->

# Medialink — operations

Accessor: `client.Medialink` · Source: `src/ActOn/Api/Medialink.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAMediaLink

- **Auth**: `options.Sec0`
- **Signature**: `AddAMediaLink(AddAMediaLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<AddAMediaLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Medialink400ErrorAddAMediaLink([NotNullWhen(true)] out Api1Medialink400ErrorAddAMediaLink? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAMediaLinkRequest` | `src/ActOn/Requests/Medialink/AddAMediaLinkRequest.cs` |
| `Api1MedialinkRequest` | `src/ActOn/Models/Api1MedialinkRequest.cs` |
| `AddAMediaLinkError` | `src/ActOn/Errors/AddAMediaLinkError.cs` |
| `Api1Medialink400ErrorAddAMediaLink` | `src/ActOn/Models/Api1Medialink400ErrorAddAMediaLink.cs` |

