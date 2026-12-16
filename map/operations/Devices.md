<!-- Generated file — do not edit; regenerated with the SDK. -->

# Devices — operations

Accessor: `client.Devices` · Source: `src/AmazonCloudWan/Api/Devices.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDevice

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDevice(CreateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `CreateDeviceResponse`
- **Result**: `Task<ApiResult<CreateDeviceResponse, CreateDeviceError>> CreateDeviceAsResult(CreateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeviceRequest` | `src/AmazonCloudWan/Requests/Devices/CreateDeviceRequest.cs` |
| `GlobalNetworksDevicesRequest` | `src/AmazonCloudWan/Models/GlobalNetworksDevicesRequest.cs` |
| `CreateDeviceResponse` | `src/AmazonCloudWan/Models/CreateDeviceResponse.cs` |
| `CreateDeviceError` | `src/AmazonCloudWan/Errors/CreateDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DeleteDevice

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDevice(DeleteDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `DeviceId`
- **Returns**: `DeleteDeviceResponse`
- **Result**: `Task<ApiResult<DeleteDeviceResponse, DeleteDeviceError>> DeleteDeviceAsResult(DeleteDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeviceRequest` | `src/AmazonCloudWan/Requests/Devices/DeleteDeviceRequest.cs` |
| `DeleteDeviceResponse` | `src/AmazonCloudWan/Models/DeleteDeviceResponse.cs` |
| `DeleteDeviceError` | `src/AmazonCloudWan/Errors/DeleteDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetDevices

- **Auth**: `options.Sigv4`
- **Signature**: `GetDevices(GetDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `deviceIds` ← `DeviceIds`, `siteId` ← `SiteId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetDevicesResponse`
- **Result**: `Task<ApiResult<GetDevicesResponse, GetDevicesError>> GetDevicesAsResult(GetDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDevicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDevicesRequest` | `src/AmazonCloudWan/Requests/Devices/GetDevicesRequest.cs` |
| `GetDevicesResponse` | `src/AmazonCloudWan/Models/GetDevicesResponse.cs` |
| `GetDevicesError` | `src/AmazonCloudWan/Errors/GetDevicesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### UpdateDevice

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDevice(UpdateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `DeviceId`
- **Returns**: `UpdateDeviceResponse`
- **Result**: `Task<ApiResult<UpdateDeviceResponse, UpdateDeviceError>> UpdateDeviceAsResult(UpdateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDeviceRequest` | `src/AmazonCloudWan/Requests/Devices/UpdateDeviceRequest.cs` |
| `GlobalNetworksDevicesRequestUpdateDevice` | `src/AmazonCloudWan/Models/GlobalNetworksDevicesRequestUpdateDevice.cs` |
| `UpdateDeviceResponse` | `src/AmazonCloudWan/Models/UpdateDeviceResponse.cs` |
| `UpdateDeviceError` | `src/AmazonCloudWan/Errors/UpdateDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

