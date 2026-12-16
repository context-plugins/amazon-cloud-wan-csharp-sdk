<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConnectPeerAssociations — operations

Accessor: `client.ConnectPeerAssociations` · Source: `src/AmazonCloudWan/Api/ConnectPeerAssociations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateConnectPeer(AssociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `AssociateConnectPeerResponse`
- **Result**: `Task<ApiResult<AssociateConnectPeerResponse, AssociateConnectPeerError>> AssociateConnectPeerAsResult(AssociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateConnectPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateConnectPeerRequest` | `src/AmazonCloudWan/Requests/ConnectPeerAssociations/AssociateConnectPeerRequest.cs` |
| `GlobalNetworksConnectPeerAssociationsRequest` | `src/AmazonCloudWan/Models/GlobalNetworksConnectPeerAssociationsRequest.cs` |
| `AssociateConnectPeerResponse` | `src/AmazonCloudWan/Models/AssociateConnectPeerResponse.cs` |
| `AssociateConnectPeerError` | `src/AmazonCloudWan/Errors/AssociateConnectPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DisassociateConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateConnectPeer(DisassociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `ConnectPeerId`
- **Returns**: `DisassociateConnectPeerResponse`
- **Result**: `Task<ApiResult<DisassociateConnectPeerResponse, DisassociateConnectPeerError>> DisassociateConnectPeerAsResult(DisassociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateConnectPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateConnectPeerRequest` | `src/AmazonCloudWan/Requests/ConnectPeerAssociations/DisassociateConnectPeerRequest.cs` |
| `DisassociateConnectPeerResponse` | `src/AmazonCloudWan/Models/DisassociateConnectPeerResponse.cs` |
| `DisassociateConnectPeerError` | `src/AmazonCloudWan/Errors/DisassociateConnectPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetConnectPeerAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectPeerAssociations(GetConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `connectPeerIds` ← `ConnectPeerIds`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetConnectPeerAssociationsResponse`
- **Result**: `Task<ApiResult<GetConnectPeerAssociationsResponse, GetConnectPeerAssociationsError>> GetConnectPeerAssociationsAsResult(GetConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectPeerAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectPeerAssociationsRequest` | `src/AmazonCloudWan/Requests/ConnectPeerAssociations/GetConnectPeerAssociationsRequest.cs` |
| `GetConnectPeerAssociationsResponse` | `src/AmazonCloudWan/Models/GetConnectPeerAssociationsResponse.cs` |
| `GetConnectPeerAssociationsError` | `src/AmazonCloudWan/Errors/GetConnectPeerAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

