<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcAttachments — operations

Accessor: `client.VpcAttachments` · Source: `src/AmazonCloudWan/Api/VpcAttachments.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpcAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcAttachment(CreateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateVpcAttachmentResponse`
- **Result**: `Task<ApiResult<CreateVpcAttachmentResponse, CreateVpcAttachmentError>> CreateVpcAttachmentAsResult(CreateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVpcAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVpcAttachmentRequest` | `src/AmazonCloudWan/Requests/VpcAttachments/CreateVpcAttachmentRequest.cs` |
| `VpcAttachmentsRequest` | `src/AmazonCloudWan/Models/VpcAttachmentsRequest.cs` |
| `CreateVpcAttachmentResponse` | `src/AmazonCloudWan/Models/CreateVpcAttachmentResponse.cs` |
| `CreateVpcAttachmentError` | `src/AmazonCloudWan/Errors/CreateVpcAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetVpcAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `GetVpcAttachment(GetVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `GetVpcAttachmentResponse`
- **Result**: `Task<ApiResult<GetVpcAttachmentResponse, GetVpcAttachmentError>> GetVpcAttachmentAsResult(GetVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetVpcAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVpcAttachmentRequest` | `src/AmazonCloudWan/Requests/VpcAttachments/GetVpcAttachmentRequest.cs` |
| `GetVpcAttachmentResponse` | `src/AmazonCloudWan/Models/GetVpcAttachmentResponse.cs` |
| `GetVpcAttachmentError` | `src/AmazonCloudWan/Errors/GetVpcAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateVpcAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVpcAttachment(UpdateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AttachmentId`
- **Returns**: `UpdateVpcAttachmentResponse`
- **Result**: `Task<ApiResult<UpdateVpcAttachmentResponse, UpdateVpcAttachmentError>> UpdateVpcAttachmentAsResult(UpdateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateVpcAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVpcAttachmentRequest` | `src/AmazonCloudWan/Requests/VpcAttachments/UpdateVpcAttachmentRequest.cs` |
| `VpcAttachmentsRequestUpdateVpcAttachment` | `src/AmazonCloudWan/Models/VpcAttachmentsRequestUpdateVpcAttachment.cs` |
| `UpdateVpcAttachmentResponse` | `src/AmazonCloudWan/Models/UpdateVpcAttachmentResponse.cs` |
| `UpdateVpcAttachmentError` | `src/AmazonCloudWan/Errors/UpdateVpcAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

