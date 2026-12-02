<!-- Generated file — do not edit; regenerated with the SDK. -->

# Logo — operations

Accessor: `client.Logo` · Source: `src/ActOn/Api/Logo.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddALogo

- **Auth**: `options.Sec0`
- **Signature**: `AddALogo(AddALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Api1LogoResponse1`
- **Error**: `ApiException<AddALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo400Error1([NotNullWhen(true)] out Api1Logo400Error1? value)` [400] · `TryGetApi1Logo422Error1([NotNullWhen(true)] out Api1Logo422Error1? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddALogoRequest` | `src/ActOn/Requests/Logo/AddALogoRequest.cs` |
| `Api1LogoRequest` | `src/ActOn/Models/Api1LogoRequest.cs` |
| `Api1LogoResponse1` | `src/ActOn/Models/Api1LogoResponse1.cs` |
| `AddALogoError` | `src/ActOn/Errors/AddALogoError.cs` |
| `Api1Logo400Error1` | `src/ActOn/Models/Api1Logo400Error1.cs` |
| `Api1Logo422Error1` | `src/ActOn/Models/Api1Logo422Error1.cs` |

### DeleteALogo

- **Auth**: `options.Sec0`
- **Signature**: `DeleteALogo(DeleteALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1LogoResponse4`
- **Error**: `ApiException<DeleteALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo404Error1([NotNullWhen(true)] out Api1Logo404Error1? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteALogoRequest` | `src/ActOn/Requests/Logo/DeleteALogoRequest.cs` |
| `Api1LogoResponse4` | `src/ActOn/Models/Api1LogoResponse4.cs` |
| `DeleteALogoError` | `src/ActOn/Errors/DeleteALogoError.cs` |
| `Api1Logo404Error1` | `src/ActOn/Models/Api1Logo404Error1.cs` |

### GetALogo

- **Auth**: `options.Sec0`
- **Signature**: `GetALogo(GetALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Api1LogoResponse2`
- **Error**: `ApiException<GetALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo404Error1([NotNullWhen(true)] out Api1Logo404Error1? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetALogoRequest` | `src/ActOn/Requests/Logo/GetALogoRequest.cs` |
| `Api1LogoResponse2` | `src/ActOn/Models/Api1LogoResponse2.cs` |
| `GetALogoError` | `src/ActOn/Errors/GetALogoError.cs` |
| `Api1Logo404Error1` | `src/ActOn/Models/Api1Logo404Error1.cs` |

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
- **Returns**: `Api1LogoResponse1`
- **Error**: `ApiException<UpdateALogoError>` — **Case A (typed)**
- **Error accessors**: `TryGetApi1Logo400Error1([NotNullWhen(true)] out Api1Logo400Error1? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateALogoRequest` | `src/ActOn/Requests/Logo/UpdateALogoRequest.cs` |
| `Api1LogoRequest1` | `src/ActOn/Models/Api1LogoRequest1.cs` |
| `Api1LogoResponse1` | `src/ActOn/Models/Api1LogoResponse1.cs` |
| `UpdateALogoError` | `src/ActOn/Errors/UpdateALogoError.cs` |
| `Api1Logo400Error1` | `src/ActOn/Models/Api1Logo400Error1.cs` |

