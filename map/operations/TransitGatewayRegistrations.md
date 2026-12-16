<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayRegistrations — operations

Accessor: `client.TransitGatewayRegistrations` · Source: `src/AmazonCloudWan/Api/TransitGatewayRegistrations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterTransitGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterTransitGateway(DeregisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `TransitGatewayArn`
- **Returns**: `DeregisterTransitGatewayResponse`
- **Result**: `Task<ApiResult<DeregisterTransitGatewayResponse, DeregisterTransitGatewayError>> DeregisterTransitGatewayAsResult(DeregisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterTransitGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterTransitGatewayRequest` | `src/AmazonCloudWan/Requests/TransitGatewayRegistrations/DeregisterTransitGatewayRequest.cs` |
| `DeregisterTransitGatewayResponse` | `src/AmazonCloudWan/Models/DeregisterTransitGatewayResponse.cs` |
| `DeregisterTransitGatewayError` | `src/AmazonCloudWan/Errors/DeregisterTransitGatewayError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetTransitGatewayRegistrations

- **Auth**: `options.Sigv4`
- **Signature**: `GetTransitGatewayRegistrations(GetTransitGatewayRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `transitGatewayArns` ← `TransitGatewayArns`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetTransitGatewayRegistrationsResponse`
- **Result**: `Task<ApiResult<GetTransitGatewayRegistrationsResponse, GetTransitGatewayRegistrationsError>> GetTransitGatewayRegistrationsAsResult(GetTransitGatewayRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTransitGatewayRegistrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTransitGatewayRegistrationsRequest` | `src/AmazonCloudWan/Requests/TransitGatewayRegistrations/GetTransitGatewayRegistrationsRequest.cs` |
| `GetTransitGatewayRegistrationsResponse` | `src/AmazonCloudWan/Models/GetTransitGatewayRegistrationsResponse.cs` |
| `GetTransitGatewayRegistrationsError` | `src/AmazonCloudWan/Errors/GetTransitGatewayRegistrationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### RegisterTransitGateway

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterTransitGateway(RegisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `RegisterTransitGatewayResponse`
- **Result**: `Task<ApiResult<RegisterTransitGatewayResponse, RegisterTransitGatewayError>> RegisterTransitGatewayAsResult(RegisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterTransitGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterTransitGatewayRequest` | `src/AmazonCloudWan/Requests/TransitGatewayRegistrations/RegisterTransitGatewayRequest.cs` |
| `GlobalNetworksTransitGatewayRegistrationsRequest` | `src/AmazonCloudWan/Models/GlobalNetworksTransitGatewayRegistrationsRequest.cs` |
| `RegisterTransitGatewayResponse` | `src/AmazonCloudWan/Models/RegisterTransitGatewayResponse.cs` |
| `RegisterTransitGatewayError` | `src/AmazonCloudWan/Errors/RegisterTransitGatewayError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

