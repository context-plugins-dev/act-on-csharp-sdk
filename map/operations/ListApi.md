<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListApi — operations

Accessor: `client.ListApi` · Source: `src/ActOn/Api/ListApi.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAContact

- **Auth**: `options.Sec0`
- **Signature**: `AddAContact(AddAContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`
- **Returns**: `Api1ListRecordResponseAddAContact`
- **Error**: `ApiException<AddAContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAContactRequest` | `src/ActOn/Requests/ListApi/AddAContactRequest.cs` |
| `Api1ListRecordResponseAddAContact` | `src/ActOn/Models/Api1ListRecordResponseAddAContact.cs` |
| `AddAContactError` | `src/ActOn/Errors/AddAContactError.cs` |

### CreateANewList

- **Auth**: `options.Sec0`
- **Signature**: `CreateANewList(CreateANewListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateANewListRequest` | `src/ActOn/Requests/ListApi/CreateANewListRequest.cs` |
| `Api1ListRequest` | `src/ActOn/Models/Api1ListRequest.cs` |

### DeleteAContact

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAContact(DeleteAContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`, `Recordid`
- **Returns**: `Api1ListRecordResponse`
- **Error**: `ApiException<DeleteAContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1ListRecord400ErrorModel([NotNullWhen(true)] out Api1ListRecord400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAContactRequest` | `src/ActOn/Requests/ListApi/DeleteAContactRequest.cs` |
| `Api1ListRecordResponse` | `src/ActOn/Models/Api1ListRecordResponse.cs` |
| `DeleteAContactError` | `src/ActOn/Errors/DeleteAContactError.cs` |
| `Api1ListRecord400ErrorModel` | `src/ActOn/Models/Api1ListRecord400ErrorModel.cs` |

### DeleteAList

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAList(DeleteAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAListRequest` | `src/ActOn/Requests/ListApi/DeleteAListRequest.cs` |

### DeleteRecordsFromAList

- **Auth**: `options.Sec0`
- **Signature**: `DeleteRecordsFromAList(DeleteRecordsFromAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`
- **Query params (wire ← C#)**: `contactids` ← `Contactids`
- **Returns**: `Api1ListRecordResponseDeleteRecordsFromAList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRecordsFromAListRequest` | `src/ActOn/Requests/ListApi/DeleteRecordsFromAListRequest.cs` |
| `Api1ListRecordResponseDeleteRecordsFromAList` | `src/ActOn/Models/Api1ListRecordResponseDeleteRecordsFromAList.cs` |

### DownloadList

- **Auth**: `options.Sec0`
- **Signature**: `DownloadList(DownloadListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`
- **Query params (wire ← C#)**: `count` ← `Count`, `offset` ← `Offset`, `modbefore` ← `Modbefore`, `modafter` ← `Modafter`, `createdbefore` ← `Createdbefore`, `createdafter` ← `Createdafter`, `fields` ← `Fields`, `datequalifiers` ← `Datequalifiers`, `responseformat` ← `Responseformat`
- **Returns**: `Api1ListResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DownloadListRequest` | `src/ActOn/Requests/ListApi/DownloadListRequest.cs` |
| `Api1ListResponse` | `src/ActOn/Models/Api1ListResponse.cs` |

### GetContactFromListBasedOnCookieIdOrEMail

- **Auth**: `options.Sec0`
- **Signature**: `GetContactFromListBasedOnCookieIdOrEMail(GetContactFromListBasedOnCookieIdOrEMailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`
- **Query params (wire ← C#)**: `email` ← `Email`, `cookieid` ← `Cookieid`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetContactFromListBasedOnCookieIdOrEMailError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactFromListBasedOnCookieIdOrEMailRequest` | `src/ActOn/Requests/ListApi/GetContactFromListBasedOnCookieIdOrEMailRequest.cs` |
| `GetContactFromListBasedOnCookieIdOrEMailError` | `src/ActOn/Errors/GetContactFromListBasedOnCookieIdOrEMailError.cs` |

### GetContactHistoryAndScore

- **Auth**: `options.Sec0`
- **Signature**: `GetContactHistoryAndScore(GetContactHistoryAndScoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`, `Recordid`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetContactHistoryAndScoreRequest` | `src/ActOn/Requests/ListApi/GetContactHistoryAndScoreRequest.cs` |

### GetContactRecord

- **Auth**: `options.Sec0`
- **Signature**: `GetContactRecord(GetContactRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`, `Recordid`
- **Returns**: `IReadOnlyList<string>`
- **Error**: `ApiException<GetContactRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1ListRecord400ErrorModel([NotNullWhen(true)] out Api1ListRecord400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactRecordRequest` | `src/ActOn/Requests/ListApi/GetContactRecordRequest.cs` |
| `GetContactRecordError` | `src/ActOn/Errors/GetContactRecordError.cs` |
| `Api1ListRecord400ErrorModel` | `src/ActOn/Models/Api1ListRecord400ErrorModel.cs` |

### GetContactRecordIdBasedOnCookieValue

- **Auth**: `options.Sec0`
- **Signature**: `GetContactRecordIdBasedOnCookieValue(GetContactRecordIdBasedOnCookieValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cookie` ← `Cookie`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetContactRecordIdBasedOnCookieValueRequest` | `src/ActOn/Requests/ListApi/GetContactRecordIdBasedOnCookieValueRequest.cs` |

### GetHardBounceList

- **Auth**: `options.Sec0`
- **Signature**: `GetHardBounceList(GetHardBounceListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `count` ← `Count`, `offset` ← `Offset`, `createdbefore` ← `Createdbefore`, `createdafter` ← `Createdafter`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetHardBounceListRequest` | `src/ActOn/Requests/ListApi/GetHardBounceListRequest.cs` |

### GetListOfActOnAssets

- **Auth**: `options.Sec0`
- **Signature**: `GetListOfActOnAssets(GetListOfActOnAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `listingtype` ← `Listingtype`, `count` ← `Count`, `offset` ← `Offset`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetListOfActOnAssetsRequest` | `src/ActOn/Requests/ListApi/GetListOfActOnAssetsRequest.cs` |

### GetListUploadStatus

- **Auth**: `options.Sec0`
- **Signature**: `GetListUploadStatus(GetListUploadStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Jobid`
- **Returns**: `Api1ListStatusResponse`
- **Error**: `ApiException<GetListUploadStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1ListStatus400ErrorGetListUploadStatus([NotNullWhen(true)] out Api1ListStatus400ErrorGetListUploadStatus? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetListUploadStatusRequest` | `src/ActOn/Requests/ListApi/GetListUploadStatusRequest.cs` |
| `Api1ListStatusResponse` | `src/ActOn/Models/AnyOf/Api1ListStatusResponse.cs` |
| `GetListUploadStatusError` | `src/ActOn/Errors/GetListUploadStatusError.cs` |
| `Api1ListStatus400ErrorGetListUploadStatus` | `src/ActOn/Models/Api1ListStatus400ErrorGetListUploadStatus.cs` |

### GetOptOutList

- **Auth**: `options.Sec0`
- **Signature**: `GetOptOutList(GetOptOutListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `count` ← `Count`, `offset` ← `Offset`, `createdbefore` ← `Createdbefore`, `createdafter` ← `Createdafter`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetOptOutListRequest` | `src/ActOn/Requests/ListApi/GetOptOutListRequest.cs` |

### GetRejectedRecordsFromAnUpload

- **Auth**: `options.Sec0`
- **Signature**: `GetRejectedRecordsFromAnUpload(GetRejectedRecordsFromAnUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filename` ← `Filename`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRejectedRecordsFromAnUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRejectedRecordsFromAnUploadRequest` | `src/ActOn/Requests/ListApi/GetRejectedRecordsFromAnUploadRequest.cs` |
| `GetRejectedRecordsFromAnUploadError` | `src/ActOn/Errors/GetRejectedRecordsFromAnUploadError.cs` |

### GetSpamComplaintList

- **Auth**: `options.Sec0`
- **Signature**: `GetSpamComplaintList(GetSpamComplaintListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `count` ← `Count`, `offset` ← `Offset`, `createdbefore` ← `Createdbefore`, `createdafter` ← `Createdafter`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSpamComplaintListRequest` | `src/ActOn/Requests/ListApi/GetSpamComplaintListRequest.cs` |

### RemoveOptOuts1

- **Auth**: `options.Sec0`
- **Signature**: `RemoveOptOuts1(RemoveOptOuts1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveOptOuts1Request` | `src/ActOn/Requests/ListApi/RemoveOptOuts1Request.cs` |
| `Api1ListOptinRequest` | `src/ActOn/Models/Api1ListOptinRequest.cs` |

### UpdateAContactByRecordId

- **Auth**: `options.Sec0`
- **Signature**: `UpdateAContactByRecordId(UpdateAContactByRecordIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`, `Recordid`
- **Query params (wire ← C#)**: `returncontact` ← `Returncontact`
- **Returns**: `Api1ListRecordResponse`
- **Error**: `ApiException<UpdateAContactByRecordIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1ListRecord400ErrorModel([NotNullWhen(true)] out Api1ListRecord400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAContactByRecordIdRequest` | `src/ActOn/Requests/ListApi/UpdateAContactByRecordIdRequest.cs` |
| `Api1ListRecordResponse` | `src/ActOn/Models/Api1ListRecordResponse.cs` |
| `UpdateAContactByRecordIdError` | `src/ActOn/Errors/UpdateAContactByRecordIdError.cs` |
| `Api1ListRecord400ErrorModel` | `src/ActOn/Models/Api1ListRecord400ErrorModel.cs` |

### UpdateOptoutList

- **Auth**: `options.Sec0`
- **Signature**: `UpdateOptoutList(UpdateOptoutListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateOptoutListRequest` | `src/ActOn/Requests/ListApi/UpdateOptoutListRequest.cs` |
| `Api1ListOptoutRequest` | `src/ActOn/Models/Api1ListOptoutRequest.cs` |

### UpdateOrMergeAList

- **Auth**: `options.Sec0`
- **Signature**: `UpdateOrMergeAList(UpdateOrMergeAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`
- **Returns**: `Api1ListResponseUpdateOrMergeAList`
- **Error**: `ApiException<UpdateOrMergeAListError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1ListResponseUpdateOrMergeAListOneOf([NotNullWhen(true)] out Api1ListResponseUpdateOrMergeAListOneOf? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrMergeAListRequest` | `src/ActOn/Requests/ListApi/UpdateOrMergeAListRequest.cs` |
| `Api1ListRequestUpdateOrMergeAList` | `src/ActOn/Models/Api1ListRequestUpdateOrMergeAList.cs` |
| `Api1ListResponseUpdateOrMergeAList` | `src/ActOn/Models/Api1ListResponseUpdateOrMergeAList.cs` |
| `UpdateOrMergeAListError` | `src/ActOn/Errors/UpdateOrMergeAListError.cs` |
| `Api1ListResponseUpdateOrMergeAListOneOf` | `src/ActOn/Models/AnyOf/Api1ListResponseUpdateOrMergeAListOneOf.cs` |

### UpsertAContactRecordByEmail

- **Auth**: `options.Sec0`
- **Signature**: `UpsertAContactRecordByEmail(UpsertAContactRecordByEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Listid`
- **Query params (wire ← C#)**: `email` ← `Email`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpsertAContactRecordByEmailRequest` | `src/ActOn/Requests/ListApi/UpsertAContactRecordByEmailRequest.cs` |

