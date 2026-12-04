<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomEvents — operations

Accessor: `client.CustomEvents` · Source: `src/ActOn/Api/CustomEvents.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetUploadCustomEventStatus

- **Auth**: `options.Sec0`
- **Signature**: `GetUploadCustomEventStatus(GetUploadCustomEventStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetUploadCustomEventStatusRequest` | `src/ActOn/Requests/CustomEvents/GetUploadCustomEventStatusRequest.cs` |

### UploadCustomEvents

- **Auth**: `options.Sec0`
- **Signature**: `UploadCustomEvents(UploadCustomEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UploadCustomEventsRequest` | `src/ActOn/Requests/CustomEvents/UploadCustomEventsRequest.cs` |
| `Api1CustomeventsRequest` | `src/ActOn/Models/Api1CustomeventsRequest.cs` |

