<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ucl — operations

Accessor: `client.Ucl` · Source: `src/ActOn/Api/Ucl.cs` · 46 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddASingleContactToTheActOnContactsList

- **Auth**: `options.Sec0`
- **Signature**: `AddASingleContactToTheActOnContactsList(AddASingleContactToTheActOnContactsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CreateContactMethod`
- **Query params (wire ← C#)**: `createContactMethod` ← `CreateContactMethod`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddASingleContactToTheActOnContactsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [406, 409, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddASingleContactToTheActOnContactsListRequest` | `src/ActOn/Requests/Ucl/AddASingleContactToTheActOnContactsListRequest.cs` |
| `CreateContactMethod` | `src/ActOn/Models/Enums/CreateContactMethod.cs` |
| `UclV2ContactRequest` | `src/ActOn/Models/UclV2ContactRequest.cs` |
| `AddASingleContactToTheActOnContactsListError` | `src/ActOn/Errors/AddASingleContactToTheActOnContactsListError.cs` |

### AddContactsToADirectSelectSegment

- **Auth**: `options.Sec0`
- **Signature**: `AddContactsToADirectSelectSegment(AddContactsToADirectSelectSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddContactsToADirectSelectSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddContactsToADirectSelectSegmentRequest` | `src/ActOn/Requests/Ucl/AddContactsToADirectSelectSegmentRequest.cs` |
| `UclV2SegmentContactsRequest` | `src/ActOn/Models/UclV2SegmentContactsRequest.cs` |
| `AddContactsToADirectSelectSegmentError` | `src/ActOn/Errors/AddContactsToADirectSelectSegmentError.cs` |

### AddContactsToADirectSelectSegmentByExternalId

- **Auth**: `options.Sec0`
- **Signature**: `AddContactsToADirectSelectSegmentByExternalId(AddContactsToADirectSelectSegmentByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddContactsToADirectSelectSegmentByExternalIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddContactsToADirectSelectSegmentByExternalIdRequest` | `src/ActOn/Requests/Ucl/AddContactsToADirectSelectSegmentByExternalIdRequest.cs` |
| `UclV2SegmentExternalIdContactsRequest` | `src/ActOn/Models/UclV2SegmentExternalIdContactsRequest.cs` |
| `AddContactsToADirectSelectSegmentByExternalIdError` | `src/ActOn/Errors/AddContactsToADirectSelectSegmentByExternalIdError.cs` |

### AddField

- **Auth**: `options.Sec0`
- **Signature**: `AddField(AddFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `UclV2SchemaFieldResponse`
- **Error**: `ApiException<AddFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFieldRequest` | `src/ActOn/Requests/Ucl/AddFieldRequest.cs` |
| `UclV2SchemaFieldRequest` | `src/ActOn/Models/UclV2SchemaFieldRequest.cs` |
| `UclV2SchemaFieldResponse` | `src/ActOn/Models/AnyOf/UclV2SchemaFieldResponse.cs` |
| `AddFieldError` | `src/ActOn/Errors/AddFieldError.cs` |

### CreateASegment

- **Auth**: `options.Sec0`
- **Signature**: `CreateASegment(CreateASegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `UclV2SegmentResponse`
- **Error**: `ApiException<CreateASegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [409, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateASegmentRequest` | `src/ActOn/Requests/Ucl/CreateASegmentRequest.cs` |
| `UclV2SegmentRequest` | `src/ActOn/Models/UclV2SegmentRequest.cs` |
| `UclV2SegmentResponse` | `src/ActOn/Models/UclV2SegmentResponse.cs` |
| `CreateASegmentError` | `src/ActOn/Errors/CreateASegmentError.cs` |

### CreateAnImportDefinition

- **Auth**: `options.Sec0`
- **Signature**: `CreateAnImportDefinition(CreateAnImportDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `UclV2ImportDefinitionResponse`
- **Error**: `ApiException<CreateAnImportDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnImportDefinitionRequest` | `src/ActOn/Requests/Ucl/CreateAnImportDefinitionRequest.cs` |
| `UclV2ImportDefinitionRequest` | `src/ActOn/Models/UclV2ImportDefinitionRequest.cs` |
| `UclV2ImportDefinitionResponse` | `src/ActOn/Models/UclV2ImportDefinitionResponse.cs` |
| `CreateAnImportDefinitionError` | `src/ActOn/Errors/CreateAnImportDefinitionError.cs` |

### DeleteContactInTheActOnContactsListByEmailAddress

- **Auth**: `options.Sec0`
- **Signature**: `DeleteContactInTheActOnContactsListByEmailAddress(DeleteContactInTheActOnContactsListByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `EmailAddress`
- **Query params (wire ← C#)**: `deleteContactPolicy` ← `DeleteContactPolicy`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteContactInTheActOnContactsListByEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 406, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactInTheActOnContactsListByEmailAddressRequest` | `src/ActOn/Requests/Ucl/DeleteContactInTheActOnContactsListByEmailAddressRequest.cs` |
| `DeleteContactInTheActOnContactsListByEmailAddressError` | `src/ActOn/Errors/DeleteContactInTheActOnContactsListByEmailAddressError.cs` |

### DeleteContactInTheActOnContactsListByExternalidAndObjectType

- **Auth**: `options.Sec0`
- **Signature**: `DeleteContactInTheActOnContactsListByExternalidAndObjectType(DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ExternalId`, `ObjectType`
- **Returns**: `bool`
- **Error**: `ApiException<DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 406, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest` | `src/ActOn/Requests/Ucl/DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest.cs` |
| `DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError` | `src/ActOn/Errors/DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError.cs` |

### DeleteContactsInTheActOnContactsListByEmails

- **Auth**: `options.Sec0`
- **Signature**: `DeleteContactsInTheActOnContactsListByEmails(DeleteContactsInTheActOnContactsListByEmailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `deleteContactPolicy` ← `DeleteContactPolicy`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteContactsInTheActOnContactsListByEmailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [406, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactsInTheActOnContactsListByEmailsRequest` | `src/ActOn/Requests/Ucl/DeleteContactsInTheActOnContactsListByEmailsRequest.cs` |
| `UclV2ContactEmailsRequest` | `src/ActOn/Models/UclV2ContactEmailsRequest.cs` |
| `DeleteContactsInTheActOnContactsListByEmailsError` | `src/ActOn/Errors/DeleteContactsInTheActOnContactsListByEmailsError.cs` |

### DeleteContactsInTheActOnContactsListByIds

- **Auth**: `options.Sec0`
- **Signature**: `DeleteContactsInTheActOnContactsListByIds(DeleteContactsInTheActOnContactsListByIdsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteContactsInTheActOnContactsListByIdsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactsInTheActOnContactsListByIdsRequest` | `src/ActOn/Requests/Ucl/DeleteContactsInTheActOnContactsListByIdsRequest.cs` |
| `UclV2ContactIdsRequest` | `src/ActOn/Models/UclV2ContactIdsRequest.cs` |
| `DeleteContactsInTheActOnContactsListByIdsError` | `src/ActOn/Errors/DeleteContactsInTheActOnContactsListByIdsError.cs` |

### DeleteField

- **Auth**: `options.Sec0`
- **Signature**: `DeleteField(DeleteFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `FieldId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFieldRequest` | `src/ActOn/Requests/Ucl/DeleteFieldRequest.cs` |
| `DeleteFieldError` | `src/ActOn/Errors/DeleteFieldError.cs` |

### DeleteImportDefinitionById

- **Auth**: `options.Sec0`
- **Signature**: `DeleteImportDefinitionById(DeleteImportDefinitionByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ImportDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteImportDefinitionByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteImportDefinitionByIdRequest` | `src/ActOn/Requests/Ucl/DeleteImportDefinitionByIdRequest.cs` |
| `DeleteImportDefinitionByIdError` | `src/ActOn/Errors/DeleteImportDefinitionByIdError.cs` |

### DeleteSegment

- **Auth**: `options.Sec0`
- **Signature**: `DeleteSegment(DeleteSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [403, 404, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSegmentRequest` | `src/ActOn/Requests/Ucl/DeleteSegmentRequest.cs` |
| `DeleteSegmentError` | `src/ActOn/Errors/DeleteSegmentError.cs` |

### GetAllScoresForAContactByEmailAddress

- **Auth**: `options.Sec0`
- **Signature**: `GetAllScoresForAContactByEmailAddress(GetAllScoresForAContactByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `EmailAddress`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetAllScoresForAContactByEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAllScoresForAContactByEmailAddressRequest` | `src/ActOn/Requests/Ucl/GetAllScoresForAContactByEmailAddressRequest.cs` |
| `GetAllScoresForAContactByEmailAddressError` | `src/ActOn/Errors/GetAllScoresForAContactByEmailAddressError.cs` |

### GetAllScoresForAContactByExternalidAndObjectType

- **Auth**: `options.Sec0`
- **Signature**: `GetAllScoresForAContactByExternalidAndObjectType(GetAllScoresForAContactByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ExternalId`, `ObjectType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetAllScoresForAContactByExternalidAndObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAllScoresForAContactByExternalidAndObjectTypeRequest` | `src/ActOn/Requests/Ucl/GetAllScoresForAContactByExternalidAndObjectTypeRequest.cs` |
| `GetAllScoresForAContactByExternalidAndObjectTypeError` | `src/ActOn/Errors/GetAllScoresForAContactByExternalidAndObjectTypeError.cs` |

### GetAllScoresForAContactById

- **Auth**: `options.Sec0`
- **Signature**: `GetAllScoresForAContactById(GetAllScoresForAContactByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetAllScoresForAContactByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAllScoresForAContactByIdRequest` | `src/ActOn/Requests/Ucl/GetAllScoresForAContactByIdRequest.cs` |
| `GetAllScoresForAContactByIdError` | `src/ActOn/Errors/GetAllScoresForAContactByIdError.cs` |

### GetAllSegmentsThatTheContactBelongByEmailAddress

- **Auth**: `options.Sec0`
- **Signature**: `GetAllSegmentsThatTheContactBelongByEmailAddress(GetAllSegmentsThatTheContactBelongByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `EmailAddress`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetAllSegmentsThatTheContactBelongByEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAllSegmentsThatTheContactBelongByEmailAddressRequest` | `src/ActOn/Requests/Ucl/GetAllSegmentsThatTheContactBelongByEmailAddressRequest.cs` |
| `GetAllSegmentsThatTheContactBelongByEmailAddressError` | `src/ActOn/Errors/GetAllSegmentsThatTheContactBelongByEmailAddressError.cs` |

### GetAllSegmentsThatTheContactBelongByExternalidAndObjectType

- **Auth**: `options.Sec0`
- **Signature**: `GetAllSegmentsThatTheContactBelongByExternalidAndObjectType(GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ExternalId`, `ObjectType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest` | `src/ActOn/Requests/Ucl/GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest.cs` |
| `GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError` | `src/ActOn/Errors/GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError.cs` |

### GetAllSegmentsThatTheContactBelongById

- **Auth**: `options.Sec0`
- **Signature**: `GetAllSegmentsThatTheContactBelongById(GetAllSegmentsThatTheContactBelongByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetAllSegmentsThatTheContactBelongByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAllSegmentsThatTheContactBelongByIdRequest` | `src/ActOn/Requests/Ucl/GetAllSegmentsThatTheContactBelongByIdRequest.cs` |
| `GetAllSegmentsThatTheContactBelongByIdError` | `src/ActOn/Errors/GetAllSegmentsThatTheContactBelongByIdError.cs` |

### GetContactHistoryByEmailAddress

- **Auth**: `options.Sec0`
- **Signature**: `GetContactHistoryByEmailAddress(GetContactHistoryByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `EmailAddress`
- **Query params (wire ← C#)**: `monthsOfPastData` ← `MonthsOfPastData`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactHistoryByEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactHistoryByEmailAddressRequest` | `src/ActOn/Requests/Ucl/GetContactHistoryByEmailAddressRequest.cs` |
| `GetContactHistoryByEmailAddressError` | `src/ActOn/Errors/GetContactHistoryByEmailAddressError.cs` |

### GetContactHistoryByExternalidAndObjectType

- **Auth**: `options.Sec0`
- **Signature**: `GetContactHistoryByExternalidAndObjectType(GetContactHistoryByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ExternalId`, `ObjectType`
- **Query params (wire ← C#)**: `monthsOfPastData` ← `MonthsOfPastData`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactHistoryByExternalidAndObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactHistoryByExternalidAndObjectTypeRequest` | `src/ActOn/Requests/Ucl/GetContactHistoryByExternalidAndObjectTypeRequest.cs` |
| `GetContactHistoryByExternalidAndObjectTypeError` | `src/ActOn/Errors/GetContactHistoryByExternalidAndObjectTypeError.cs` |

### GetContactHistoryById

- **Auth**: `options.Sec0`
- **Signature**: `GetContactHistoryById(GetContactHistoryByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Id`
- **Query params (wire ← C#)**: `monthsOfPastData` ← `MonthsOfPastData`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactHistoryByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactHistoryByIdRequest` | `src/ActOn/Requests/Ucl/GetContactHistoryByIdRequest.cs` |
| `GetContactHistoryByIdError` | `src/ActOn/Errors/GetContactHistoryByIdError.cs` |

### GetContactInTheActOnContactsListByCookieId

- **Auth**: `options.Sec0`
- **Signature**: `GetContactInTheActOnContactsListByCookieId(GetContactInTheActOnContactsListByCookieIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CookieId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactInTheActOnContactsListByCookieIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactInTheActOnContactsListByCookieIdRequest` | `src/ActOn/Requests/Ucl/GetContactInTheActOnContactsListByCookieIdRequest.cs` |
| `GetContactInTheActOnContactsListByCookieIdError` | `src/ActOn/Errors/GetContactInTheActOnContactsListByCookieIdError.cs` |

### GetContactInTheActOnContactsListByExternalidAndObjectType

- **Auth**: `options.Sec0`
- **Signature**: `GetContactInTheActOnContactsListByExternalidAndObjectType(GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ExternalId`, `ObjectType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactInTheActOnContactsListByExternalidAndObjectTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 406, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest` | `src/ActOn/Requests/Ucl/GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest.cs` |
| `GetContactInTheActOnContactsListByExternalidAndObjectTypeError` | `src/ActOn/Errors/GetContactInTheActOnContactsListByExternalidAndObjectTypeError.cs` |

### GetContactInTheActOnContactsListById

- **Auth**: `options.Sec0`
- **Signature**: `GetContactInTheActOnContactsListById(GetContactInTheActOnContactsListByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactInTheActOnContactsListByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 406, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactInTheActOnContactsListByIdRequest` | `src/ActOn/Requests/Ucl/GetContactInTheActOnContactsListByIdRequest.cs` |
| `GetContactInTheActOnContactsListByIdError` | `src/ActOn/Errors/GetContactInTheActOnContactsListByIdError.cs` |

### GetContactsFromASegment

- **Auth**: `options.Sec0`
- **Signature**: `GetContactsFromASegment(GetContactsFromASegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Query params (wire ← C#)**: `page` ← `Page`, `pageSize` ← `PageSize`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactsFromASegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactsFromASegmentRequest` | `src/ActOn/Requests/Ucl/GetContactsFromASegmentRequest.cs` |
| `GetContactsFromASegmentError` | `src/ActOn/Errors/GetContactsFromASegmentError.cs` |

### GetContactsFromTheActOnContactsList

- **Auth**: `options.Sec0`
- **Signature**: `GetContactsFromTheActOnContactsList(GetContactsFromTheActOnContactsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `createdAfter` ← `CreatedAfter`, `createdBefore` ← `CreatedBefore`, `page` ← `Page`, `pageSize` ← `PageSize`, `updatedAfter` ← `UpdatedAfter`, `updatedBefore` ← `UpdatedBefore`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactsFromTheActOnContactsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [406, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactsFromTheActOnContactsListRequest` | `src/ActOn/Requests/Ucl/GetContactsFromTheActOnContactsListRequest.cs` |
| `GetContactsFromTheActOnContactsListError` | `src/ActOn/Errors/GetContactsFromTheActOnContactsListError.cs` |

### GetContactsFromTheActOnContactsListByEmailAddress

- **Auth**: `options.Sec0`
- **Signature**: `GetContactsFromTheActOnContactsListByEmailAddress(GetContactsFromTheActOnContactsListByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `EmailAddress`
- **Query params (wire ← C#)**: `page` ← `Page`, `pageSize` ← `PageSize`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactsFromTheActOnContactsListByEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [406, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactsFromTheActOnContactsListByEmailAddressRequest` | `src/ActOn/Requests/Ucl/GetContactsFromTheActOnContactsListByEmailAddressRequest.cs` |
| `GetContactsFromTheActOnContactsListByEmailAddressError` | `src/ActOn/Errors/GetContactsFromTheActOnContactsListByEmailAddressError.cs` |

### GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturned

- **Auth**: `options.Sec0`
- **Signature**: `GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturned(GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `createdAfter` ← `CreatedAfter`, `createdBefore` ← `CreatedBefore`, `page` ← `Page`, `pageSize` ← `PageSize`, `updatedAfter` ← `UpdatedAfter`, `updatedBefore` ← `UpdatedBefore`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest` | `src/ActOn/Requests/Ucl/GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest.cs` |
| `UclV2ContactByFieldsRequest` | `src/ActOn/Models/UclV2ContactByFieldsRequest.cs` |
| `GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError` | `src/ActOn/Errors/GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError.cs` |

### GetImportDefinitionById

- **Auth**: `options.Sec0`
- **Signature**: `GetImportDefinitionById(GetImportDefinitionByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ImportDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetImportDefinitionByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401, 404, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImportDefinitionByIdRequest` | `src/ActOn/Requests/Ucl/GetImportDefinitionByIdRequest.cs` |
| `GetImportDefinitionByIdError` | `src/ActOn/Errors/GetImportDefinitionByIdError.cs` |

### GetImportDefinitions

- **Auth**: `options.Sec0`
- **Signature**: `GetImportDefinitions(GetImportDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetImportDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImportDefinitionsRequest` | `src/ActOn/Requests/Ucl/GetImportDefinitionsRequest.cs` |
| `GetImportDefinitionsError` | `src/ActOn/Errors/GetImportDefinitionsError.cs` |

### GetImportStatus

- **Auth**: `options.Sec0`
- **Signature**: `GetImportStatus(GetImportStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ImportId`
- **Returns**: `UclV2ImportStatusResponse`
- **Error**: `ApiException<GetImportStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImportStatusRequest` | `src/ActOn/Requests/Ucl/GetImportStatusRequest.cs` |
| `UclV2ImportStatusResponse` | `src/ActOn/Models/UclV2ImportStatusResponse.cs` |
| `GetImportStatusError` | `src/ActOn/Errors/GetImportStatusError.cs` |

### GetSchema

- **Auth**: `options.Sec0`
- **Signature**: `GetSchema(GetSchemaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skipHidden` ← `SkipHidden`, `skipReadOnly` ← `SkipReadOnly`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetSchemaApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSchemaOperationRequest` | `src/ActOn/Requests/Ucl/GetSchemaOperationRequest.cs` |
| `GetSchemaApiError` | `src/ActOn/Errors/GetSchemaApiError.cs` |

### GetSegmentById

- **Auth**: `options.Sec0`
- **Signature**: `GetSegmentById(GetSegmentByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetSegmentByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentByIdRequest` | `src/ActOn/Requests/Ucl/GetSegmentByIdRequest.cs` |
| `GetSegmentByIdError` | `src/ActOn/Errors/GetSegmentByIdError.cs` |

### GetSegments

- **Auth**: `options.Sec0`
- **Signature**: `GetSegments(GetSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `page` ← `Page`, `pageSize` ← `PageSize`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentsRequest` | `src/ActOn/Requests/Ucl/GetSegmentsRequest.cs` |
| `GetSegmentsError` | `src/ActOn/Errors/GetSegmentsError.cs` |

### ImportContacts

- **Auth**: `options.Sec0`
- **Signature**: `ImportContacts(ImportContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ImportDefinitionId`
- **Query params (wire ← C#)**: `cleanupImportDefinition` ← `CleanupImportDefinition`
- **Returns**: `UclV2ImportContactsResponse`
- **Error**: `ApiException<ImportContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUclV2ImportContacts400ErrorImportContacts([NotNullWhen(true)] out UclV2ImportContacts400ErrorImportContacts? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401, 403, 413, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportContactsRequest` | `src/ActOn/Requests/Ucl/ImportContactsRequest.cs` |
| `UclV2ImportContactsRequest` | `src/ActOn/Models/UclV2ImportContactsRequest.cs` |
| `UclV2ImportContactsResponse` | `src/ActOn/Models/UclV2ImportContactsResponse.cs` |
| `ImportContactsError` | `src/ActOn/Errors/ImportContactsError.cs` |
| `UclV2ImportContacts400ErrorImportContacts` | `src/ActOn/Models/UclV2ImportContacts400ErrorImportContacts.cs` |

### RemoveContactsFromDirectSelectSegment

- **Auth**: `options.Sec0`
- **Signature**: `RemoveContactsFromDirectSelectSegment(RemoveContactsFromDirectSelectSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveContactsFromDirectSelectSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveContactsFromDirectSelectSegmentRequest` | `src/ActOn/Requests/Ucl/RemoveContactsFromDirectSelectSegmentRequest.cs` |
| `UclV2SegmentContactsRequestRemoveContactsFromDirectSelectSegment` | `src/ActOn/Models/UclV2SegmentContactsRequestRemoveContactsFromDirectSelectSegment.cs` |
| `RemoveContactsFromDirectSelectSegmentError` | `src/ActOn/Errors/RemoveContactsFromDirectSelectSegmentError.cs` |

### RemoveContactsFromDirectSelectSegmentByEmail

- **Auth**: `options.Sec0`
- **Signature**: `RemoveContactsFromDirectSelectSegmentByEmail(RemoveContactsFromDirectSelectSegmentByEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`, `Email`
- **Query params (wire ← C#)**: `email` ← `Email`, `policy` ← `Policy`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveContactsFromDirectSelectSegmentByEmailError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveContactsFromDirectSelectSegmentByEmailRequest` | `src/ActOn/Requests/Ucl/RemoveContactsFromDirectSelectSegmentByEmailRequest.cs` |
| `RemoveContactsFromDirectSelectSegmentByEmailError` | `src/ActOn/Errors/RemoveContactsFromDirectSelectSegmentByEmailError.cs` |

### RemoveContactsFromDirectSelectSegmentByExternalId

- **Auth**: `options.Sec0`
- **Signature**: `RemoveContactsFromDirectSelectSegmentByExternalId(RemoveContactsFromDirectSelectSegmentByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveContactsFromDirectSelectSegmentByExternalIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveContactsFromDirectSelectSegmentByExternalIdRequest` | `src/ActOn/Requests/Ucl/RemoveContactsFromDirectSelectSegmentByExternalIdRequest.cs` |
| `UclV2SegmentExternalIdContactsRequest` | `src/ActOn/Models/UclV2SegmentExternalIdContactsRequest.cs` |
| `RemoveContactsFromDirectSelectSegmentByExternalIdError` | `src/ActOn/Errors/RemoveContactsFromDirectSelectSegmentByExternalIdError.cs` |

### TestApi

- **Auth**: `options.Sec0`
- **Signature**: `TestApi(TestApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ImportDefinitionId`
- **Returns**: `UclV2UclV2ImportContactsResponse`
- **Error**: `ApiException<TestApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestApiRequest` | `src/ActOn/Requests/Ucl/TestApiRequest.cs` |
| `Filter` | `src/ActOn/Models/Filter.cs` |
| `UclV2UclV2ImportContactsResponse` | `src/ActOn/Models/UclV2UclV2ImportContactsResponse.cs` |
| `TestApiError` | `src/ActOn/Errors/TestApiError.cs` |

### UpdateAnImportDefinition

- **Auth**: `options.Sec0`
- **Signature**: `UpdateAnImportDefinition(UpdateAnImportDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ImportDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateAnImportDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnImportDefinitionRequest` | `src/ActOn/Requests/Ucl/UpdateAnImportDefinitionRequest.cs` |
| `UclV2ImportDefinitionRequestUpdateAnImportDefinition` | `src/ActOn/Models/UclV2ImportDefinitionRequestUpdateAnImportDefinition.cs` |
| `UpdateAnImportDefinitionError` | `src/ActOn/Errors/UpdateAnImportDefinitionError.cs` |

### UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatch

- **Auth**: `options.Sec0`
- **Signature**: `UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatch(UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `ExternalId`, `ObjectType`
- **Query params (wire ← C#)**: `upsertContactPolicy` ← `UpsertContactPolicy`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [406, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest` | `src/ActOn/Requests/Ucl/UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest.cs` |
| `UpsertContactPolicy` | `src/ActOn/Models/Enums/UpsertContactPolicy.cs` |
| `UclV2ContactExternalIdExternalIdRequest` | `src/ActOn/Models/UclV2ContactExternalIdExternalIdRequest.cs` |
| `UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError` | `src/ActOn/Errors/UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError.cs` |

### UpdateContactInTheActOnContactsListById

- **Auth**: `options.Sec0`
- **Signature**: `UpdateContactInTheActOnContactsListById(UpdateContactInTheActOnContactsListByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateContactInTheActOnContactsListByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [404, 406, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactInTheActOnContactsListByIdRequest` | `src/ActOn/Requests/Ucl/UpdateContactInTheActOnContactsListByIdRequest.cs` |
| `UclV2ContactIdRequest` | `src/ActOn/Models/UclV2ContactIdRequest.cs` |
| `UpdateContactInTheActOnContactsListByIdError` | `src/ActOn/Errors/UpdateContactInTheActOnContactsListByIdError.cs` |

### UpdateContactsInTheActOnContactsListByEmailAddress

- **Auth**: `options.Sec0`
- **Signature**: `UpdateContactsInTheActOnContactsListByEmailAddress(UpdateContactsInTheActOnContactsListByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `EmailAddress`
- **Query params (wire ← C#)**: `upsertContactPolicy` ← `UpsertContactPolicy`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateContactsInTheActOnContactsListByEmailAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [406, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContactsInTheActOnContactsListByEmailAddressRequest` | `src/ActOn/Requests/Ucl/UpdateContactsInTheActOnContactsListByEmailAddressRequest.cs` |
| `UpsertContactPolicy` | `src/ActOn/Models/Enums/UpsertContactPolicy.cs` |
| `UclV2ContactEmailRequest` | `src/ActOn/Models/UclV2ContactEmailRequest.cs` |
| `UpdateContactsInTheActOnContactsListByEmailAddressError` | `src/ActOn/Errors/UpdateContactsInTheActOnContactsListByEmailAddressError.cs` |

### UpdateFielddefinition

- **Auth**: `options.Sec0`
- **Signature**: `UpdateFielddefinition(UpdateFielddefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `FieldId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateFielddefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [415, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFielddefinitionRequest` | `src/ActOn/Requests/Ucl/UpdateFielddefinitionRequest.cs` |
| `UclV2SchemaFieldRequestUpdateFielddefinition` | `src/ActOn/Models/UclV2SchemaFieldRequestUpdateFielddefinition.cs` |
| `UpdateFielddefinitionError` | `src/ActOn/Errors/UpdateFielddefinitionError.cs` |

### UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated

- **Auth**: `options.Sec0`
- **Signature**: `UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated(UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SegmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [403, 404, 415] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest` | `src/ActOn/Requests/Ucl/UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest.cs` |
| `UclV2SegmentRequestUpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated` | `src/ActOn/Models/UclV2SegmentRequestUpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated.cs` |
| `UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError` | `src/ActOn/Errors/UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError.cs` |

