<!-- Generated file — do not edit; regenerated with the SDK. -->

# User — operations

Accessor: `client.User` · Source: `src/ActOn/Api/User.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNewAccountUser

- **Auth**: `options.Sec0`
- **Signature**: `CreateNewAccountUser(CreateNewAccountUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Api1UserResponse>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNewAccountUserRequest` | `src/ActOn/Requests/User/CreateNewAccountUserRequest.cs` |
| `Api1UserResponse` | `src/ActOn/Models/Api1UserResponse.cs` |

### DeleteAccountUser

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAccountUser(DeleteAccountUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Email`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAccountUserRequest` | `src/ActOn/Requests/User/DeleteAccountUserRequest.cs` |

### DeleteAccountUsers

- **Auth**: `options.Sec0`
- **Signature**: `DeleteAccountUsers(DeleteAccountUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAccountUsersRequest` | `src/ActOn/Requests/User/DeleteAccountUsersRequest.cs` |

