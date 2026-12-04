<!-- Generated file — do not edit; regenerated with the SDK. -->

# Media — operations

Accessor: `client.Media` · Source: `src/ActOn/Api/Media.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAMediaFile

- **Auth**: `options.Sec0`
- **Signature**: `AddAMediaFile(AddAMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Api1MediaResponseWithStatus`
- **Error**: `ApiException<AddAMediaFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Media403ErrorAddAMediaFile([NotNullWhen(true)] out Api1Media403ErrorAddAMediaFile? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAMediaFileRequest` | `src/ActOn/Requests/Media/AddAMediaFileRequest.cs` |
| `Api1MediaRequestAddAMediaFile` | `src/ActOn/Models/Api1MediaRequestAddAMediaFile.cs` |
| `Api1MediaResponseWithStatus` | `src/ActOn/Models/Api1MediaResponseWithStatus.cs` |
| `AddAMediaFileError` | `src/ActOn/Errors/AddAMediaFileError.cs` |
| `Api1Media403ErrorAddAMediaFile` | `src/ActOn/Models/Api1Media403ErrorAddAMediaFile.cs` |

### DeleteAMediaObject

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAMediaObject(DeleteAMediaObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MediaResponseDeleteAMediaObject`
- **Error**: `ApiException<DeleteAMediaObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Media404ErrorDeleteAMediaObject([NotNullWhen(true)] out Api1Media404ErrorDeleteAMediaObject? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAMediaObjectRequest` | `src/ActOn/Requests/Media/DeleteAMediaObjectRequest.cs` |
| `Api1MediaResponseDeleteAMediaObject` | `src/ActOn/Models/Api1MediaResponseDeleteAMediaObject.cs` |
| `DeleteAMediaObjectError` | `src/ActOn/Errors/DeleteAMediaObjectError.cs` |
| `Api1Media404ErrorDeleteAMediaObject` | `src/ActOn/Models/Api1Media404ErrorDeleteAMediaObject.cs` |

### GetAMediaTimelineReport

- **Auth**: `options.Sec0`
- **Signature**: `GetAMediaTimelineReport(GetAMediaTimelineReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyList<Api1MediaReportTimelineResponse>`
- **Error**: `ApiException<GetAMediaTimelineReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MediaReportTimeline400ErrorGetAMediaTimelineReport([NotNullWhen(true)] out Api1MediaReportTimeline400ErrorGetAMediaTimelineReport? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAMediaTimelineReportRequest` | `src/ActOn/Requests/Media/GetAMediaTimelineReportRequest.cs` |
| `Api1MediaReportTimelineResponse` | `src/ActOn/Models/Api1MediaReportTimelineResponse.cs` |
| `GetAMediaTimelineReportError` | `src/ActOn/Errors/GetAMediaTimelineReportError.cs` |
| `Api1MediaReportTimeline400ErrorGetAMediaTimelineReport` | `src/ActOn/Models/Api1MediaReportTimeline400ErrorGetAMediaTimelineReport.cs` |

### GetAMediaViewReport

- **Auth**: `options.Sec0`
- **Signature**: `GetAMediaViewReport(GetAMediaViewReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyList<Api1MediaReportViewsResponse>`
- **Error**: `ApiException<GetAMediaViewReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MediaReportViews400ErrorGetAMediaViewReport([NotNullWhen(true)] out Api1MediaReportViews400ErrorGetAMediaViewReport? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAMediaViewReportRequest` | `src/ActOn/Requests/Media/GetAMediaViewReportRequest.cs` |
| `Api1MediaReportViewsResponse` | `src/ActOn/Models/Api1MediaReportViewsResponse.cs` |
| `GetAMediaViewReportError` | `src/ActOn/Errors/GetAMediaViewReportError.cs` |
| `Api1MediaReportViews400ErrorGetAMediaViewReport` | `src/ActOn/Models/Api1MediaReportViews400ErrorGetAMediaViewReport.cs` |

### GetMediaFile

- **Auth**: `options.Sec0`
- **Signature**: `GetMediaFile(GetMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MediaResponseGetMediaFile`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMediaFileRequest` | `src/ActOn/Requests/Media/GetMediaFileRequest.cs` |
| `Api1MediaResponseGetMediaFile` | `src/ActOn/Models/Api1MediaResponseGetMediaFile.cs` |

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
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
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
- **Error accessors**: `TryGetApi1MediaReport400ErrorGetMediaReport([NotNullWhen(true)] out Api1MediaReport400ErrorGetMediaReport? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMediaReportRequest` | `src/ActOn/Requests/Media/GetMediaReportRequest.cs` |
| `Api1MediaReportResponse` | `src/ActOn/Models/Api1MediaReportResponse.cs` |
| `GetMediaReportError` | `src/ActOn/Errors/GetMediaReportError.cs` |
| `Api1MediaReport400ErrorGetMediaReport` | `src/ActOn/Models/Api1MediaReport400ErrorGetMediaReport.cs` |

### UpdateMediaFile

- **Auth**: `options.Sec0`
- **Signature**: `UpdateMediaFile(UpdateMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MediaResponseWithStatus`
- **Error**: `ApiException<UpdateMediaFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Media400ErrorUpdateMediaFile([NotNullWhen(true)] out Api1Media400ErrorUpdateMediaFile? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMediaFileRequest` | `src/ActOn/Requests/Media/UpdateMediaFileRequest.cs` |
| `Api1MediaRequest` | `src/ActOn/Models/Api1MediaRequest.cs` |
| `Api1MediaResponseWithStatus` | `src/ActOn/Models/Api1MediaResponseWithStatus.cs` |
| `UpdateMediaFileError` | `src/ActOn/Errors/UpdateMediaFileError.cs` |
| `Api1Media400ErrorUpdateMediaFile` | `src/ActOn/Models/Api1Media400ErrorUpdateMediaFile.cs` |

