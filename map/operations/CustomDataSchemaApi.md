<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomDataSchemaApi — operations

Accessor: `client.CustomDataSchemaApi` · Source: `src/ActOn/Api/CustomDataSchemaApi.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddFields

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `AddFields(AddFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFieldsRequest` | `src/ActOn/Requests/CustomDataSchemaApi/AddFieldsRequest.cs` |
| `FieldDefinitionDto` | `src/ActOn/Models/FieldDefinitionDto.cs` |
| `AddFieldsError` | `src/ActOn/Errors/AddFieldsError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### CreateSchema

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `CreateSchema(CreateSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Query params (wire ← C#)**: `dryRun` ← `DryRun`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CreateSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403, 409, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSchemaRequest` | `src/ActOn/Requests/CustomDataSchemaApi/CreateSchemaRequest.cs` |
| `CreateSchemaRequestDto` | `src/ActOn/Models/CreateSchemaRequestDto.cs` |
| `CreateSchemaError` | `src/ActOn/Errors/CreateSchemaError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### DeleteAllSchemas

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteAllSchemas(DeleteAllSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `hard` ← `Hard`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAllSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAllSchemasRequest` | `src/ActOn/Requests/CustomDataSchemaApi/DeleteAllSchemasRequest.cs` |
| `DeleteAllSchemasError` | `src/ActOn/Errors/DeleteAllSchemasError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### DeleteFields

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteFields(DeleteFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFieldsRequest` | `src/ActOn/Requests/CustomDataSchemaApi/DeleteFieldsRequest.cs` |
| `DeleteFieldsError` | `src/ActOn/Errors/DeleteFieldsError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### DeleteSchema

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteSchema(DeleteSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`
- **Query params (wire ← C#)**: `hard` ← `Hard`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSchemaRequest` | `src/ActOn/Requests/CustomDataSchemaApi/DeleteSchemaRequest.cs` |
| `DeleteSchemaError` | `src/ActOn/Errors/DeleteSchemaError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### GetAllSchemas

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `GetAllSchemas(GetAllSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetAllSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAllSchemasRequest` | `src/ActOn/Requests/CustomDataSchemaApi/GetAllSchemasRequest.cs` |
| `GetAllSchemasError` | `src/ActOn/Errors/GetAllSchemasError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### GetSchema

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `GetSchema(GetSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSchemaRequest` | `src/ActOn/Requests/CustomDataSchemaApi/GetSchemaRequest.cs` |
| `GetSchemaError` | `src/ActOn/Errors/GetSchemaError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### UpdateFields

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateFields(UpdateFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFieldsRequest` | `src/ActOn/Requests/CustomDataSchemaApi/UpdateFieldsRequest.cs` |
| `FieldDefinitionDto` | `src/ActOn/Models/FieldDefinitionDto.cs` |
| `UpdateFieldsError` | `src/ActOn/Errors/UpdateFieldsError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

### UpdateSchema

- **Server group**: `DefaultCustomObjectsServiceCustomDataDatasetApi`
- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateSchema(UpdateSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ObjectId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpErrorResponse([NotNullWhen(true)] out HttpErrorResponse? value)` [400, 401, 500] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSchemaRequest` | `src/ActOn/Requests/CustomDataSchemaApi/UpdateSchemaRequest.cs` |
| `CreateSchemaRequestDto` | `src/ActOn/Models/CreateSchemaRequestDto.cs` |
| `UpdateSchemaError` | `src/ActOn/Errors/UpdateSchemaError.cs` |
| `HttpErrorResponse` | `src/ActOn/Models/HttpErrorResponse.cs` |

