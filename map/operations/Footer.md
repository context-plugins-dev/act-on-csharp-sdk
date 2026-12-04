<!-- Generated file — do not edit; regenerated with the SDK. -->

# Footer — operations

Accessor: `client.Footer` · Source: `src/ActOn/Api/Footer.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddANewFooter

- **Auth**: `options.Sec0`
- **Signature**: `AddANewFooter(AddANewFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddANewFooterRequest` | `src/ActOn/Requests/Footer/AddANewFooterRequest.cs` |
| `Api1FooterRequestAddANewFooter` | `src/ActOn/Models/Api1FooterRequestAddANewFooter.cs` |

### DeleteAFooter

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAFooter(DeleteAFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAFooterRequest` | `src/ActOn/Requests/Footer/DeleteAFooterRequest.cs` |

### GetAFooter

- **Auth**: `options.Sec0`
- **Signature**: `GetAFooter(GetAFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAFooterRequest` | `src/ActOn/Requests/Footer/GetAFooterRequest.cs` |

### GetFooterList

- **Auth**: `options.Sec0`
- **Signature**: `GetFooterList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

### UpdateAFooter

- **Auth**: `options.Sec0`
- **Signature**: `UpdateAFooter(UpdateAFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAFooterRequest` | `src/ActOn/Requests/Footer/UpdateAFooterRequest.cs` |
| `Api1FooterRequest` | `src/ActOn/Models/Api1FooterRequest.cs` |

