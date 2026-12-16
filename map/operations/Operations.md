<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloudWan/Api/Operations.cs` · 40 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptAttachment(AcceptAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `AcceptAttachmentResponse`
- **Result**: `Task<ApiResult<AcceptAttachmentResponse, AcceptAttachmentError>> AcceptAttachmentAsResult(AcceptAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/AcceptAttachmentRequest.cs` |
| `AcceptAttachmentResponse` | `src/AmazonCloudWan/Models/AcceptAttachmentResponse.cs` |
| `AcceptAttachmentError` | `src/AmazonCloudWan/Errors/AcceptAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### CreateConnectAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnectAttachment(CreateConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConnectAttachmentResponse`
- **Result**: `Task<ApiResult<CreateConnectAttachmentResponse, CreateConnectAttachmentError>> CreateConnectAttachmentAsResult(CreateConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/CreateConnectAttachmentRequest.cs` |
| `ConnectAttachmentsRequest` | `src/AmazonCloudWan/Models/ConnectAttachmentsRequest.cs` |
| `CreateConnectAttachmentResponse` | `src/AmazonCloudWan/Models/CreateConnectAttachmentResponse.cs` |
| `CreateConnectAttachmentError` | `src/AmazonCloudWan/Errors/CreateConnectAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### CreateCoreNetworkPrefixListAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCoreNetworkPrefixListAssociation(CreateCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCoreNetworkPrefixListAssociationResponse`
- **Result**: `Task<ApiResult<CreateCoreNetworkPrefixListAssociationResponse, CreateCoreNetworkPrefixListAssociationError>> CreateCoreNetworkPrefixListAssociationAsResult(CreateCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCoreNetworkPrefixListAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCoreNetworkPrefixListAssociationRequest` | `src/AmazonCloudWan/Requests/Operations/CreateCoreNetworkPrefixListAssociationRequest.cs` |
| `PrefixListRequest` | `src/AmazonCloudWan/Models/PrefixListRequest.cs` |
| `CreateCoreNetworkPrefixListAssociationResponse` | `src/AmazonCloudWan/Models/CreateCoreNetworkPrefixListAssociationResponse.cs` |
| `CreateCoreNetworkPrefixListAssociationError` | `src/AmazonCloudWan/Errors/CreateCoreNetworkPrefixListAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### CreateSiteToSiteVpnAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSiteToSiteVpnAttachment(CreateSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSiteToSiteVpnAttachmentResponse`
- **Result**: `Task<ApiResult<CreateSiteToSiteVpnAttachmentResponse, CreateSiteToSiteVpnAttachmentError>> CreateSiteToSiteVpnAttachmentAsResult(CreateSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSiteToSiteVpnAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSiteToSiteVpnAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/CreateSiteToSiteVpnAttachmentRequest.cs` |
| `SiteToSiteVpnAttachmentsRequest` | `src/AmazonCloudWan/Models/SiteToSiteVpnAttachmentsRequest.cs` |
| `CreateSiteToSiteVpnAttachmentResponse` | `src/AmazonCloudWan/Models/CreateSiteToSiteVpnAttachmentResponse.cs` |
| `CreateSiteToSiteVpnAttachmentError` | `src/AmazonCloudWan/Errors/CreateSiteToSiteVpnAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### CreateTransitGatewayPeering

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGatewayPeering(CreateTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateTransitGatewayPeeringResponse`
- **Result**: `Task<ApiResult<CreateTransitGatewayPeeringResponse, CreateTransitGatewayPeeringError>> CreateTransitGatewayPeeringAsResult(CreateTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTransitGatewayPeeringError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTransitGatewayPeeringRequest` | `src/AmazonCloudWan/Requests/Operations/CreateTransitGatewayPeeringRequest.cs` |
| `TransitGatewayPeeringsRequest` | `src/AmazonCloudWan/Models/TransitGatewayPeeringsRequest.cs` |
| `CreateTransitGatewayPeeringResponse` | `src/AmazonCloudWan/Models/CreateTransitGatewayPeeringResponse.cs` |
| `CreateTransitGatewayPeeringError` | `src/AmazonCloudWan/Errors/CreateTransitGatewayPeeringError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### CreateTransitGatewayRouteTableAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGatewayRouteTableAttachment(CreateTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateTransitGatewayRouteTableAttachmentResponse`
- **Result**: `Task<ApiResult<CreateTransitGatewayRouteTableAttachmentResponse, CreateTransitGatewayRouteTableAttachmentError>> CreateTransitGatewayRouteTableAttachmentAsResult(CreateTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTransitGatewayRouteTableAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTransitGatewayRouteTableAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/CreateTransitGatewayRouteTableAttachmentRequest.cs` |
| `TransitGatewayRouteTableAttachmentsRequest` | `src/AmazonCloudWan/Models/TransitGatewayRouteTableAttachmentsRequest.cs` |
| `CreateTransitGatewayRouteTableAttachmentResponse` | `src/AmazonCloudWan/Models/CreateTransitGatewayRouteTableAttachmentResponse.cs` |
| `CreateTransitGatewayRouteTableAttachmentError` | `src/AmazonCloudWan/Errors/CreateTransitGatewayRouteTableAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAttachment(DeleteAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `DeleteAttachmentResponse`
- **Result**: `Task<ApiResult<DeleteAttachmentResponse, DeleteAttachmentError>> DeleteAttachmentAsResult(DeleteAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/DeleteAttachmentRequest.cs` |
| `DeleteAttachmentResponse` | `src/AmazonCloudWan/Models/DeleteAttachmentResponse.cs` |
| `DeleteAttachmentError` | `src/AmazonCloudWan/Errors/DeleteAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteCoreNetworkPolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCoreNetworkPolicyVersion(DeleteCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`, `PolicyVersionId`
- **Returns**: `DeleteCoreNetworkPolicyVersionResponse`
- **Result**: `Task<ApiResult<DeleteCoreNetworkPolicyVersionResponse, DeleteCoreNetworkPolicyVersionError>> DeleteCoreNetworkPolicyVersionAsResult(DeleteCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCoreNetworkPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCoreNetworkPolicyVersionRequest` | `src/AmazonCloudWan/Requests/Operations/DeleteCoreNetworkPolicyVersionRequest.cs` |
| `DeleteCoreNetworkPolicyVersionResponse` | `src/AmazonCloudWan/Models/DeleteCoreNetworkPolicyVersionResponse.cs` |
| `DeleteCoreNetworkPolicyVersionError` | `src/AmazonCloudWan/Errors/DeleteCoreNetworkPolicyVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeletePeering

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePeering(DeletePeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PeeringId`
- **Returns**: `DeletePeeringResponse`
- **Result**: `Task<ApiResult<DeletePeeringResponse, DeletePeeringError>> DeletePeeringAsResult(DeletePeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePeeringError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePeeringRequest` | `src/AmazonCloudWan/Requests/Operations/DeletePeeringRequest.cs` |
| `DeletePeeringResponse` | `src/AmazonCloudWan/Models/DeletePeeringResponse.cs` |
| `DeletePeeringError` | `src/AmazonCloudWan/Errors/DeletePeeringError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ExecuteCoreNetworkChangeSet

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteCoreNetworkChangeSet(ExecuteCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`, `PolicyVersionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ExecuteCoreNetworkChangeSetError>> ExecuteCoreNetworkChangeSetAsResult(ExecuteCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteCoreNetworkChangeSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteCoreNetworkChangeSetRequest` | `src/AmazonCloudWan/Requests/Operations/ExecuteCoreNetworkChangeSetRequest.cs` |
| `ExecuteCoreNetworkChangeSetError` | `src/AmazonCloudWan/Errors/ExecuteCoreNetworkChangeSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetConnectAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectAttachment(GetConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `GetConnectAttachmentResponse`
- **Result**: `Task<ApiResult<GetConnectAttachmentResponse, GetConnectAttachmentError>> GetConnectAttachmentAsResult(GetConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/GetConnectAttachmentRequest.cs` |
| `GetConnectAttachmentResponse` | `src/AmazonCloudWan/Models/GetConnectAttachmentResponse.cs` |
| `GetConnectAttachmentError` | `src/AmazonCloudWan/Errors/GetConnectAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetCoreNetworkChangeEvents

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoreNetworkChangeEvents(GetCoreNetworkChangeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`, `PolicyVersionId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetCoreNetworkChangeEventsResponse`
- **Result**: `Task<ApiResult<GetCoreNetworkChangeEventsResponse, GetCoreNetworkChangeEventsError>> GetCoreNetworkChangeEventsAsResult(GetCoreNetworkChangeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoreNetworkChangeEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoreNetworkChangeEventsRequest` | `src/AmazonCloudWan/Requests/Operations/GetCoreNetworkChangeEventsRequest.cs` |
| `GetCoreNetworkChangeEventsResponse` | `src/AmazonCloudWan/Models/GetCoreNetworkChangeEventsResponse.cs` |
| `GetCoreNetworkChangeEventsError` | `src/AmazonCloudWan/Errors/GetCoreNetworkChangeEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetCoreNetworkChangeSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoreNetworkChangeSet(GetCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`, `PolicyVersionId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetCoreNetworkChangeSetResponse`
- **Result**: `Task<ApiResult<GetCoreNetworkChangeSetResponse, GetCoreNetworkChangeSetError>> GetCoreNetworkChangeSetAsResult(GetCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoreNetworkChangeSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoreNetworkChangeSetRequest` | `src/AmazonCloudWan/Requests/Operations/GetCoreNetworkChangeSetRequest.cs` |
| `GetCoreNetworkChangeSetResponse` | `src/AmazonCloudWan/Models/GetCoreNetworkChangeSetResponse.cs` |
| `GetCoreNetworkChangeSetError` | `src/AmazonCloudWan/Errors/GetCoreNetworkChangeSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetCoreNetworkPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoreNetworkPolicy(GetCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Query params (wire ← C#)**: `policyVersionId` ← `PolicyVersionId`, `alias` ← `Alias`
- **Returns**: `GetCoreNetworkPolicyResponse`
- **Result**: `Task<ApiResult<GetCoreNetworkPolicyResponse, GetCoreNetworkPolicyError>> GetCoreNetworkPolicyAsResult(GetCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoreNetworkPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoreNetworkPolicyRequest` | `src/AmazonCloudWan/Requests/Operations/GetCoreNetworkPolicyRequest.cs` |
| `AliasGetCoreNetworkPolicy` | `src/AmazonCloudWan/Models/Enums/AliasGetCoreNetworkPolicy.cs` |
| `GetCoreNetworkPolicyResponse` | `src/AmazonCloudWan/Models/GetCoreNetworkPolicyResponse.cs` |
| `GetCoreNetworkPolicyError` | `src/AmazonCloudWan/Errors/GetCoreNetworkPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetNetworkResourceCounts

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkResourceCounts(GetNetworkResourceCountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetNetworkResourceCountsResponse`
- **Result**: `Task<ApiResult<GetNetworkResourceCountsResponse, GetNetworkResourceCountsError>> GetNetworkResourceCountsAsResult(GetNetworkResourceCountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkResourceCountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkResourceCountsRequest` | `src/AmazonCloudWan/Requests/Operations/GetNetworkResourceCountsRequest.cs` |
| `GetNetworkResourceCountsResponse` | `src/AmazonCloudWan/Models/GetNetworkResourceCountsResponse.cs` |
| `GetNetworkResourceCountsError` | `src/AmazonCloudWan/Errors/GetNetworkResourceCountsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetNetworkResourceRelationships

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkResourceRelationships(GetNetworkResourceRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `coreNetworkId` ← `CoreNetworkId`, `registeredGatewayArn` ← `RegisteredGatewayArn`, `awsRegion` ← `AwsRegion`, `accountId` ← `AccountId`, `resourceType` ← `ResourceType`, `resourceArn` ← `ResourceArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetNetworkResourceRelationshipsResponse`
- **Result**: `Task<ApiResult<GetNetworkResourceRelationshipsResponse, GetNetworkResourceRelationshipsError>> GetNetworkResourceRelationshipsAsResult(GetNetworkResourceRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkResourceRelationshipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkResourceRelationshipsRequest` | `src/AmazonCloudWan/Requests/Operations/GetNetworkResourceRelationshipsRequest.cs` |
| `GetNetworkResourceRelationshipsResponse` | `src/AmazonCloudWan/Models/GetNetworkResourceRelationshipsResponse.cs` |
| `GetNetworkResourceRelationshipsError` | `src/AmazonCloudWan/Errors/GetNetworkResourceRelationshipsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetNetworkResources

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkResources(GetNetworkResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `coreNetworkId` ← `CoreNetworkId`, `registeredGatewayArn` ← `RegisteredGatewayArn`, `awsRegion` ← `AwsRegion`, `accountId` ← `AccountId`, `resourceType` ← `ResourceType`, `resourceArn` ← `ResourceArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetNetworkResourcesResponse`
- **Result**: `Task<ApiResult<GetNetworkResourcesResponse, GetNetworkResourcesError>> GetNetworkResourcesAsResult(GetNetworkResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkResourcesRequest` | `src/AmazonCloudWan/Requests/Operations/GetNetworkResourcesRequest.cs` |
| `GetNetworkResourcesResponse` | `src/AmazonCloudWan/Models/GetNetworkResourcesResponse.cs` |
| `GetNetworkResourcesError` | `src/AmazonCloudWan/Errors/GetNetworkResourcesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetNetworkRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkRoutes(GetNetworkRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `GetNetworkRoutesResponse`
- **Result**: `Task<ApiResult<GetNetworkRoutesResponse, GetNetworkRoutesError>> GetNetworkRoutesAsResult(GetNetworkRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkRoutesRequest` | `src/AmazonCloudWan/Requests/Operations/GetNetworkRoutesRequest.cs` |
| `GlobalNetworksNetworkRoutesRequest` | `src/AmazonCloudWan/Models/GlobalNetworksNetworkRoutesRequest.cs` |
| `GetNetworkRoutesResponse` | `src/AmazonCloudWan/Models/GetNetworkRoutesResponse.cs` |
| `GetNetworkRoutesError` | `src/AmazonCloudWan/Errors/GetNetworkRoutesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetNetworkTelemetry

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkTelemetry(GetNetworkTelemetryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `coreNetworkId` ← `CoreNetworkId`, `registeredGatewayArn` ← `RegisteredGatewayArn`, `awsRegion` ← `AwsRegion`, `accountId` ← `AccountId`, `resourceType` ← `ResourceType`, `resourceArn` ← `ResourceArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetNetworkTelemetryResponse`
- **Result**: `Task<ApiResult<GetNetworkTelemetryResponse, GetNetworkTelemetryError>> GetNetworkTelemetryAsResult(GetNetworkTelemetryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkTelemetryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkTelemetryRequest` | `src/AmazonCloudWan/Requests/Operations/GetNetworkTelemetryRequest.cs` |
| `GetNetworkTelemetryResponse` | `src/AmazonCloudWan/Models/GetNetworkTelemetryResponse.cs` |
| `GetNetworkTelemetryError` | `src/AmazonCloudWan/Errors/GetNetworkTelemetryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetRouteAnalysis

- **Auth**: `options.Sigv4`
- **Signature**: `GetRouteAnalysis(GetRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `RouteAnalysisId`
- **Returns**: `GetRouteAnalysisResponse`
- **Result**: `Task<ApiResult<GetRouteAnalysisResponse, GetRouteAnalysisError>> GetRouteAnalysisAsResult(GetRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRouteAnalysisError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRouteAnalysisRequest` | `src/AmazonCloudWan/Requests/Operations/GetRouteAnalysisRequest.cs` |
| `GetRouteAnalysisResponse` | `src/AmazonCloudWan/Models/GetRouteAnalysisResponse.cs` |
| `GetRouteAnalysisError` | `src/AmazonCloudWan/Errors/GetRouteAnalysisError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetSiteToSiteVpnAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `GetSiteToSiteVpnAttachment(GetSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `GetSiteToSiteVpnAttachmentResponse`
- **Result**: `Task<ApiResult<GetSiteToSiteVpnAttachmentResponse, GetSiteToSiteVpnAttachmentError>> GetSiteToSiteVpnAttachmentAsResult(GetSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSiteToSiteVpnAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSiteToSiteVpnAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/GetSiteToSiteVpnAttachmentRequest.cs` |
| `GetSiteToSiteVpnAttachmentResponse` | `src/AmazonCloudWan/Models/GetSiteToSiteVpnAttachmentResponse.cs` |
| `GetSiteToSiteVpnAttachmentError` | `src/AmazonCloudWan/Errors/GetSiteToSiteVpnAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetTransitGatewayPeering

- **Auth**: `options.Sigv4`
- **Signature**: `GetTransitGatewayPeering(GetTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PeeringId`
- **Returns**: `GetTransitGatewayPeeringResponse`
- **Result**: `Task<ApiResult<GetTransitGatewayPeeringResponse, GetTransitGatewayPeeringError>> GetTransitGatewayPeeringAsResult(GetTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTransitGatewayPeeringError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTransitGatewayPeeringRequest` | `src/AmazonCloudWan/Requests/Operations/GetTransitGatewayPeeringRequest.cs` |
| `GetTransitGatewayPeeringResponse` | `src/AmazonCloudWan/Models/GetTransitGatewayPeeringResponse.cs` |
| `GetTransitGatewayPeeringError` | `src/AmazonCloudWan/Errors/GetTransitGatewayPeeringError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetTransitGatewayRouteTableAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `GetTransitGatewayRouteTableAttachment(GetTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `GetTransitGatewayRouteTableAttachmentResponse`
- **Result**: `Task<ApiResult<GetTransitGatewayRouteTableAttachmentResponse, GetTransitGatewayRouteTableAttachmentError>> GetTransitGatewayRouteTableAttachmentAsResult(GetTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTransitGatewayRouteTableAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTransitGatewayRouteTableAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/GetTransitGatewayRouteTableAttachmentRequest.cs` |
| `GetTransitGatewayRouteTableAttachmentResponse` | `src/AmazonCloudWan/Models/GetTransitGatewayRouteTableAttachmentResponse.cs` |
| `GetTransitGatewayRouteTableAttachmentError` | `src/AmazonCloudWan/Errors/GetTransitGatewayRouteTableAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListAttachmentNatConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachmentNatConfigurations(ListAttachmentNatConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAttachmentNatConfigurationsResponse`
- **Result**: `Task<ApiResult<ListAttachmentNatConfigurationsResponse, ListAttachmentNatConfigurationsError>> ListAttachmentNatConfigurationsAsResult(ListAttachmentNatConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachmentNatConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachmentNatConfigurationsRequest` | `src/AmazonCloudWan/Requests/Operations/ListAttachmentNatConfigurationsRequest.cs` |
| `NatConfigurationsRequest` | `src/AmazonCloudWan/Models/NatConfigurationsRequest.cs` |
| `ListAttachmentNatConfigurationsResponse` | `src/AmazonCloudWan/Models/ListAttachmentNatConfigurationsResponse.cs` |
| `ListAttachmentNatConfigurationsError` | `src/AmazonCloudWan/Errors/ListAttachmentNatConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListAttachmentRoutingPolicyAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachmentRoutingPolicyAssociations(ListAttachmentRoutingPolicyAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Query params (wire ← C#)**: `attachmentId` ← `AttachmentId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAttachmentRoutingPolicyAssociationsResponse`
- **Result**: `Task<ApiResult<ListAttachmentRoutingPolicyAssociationsResponse, ListAttachmentRoutingPolicyAssociationsError>> ListAttachmentRoutingPolicyAssociationsAsResult(ListAttachmentRoutingPolicyAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachmentRoutingPolicyAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachmentRoutingPolicyAssociationsRequest` | `src/AmazonCloudWan/Requests/Operations/ListAttachmentRoutingPolicyAssociationsRequest.cs` |
| `ListAttachmentRoutingPolicyAssociationsResponse` | `src/AmazonCloudWan/Models/ListAttachmentRoutingPolicyAssociationsResponse.cs` |
| `ListAttachmentRoutingPolicyAssociationsError` | `src/AmazonCloudWan/Errors/ListAttachmentRoutingPolicyAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListAttachments

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachments(ListAttachmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `coreNetworkId` ← `CoreNetworkId`, `attachmentType` ← `AttachmentType`, `edgeLocation` ← `EdgeLocation`, `state` ← `State`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAttachmentsResponse`
- **Result**: `Task<ApiResult<ListAttachmentsResponse, ListAttachmentsError>> ListAttachmentsAsResult(ListAttachmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachmentsRequest` | `src/AmazonCloudWan/Requests/Operations/ListAttachmentsRequest.cs` |
| `AttachmentTypeListAttachments` | `src/AmazonCloudWan/Models/Enums/AttachmentTypeListAttachments.cs` |
| `StateListAttachments` | `src/AmazonCloudWan/Models/Enums/StateListAttachments.cs` |
| `ListAttachmentsResponse` | `src/AmazonCloudWan/Models/ListAttachmentsResponse.cs` |
| `ListAttachmentsError` | `src/AmazonCloudWan/Errors/ListAttachmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListCoreNetworkPolicyVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoreNetworkPolicyVersions(ListCoreNetworkPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListCoreNetworkPolicyVersionsResponse`
- **Result**: `Task<ApiResult<ListCoreNetworkPolicyVersionsResponse, ListCoreNetworkPolicyVersionsError>> ListCoreNetworkPolicyVersionsAsResult(ListCoreNetworkPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoreNetworkPolicyVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoreNetworkPolicyVersionsRequest` | `src/AmazonCloudWan/Requests/Operations/ListCoreNetworkPolicyVersionsRequest.cs` |
| `ListCoreNetworkPolicyVersionsResponse` | `src/AmazonCloudWan/Models/ListCoreNetworkPolicyVersionsResponse.cs` |
| `ListCoreNetworkPolicyVersionsError` | `src/AmazonCloudWan/Errors/ListCoreNetworkPolicyVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListCoreNetworkPrefixListAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoreNetworkPrefixListAssociations(ListCoreNetworkPrefixListAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Query params (wire ← C#)**: `prefixListArn` ← `PrefixListArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListCoreNetworkPrefixListAssociationsResponse`
- **Result**: `Task<ApiResult<ListCoreNetworkPrefixListAssociationsResponse, ListCoreNetworkPrefixListAssociationsError>> ListCoreNetworkPrefixListAssociationsAsResult(ListCoreNetworkPrefixListAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoreNetworkPrefixListAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoreNetworkPrefixListAssociationsRequest` | `src/AmazonCloudWan/Requests/Operations/ListCoreNetworkPrefixListAssociationsRequest.cs` |
| `ListCoreNetworkPrefixListAssociationsResponse` | `src/AmazonCloudWan/Models/ListCoreNetworkPrefixListAssociationsResponse.cs` |
| `ListCoreNetworkPrefixListAssociationsError` | `src/AmazonCloudWan/Errors/ListCoreNetworkPrefixListAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListCoreNetworkRoutingInformation

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoreNetworkRoutingInformation(ListCoreNetworkRoutingInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListCoreNetworkRoutingInformationResponse`
- **Result**: `Task<ApiResult<ListCoreNetworkRoutingInformationResponse, ListCoreNetworkRoutingInformationError>> ListCoreNetworkRoutingInformationAsResult(ListCoreNetworkRoutingInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoreNetworkRoutingInformationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoreNetworkRoutingInformationRequest` | `src/AmazonCloudWan/Requests/Operations/ListCoreNetworkRoutingInformationRequest.cs` |
| `CoreNetworksCoreNetworkRoutingInformationRequest` | `src/AmazonCloudWan/Models/CoreNetworksCoreNetworkRoutingInformationRequest.cs` |
| `ListCoreNetworkRoutingInformationResponse` | `src/AmazonCloudWan/Models/ListCoreNetworkRoutingInformationResponse.cs` |
| `ListCoreNetworkRoutingInformationError` | `src/AmazonCloudWan/Errors/ListCoreNetworkRoutingInformationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListOrganizationServiceAccessStatus

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrganizationServiceAccessStatus(ListOrganizationServiceAccessStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListOrganizationServiceAccessStatusResponse`
- **Result**: `Task<ApiResult<ListOrganizationServiceAccessStatusResponse, RawError>> ListOrganizationServiceAccessStatusAsResult(ListOrganizationServiceAccessStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListOrganizationServiceAccessStatusRequest` | `src/AmazonCloudWan/Requests/Operations/ListOrganizationServiceAccessStatusRequest.cs` |
| `ListOrganizationServiceAccessStatusResponse` | `src/AmazonCloudWan/Models/ListOrganizationServiceAccessStatusResponse.cs` |

### ListPeerings

- **Auth**: `options.Sigv4`
- **Signature**: `ListPeerings(ListPeeringsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `coreNetworkId` ← `CoreNetworkId`, `peeringType` ← `PeeringType`, `edgeLocation` ← `EdgeLocation`, `state` ← `State`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPeeringsResponse`
- **Result**: `Task<ApiResult<ListPeeringsResponse, ListPeeringsError>> ListPeeringsAsResult(ListPeeringsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPeeringsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPeeringsRequest` | `src/AmazonCloudWan/Requests/Operations/ListPeeringsRequest.cs` |
| `PeeringTypeListPeerings` | `src/AmazonCloudWan/Models/Enums/PeeringTypeListPeerings.cs` |
| `StateListPeerings` | `src/AmazonCloudWan/Models/Enums/StateListPeerings.cs` |
| `ListPeeringsResponse` | `src/AmazonCloudWan/Models/ListPeeringsResponse.cs` |
| `ListPeeringsError` | `src/AmazonCloudWan/Errors/ListPeeringsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### PutAttachmentRoutingPolicyLabel

- **Auth**: `options.Sigv4`
- **Signature**: `PutAttachmentRoutingPolicyLabel(PutAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutAttachmentRoutingPolicyLabelResponse`
- **Result**: `Task<ApiResult<PutAttachmentRoutingPolicyLabelResponse, PutAttachmentRoutingPolicyLabelError>> PutAttachmentRoutingPolicyLabelAsResult(PutAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAttachmentRoutingPolicyLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAttachmentRoutingPolicyLabelRequest` | `src/AmazonCloudWan/Requests/Operations/PutAttachmentRoutingPolicyLabelRequest.cs` |
| `RoutingPolicyLabelRequest` | `src/AmazonCloudWan/Models/RoutingPolicyLabelRequest.cs` |
| `PutAttachmentRoutingPolicyLabelResponse` | `src/AmazonCloudWan/Models/PutAttachmentRoutingPolicyLabelResponse.cs` |
| `PutAttachmentRoutingPolicyLabelError` | `src/AmazonCloudWan/Errors/PutAttachmentRoutingPolicyLabelError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### PutCoreNetworkPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutCoreNetworkPolicy(PutCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Returns**: `PutCoreNetworkPolicyResponse`
- **Result**: `Task<ApiResult<PutCoreNetworkPolicyResponse, PutCoreNetworkPolicyError>> PutCoreNetworkPolicyAsResult(PutCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutCoreNetworkPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetCoreNetworkPolicyException([NotNullWhen(true)] out CoreNetworkPolicyException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCoreNetworkPolicyRequest` | `src/AmazonCloudWan/Requests/Operations/PutCoreNetworkPolicyRequest.cs` |
| `CoreNetworksCoreNetworkPolicyRequest` | `src/AmazonCloudWan/Models/CoreNetworksCoreNetworkPolicyRequest.cs` |
| `PutCoreNetworkPolicyResponse` | `src/AmazonCloudWan/Models/PutCoreNetworkPolicyResponse.cs` |
| `PutCoreNetworkPolicyError` | `src/AmazonCloudWan/Errors/PutCoreNetworkPolicyError.cs` |
| `CoreNetworkPolicyException` | `src/AmazonCloudWan/Models/CoreNetworkPolicyException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### RejectAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `RejectAttachment(RejectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `RejectAttachmentResponse`
- **Result**: `Task<ApiResult<RejectAttachmentResponse, RejectAttachmentError>> RejectAttachmentAsResult(RejectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RejectAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectAttachmentRequest` | `src/AmazonCloudWan/Requests/Operations/RejectAttachmentRequest.cs` |
| `RejectAttachmentResponse` | `src/AmazonCloudWan/Models/RejectAttachmentResponse.cs` |
| `RejectAttachmentError` | `src/AmazonCloudWan/Errors/RejectAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### RemoveAttachmentRoutingPolicyLabel

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveAttachmentRoutingPolicyLabel(RemoveAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`, `AttachmentId`
- **Returns**: `RemoveAttachmentRoutingPolicyLabelResponse`
- **Result**: `Task<ApiResult<RemoveAttachmentRoutingPolicyLabelResponse, RemoveAttachmentRoutingPolicyLabelError>> RemoveAttachmentRoutingPolicyLabelAsResult(RemoveAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveAttachmentRoutingPolicyLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveAttachmentRoutingPolicyLabelRequest` | `src/AmazonCloudWan/Requests/Operations/RemoveAttachmentRoutingPolicyLabelRequest.cs` |
| `RemoveAttachmentRoutingPolicyLabelResponse` | `src/AmazonCloudWan/Models/RemoveAttachmentRoutingPolicyLabelResponse.cs` |
| `RemoveAttachmentRoutingPolicyLabelError` | `src/AmazonCloudWan/Errors/RemoveAttachmentRoutingPolicyLabelError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### RestoreCoreNetworkPolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreCoreNetworkPolicyVersion(RestoreCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`, `PolicyVersionId`
- **Returns**: `RestoreCoreNetworkPolicyVersionResponse`
- **Result**: `Task<ApiResult<RestoreCoreNetworkPolicyVersionResponse, RestoreCoreNetworkPolicyVersionError>> RestoreCoreNetworkPolicyVersionAsResult(RestoreCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreCoreNetworkPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreCoreNetworkPolicyVersionRequest` | `src/AmazonCloudWan/Requests/Operations/RestoreCoreNetworkPolicyVersionRequest.cs` |
| `RestoreCoreNetworkPolicyVersionResponse` | `src/AmazonCloudWan/Models/RestoreCoreNetworkPolicyVersionResponse.cs` |
| `RestoreCoreNetworkPolicyVersionError` | `src/AmazonCloudWan/Errors/RestoreCoreNetworkPolicyVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### StartOrganizationServiceAccessUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `StartOrganizationServiceAccessUpdate(StartOrganizationServiceAccessUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartOrganizationServiceAccessUpdateResponse`
- **Result**: `Task<ApiResult<StartOrganizationServiceAccessUpdateResponse, StartOrganizationServiceAccessUpdateError>> StartOrganizationServiceAccessUpdateAsResult(StartOrganizationServiceAccessUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartOrganizationServiceAccessUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOrganizationServiceAccessUpdateRequest` | `src/AmazonCloudWan/Requests/Operations/StartOrganizationServiceAccessUpdateRequest.cs` |
| `OrganizationsServiceAccessRequest` | `src/AmazonCloudWan/Models/OrganizationsServiceAccessRequest.cs` |
| `StartOrganizationServiceAccessUpdateResponse` | `src/AmazonCloudWan/Models/StartOrganizationServiceAccessUpdateResponse.cs` |
| `StartOrganizationServiceAccessUpdateError` | `src/AmazonCloudWan/Errors/StartOrganizationServiceAccessUpdateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### StartRouteAnalysis

- **Auth**: `options.Sigv4`
- **Signature**: `StartRouteAnalysis(StartRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `StartRouteAnalysisResponse`
- **Result**: `Task<ApiResult<StartRouteAnalysisResponse, StartRouteAnalysisError>> StartRouteAnalysisAsResult(StartRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartRouteAnalysisError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartRouteAnalysisRequest` | `src/AmazonCloudWan/Requests/Operations/StartRouteAnalysisRequest.cs` |
| `GlobalNetworksRouteAnalysesRequest` | `src/AmazonCloudWan/Models/GlobalNetworksRouteAnalysesRequest.cs` |
| `StartRouteAnalysisResponse` | `src/AmazonCloudWan/Models/StartRouteAnalysisResponse.cs` |
| `StartRouteAnalysisError` | `src/AmazonCloudWan/Errors/StartRouteAnalysisError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateAttachmentNatConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAttachmentNatConfiguration(UpdateAttachmentNatConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `UpdateAttachmentNatConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateAttachmentNatConfigurationResponse, UpdateAttachmentNatConfigurationError>> UpdateAttachmentNatConfigurationAsResult(UpdateAttachmentNatConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAttachmentNatConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAttachmentNatConfigurationRequest` | `src/AmazonCloudWan/Requests/Operations/UpdateAttachmentNatConfigurationRequest.cs` |
| `AttachmentsNatConfigurationRequest` | `src/AmazonCloudWan/Models/AttachmentsNatConfigurationRequest.cs` |
| `UpdateAttachmentNatConfigurationResponse` | `src/AmazonCloudWan/Models/UpdateAttachmentNatConfigurationResponse.cs` |
| `UpdateAttachmentNatConfigurationError` | `src/AmazonCloudWan/Errors/UpdateAttachmentNatConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateNetworkResourceMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNetworkResourceMetadata(UpdateNetworkResourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `ResourceArn`
- **Returns**: `UpdateNetworkResourceMetadataResponse`
- **Result**: `Task<ApiResult<UpdateNetworkResourceMetadataResponse, UpdateNetworkResourceMetadataError>> UpdateNetworkResourceMetadataAsResult(UpdateNetworkResourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNetworkResourceMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNetworkResourceMetadataRequest` | `src/AmazonCloudWan/Requests/Operations/UpdateNetworkResourceMetadataRequest.cs` |
| `GlobalNetworksNetworkResourcesMetadataRequest` | `src/AmazonCloudWan/Models/GlobalNetworksNetworkResourcesMetadataRequest.cs` |
| `UpdateNetworkResourceMetadataResponse` | `src/AmazonCloudWan/Models/UpdateNetworkResourceMetadataResponse.cs` |
| `UpdateNetworkResourceMetadataError` | `src/AmazonCloudWan/Errors/UpdateNetworkResourceMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

