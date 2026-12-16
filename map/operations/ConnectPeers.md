<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConnectPeers — operations

Accessor: `client.ConnectPeers` · Source: `src/AmazonCloudWan/Api/ConnectPeers.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnectPeer(CreateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConnectPeerResponse`
- **Result**: `Task<ApiResult<CreateConnectPeerResponse, CreateConnectPeerError>> CreateConnectPeerAsResult(CreateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectPeerRequest` | `src/AmazonCloudWan/Requests/ConnectPeers/CreateConnectPeerRequest.cs` |
| `ConnectPeersRequest` | `src/AmazonCloudWan/Models/ConnectPeersRequest.cs` |
| `CreateConnectPeerResponse` | `src/AmazonCloudWan/Models/CreateConnectPeerResponse.cs` |
| `CreateConnectPeerError` | `src/AmazonCloudWan/Errors/CreateConnectPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnectPeer(DeleteConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectPeerId`
- **Returns**: `DeleteConnectPeerResponse`
- **Result**: `Task<ApiResult<DeleteConnectPeerResponse, DeleteConnectPeerError>> DeleteConnectPeerAsResult(DeleteConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectPeerRequest` | `src/AmazonCloudWan/Requests/ConnectPeers/DeleteConnectPeerRequest.cs` |
| `DeleteConnectPeerResponse` | `src/AmazonCloudWan/Models/DeleteConnectPeerResponse.cs` |
| `DeleteConnectPeerError` | `src/AmazonCloudWan/Errors/DeleteConnectPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectPeer(GetConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectPeerId`
- **Returns**: `GetConnectPeerResponse`
- **Result**: `Task<ApiResult<GetConnectPeerResponse, GetConnectPeerError>> GetConnectPeerAsResult(GetConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectPeerRequest` | `src/AmazonCloudWan/Requests/ConnectPeers/GetConnectPeerRequest.cs` |
| `GetConnectPeerResponse` | `src/AmazonCloudWan/Models/GetConnectPeerResponse.cs` |
| `GetConnectPeerError` | `src/AmazonCloudWan/Errors/GetConnectPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListConnectPeers

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectPeers(ListConnectPeersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `coreNetworkId` ← `CoreNetworkId`, `connectAttachmentId` ← `ConnectAttachmentId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListConnectPeersResponse`
- **Result**: `Task<ApiResult<ListConnectPeersResponse, ListConnectPeersError>> ListConnectPeersAsResult(ListConnectPeersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectPeersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectPeersRequest` | `src/AmazonCloudWan/Requests/ConnectPeers/ListConnectPeersRequest.cs` |
| `ListConnectPeersResponse` | `src/AmazonCloudWan/Models/ListConnectPeersResponse.cs` |
| `ListConnectPeersError` | `src/AmazonCloudWan/Errors/ListConnectPeersError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

