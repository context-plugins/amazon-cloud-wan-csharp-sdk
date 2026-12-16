<!-- Generated file — do not edit; regenerated with the SDK. -->

# GlobalNetworks — operations

Accessor: `client.GlobalNetworks` · Source: `src/AmazonCloudWan/Api/GlobalNetworks.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGlobalNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGlobalNetwork(CreateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGlobalNetworkResponse`
- **Result**: `Task<ApiResult<CreateGlobalNetworkResponse, CreateGlobalNetworkError>> CreateGlobalNetworkAsResult(CreateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGlobalNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGlobalNetworkRequest` | `src/AmazonCloudWan/Requests/GlobalNetworks/CreateGlobalNetworkRequest.cs` |
| `GlobalNetworksRequest` | `src/AmazonCloudWan/Models/GlobalNetworksRequest.cs` |
| `CreateGlobalNetworkResponse` | `src/AmazonCloudWan/Models/CreateGlobalNetworkResponse.cs` |
| `CreateGlobalNetworkError` | `src/AmazonCloudWan/Errors/CreateGlobalNetworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteGlobalNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGlobalNetwork(DeleteGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `DeleteGlobalNetworkResponse`
- **Result**: `Task<ApiResult<DeleteGlobalNetworkResponse, DeleteGlobalNetworkError>> DeleteGlobalNetworkAsResult(DeleteGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGlobalNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGlobalNetworkRequest` | `src/AmazonCloudWan/Requests/GlobalNetworks/DeleteGlobalNetworkRequest.cs` |
| `DeleteGlobalNetworkResponse` | `src/AmazonCloudWan/Models/DeleteGlobalNetworkResponse.cs` |
| `DeleteGlobalNetworkError` | `src/AmazonCloudWan/Errors/DeleteGlobalNetworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DescribeGlobalNetworks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGlobalNetworks(DescribeGlobalNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `globalNetworkIds` ← `GlobalNetworkIds`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeGlobalNetworksResponse`
- **Result**: `Task<ApiResult<DescribeGlobalNetworksResponse, DescribeGlobalNetworksError>> DescribeGlobalNetworksAsResult(DescribeGlobalNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGlobalNetworksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGlobalNetworksRequest` | `src/AmazonCloudWan/Requests/GlobalNetworks/DescribeGlobalNetworksRequest.cs` |
| `DescribeGlobalNetworksResponse` | `src/AmazonCloudWan/Models/DescribeGlobalNetworksResponse.cs` |
| `DescribeGlobalNetworksError` | `src/AmazonCloudWan/Errors/DescribeGlobalNetworksError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateGlobalNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGlobalNetwork(UpdateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `UpdateGlobalNetworkResponse`
- **Result**: `Task<ApiResult<UpdateGlobalNetworkResponse, UpdateGlobalNetworkError>> UpdateGlobalNetworkAsResult(UpdateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGlobalNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGlobalNetworkRequest` | `src/AmazonCloudWan/Requests/GlobalNetworks/UpdateGlobalNetworkRequest.cs` |
| `GlobalNetworksRequestUpdateGlobalNetwork` | `src/AmazonCloudWan/Models/GlobalNetworksRequestUpdateGlobalNetwork.cs` |
| `UpdateGlobalNetworkResponse` | `src/AmazonCloudWan/Models/UpdateGlobalNetworkResponse.cs` |
| `UpdateGlobalNetworkError` | `src/AmazonCloudWan/Errors/UpdateGlobalNetworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

