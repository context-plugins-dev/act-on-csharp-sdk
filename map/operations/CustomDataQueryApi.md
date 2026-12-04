<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomDataQueryApi — operations

Accessor: `client.CustomDataQueryApi` · Source: `src/ActOn/Api/CustomDataQueryApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CacheHydrationPreflight

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `CacheHydrationPreflight(CacheHydrationPreflightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CacheHydrationPreflightError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CacheHydrationPreflightRequest` | `src/ActOn/Requests/CustomDataQueryApi/CacheHydrationPreflightRequest.cs` |
| `CacheHydrationPreflightError` | `src/ActOn/Errors/CacheHydrationPreflightError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### InternalQueryData

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `InternalQueryData(InternalQueryDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `DatasetId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<InternalQueryDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InternalQueryDataRequest` | `src/ActOn/Requests/CustomDataQueryApi/InternalQueryDataRequest.cs` |
| `DataQueryRequestDto` | `src/ActOn/Models/DataQueryRequestDto.cs` |
| `InternalQueryDataError` | `src/ActOn/Errors/InternalQueryDataError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### QueryData

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `QueryData(QueryDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `DatasetId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<QueryDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryDataRequest` | `src/ActOn/Requests/CustomDataQueryApi/QueryDataRequest.cs` |
| `DataQueryRequestDto` | `src/ActOn/Models/DataQueryRequestDto.cs` |
| `QueryDataError` | `src/ActOn/Errors/QueryDataError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

