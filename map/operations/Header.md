<!-- Generated file — do not edit; regenerated with the SDK. -->

# Header — operations

Accessor: `client.Header` · Source: `src/ActOn/Api/Header.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAHeader

- **Auth**: `options.Sec0`
- **Signature**: `AddAHeader(AddAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `object`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddAHeaderRequest` | `src/ActOn/Requests/Header/AddAHeaderRequest.cs` |
| `Api1HeaderRequest1` | `src/ActOn/Models/Api1HeaderRequest1.cs` |

### DeleteAHeader

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAHeader(DeleteAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `object`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAHeaderRequest` | `src/ActOn/Requests/Header/DeleteAHeaderRequest.cs` |

### GetAHeader

- **Auth**: `options.Sec0`
- **Signature**: `GetAHeader(GetAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `object`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAHeaderRequest` | `src/ActOn/Requests/Header/GetAHeaderRequest.cs` |

### GetHeaderList

- **Auth**: `options.Sec0`
- **Signature**: `GetHeaderList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `object`
- **Error**: `ApiException<RawError>` — **Case B**

### UpdateAHeader

- **Auth**: `options.Sec0`
- **Signature**: `UpdateAHeader(UpdateAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `object`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAHeaderRequest` | `src/ActOn/Requests/Header/UpdateAHeaderRequest.cs` |
| `Api1HeaderRequest` | `src/ActOn/Models/Api1HeaderRequest.cs` |

