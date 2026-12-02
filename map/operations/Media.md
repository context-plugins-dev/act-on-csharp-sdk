<!-- Generated file — do not edit; regenerated with the SDK. -->

# Media — operations

Accessor: `client.Media` · Source: `src/ActOn/Api/Media.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAMediaFile

- **Auth**: `options.Sec0`
- **Signature**: `AddAMediaFile(AddAMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Api1MediaResponse2`
- **Error**: `ApiException<AddAMediaFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Media403Error1([NotNullWhen(true)] out Api1Media403Error1? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAMediaFileRequest` | `src/ActOn/Requests/Media/AddAMediaFileRequest.cs` |
| `Api1MediaRequest1` | `src/ActOn/Models/Api1MediaRequest1.cs` |
| `Api1MediaResponse2` | `src/ActOn/Models/Api1MediaResponse2.cs` |
| `AddAMediaFileError` | `src/ActOn/Errors/AddAMediaFileError.cs` |
| `Api1Media403Error1` | `src/ActOn/Models/Api1Media403Error1.cs` |

### DeleteAMediaObject

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAMediaObject(DeleteAMediaObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MediaResponse3`
- **Error**: `ApiException<DeleteAMediaObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Media404Error1([NotNullWhen(true)] out Api1Media404Error1? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAMediaObjectRequest` | `src/ActOn/Requests/Media/DeleteAMediaObjectRequest.cs` |
| `Api1MediaResponse3` | `src/ActOn/Models/Api1MediaResponse3.cs` |
| `DeleteAMediaObjectError` | `src/ActOn/Errors/DeleteAMediaObjectError.cs` |
| `Api1Media404Error1` | `src/ActOn/Models/Api1Media404Error1.cs` |

### GetAMediaTimelineReport

- **Auth**: `options.Sec0`
- **Signature**: `GetAMediaTimelineReport(GetAMediaTimelineReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyList<Api1MediaReportTimelineResponse>`
- **Error**: `ApiException<GetAMediaTimelineReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MediaReportTimeline400Error1([NotNullWhen(true)] out Api1MediaReportTimeline400Error1? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAMediaTimelineReportRequest` | `src/ActOn/Requests/Media/GetAMediaTimelineReportRequest.cs` |
| `Api1MediaReportTimelineResponse` | `src/ActOn/Models/Api1MediaReportTimelineResponse.cs` |
| `GetAMediaTimelineReportError` | `src/ActOn/Errors/GetAMediaTimelineReportError.cs` |
| `Api1MediaReportTimeline400Error1` | `src/ActOn/Models/Api1MediaReportTimeline400Error1.cs` |

### GetAMediaViewReport

- **Auth**: `options.Sec0`
- **Signature**: `GetAMediaViewReport(GetAMediaViewReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyList<Api1MediaReportViewsResponse>`
- **Error**: `ApiException<GetAMediaViewReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MediaReportViews400Error1([NotNullWhen(true)] out Api1MediaReportViews400Error1? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAMediaViewReportRequest` | `src/ActOn/Requests/Media/GetAMediaViewReportRequest.cs` |
| `Api1MediaReportViewsResponse` | `src/ActOn/Models/Api1MediaReportViewsResponse.cs` |
| `GetAMediaViewReportError` | `src/ActOn/Errors/GetAMediaViewReportError.cs` |
| `Api1MediaReportViews400Error1` | `src/ActOn/Models/Api1MediaReportViews400Error1.cs` |

### GetMediaFile

- **Auth**: `options.Sec0`
- **Signature**: `GetMediaFile(GetMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MediaResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMediaFileRequest` | `src/ActOn/Requests/Media/GetMediaFileRequest.cs` |
| `Api1MediaResponse1` | `src/ActOn/Models/Api1MediaResponse1.cs` |

### GetMediaList

- **Auth**: `options.Sec0`
- **Signature**: `GetMediaList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Api1MediaResponse>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Api1MediaResponse` | `src/ActOn/Models/Api1MediaResponse.cs` |

### GetMediaMessageReport

- **Auth**: `options.Sec0`
- **Signature**: `GetMediaMessageReport(GetMediaMessageReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `object`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMediaMessageReportRequest` | `src/ActOn/Requests/Media/GetMediaMessageReportRequest.cs` |

### GetMediaReport

- **Auth**: `options.Sec0`
- **Signature**: `GetMediaReport(GetMediaReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MediaReportResponse`
- **Error**: `ApiException<GetMediaReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MediaReport400Error1([NotNullWhen(true)] out Api1MediaReport400Error1? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMediaReportRequest` | `src/ActOn/Requests/Media/GetMediaReportRequest.cs` |
| `Api1MediaReportResponse` | `src/ActOn/Models/Api1MediaReportResponse.cs` |
| `GetMediaReportError` | `src/ActOn/Errors/GetMediaReportError.cs` |
| `Api1MediaReport400Error1` | `src/ActOn/Models/Api1MediaReport400Error1.cs` |

### UpdateMediaFile

- **Auth**: `options.Sec0`
- **Signature**: `UpdateMediaFile(UpdateMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MediaResponse2`
- **Error**: `ApiException<UpdateMediaFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Media400Error1([NotNullWhen(true)] out Api1Media400Error1? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMediaFileRequest` | `src/ActOn/Requests/Media/UpdateMediaFileRequest.cs` |
| `Api1MediaRequest` | `src/ActOn/Models/Api1MediaRequest.cs` |
| `Api1MediaResponse2` | `src/ActOn/Models/Api1MediaResponse2.cs` |
| `UpdateMediaFileError` | `src/ActOn/Errors/UpdateMediaFileError.cs` |
| `Api1Media400Error1` | `src/ActOn/Models/Api1Media400Error1.cs` |

