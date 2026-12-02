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
- **Error accessors**: `TryGetEteV1EmailResponse1([NotNullWhen(true)] out EteV1EmailResponse1? value)` [400] · `TryGetEteV1Email500Error1([NotNullWhen(true)] out EteV1Email500Error1? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EteRequest` | `src/ActOn/Requests/Ete/EteRequest.cs` |
| `EteV1EmailResponse` | `src/ActOn/Models/EteV1EmailResponse.cs` |
| `EteRequestError` | `src/ActOn/Errors/EteRequestError.cs` |
| `EteV1EmailResponse1` | `src/ActOn/Models/AnyOf/EteV1EmailResponse1.cs` |
| `EteV1Email500Error1` | `src/ActOn/Models/EteV1Email500Error1.cs` |

