<!-- Generated file — do not edit; regenerated with the SDK. -->

# Page — operations

Accessor: `client.Page` · Source: `src/ActOn/Api/Page.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteLandingPage

- **Auth**: `options.Sec0`
- **Signature**: `DeleteLandingPage(DeleteLandingPageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLandingPageRequest` | `src/ActOn/Requests/Page/DeleteLandingPageRequest.cs` |

### GetLandingPage

- **Auth**: `options.Sec0`
- **Signature**: `GetLandingPage(GetLandingPageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetLandingPageRequest` | `src/ActOn/Requests/Page/GetLandingPageRequest.cs` |

### GetLandingPageList

- **Auth**: `options.Sec0`
- **Signature**: `GetLandingPageList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Api1PageResponse>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Api1PageResponse` | `src/ActOn/Models/Api1PageResponse.cs` |

### GetLandingPageReport

- **Auth**: `options.Sec0`
- **Signature**: `GetLandingPageReport(GetLandingPageReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1PageReportResponse`
- **Error**: `ApiException<GetLandingPageReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1PageReport400ErrorGetLandingPageReport([NotNullWhen(true)] out Api1PageReport400ErrorGetLandingPageReport? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLandingPageReportRequest` | `src/ActOn/Requests/Page/GetLandingPageReportRequest.cs` |
| `Api1PageReportResponse` | `src/ActOn/Models/Api1PageReportResponse.cs` |
| `GetLandingPageReportError` | `src/ActOn/Errors/GetLandingPageReportError.cs` |
| `Api1PageReport400ErrorGetLandingPageReport` | `src/ActOn/Models/Api1PageReport400ErrorGetLandingPageReport.cs` |

### GetLandingPageUrls

- **Auth**: `options.Sec0`
- **Signature**: `GetLandingPageUrls(GetLandingPageUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetLandingPageUrlsRequest` | `src/ActOn/Requests/Page/GetLandingPageUrlsRequest.cs` |

