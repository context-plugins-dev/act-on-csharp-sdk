<!-- Generated file — do not edit; regenerated with the SDK. -->

# Message — operations

Accessor: `client.Message` · Source: `src/ActOn/Api/Message.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddNewTemplateOrDraftMessage

- **Auth**: `options.Sec0`
- **Signature**: `AddNewTemplateOrDraftMessage(AddNewTemplateOrDraftMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddNewTemplateOrDraftMessageRequest` | `src/ActOn/Requests/Message/AddNewTemplateOrDraftMessageRequest.cs` |
| `Api1MessageRequest` | `src/ActOn/Models/Api1MessageRequest.cs` |

### DeleteAMessage

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAMessage(DeleteAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAMessageRequest` | `src/ActOn/Requests/Message/DeleteAMessageRequest.cs` |

### GetMessageHtmlContents

- **Auth**: `options.Sec0`
- **Signature**: `GetMessageHtmlContents(GetMessageHtmlContentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Recid`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMessageHtmlContentsRequest` | `src/ActOn/Requests/Message/GetMessageHtmlContentsRequest.cs` |

### GetMessageList

- **Auth**: `options.Sec0`
- **Signature**: `GetMessageList(GetMessageListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `type` ← `Type`, `count` ← `Count`, `offset` ← `Offset`
- **Returns**: `Api1MessageResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMessageListRequest` | `src/ActOn/Requests/Message/GetMessageListRequest.cs` |
| `Api1MessageResponse` | `src/ActOn/Models/Api1MessageResponse.cs` |

### GetMessageReport

- **Auth**: `options.Sec0`
- **Signature**: `GetMessageReport(GetMessageReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1MessageReportResponse`
- **Error**: `ApiException<GetMessageReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MessageReport400ErrorModel([NotNullWhen(true)] out Api1MessageReport400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMessageReportRequest` | `src/ActOn/Requests/Message/GetMessageReportRequest.cs` |
| `Api1MessageReportResponse` | `src/ActOn/Models/Api1MessageReportResponse.cs` |
| `GetMessageReportError` | `src/ActOn/Errors/GetMessageReportError.cs` |
| `Api1MessageReport400ErrorModel` | `src/ActOn/Models/Api1MessageReport400ErrorModel.cs` |

### GetMessageReportByTimePeriod

- **Auth**: `options.Sec0`
- **Signature**: `GetMessageReportByTimePeriod(GetMessageReportByTimePeriodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `period` ← `Period`
- **Returns**: `JsonElement`
- **Error**: `ApiException<GetMessageReportByTimePeriodError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MessageReport400ErrorModel([NotNullWhen(true)] out Api1MessageReport400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMessageReportByTimePeriodRequest` | `src/ActOn/Requests/Message/GetMessageReportByTimePeriodRequest.cs` |
| `GetMessageReportByTimePeriodError` | `src/ActOn/Errors/GetMessageReportByTimePeriodError.cs` |
| `Api1MessageReport400ErrorModel` | `src/ActOn/Models/Api1MessageReport400ErrorModel.cs` |

### GetMessageReportDrilldown

- **Auth**: `options.Sec0`
- **Signature**: `GetMessageReportDrilldown(GetMessageReportDrilldownRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Drilldown`
- **Query params (wire ← C#)**: `count` ← `Count`, `offset` ← `Offset`, `responseformat` ← `Responseformat`
- **Returns**: `Api1MessageReportResponseGetMessageReportDrilldown`
- **Error**: `ApiException<GetMessageReportDrilldownError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1MessageReport400ErrorModel([NotNullWhen(true)] out Api1MessageReport400ErrorModel? value)` [400] · `TryGetApi1MessageReport404ErrorGetMessageReportDrilldown([NotNullWhen(true)] out Api1MessageReport404ErrorGetMessageReportDrilldown? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMessageReportDrilldownRequest` | `src/ActOn/Requests/Message/GetMessageReportDrilldownRequest.cs` |
| `Api1MessageReportResponseGetMessageReportDrilldown` | `src/ActOn/Models/Api1MessageReportResponseGetMessageReportDrilldown.cs` |
| `GetMessageReportDrilldownError` | `src/ActOn/Errors/GetMessageReportDrilldownError.cs` |
| `Api1MessageReport400ErrorModel` | `src/ActOn/Models/Api1MessageReport400ErrorModel.cs` |
| `Api1MessageReport404ErrorGetMessageReportDrilldown` | `src/ActOn/Models/Api1MessageReport404ErrorGetMessageReportDrilldown.cs` |

### ResendAMessage

- **Auth**: `options.Sec0`
- **Signature**: `ResendAMessage(ResendAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Msgid`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ResendAMessageRequest` | `src/ActOn/Requests/Message/ResendAMessageRequest.cs` |
| `Api1MessageSendRequestResendAMessage` | `src/ActOn/Models/Api1MessageSendRequestResendAMessage.cs` |

### SendAMessage

- **Auth**: `options.Sec0`
- **Signature**: `SendAMessage(SendAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Msgid`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<SendAMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendAMessageRequest` | `src/ActOn/Requests/Message/SendAMessageRequest.cs` |
| `Api1MessageSendRequest` | `src/ActOn/Models/Api1MessageSendRequest.cs` |
| `SendAMessageError` | `src/ActOn/Errors/SendAMessageError.cs` |

### UpdateTemplateOrDraftMessage

- **Auth**: `options.Sec0`
- **Signature**: `UpdateTemplateOrDraftMessage(UpdateTemplateOrDraftMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTemplateOrDraftMessageRequest` | `src/ActOn/Requests/Message/UpdateTemplateOrDraftMessageRequest.cs` |
| `Api1MessageRequestUpdateTemplateOrDraftMessage` | `src/ActOn/Models/Api1MessageRequestUpdateTemplateOrDraftMessage.cs` |

