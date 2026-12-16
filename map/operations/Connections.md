<!-- Generated file — do not edit; regenerated with the SDK. -->

# Connections — operations

Accessor: `client.Connections` · Source: `src/AmazonCloudWan/Api/Connections.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnection(CreateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `CreateConnectionResponse`
- **Result**: `Task<ApiResult<CreateConnectionResponse, CreateConnectionError>> CreateConnectionAsResult(CreateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectionRequest` | `src/AmazonCloudWan/Requests/Connections/CreateConnectionRequest.cs` |
| `GlobalNetworksConnectionsRequest` | `src/AmazonCloudWan/Models/GlobalNetworksConnectionsRequest.cs` |
| `CreateConnectionResponse` | `src/AmazonCloudWan/Models/CreateConnectionResponse.cs` |
| `CreateConnectionError` | `src/AmazonCloudWan/Errors/CreateConnectionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `ConnectionId`
- **Returns**: `DeleteConnectionResponse`
- **Result**: `Task<ApiResult<DeleteConnectionResponse, DeleteConnectionError>> DeleteConnectionAsResult(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectionRequest` | `src/AmazonCloudWan/Requests/Connections/DeleteConnectionRequest.cs` |
| `DeleteConnectionResponse` | `src/AmazonCloudWan/Models/DeleteConnectionResponse.cs` |
| `DeleteConnectionError` | `src/AmazonCloudWan/Errors/DeleteConnectionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetConnections

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnections(GetConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `connectionIds` ← `ConnectionIds`, `deviceId` ← `DeviceId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetConnectionsResponse`
- **Result**: `Task<ApiResult<GetConnectionsResponse, GetConnectionsError>> GetConnectionsAsResult(GetConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectionsRequest` | `src/AmazonCloudWan/Requests/Connections/GetConnectionsRequest.cs` |
| `GetConnectionsResponse` | `src/AmazonCloudWan/Models/GetConnectionsResponse.cs` |
| `GetConnectionsError` | `src/AmazonCloudWan/Errors/GetConnectionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateConnection

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnection(UpdateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `ConnectionId`
- **Returns**: `UpdateConnectionResponse`
- **Result**: `Task<ApiResult<UpdateConnectionResponse, UpdateConnectionError>> UpdateConnectionAsResult(UpdateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectionRequest` | `src/AmazonCloudWan/Requests/Connections/UpdateConnectionRequest.cs` |
| `GlobalNetworksConnectionsRequestUpdateConnection` | `src/AmazonCloudWan/Models/GlobalNetworksConnectionsRequestUpdateConnection.cs` |
| `UpdateConnectionResponse` | `src/AmazonCloudWan/Models/UpdateConnectionResponse.cs` |
| `UpdateConnectionError` | `src/AmazonCloudWan/Errors/UpdateConnectionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

