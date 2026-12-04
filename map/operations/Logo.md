<!-- Generated file — do not edit; regenerated with the SDK. -->

# Logo — operations

Accessor: `client.Logo` · Source: `src/ActOn/Api/Logo.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddALogo

- **Auth**: `options.Sec0`
- **Signature**: `AddALogo(AddALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Api1LogoResponseWithStatus`
- **Error**: `ApiException<AddALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo400ErrorModel([NotNullWhen(true)] out Api1Logo400ErrorModel? value)` [400] · `TryGetApi1Logo422ErrorAddALogo([NotNullWhen(true)] out Api1Logo422ErrorAddALogo? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddALogoRequest` | `src/ActOn/Requests/Logo/AddALogoRequest.cs` |
| `Api1LogoRequest` | `src/ActOn/Models/Api1LogoRequest.cs` |
| `Api1LogoResponseWithStatus` | `src/ActOn/Models/Api1LogoResponseWithStatus.cs` |
| `AddALogoError` | `src/ActOn/Errors/AddALogoError.cs` |
| `Api1Logo400ErrorModel` | `src/ActOn/Models/Api1Logo400ErrorModel.cs` |
| `Api1Logo422ErrorAddALogo` | `src/ActOn/Models/Api1Logo422ErrorAddALogo.cs` |

### DeleteALogo

- **Auth**: `options.Sec0`
- **Signature**: `DeleteALogo(DeleteALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1LogoResponseDeleteALogo`
- **Error**: `ApiException<DeleteALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo404ErrorModel([NotNullWhen(true)] out Api1Logo404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteALogoRequest` | `src/ActOn/Requests/Logo/DeleteALogoRequest.cs` |
| `Api1LogoResponseDeleteALogo` | `src/ActOn/Models/Api1LogoResponseDeleteALogo.cs` |
| `DeleteALogoError` | `src/ActOn/Errors/DeleteALogoError.cs` |
| `Api1Logo404ErrorModel` | `src/ActOn/Models/Api1Logo404ErrorModel.cs` |

### GetALogo

- **Auth**: `options.Sec0`
- **Signature**: `GetALogo(GetALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1LogoResponseGetALogo`
- **Error**: `ApiException<GetALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo404ErrorModel([NotNullWhen(true)] out Api1Logo404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetALogoRequest` | `src/ActOn/Requests/Logo/GetALogoRequest.cs` |
| `Api1LogoResponseGetALogo` | `src/ActOn/Models/Api1LogoResponseGetALogo.cs` |
| `GetALogoError` | `src/ActOn/Errors/GetALogoError.cs` |
| `Api1Logo404ErrorModel` | `src/ActOn/Models/Api1Logo404ErrorModel.cs` |

### GetLogoList

- **Auth**: `options.Sec0`
- **Signature**: `GetLogoList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Api1LogoResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Api1LogoResponse` | `src/ActOn/Models/Api1LogoResponse.cs` |

### UpdateALogo

- **Auth**: `options.Sec0`
- **Signature**: `UpdateALogo(UpdateALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1LogoResponseWithStatus`
- **Error**: `ApiException<UpdateALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo400ErrorModel([NotNullWhen(true)] out Api1Logo400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateALogoRequest` | `src/ActOn/Requests/Logo/UpdateALogoRequest.cs` |
| `Api1LogoRequestUpdateALogo` | `src/ActOn/Models/Api1LogoRequestUpdateALogo.cs` |
| `Api1LogoResponseWithStatus` | `src/ActOn/Models/Api1LogoResponseWithStatus.cs` |
| `UpdateALogoError` | `src/ActOn/Errors/UpdateALogoError.cs` |
| `Api1Logo400ErrorModel` | `src/ActOn/Models/Api1Logo400ErrorModel.cs` |

