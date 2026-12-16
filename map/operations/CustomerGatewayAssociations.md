<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomerGatewayAssociations — operations

Accessor: `client.CustomerGatewayAssociations` · Source: `src/AmazonCloudWan/Api/CustomerGatewayAssociations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateCustomerGateway

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateCustomerGateway(AssociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `AssociateCustomerGatewayResponse`
- **Result**: `Task<ApiResult<AssociateCustomerGatewayResponse, AssociateCustomerGatewayError>> AssociateCustomerGatewayAsResult(AssociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateCustomerGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateCustomerGatewayRequest` | `src/AmazonCloudWan/Requests/CustomerGatewayAssociations/AssociateCustomerGatewayRequest.cs` |
| `GlobalNetworksCustomerGatewayAssociationsRequest` | `src/AmazonCloudWan/Models/GlobalNetworksCustomerGatewayAssociationsRequest.cs` |
| `AssociateCustomerGatewayResponse` | `src/AmazonCloudWan/Models/AssociateCustomerGatewayResponse.cs` |
| `AssociateCustomerGatewayError` | `src/AmazonCloudWan/Errors/AssociateCustomerGatewayError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DisassociateCustomerGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateCustomerGateway(DisassociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `CustomerGatewayArn`
- **Returns**: `DisassociateCustomerGatewayResponse`
- **Result**: `Task<ApiResult<DisassociateCustomerGatewayResponse, DisassociateCustomerGatewayError>> DisassociateCustomerGatewayAsResult(DisassociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateCustomerGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateCustomerGatewayRequest` | `src/AmazonCloudWan/Requests/CustomerGatewayAssociations/DisassociateCustomerGatewayRequest.cs` |
| `DisassociateCustomerGatewayResponse` | `src/AmazonCloudWan/Models/DisassociateCustomerGatewayResponse.cs` |
| `DisassociateCustomerGatewayError` | `src/AmazonCloudWan/Errors/DisassociateCustomerGatewayError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetCustomerGatewayAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `GetCustomerGatewayAssociations(GetCustomerGatewayAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `customerGatewayArns` ← `CustomerGatewayArns`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetCustomerGatewayAssociationsResponse`
- **Result**: `Task<ApiResult<GetCustomerGatewayAssociationsResponse, GetCustomerGatewayAssociationsError>> GetCustomerGatewayAssociationsAsResult(GetCustomerGatewayAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCustomerGatewayAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomerGatewayAssociationsRequest` | `src/AmazonCloudWan/Requests/CustomerGatewayAssociations/GetCustomerGatewayAssociationsRequest.cs` |
| `GetCustomerGatewayAssociationsResponse` | `src/AmazonCloudWan/Models/GetCustomerGatewayAssociationsResponse.cs` |
| `GetCustomerGatewayAssociationsError` | `src/AmazonCloudWan/Errors/GetCustomerGatewayAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

