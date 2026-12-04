<!-- Generated file — do not edit; regenerated with the SDK. -->

# Form — operations

Accessor: `client.Form` · Source: `src/ActOn/Api/Form.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetClassicFormUrls

- **Auth**: `options.Sec0`
- **Signature**: `GetClassicFormUrls(GetClassicFormUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClassicFormUrlsRequest` | `src/ActOn/Requests/Form/GetClassicFormUrlsRequest.cs` |

### GetFormList

- **Auth**: `options.Sec0`
- **Signature**: `GetFormList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Api1FormResponse>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Api1FormResponse` | `src/ActOn/Models/Api1FormResponse.cs` |

### GetFormReport

- **Auth**: `options.Sec0`
- **Signature**: `GetFormReport(GetFormReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1FormReportResponse`
- **Error**: `ApiException<GetFormReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1FormReport400ErrorGetFormReport([NotNullWhen(true)] out Api1FormReport400ErrorGetFormReport? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFormReportRequest` | `src/ActOn/Requests/Form/GetFormReportRequest.cs` |
| `Api1FormReportResponse` | `src/ActOn/Models/Api1FormReportResponse.cs` |
| `GetFormReportError` | `src/ActOn/Errors/GetFormReportError.cs` |
| `Api1FormReport400ErrorGetFormReport` | `src/ActOn/Models/Api1FormReport400ErrorGetFormReport.cs` |

