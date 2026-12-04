<!-- Generated file — do not edit; regenerated with the SDK. -->

# Program — operations

Accessor: `client.Program` · Source: `src/ActOn/Api/Program.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetListOfPrograms

- **Auth**: `options.Sec0`
- **Signature**: `GetListOfPrograms(GetListOfProgramsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `type` ← `Type`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetListOfProgramsRequest` | `src/ActOn/Requests/Program/GetListOfProgramsRequest.cs` |

