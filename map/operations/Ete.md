<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ete — operations

Accessor: `client.Ete` · Source: `src/ActOn/Api/Ete.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EteRequest

- **Auth**: `options.Sec0`
- **Signature**: `EteRequest(EteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Accountid`, `Templateid`
- **Returns**: `EteV1EmailResponse`
- **Error**: `ApiException<EteRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetEteV1EmailResponseEteRequest([NotNullWhen(true)] out EteV1EmailResponseEteRequest? value)` [400] · `TryGetEteV1Email500ErrorEteRequest([NotNullWhen(true)] out EteV1Email500ErrorEteRequest? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EteRequest` | `src/ActOn/Requests/Ete/EteRequest.cs` |
| `EteV1EmailResponse` | `src/ActOn/Models/EteV1EmailResponse.cs` |
| `EteRequestError` | `src/ActOn/Errors/EteRequestError.cs` |
| `EteV1EmailResponseEteRequest` | `src/ActOn/Models/AnyOf/EteV1EmailResponseEteRequest.cs` |
| `EteV1Email500ErrorEteRequest` | `src/ActOn/Models/EteV1Email500ErrorEteRequest.cs` |

