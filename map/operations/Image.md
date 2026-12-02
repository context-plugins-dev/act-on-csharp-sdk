<!-- Generated file — do not edit; regenerated with the SDK. -->

# Image — operations

Accessor: `client.Image` · Source: `src/ActOn/Api/Image.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAnImage

- **Auth**: `options.Sec0`
- **Signature**: `AddAnImage(AddAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<AddAnImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Image400Error1([NotNullWhen(true)] out Api1Image400Error1? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAnImageRequest` | `src/ActOn/Requests/Image/AddAnImageRequest.cs` |
| `Api1ImageRequest` | `src/ActOn/Models/Api1ImageRequest.cs` |
| `AddAnImageError` | `src/ActOn/Errors/AddAnImageError.cs` |
| `Api1Image400Error1` | `src/ActOn/Models/Api1Image400Error1.cs` |

### DeleteAnImage

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAnImage(DeleteAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1ImageResponse2`
- **Error**: `ApiException<DeleteAnImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Image404Error1([NotNullWhen(true)] out Api1Image404Error1? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnImageRequest` | `src/ActOn/Requests/Image/DeleteAnImageRequest.cs` |
| `Api1ImageResponse2` | `src/ActOn/Models/Api1ImageResponse2.cs` |
| `DeleteAnImageError` | `src/ActOn/Errors/DeleteAnImageError.cs` |
| `Api1Image404Error1` | `src/ActOn/Models/Api1Image404Error1.cs` |

### GetAnImage

- **Auth**: `options.Sec0`
- **Signature**: `GetAnImage(GetAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1ImageResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAnImageRequest` | `src/ActOn/Requests/Image/GetAnImageRequest.cs` |
| `Api1ImageResponse1` | `src/ActOn/Models/Api1ImageResponse1.cs` |

### GetImageList

- **Auth**: `options.Sec0`
- **Signature**: `GetImageList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Api1ImageResponse>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Api1ImageResponse` | `src/ActOn/Models/Api1ImageResponse.cs` |

### UpdateAnImage

- **Auth**: `options.Sec0`
- **Signature**: `UpdateAnImage(UpdateAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAnImageRequest` | `src/ActOn/Requests/Image/UpdateAnImageRequest.cs` |
| `Api1ImageRequest1` | `src/ActOn/Models/Api1ImageRequest1.cs` |

