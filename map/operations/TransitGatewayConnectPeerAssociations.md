<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayConnectPeerAssociations — operations

Accessor: `client.TransitGatewayConnectPeerAssociations` · Source: `src/AmazonCloudWan/Api/TransitGatewayConnectPeerAssociations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateTransitGatewayConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateTransitGatewayConnectPeer(AssociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `AssociateTransitGatewayConnectPeerResponse`
- **Result**: `Task<ApiResult<AssociateTransitGatewayConnectPeerResponse, AssociateTransitGatewayConnectPeerError>> AssociateTransitGatewayConnectPeerAsResult(AssociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateTransitGatewayConnectPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateTransitGatewayConnectPeerRequest` | `src/AmazonCloudWan/Requests/TransitGatewayConnectPeerAssociations/AssociateTransitGatewayConnectPeerRequest.cs` |
| `GlobalNetworksTransitGatewayConnectPeerAssociationsRequest` | `src/AmazonCloudWan/Models/GlobalNetworksTransitGatewayConnectPeerAssociationsRequest.cs` |
| `AssociateTransitGatewayConnectPeerResponse` | `src/AmazonCloudWan/Models/AssociateTransitGatewayConnectPeerResponse.cs` |
| `AssociateTransitGatewayConnectPeerError` | `src/AmazonCloudWan/Errors/AssociateTransitGatewayConnectPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DisassociateTransitGatewayConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateTransitGatewayConnectPeer(DisassociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `TransitGatewayConnectPeerArn`
- **Returns**: `DisassociateTransitGatewayConnectPeerResponse`
- **Result**: `Task<ApiResult<DisassociateTransitGatewayConnectPeerResponse, DisassociateTransitGatewayConnectPeerError>> DisassociateTransitGatewayConnectPeerAsResult(DisassociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateTransitGatewayConnectPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateTransitGatewayConnectPeerRequest` | `src/AmazonCloudWan/Requests/TransitGatewayConnectPeerAssociations/DisassociateTransitGatewayConnectPeerRequest.cs` |
| `DisassociateTransitGatewayConnectPeerResponse` | `src/AmazonCloudWan/Models/DisassociateTransitGatewayConnectPeerResponse.cs` |
| `DisassociateTransitGatewayConnectPeerError` | `src/AmazonCloudWan/Errors/DisassociateTransitGatewayConnectPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetTransitGatewayConnectPeerAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `GetTransitGatewayConnectPeerAssociations(GetTransitGatewayConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `transitGatewayConnectPeerArns` ← `TransitGatewayConnectPeerArns`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetTransitGatewayConnectPeerAssociationsResponse`
- **Result**: `Task<ApiResult<GetTransitGatewayConnectPeerAssociationsResponse, GetTransitGatewayConnectPeerAssociationsError>> GetTransitGatewayConnectPeerAssociationsAsResult(GetTransitGatewayConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTransitGatewayConnectPeerAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTransitGatewayConnectPeerAssociationsRequest` | `src/AmazonCloudWan/Requests/TransitGatewayConnectPeerAssociations/GetTransitGatewayConnectPeerAssociationsRequest.cs` |
| `GetTransitGatewayConnectPeerAssociationsResponse` | `src/AmazonCloudWan/Models/GetTransitGatewayConnectPeerAssociationsResponse.cs` |
| `GetTransitGatewayConnectPeerAssociationsError` | `src/AmazonCloudWan/Errors/GetTransitGatewayConnectPeerAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

