<!-- Generated file — do not edit; regenerated with the SDK. -->

# DirectConnectGatewayAttachments — operations

Accessor: `client.DirectConnectGatewayAttachments` · Source: `src/AmazonCloudWan/Api/DirectConnectGatewayAttachments.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDirectConnectGatewayAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDirectConnectGatewayAttachment(CreateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDirectConnectGatewayAttachmentResponse`
- **Result**: `Task<ApiResult<CreateDirectConnectGatewayAttachmentResponse, CreateDirectConnectGatewayAttachmentError>> CreateDirectConnectGatewayAttachmentAsResult(CreateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDirectConnectGatewayAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDirectConnectGatewayAttachmentRequest` | `src/AmazonCloudWan/Requests/DirectConnectGatewayAttachments/CreateDirectConnectGatewayAttachmentRequest.cs` |
| `DirectConnectGatewayAttachmentsRequest` | `src/AmazonCloudWan/Models/DirectConnectGatewayAttachmentsRequest.cs` |
| `CreateDirectConnectGatewayAttachmentResponse` | `src/AmazonCloudWan/Models/CreateDirectConnectGatewayAttachmentResponse.cs` |
| `CreateDirectConnectGatewayAttachmentError` | `src/AmazonCloudWan/Errors/CreateDirectConnectGatewayAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetDirectConnectGatewayAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `GetDirectConnectGatewayAttachment(GetDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `GetDirectConnectGatewayAttachmentResponse`
- **Result**: `Task<ApiResult<GetDirectConnectGatewayAttachmentResponse, GetDirectConnectGatewayAttachmentError>> GetDirectConnectGatewayAttachmentAsResult(GetDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDirectConnectGatewayAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDirectConnectGatewayAttachmentRequest` | `src/AmazonCloudWan/Requests/DirectConnectGatewayAttachments/GetDirectConnectGatewayAttachmentRequest.cs` |
| `GetDirectConnectGatewayAttachmentResponse` | `src/AmazonCloudWan/Models/GetDirectConnectGatewayAttachmentResponse.cs` |
| `GetDirectConnectGatewayAttachmentError` | `src/AmazonCloudWan/Errors/GetDirectConnectGatewayAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateDirectConnectGatewayAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDirectConnectGatewayAttachment(UpdateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `UpdateDirectConnectGatewayAttachmentResponse`
- **Result**: `Task<ApiResult<UpdateDirectConnectGatewayAttachmentResponse, UpdateDirectConnectGatewayAttachmentError>> UpdateDirectConnectGatewayAttachmentAsResult(UpdateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDirectConnectGatewayAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDirectConnectGatewayAttachmentRequest` | `src/AmazonCloudWan/Requests/DirectConnectGatewayAttachments/UpdateDirectConnectGatewayAttachmentRequest.cs` |
| `DirectConnectGatewayAttachmentsRequestUpdateDirectConnectGatewayAttachment` | `src/AmazonCloudWan/Models/DirectConnectGatewayAttachmentsRequestUpdateDirectConnectGatewayAttachment.cs` |
| `UpdateDirectConnectGatewayAttachmentResponse` | `src/AmazonCloudWan/Models/UpdateDirectConnectGatewayAttachmentResponse.cs` |
| `UpdateDirectConnectGatewayAttachmentError` | `src/AmazonCloudWan/Errors/UpdateDirectConnectGatewayAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

