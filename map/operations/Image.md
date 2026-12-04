<!-- Generated file — do not edit; regenerated with the SDK. -->

# Image — operations

Accessor: `client.Image` · Source: `src/ActOn/Api/Image.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAnImage

- **Auth**: `options.Sec0`
- **Signature**: `AddAnImage(AddAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<AddAnImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Image400ErrorAddAnImage([NotNullWhen(true)] out Api1Image400ErrorAddAnImage? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAnImageRequest` | `src/ActOn/Requests/Image/AddAnImageRequest.cs` |
| `Api1ImageRequest` | `src/ActOn/Models/Api1ImageRequest.cs` |
| `AddAnImageError` | `src/ActOn/Errors/AddAnImageError.cs` |
| `Api1Image400ErrorAddAnImage` | `src/ActOn/Models/Api1Image400ErrorAddAnImage.cs` |

### DeleteAnImage

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAnImage(DeleteAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1ImageResponseDeleteAnImage`
- **Error**: `ApiException<DeleteAnImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Image404ErrorDeleteAnImage([NotNullWhen(true)] out Api1Image404ErrorDeleteAnImage? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnImageRequest` | `src/ActOn/Requests/Image/DeleteAnImageRequest.cs` |
| `Api1ImageResponseDeleteAnImage` | `src/ActOn/Models/Api1ImageResponseDeleteAnImage.cs` |
| `DeleteAnImageError` | `src/ActOn/Errors/DeleteAnImageError.cs` |
| `Api1Image404ErrorDeleteAnImage` | `src/ActOn/Models/Api1Image404ErrorDeleteAnImage.cs` |

### GetAnImage

- **Auth**: `options.Sec0`
- **Signature**: `GetAnImage(GetAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1ImageResponseGetAnImage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAnImageRequest` | `src/ActOn/Requests/Image/GetAnImageRequest.cs` |
| `Api1ImageResponseGetAnImage` | `src/ActOn/Models/Api1ImageResponseGetAnImage.cs` |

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
| `Api1ImageRequestUpdateAnImage` | `src/ActOn/Models/Api1ImageRequestUpdateAnImage.cs` |

