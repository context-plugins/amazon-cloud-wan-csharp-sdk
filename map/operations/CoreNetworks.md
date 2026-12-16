<!-- Generated file — do not edit; regenerated with the SDK. -->

# CoreNetworks — operations

Accessor: `client.CoreNetworks` · Source: `src/AmazonCloudWan/Api/CoreNetworks.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCoreNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCoreNetwork(CreateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCoreNetworkResponse`
- **Result**: `Task<ApiResult<CreateCoreNetworkResponse, CreateCoreNetworkError>> CreateCoreNetworkAsResult(CreateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCoreNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetCoreNetworkPolicyException([NotNullWhen(true)] out CoreNetworkPolicyException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCoreNetworkRequest` | `src/AmazonCloudWan/Requests/CoreNetworks/CreateCoreNetworkRequest.cs` |
| `CoreNetworksRequest` | `src/AmazonCloudWan/Models/CoreNetworksRequest.cs` |
| `CreateCoreNetworkResponse` | `src/AmazonCloudWan/Models/CreateCoreNetworkResponse.cs` |
| `CreateCoreNetworkError` | `src/AmazonCloudWan/Errors/CreateCoreNetworkError.cs` |
| `CoreNetworkPolicyException` | `src/AmazonCloudWan/Models/CoreNetworkPolicyException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteCoreNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCoreNetwork(DeleteCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Returns**: `DeleteCoreNetworkResponse`
- **Result**: `Task<ApiResult<DeleteCoreNetworkResponse, DeleteCoreNetworkError>> DeleteCoreNetworkAsResult(DeleteCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCoreNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCoreNetworkRequest` | `src/AmazonCloudWan/Requests/CoreNetworks/DeleteCoreNetworkRequest.cs` |
| `DeleteCoreNetworkResponse` | `src/AmazonCloudWan/Models/DeleteCoreNetworkResponse.cs` |
| `DeleteCoreNetworkError` | `src/AmazonCloudWan/Errors/DeleteCoreNetworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteCoreNetworkPrefixListAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCoreNetworkPrefixListAssociation(DeleteCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`, `PrefixListArn`
- **Returns**: `DeleteCoreNetworkPrefixListAssociationResponse`
- **Result**: `Task<ApiResult<DeleteCoreNetworkPrefixListAssociationResponse, DeleteCoreNetworkPrefixListAssociationError>> DeleteCoreNetworkPrefixListAssociationAsResult(DeleteCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCoreNetworkPrefixListAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCoreNetworkPrefixListAssociationRequest` | `src/AmazonCloudWan/Requests/CoreNetworks/DeleteCoreNetworkPrefixListAssociationRequest.cs` |
| `DeleteCoreNetworkPrefixListAssociationResponse` | `src/AmazonCloudWan/Models/DeleteCoreNetworkPrefixListAssociationResponse.cs` |
| `DeleteCoreNetworkPrefixListAssociationError` | `src/AmazonCloudWan/Errors/DeleteCoreNetworkPrefixListAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetCoreNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoreNetwork(GetCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Returns**: `GetCoreNetworkResponse`
- **Result**: `Task<ApiResult<GetCoreNetworkResponse, GetCoreNetworkError>> GetCoreNetworkAsResult(GetCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoreNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoreNetworkRequest` | `src/AmazonCloudWan/Requests/CoreNetworks/GetCoreNetworkRequest.cs` |
| `GetCoreNetworkResponse` | `src/AmazonCloudWan/Models/GetCoreNetworkResponse.cs` |
| `GetCoreNetworkError` | `src/AmazonCloudWan/Errors/GetCoreNetworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### ListCoreNetworks

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoreNetworks(ListCoreNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListCoreNetworksResponse`
- **Result**: `Task<ApiResult<ListCoreNetworksResponse, ListCoreNetworksError>> ListCoreNetworksAsResult(ListCoreNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoreNetworksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoreNetworksRequest` | `src/AmazonCloudWan/Requests/CoreNetworks/ListCoreNetworksRequest.cs` |
| `ListCoreNetworksResponse` | `src/AmazonCloudWan/Models/ListCoreNetworksResponse.cs` |
| `ListCoreNetworksError` | `src/AmazonCloudWan/Errors/ListCoreNetworksError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateCoreNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCoreNetwork(UpdateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreNetworkId`
- **Returns**: `UpdateCoreNetworkResponse`
- **Result**: `Task<ApiResult<UpdateCoreNetworkResponse, UpdateCoreNetworkError>> UpdateCoreNetworkAsResult(UpdateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCoreNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCoreNetworkRequest` | `src/AmazonCloudWan/Requests/CoreNetworks/UpdateCoreNetworkRequest.cs` |
| `CoreNetworksRequestUpdateCoreNetwork` | `src/AmazonCloudWan/Models/CoreNetworksRequestUpdateCoreNetwork.cs` |
| `UpdateCoreNetworkResponse` | `src/AmazonCloudWan/Models/UpdateCoreNetworkResponse.cs` |
| `UpdateCoreNetworkError` | `src/AmazonCloudWan/Errors/UpdateCoreNetworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

