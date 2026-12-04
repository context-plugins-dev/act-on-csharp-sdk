<!-- Generated file — do not edit; regenerated with the SDK. -->

# Seoreport — operations

Accessor: `client.Seoreport` · Source: `src/ActOn/Api/Seoreport.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetANewSeoReport

- **Auth**: `options.Sec0`
- **Signature**: `GetANewSeoReport(GetANewSeoReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `keyword` ← `Keyword`, `url` ← `Url`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetANewSeoReportRequest` | `src/ActOn/Requests/Seoreport/GetANewSeoReportRequest.cs` |

