<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomDataDatasetApi — operations

Accessor: `client.CustomDataDatasetApi` · Source: `src/ActOn/Api/CustomDataDatasetApi.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataset

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `CreateDataset(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CreateDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDatasetRequest` | `src/ActOn/Requests/CustomDataDatasetApi/CreateDatasetRequest.cs` |
| `CreateDatasetRequestDto` | `src/ActOn/Models/CreateDatasetRequestDto.cs` |
| `CreateDatasetError` | `src/ActOn/Errors/CreateDatasetError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### DeleteDataset

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Identifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDatasetRequest` | `src/ActOn/Requests/CustomDataDatasetApi/DeleteDatasetRequest.cs` |
| `DeleteDatasetError` | `src/ActOn/Errors/DeleteDatasetError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### DeleteIds

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteIds(DeleteIdsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Identifier`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteIdsError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdsRequest` | `src/ActOn/Requests/CustomDataDatasetApi/DeleteIdsRequest.cs` |
| `DeleteRecordsRequestDto` | `src/ActOn/Models/DeleteRecordsRequestDto.cs` |
| `DeleteIdsError` | `src/ActOn/Errors/DeleteIdsError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### DescribeDataset

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Identifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DescribeDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDatasetRequest` | `src/ActOn/Requests/CustomDataDatasetApi/DescribeDatasetRequest.cs` |
| `DescribeDatasetError` | `src/ActOn/Errors/DescribeDatasetError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### GetJobReport

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `GetJobReport(GetJobReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `JobId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetJobReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobReportRequest` | `src/ActOn/Requests/CustomDataDatasetApi/GetJobReportRequest.cs` |
| `GetJobReportError` | `src/ActOn/Errors/GetJobReportError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### GetJobStatus

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `GetJobStatus(GetJobStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `JobId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetJobStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobStatusRequest` | `src/ActOn/Requests/CustomDataDatasetApi/GetJobStatusRequest.cs` |
| `GetJobStatusError` | `src/ActOn/Errors/GetJobStatusError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### IngestFile

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `IngestFile(IngestFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Identifier`, `File`
- **Query params (wire ← C#)**: `ingestMode` ← `IngestMode`, `createNewDataset` ← `CreateNewDataset`, `abortOnInvalidRow` ← `AbortOnInvalidRow`, `description` ← `Description`, `fileType` ← `FileType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<IngestFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 409, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IngestFileRequest` | `src/ActOn/Requests/CustomDataDatasetApi/IngestFileRequest.cs` |
| `IngestMode` | `src/ActOn/Models/Enums/IngestMode.cs` |
| `IngestFileError` | `src/ActOn/Errors/IngestFileError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### IngestJsonStream

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `IngestJsonStream(IngestJsonStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Identifier`, `IngestMode`, `AbortOnInvalidRow`
- **Query params (wire ← C#)**: `ingestMode` ← `IngestMode`, `abortOnInvalidRow` ← `AbortOnInvalidRow`, `description` ← `Description`, `createNewDataset` ← `CreateNewDataset`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<IngestJsonStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 409, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IngestJsonStreamRequest` | `src/ActOn/Requests/CustomDataDatasetApi/IngestJsonStreamRequest.cs` |
| `IngestJsonStreamError` | `src/ActOn/Errors/IngestJsonStreamError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### ListAllDatasets

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `ListAllDatasets(ListAllDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ListAllDatasetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllDatasetsRequest` | `src/ActOn/Requests/CustomDataDatasetApi/ListAllDatasetsRequest.cs` |
| `ListAllDatasetsError` | `src/ActOn/Errors/ListAllDatasetsError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### ListDatasetsBySchemaId

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `ListDatasetsBySchemaId(ListDatasetsBySchemaIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ListDatasetsBySchemaIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetsBySchemaIdRequest` | `src/ActOn/Requests/CustomDataDatasetApi/ListDatasetsBySchemaIdRequest.cs` |
| `ListDatasetsBySchemaIdError` | `src/ActOn/Errors/ListDatasetsBySchemaIdError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### UpdateDataset

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateDataset(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Identifier`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDatasetRequest` | `src/ActOn/Requests/CustomDataDatasetApi/UpdateDatasetRequest.cs` |
| `UpdateDatasetRequestDto` | `src/ActOn/Models/UpdateDatasetRequestDto.cs` |
| `UpdateDatasetError` | `src/ActOn/Errors/UpdateDatasetError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### ValidateFile

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `ValidateFile(ValidateFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `File`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ValidateFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 409, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateFileRequest` | `src/ActOn/Requests/CustomDataDatasetApi/ValidateFileRequest.cs` |
| `ValidateFileError` | `src/ActOn/Errors/ValidateFileError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

