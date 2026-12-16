<!-- Generated file — do not edit; regenerated with the SDK. -->

# LinkAssociations — operations

Accessor: `client.LinkAssociations` · Source: `src/AmazonCloudWan/Api/LinkAssociations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateLink

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateLink(AssociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Returns**: `AssociateLinkResponse`
- **Result**: `Task<ApiResult<AssociateLinkResponse, AssociateLinkError>> AssociateLinkAsResult(AssociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateLinkRequest` | `src/AmazonCloudWan/Requests/LinkAssociations/AssociateLinkRequest.cs` |
| `GlobalNetworksLinkAssociationsRequest` | `src/AmazonCloudWan/Models/GlobalNetworksLinkAssociationsRequest.cs` |
| `AssociateLinkResponse` | `src/AmazonCloudWan/Models/AssociateLinkResponse.cs` |
| `AssociateLinkError` | `src/AmazonCloudWan/Errors/AssociateLinkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCloudWan/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### DisassociateLink

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateLink(DisassociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`, `DeviceId`, `LinkId`
- **Query params (wire ← C#)**: `deviceId` ← `DeviceId`, `linkId` ← `LinkId`
- **Returns**: `DisassociateLinkResponse`
- **Result**: `Task<ApiResult<DisassociateLinkResponse, DisassociateLinkError>> DisassociateLinkAsResult(DisassociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateLinkRequest` | `src/AmazonCloudWan/Requests/LinkAssociations/DisassociateLinkRequest.cs` |
| `DisassociateLinkResponse` | `src/AmazonCloudWan/Models/DisassociateLinkResponse.cs` |
| `DisassociateLinkError` | `src/AmazonCloudWan/Errors/DisassociateLinkError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudWan/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

### GetLinkAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `GetLinkAssociations(GetLinkAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GlobalNetworkId`
- **Query params (wire ← C#)**: `deviceId` ← `DeviceId`, `linkId` ← `LinkId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetLinkAssociationsResponse`
- **Result**: `Task<ApiResult<GetLinkAssociationsResponse, GetLinkAssociationsError>> GetLinkAssociationsAsResult(GetLinkAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLinkAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLinkAssociationsRequest` | `src/AmazonCloudWan/Requests/LinkAssociations/GetLinkAssociationsRequest.cs` |
| `GetLinkAssociationsResponse` | `src/AmazonCloudWan/Models/GetLinkAssociationsResponse.cs` |
| `GetLinkAssociationsError` | `src/AmazonCloudWan/Errors/GetLinkAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudWan/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudWan/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCloudWan/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudWan/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudWan/Models/InternalServerException.cs` |

