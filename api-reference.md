# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloudWanClient](src/AmazonCloudWan/AmazonCloudWanClient.cs)

## ConnectPeerAssociations

> Source: [ConnectPeerAssociations](src/AmazonCloudWan/Api/ConnectPeerAssociations.cs)

<details>
<summary><code>Task&lt;AssociateConnectPeerResponse&gt; AssociateConnectPeer(AssociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a core network Connect peer with a device and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate core network Connect peers that have been created on a core network Connect attachment on a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectPeerAssociations.AssociateConnectPeer(new AssociateConnectPeerRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type AssociateConnectPeerResponse
}
catch (ApiException<AssociateConnectPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConnectPeerAssociations.AssociateConnectPeerAsResult(new AssociateConnectPeerRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateConnectPeerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateConnectPeerRequest](src/AmazonCloudWan/Requests/ConnectPeerAssociations/AssociateConnectPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateConnectPeerResponse](src/AmazonCloudWan/Models/AssociateConnectPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[AssociateConnectPeerError](src/AmazonCloudWan/Errors/AssociateConnectPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateConnectPeerResponse, AssociateConnectPeerError&gt;&gt; AssociateConnectPeerAsResult(AssociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateConnectPeerResponse&gt; DisassociateConnectPeer(DisassociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a core network Connect peer from a device and a link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectPeerAssociations.DisassociateConnectPeer(new DisassociateConnectPeerRequest
    {
        GlobalNetworkId = "some example string",
        ConnectPeerId = "some example string",
    });
    // TODO: Handle 'response' of type DisassociateConnectPeerResponse
}
catch (ApiException<DisassociateConnectPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConnectPeerAssociations.DisassociateConnectPeerAsResult(new DisassociateConnectPeerRequest
{
    GlobalNetworkId = "some example string",
    ConnectPeerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateConnectPeerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateConnectPeerRequest](src/AmazonCloudWan/Requests/ConnectPeerAssociations/DisassociateConnectPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateConnectPeerResponse](src/AmazonCloudWan/Models/DisassociateConnectPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DisassociateConnectPeerError](src/AmazonCloudWan/Errors/DisassociateConnectPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateConnectPeerResponse, DisassociateConnectPeerError&gt;&gt; DisassociateConnectPeerAsResult(DisassociateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectPeerAssociationsResponse&gt; GetConnectPeerAssociations(GetConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a core network Connect peer associations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectPeerAssociations.GetConnectPeerAssociations(new GetConnectPeerAssociationsRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectPeerAssociationsResponse
}
catch (ApiException<GetConnectPeerAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConnectPeerAssociations.GetConnectPeerAssociationsAsResult(
    new GetConnectPeerAssociationsRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConnectPeerAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectPeerAssociationsRequest](src/AmazonCloudWan/Requests/ConnectPeerAssociations/GetConnectPeerAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectPeerAssociationsResponse](src/AmazonCloudWan/Models/GetConnectPeerAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetConnectPeerAssociationsError](src/AmazonCloudWan/Errors/GetConnectPeerAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConnectPeerAssociationsResponse, GetConnectPeerAssociationsError&gt;&gt; GetConnectPeerAssociationsAsResult(GetConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConnectPeers

> Source: [ConnectPeers](src/AmazonCloudWan/Api/ConnectPeers.cs)

<details>
<summary><code>Task&lt;CreateConnectPeerResponse&gt; CreateConnectPeer(CreateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a core network Connect peer for a specified core network connect attachment between a core network and an appliance. The peer address and transit gateway address must be the same IP address family (IPv4 or IPv6).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectPeers.CreateConnectPeer(new CreateConnectPeerRequest());
    // TODO: Handle 'response' of type CreateConnectPeerResponse
}
catch (ApiException<CreateConnectPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConnectPeers.CreateConnectPeerAsResult(new CreateConnectPeerRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConnectPeerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectPeerRequest](src/AmazonCloudWan/Requests/ConnectPeers/CreateConnectPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectPeerResponse](src/AmazonCloudWan/Models/CreateConnectPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateConnectPeerError](src/AmazonCloudWan/Errors/CreateConnectPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConnectPeerResponse, CreateConnectPeerError&gt;&gt; CreateConnectPeerAsResult(CreateConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteConnectPeerResponse&gt; DeleteConnectPeer(DeleteConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Connect peer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectPeers.DeleteConnectPeer(new DeleteConnectPeerRequest
    {
        ConnectPeerId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteConnectPeerResponse
}
catch (ApiException<DeleteConnectPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConnectPeers.DeleteConnectPeerAsResult(new DeleteConnectPeerRequest
{
    ConnectPeerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteConnectPeerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectPeerRequest](src/AmazonCloudWan/Requests/ConnectPeers/DeleteConnectPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteConnectPeerResponse](src/AmazonCloudWan/Models/DeleteConnectPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectPeerError](src/AmazonCloudWan/Errors/DeleteConnectPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteConnectPeerResponse, DeleteConnectPeerError&gt;&gt; DeleteConnectPeerAsResult(DeleteConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectPeerResponse&gt; GetConnectPeer(GetConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a core network Connect peer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectPeers.GetConnectPeer(new GetConnectPeerRequest
    {
        ConnectPeerId = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectPeerResponse
}
catch (ApiException<GetConnectPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConnectPeers.GetConnectPeerAsResult(new GetConnectPeerRequest
{
    ConnectPeerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConnectPeerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectPeerRequest](src/AmazonCloudWan/Requests/ConnectPeers/GetConnectPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectPeerResponse](src/AmazonCloudWan/Models/GetConnectPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetConnectPeerError](src/AmazonCloudWan/Errors/GetConnectPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConnectPeerResponse, GetConnectPeerError&gt;&gt; GetConnectPeerAsResult(GetConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectPeersResponse&gt; ListConnectPeers(ListConnectPeersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of core network Connect peers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectPeers.ListConnectPeers(new ListConnectPeersRequest());
    // TODO: Handle 'response' of type ListConnectPeersResponse
}
catch (ApiException<ListConnectPeersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConnectPeers.ListConnectPeersAsResult(new ListConnectPeersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConnectPeersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectPeersRequest](src/AmazonCloudWan/Requests/ConnectPeers/ListConnectPeersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectPeersResponse](src/AmazonCloudWan/Models/ListConnectPeersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListConnectPeersError](src/AmazonCloudWan/Errors/ListConnectPeersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConnectPeersResponse, ListConnectPeersError&gt;&gt; ListConnectPeersAsResult(ListConnectPeersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Connections

> Source: [Connections](src/AmazonCloudWan/Api/Connections.cs)

<details>
<summary><code>Task&lt;CreateConnectionResponse&gt; CreateConnection(CreateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a connection between two devices. The devices can be a physical or virtual appliance that connects to a third-party appliance in a VPC, or a physical appliance that connects to another physical appliance in an on-premises network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.CreateConnection(new CreateConnectionRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type CreateConnectionResponse
}
catch (ApiException<CreateConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connections.CreateConnectionAsResult(new CreateConnectionRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConnectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectionRequest](src/AmazonCloudWan/Requests/Connections/CreateConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectionResponse](src/AmazonCloudWan/Models/CreateConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateConnectionError](src/AmazonCloudWan/Errors/CreateConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConnectionResponse, CreateConnectionError&gt;&gt; CreateConnectionAsResult(CreateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteConnectionResponse&gt; DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified connection in your global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.DeleteConnection(new DeleteConnectionRequest
    {
        GlobalNetworkId = "some example string",
        ConnectionId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteConnectionResponse
}
catch (ApiException<DeleteConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connections.DeleteConnectionAsResult(new DeleteConnectionRequest
{
    GlobalNetworkId = "some example string",
    ConnectionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteConnectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectionRequest](src/AmazonCloudWan/Requests/Connections/DeleteConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteConnectionResponse](src/AmazonCloudWan/Models/DeleteConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectionError](src/AmazonCloudWan/Errors/DeleteConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteConnectionResponse, DeleteConnectionError&gt;&gt; DeleteConnectionAsResult(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectionsResponse&gt; GetConnections(GetConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more of your connections in a global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.GetConnections(new GetConnectionsRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectionsResponse
}
catch (ApiException<GetConnectionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connections.GetConnectionsAsResult(new GetConnectionsRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConnectionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectionsRequest](src/AmazonCloudWan/Requests/Connections/GetConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectionsResponse](src/AmazonCloudWan/Models/GetConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetConnectionsError](src/AmazonCloudWan/Errors/GetConnectionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConnectionsResponse, GetConnectionsError&gt;&gt; GetConnectionsAsResult(GetConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectionResponse&gt; UpdateConnection(UpdateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the information for an existing connection. To remove information for any of the parameters, specify an empty string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.UpdateConnection(new UpdateConnectionRequest
    {
        GlobalNetworkId = "some example string",
        ConnectionId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConnectionResponse
}
catch (ApiException<UpdateConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connections.UpdateConnectionAsResult(new UpdateConnectionRequest
{
    GlobalNetworkId = "some example string",
    ConnectionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateConnectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectionRequest](src/AmazonCloudWan/Requests/Connections/UpdateConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectionResponse](src/AmazonCloudWan/Models/UpdateConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectionError](src/AmazonCloudWan/Errors/UpdateConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateConnectionResponse, UpdateConnectionError&gt;&gt; UpdateConnectionAsResult(UpdateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CoreNetworks

> Source: [CoreNetworks](src/AmazonCloudWan/Api/CoreNetworks.cs)

<details>
<summary><code>Task&lt;CreateCoreNetworkResponse&gt; CreateCoreNetwork(CreateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a core network as part of your global network, and optionally, with a core network policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CoreNetworks.CreateCoreNetwork(new CreateCoreNetworkRequest());
    // TODO: Handle 'response' of type CreateCoreNetworkResponse
}
catch (ApiException<CreateCoreNetworkError> ex)
{
    if (ex.Error.TryGetCoreNetworkPolicyException(out var error))
    {
        // TODO: Handle 'error' of type CoreNetworkPolicyException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CoreNetworks.CreateCoreNetworkAsResult(new CreateCoreNetworkRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCoreNetworkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCoreNetworkPolicyException(out var payload))
    {
        // TODO: Handle 'payload' of type CoreNetworkPolicyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCoreNetworkRequest](src/AmazonCloudWan/Requests/CoreNetworks/CreateCoreNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCoreNetworkResponse](src/AmazonCloudWan/Models/CreateCoreNetworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateCoreNetworkError](src/AmazonCloudWan/Errors/CreateCoreNetworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCoreNetworkResponse, CreateCoreNetworkError&gt;&gt; CreateCoreNetworkAsResult(CreateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCoreNetworkResponse&gt; DeleteCoreNetwork(DeleteCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a core network along with all core network policies. This can only be done if there are no attachments on a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CoreNetworks.DeleteCoreNetwork(new DeleteCoreNetworkRequest
    {
        CoreNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteCoreNetworkResponse
}
catch (ApiException<DeleteCoreNetworkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CoreNetworks.DeleteCoreNetworkAsResult(new DeleteCoreNetworkRequest
{
    CoreNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteCoreNetworkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCoreNetworkRequest](src/AmazonCloudWan/Requests/CoreNetworks/DeleteCoreNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCoreNetworkResponse](src/AmazonCloudWan/Models/DeleteCoreNetworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteCoreNetworkError](src/AmazonCloudWan/Errors/DeleteCoreNetworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteCoreNetworkResponse, DeleteCoreNetworkError&gt;&gt; DeleteCoreNetworkAsResult(DeleteCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCoreNetworkPrefixListAssociationResponse&gt; DeleteCoreNetworkPrefixListAssociation(DeleteCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an association between a core network and a prefix list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CoreNetworks.DeleteCoreNetworkPrefixListAssociation(
        new DeleteCoreNetworkPrefixListAssociationRequest
        {
            CoreNetworkId = "some example string",
            PrefixListArn = "some example string",
        });
    // TODO: Handle 'response' of type DeleteCoreNetworkPrefixListAssociationResponse
}
catch (ApiException<DeleteCoreNetworkPrefixListAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CoreNetworks.DeleteCoreNetworkPrefixListAssociationAsResult(
    new DeleteCoreNetworkPrefixListAssociationRequest
    {
        CoreNetworkId = "some example string",
        PrefixListArn = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteCoreNetworkPrefixListAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCoreNetworkPrefixListAssociationRequest](src/AmazonCloudWan/Requests/CoreNetworks/DeleteCoreNetworkPrefixListAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCoreNetworkPrefixListAssociationResponse](src/AmazonCloudWan/Models/DeleteCoreNetworkPrefixListAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteCoreNetworkPrefixListAssociationError](src/AmazonCloudWan/Errors/DeleteCoreNetworkPrefixListAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteCoreNetworkPrefixListAssociationResponse, DeleteCoreNetworkPrefixListAssociationError&gt;&gt; DeleteCoreNetworkPrefixListAssociationAsResult(DeleteCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoreNetworkResponse&gt; GetCoreNetwork(GetCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the LIVE policy for a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CoreNetworks.GetCoreNetwork(new GetCoreNetworkRequest
    {
        CoreNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetCoreNetworkResponse
}
catch (ApiException<GetCoreNetworkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CoreNetworks.GetCoreNetworkAsResult(new GetCoreNetworkRequest
{
    CoreNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoreNetworkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoreNetworkRequest](src/AmazonCloudWan/Requests/CoreNetworks/GetCoreNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoreNetworkResponse](src/AmazonCloudWan/Models/GetCoreNetworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetCoreNetworkError](src/AmazonCloudWan/Errors/GetCoreNetworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoreNetworkResponse, GetCoreNetworkError&gt;&gt; GetCoreNetworkAsResult(GetCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoreNetworksResponse&gt; ListCoreNetworks(ListCoreNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of owned and shared core networks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CoreNetworks.ListCoreNetworks(new ListCoreNetworksRequest());
    // TODO: Handle 'response' of type ListCoreNetworksResponse
}
catch (ApiException<ListCoreNetworksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CoreNetworks.ListCoreNetworksAsResult(new ListCoreNetworksRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoreNetworksResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoreNetworksRequest](src/AmazonCloudWan/Requests/CoreNetworks/ListCoreNetworksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoreNetworksResponse](src/AmazonCloudWan/Models/ListCoreNetworksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListCoreNetworksError](src/AmazonCloudWan/Errors/ListCoreNetworksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoreNetworksResponse, ListCoreNetworksError&gt;&gt; ListCoreNetworksAsResult(ListCoreNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCoreNetworkResponse&gt; UpdateCoreNetwork(UpdateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the description of a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CoreNetworks.UpdateCoreNetwork(new UpdateCoreNetworkRequest
    {
        CoreNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCoreNetworkResponse
}
catch (ApiException<UpdateCoreNetworkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CoreNetworks.UpdateCoreNetworkAsResult(new UpdateCoreNetworkRequest
{
    CoreNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateCoreNetworkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCoreNetworkRequest](src/AmazonCloudWan/Requests/CoreNetworks/UpdateCoreNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCoreNetworkResponse](src/AmazonCloudWan/Models/UpdateCoreNetworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateCoreNetworkError](src/AmazonCloudWan/Errors/UpdateCoreNetworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateCoreNetworkResponse, UpdateCoreNetworkError&gt;&gt; UpdateCoreNetworkAsResult(UpdateCoreNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomerGatewayAssociations

> Source: [CustomerGatewayAssociations](src/AmazonCloudWan/Api/CustomerGatewayAssociations.cs)

<details>
<summary><code>Task&lt;AssociateCustomerGatewayResponse&gt; AssociateCustomerGateway(AssociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a customer gateway with a device and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate customer gateways that are connected to a VPN attachment on a transit gateway or core network registered in your global network. When you register a transit gateway or core network, customer gateways that are connected to the transit gateway are automatically included in the global network. To list customer gateways that are connected to a transit gateway, use the DescribeVpnConnections EC2 API and filter by transit-gateway-id. You cannot associate a customer gateway with more than one device and link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomerGatewayAssociations.AssociateCustomerGateway(new AssociateCustomerGatewayRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type AssociateCustomerGatewayResponse
}
catch (ApiException<AssociateCustomerGatewayError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomerGatewayAssociations.AssociateCustomerGatewayAsResult(
    new AssociateCustomerGatewayRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateCustomerGatewayResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateCustomerGatewayRequest](src/AmazonCloudWan/Requests/CustomerGatewayAssociations/AssociateCustomerGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateCustomerGatewayResponse](src/AmazonCloudWan/Models/AssociateCustomerGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[AssociateCustomerGatewayError](src/AmazonCloudWan/Errors/AssociateCustomerGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateCustomerGatewayResponse, AssociateCustomerGatewayError&gt;&gt; AssociateCustomerGatewayAsResult(AssociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateCustomerGatewayResponse&gt; DisassociateCustomerGateway(DisassociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a customer gateway from a device and a link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomerGatewayAssociations.DisassociateCustomerGateway(
        new DisassociateCustomerGatewayRequest
        {
            GlobalNetworkId = "some example string",
            CustomerGatewayArn = "some example string",
        });
    // TODO: Handle 'response' of type DisassociateCustomerGatewayResponse
}
catch (ApiException<DisassociateCustomerGatewayError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomerGatewayAssociations.DisassociateCustomerGatewayAsResult(
    new DisassociateCustomerGatewayRequest
    {
        GlobalNetworkId = "some example string",
        CustomerGatewayArn = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateCustomerGatewayResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateCustomerGatewayRequest](src/AmazonCloudWan/Requests/CustomerGatewayAssociations/DisassociateCustomerGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateCustomerGatewayResponse](src/AmazonCloudWan/Models/DisassociateCustomerGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DisassociateCustomerGatewayError](src/AmazonCloudWan/Errors/DisassociateCustomerGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateCustomerGatewayResponse, DisassociateCustomerGatewayError&gt;&gt; DisassociateCustomerGatewayAsResult(DisassociateCustomerGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomerGatewayAssociationsResponse&gt; GetCustomerGatewayAssociations(GetCustomerGatewayAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the association information for customer gateways that are associated with devices and links in your global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomerGatewayAssociations.GetCustomerGatewayAssociations(
        new GetCustomerGatewayAssociationsRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type GetCustomerGatewayAssociationsResponse
}
catch (ApiException<GetCustomerGatewayAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CustomerGatewayAssociations.GetCustomerGatewayAssociationsAsResult(
    new GetCustomerGatewayAssociationsRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCustomerGatewayAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomerGatewayAssociationsRequest](src/AmazonCloudWan/Requests/CustomerGatewayAssociations/GetCustomerGatewayAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomerGatewayAssociationsResponse](src/AmazonCloudWan/Models/GetCustomerGatewayAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetCustomerGatewayAssociationsError](src/AmazonCloudWan/Errors/GetCustomerGatewayAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCustomerGatewayAssociationsResponse, GetCustomerGatewayAssociationsError&gt;&gt; GetCustomerGatewayAssociationsAsResult(GetCustomerGatewayAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Devices

> Source: [Devices](src/AmazonCloudWan/Api/Devices.cs)

<details>
<summary><code>Task&lt;CreateDeviceResponse&gt; CreateDevice(CreateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new device in a global network. If you specify both a site ID and a location, the location of the site is used for visualization in the Network Manager console.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.CreateDevice(new CreateDeviceRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDeviceResponse
}
catch (ApiException<CreateDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devices.CreateDeviceAsResult(new CreateDeviceRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDeviceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeviceRequest](src/AmazonCloudWan/Requests/Devices/CreateDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDeviceResponse](src/AmazonCloudWan/Models/CreateDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateDeviceError](src/AmazonCloudWan/Errors/CreateDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDeviceResponse, CreateDeviceError&gt;&gt; CreateDeviceAsResult(CreateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDeviceResponse&gt; DeleteDevice(DeleteDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing device. You must first disassociate the device from any links and customer gateways.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.DeleteDevice(new DeleteDeviceRequest
    {
        GlobalNetworkId = "some example string",
        DeviceId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDeviceResponse
}
catch (ApiException<DeleteDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devices.DeleteDeviceAsResult(new DeleteDeviceRequest
{
    GlobalNetworkId = "some example string",
    DeviceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDeviceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeviceRequest](src/AmazonCloudWan/Requests/Devices/DeleteDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDeviceResponse](src/AmazonCloudWan/Models/DeleteDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteDeviceError](src/AmazonCloudWan/Errors/DeleteDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDeviceResponse, DeleteDeviceError&gt;&gt; DeleteDeviceAsResult(DeleteDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDevicesResponse&gt; GetDevices(GetDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more of your devices in a global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.GetDevices(new GetDevicesRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type GetDevicesResponse
}
catch (ApiException<GetDevicesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devices.GetDevicesAsResult(new GetDevicesRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDevicesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDevicesRequest](src/AmazonCloudWan/Requests/Devices/GetDevicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDevicesResponse](src/AmazonCloudWan/Models/GetDevicesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetDevicesError](src/AmazonCloudWan/Errors/GetDevicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDevicesResponse, GetDevicesError&gt;&gt; GetDevicesAsResult(GetDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDeviceResponse&gt; UpdateDevice(UpdateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the details for an existing device. To remove information for any of the parameters, specify an empty string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devices.UpdateDevice(new UpdateDeviceRequest
    {
        GlobalNetworkId = "some example string",
        DeviceId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDeviceResponse
}
catch (ApiException<UpdateDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devices.UpdateDeviceAsResult(new UpdateDeviceRequest
{
    GlobalNetworkId = "some example string",
    DeviceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDeviceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDeviceRequest](src/AmazonCloudWan/Requests/Devices/UpdateDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDeviceResponse](src/AmazonCloudWan/Models/UpdateDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateDeviceError](src/AmazonCloudWan/Errors/UpdateDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDeviceResponse, UpdateDeviceError&gt;&gt; UpdateDeviceAsResult(UpdateDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DirectConnectGatewayAttachments

> Source: [DirectConnectGatewayAttachments](src/AmazonCloudWan/Api/DirectConnectGatewayAttachments.cs)

<details>
<summary><code>Task&lt;CreateDirectConnectGatewayAttachmentResponse&gt; CreateDirectConnectGatewayAttachment(CreateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Web Services Direct Connect gateway attachment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DirectConnectGatewayAttachments.CreateDirectConnectGatewayAttachment(
        new CreateDirectConnectGatewayAttachmentRequest());
    // TODO: Handle 'response' of type CreateDirectConnectGatewayAttachmentResponse
}
catch (ApiException<CreateDirectConnectGatewayAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DirectConnectGatewayAttachments.CreateDirectConnectGatewayAttachmentAsResult(
    new CreateDirectConnectGatewayAttachmentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDirectConnectGatewayAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDirectConnectGatewayAttachmentRequest](src/AmazonCloudWan/Requests/DirectConnectGatewayAttachments/CreateDirectConnectGatewayAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDirectConnectGatewayAttachmentResponse](src/AmazonCloudWan/Models/CreateDirectConnectGatewayAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateDirectConnectGatewayAttachmentError](src/AmazonCloudWan/Errors/CreateDirectConnectGatewayAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDirectConnectGatewayAttachmentResponse, CreateDirectConnectGatewayAttachmentError&gt;&gt; CreateDirectConnectGatewayAttachmentAsResult(CreateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDirectConnectGatewayAttachmentResponse&gt; GetDirectConnectGatewayAttachment(GetDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specific Amazon Web Services Direct Connect gateway attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DirectConnectGatewayAttachments.GetDirectConnectGatewayAttachment(
        new GetDirectConnectGatewayAttachmentRequest { AttachmentId = "some example string" });
    // TODO: Handle 'response' of type GetDirectConnectGatewayAttachmentResponse
}
catch (ApiException<GetDirectConnectGatewayAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DirectConnectGatewayAttachments.GetDirectConnectGatewayAttachmentAsResult(
    new GetDirectConnectGatewayAttachmentRequest { AttachmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDirectConnectGatewayAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDirectConnectGatewayAttachmentRequest](src/AmazonCloudWan/Requests/DirectConnectGatewayAttachments/GetDirectConnectGatewayAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDirectConnectGatewayAttachmentResponse](src/AmazonCloudWan/Models/GetDirectConnectGatewayAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetDirectConnectGatewayAttachmentError](src/AmazonCloudWan/Errors/GetDirectConnectGatewayAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDirectConnectGatewayAttachmentResponse, GetDirectConnectGatewayAttachmentError&gt;&gt; GetDirectConnectGatewayAttachmentAsResult(GetDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDirectConnectGatewayAttachmentResponse&gt; UpdateDirectConnectGatewayAttachment(UpdateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the edge locations associated with an Amazon Web Services Direct Connect gateway attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DirectConnectGatewayAttachments.UpdateDirectConnectGatewayAttachment(
        new UpdateDirectConnectGatewayAttachmentRequest { AttachmentId = "some example string" });
    // TODO: Handle 'response' of type UpdateDirectConnectGatewayAttachmentResponse
}
catch (ApiException<UpdateDirectConnectGatewayAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DirectConnectGatewayAttachments.UpdateDirectConnectGatewayAttachmentAsResult(
    new UpdateDirectConnectGatewayAttachmentRequest { AttachmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDirectConnectGatewayAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDirectConnectGatewayAttachmentRequest](src/AmazonCloudWan/Requests/DirectConnectGatewayAttachments/UpdateDirectConnectGatewayAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDirectConnectGatewayAttachmentResponse](src/AmazonCloudWan/Models/UpdateDirectConnectGatewayAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateDirectConnectGatewayAttachmentError](src/AmazonCloudWan/Errors/UpdateDirectConnectGatewayAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDirectConnectGatewayAttachmentResponse, UpdateDirectConnectGatewayAttachmentError&gt;&gt; UpdateDirectConnectGatewayAttachmentAsResult(UpdateDirectConnectGatewayAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GlobalNetworks

> Source: [GlobalNetworks](src/AmazonCloudWan/Api/GlobalNetworks.cs)

<details>
<summary><code>Task&lt;CreateGlobalNetworkResponse&gt; CreateGlobalNetwork(CreateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new, empty global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalNetworks.CreateGlobalNetwork(new CreateGlobalNetworkRequest());
    // TODO: Handle 'response' of type CreateGlobalNetworkResponse
}
catch (ApiException<CreateGlobalNetworkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalNetworks.CreateGlobalNetworkAsResult(new CreateGlobalNetworkRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGlobalNetworkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGlobalNetworkRequest](src/AmazonCloudWan/Requests/GlobalNetworks/CreateGlobalNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGlobalNetworkResponse](src/AmazonCloudWan/Models/CreateGlobalNetworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateGlobalNetworkError](src/AmazonCloudWan/Errors/CreateGlobalNetworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGlobalNetworkResponse, CreateGlobalNetworkError&gt;&gt; CreateGlobalNetworkAsResult(CreateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteGlobalNetworkResponse&gt; DeleteGlobalNetwork(DeleteGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing global network. You must first delete all global network objects (devices, links, and sites), deregister all transit gateways, and delete any core networks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalNetworks.DeleteGlobalNetwork(new DeleteGlobalNetworkRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteGlobalNetworkResponse
}
catch (ApiException<DeleteGlobalNetworkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalNetworks.DeleteGlobalNetworkAsResult(new DeleteGlobalNetworkRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteGlobalNetworkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGlobalNetworkRequest](src/AmazonCloudWan/Requests/GlobalNetworks/DeleteGlobalNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteGlobalNetworkResponse](src/AmazonCloudWan/Models/DeleteGlobalNetworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteGlobalNetworkError](src/AmazonCloudWan/Errors/DeleteGlobalNetworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteGlobalNetworkResponse, DeleteGlobalNetworkError&gt;&gt; DeleteGlobalNetworkAsResult(DeleteGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeGlobalNetworksResponse&gt; DescribeGlobalNetworks(DescribeGlobalNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more global networks. By default, all global networks are described. To describe the objects in your global network, you must use the appropriate Get* action. For example, to list the transit gateways in your global network, use GetTransitGatewayRegistrations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalNetworks.DescribeGlobalNetworks(new DescribeGlobalNetworksRequest());
    // TODO: Handle 'response' of type DescribeGlobalNetworksResponse
}
catch (ApiException<DescribeGlobalNetworksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalNetworks.DescribeGlobalNetworksAsResult(new DescribeGlobalNetworksRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeGlobalNetworksResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGlobalNetworksRequest](src/AmazonCloudWan/Requests/GlobalNetworks/DescribeGlobalNetworksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeGlobalNetworksResponse](src/AmazonCloudWan/Models/DescribeGlobalNetworksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DescribeGlobalNetworksError](src/AmazonCloudWan/Errors/DescribeGlobalNetworksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeGlobalNetworksResponse, DescribeGlobalNetworksError&gt;&gt; DescribeGlobalNetworksAsResult(DescribeGlobalNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGlobalNetworkResponse&gt; UpdateGlobalNetwork(UpdateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing global network. To remove information for any of the parameters, specify an empty string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalNetworks.UpdateGlobalNetwork(new UpdateGlobalNetworkRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGlobalNetworkResponse
}
catch (ApiException<UpdateGlobalNetworkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalNetworks.UpdateGlobalNetworkAsResult(new UpdateGlobalNetworkRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateGlobalNetworkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGlobalNetworkRequest](src/AmazonCloudWan/Requests/GlobalNetworks/UpdateGlobalNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGlobalNetworkResponse](src/AmazonCloudWan/Models/UpdateGlobalNetworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateGlobalNetworkError](src/AmazonCloudWan/Errors/UpdateGlobalNetworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateGlobalNetworkResponse, UpdateGlobalNetworkError&gt;&gt; UpdateGlobalNetworkAsResult(UpdateGlobalNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LinkAssociations

> Source: [LinkAssociations](src/AmazonCloudWan/Api/LinkAssociations.cs)

<details>
<summary><code>Task&lt;AssociateLinkResponse&gt; AssociateLink(AssociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a link to a device. A device can be associated to multiple links and a link can be associated to multiple devices. The device and link must be in the same global network and the same site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LinkAssociations.AssociateLink(new AssociateLinkRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type AssociateLinkResponse
}
catch (ApiException<AssociateLinkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LinkAssociations.AssociateLinkAsResult(new AssociateLinkRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateLinkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateLinkRequest](src/AmazonCloudWan/Requests/LinkAssociations/AssociateLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateLinkResponse](src/AmazonCloudWan/Models/AssociateLinkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[AssociateLinkError](src/AmazonCloudWan/Errors/AssociateLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateLinkResponse, AssociateLinkError&gt;&gt; AssociateLinkAsResult(AssociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateLinkResponse&gt; DisassociateLink(DisassociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates an existing device from a link. You must first disassociate any customer gateways that are associated with the link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LinkAssociations.DisassociateLink(new DisassociateLinkRequest
    {
        GlobalNetworkId = "some example string",
        DeviceId = "some example string",
        LinkId = "some example string",
    });
    // TODO: Handle 'response' of type DisassociateLinkResponse
}
catch (ApiException<DisassociateLinkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LinkAssociations.DisassociateLinkAsResult(new DisassociateLinkRequest
{
    GlobalNetworkId = "some example string",
    DeviceId = "some example string",
    LinkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateLinkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateLinkRequest](src/AmazonCloudWan/Requests/LinkAssociations/DisassociateLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateLinkResponse](src/AmazonCloudWan/Models/DisassociateLinkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DisassociateLinkError](src/AmazonCloudWan/Errors/DisassociateLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateLinkResponse, DisassociateLinkError&gt;&gt; DisassociateLinkAsResult(DisassociateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLinkAssociationsResponse&gt; GetLinkAssociations(GetLinkAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the link associations for a device or a link. Either the device ID or the link ID must be specified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LinkAssociations.GetLinkAssociations(new GetLinkAssociationsRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetLinkAssociationsResponse
}
catch (ApiException<GetLinkAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LinkAssociations.GetLinkAssociationsAsResult(new GetLinkAssociationsRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLinkAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLinkAssociationsRequest](src/AmazonCloudWan/Requests/LinkAssociations/GetLinkAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLinkAssociationsResponse](src/AmazonCloudWan/Models/GetLinkAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetLinkAssociationsError](src/AmazonCloudWan/Errors/GetLinkAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLinkAssociationsResponse, GetLinkAssociationsError&gt;&gt; GetLinkAssociationsAsResult(GetLinkAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Links

> Source: [Links](src/AmazonCloudWan/Api/Links.cs)

<details>
<summary><code>Task&lt;CreateLinkResponse&gt; CreateLink(CreateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new link for a specified site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.CreateLink(new CreateLinkRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type CreateLinkResponse
}
catch (ApiException<CreateLinkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.CreateLinkAsResult(new CreateLinkRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLinkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLinkRequest](src/AmazonCloudWan/Requests/Links/CreateLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLinkResponse](src/AmazonCloudWan/Models/CreateLinkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateLinkError](src/AmazonCloudWan/Errors/CreateLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLinkResponse, CreateLinkError&gt;&gt; CreateLinkAsResult(CreateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteLinkResponse&gt; DeleteLink(DeleteLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing link. You must first disassociate the link from any devices and customer gateways.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.DeleteLink(new DeleteLinkRequest
    {
        GlobalNetworkId = "some example string",
        LinkId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteLinkResponse
}
catch (ApiException<DeleteLinkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.DeleteLinkAsResult(new DeleteLinkRequest
{
    GlobalNetworkId = "some example string",
    LinkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteLinkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLinkRequest](src/AmazonCloudWan/Requests/Links/DeleteLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteLinkResponse](src/AmazonCloudWan/Models/DeleteLinkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteLinkError](src/AmazonCloudWan/Errors/DeleteLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteLinkResponse, DeleteLinkError&gt;&gt; DeleteLinkAsResult(DeleteLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLinksResponse&gt; GetLinks(GetLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more links in a specified global network. If you specify the site ID, you cannot specify the type or provider in the same request. You can specify the type and provider in the same request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.GetLinks(new GetLinksRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type GetLinksResponse
}
catch (ApiException<GetLinksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.GetLinksAsResult(new GetLinksRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLinksResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLinksRequest](src/AmazonCloudWan/Requests/Links/GetLinksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLinksResponse](src/AmazonCloudWan/Models/GetLinksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetLinksError](src/AmazonCloudWan/Errors/GetLinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLinksResponse, GetLinksError&gt;&gt; GetLinksAsResult(GetLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateLinkResponse&gt; UpdateLink(UpdateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the details for an existing link. To remove information for any of the parameters, specify an empty string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.UpdateLink(new UpdateLinkRequest
    {
        GlobalNetworkId = "some example string",
        LinkId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateLinkResponse
}
catch (ApiException<UpdateLinkError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.UpdateLinkAsResult(new UpdateLinkRequest
{
    GlobalNetworkId = "some example string",
    LinkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateLinkResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLinkRequest](src/AmazonCloudWan/Requests/Links/UpdateLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateLinkResponse](src/AmazonCloudWan/Models/UpdateLinkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateLinkError](src/AmazonCloudWan/Errors/UpdateLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateLinkResponse, UpdateLinkError&gt;&gt; UpdateLinkAsResult(UpdateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloudWan/Api/Operations.cs)

<details>
<summary><code>Task&lt;AcceptAttachmentResponse&gt; AcceptAttachment(AcceptAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts a core network attachment request. Once the attachment request is accepted by a core network owner, the attachment is created and connected to a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AcceptAttachment(new AcceptAttachmentRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type AcceptAttachmentResponse
}
catch (ApiException<AcceptAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AcceptAttachmentAsResult(new AcceptAttachmentRequest
{
    AttachmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AcceptAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptAttachmentRequest](src/AmazonCloudWan/Requests/Operations/AcceptAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptAttachmentResponse](src/AmazonCloudWan/Models/AcceptAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[AcceptAttachmentError](src/AmazonCloudWan/Errors/AcceptAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AcceptAttachmentResponse, AcceptAttachmentError&gt;&gt; AcceptAttachmentAsResult(AcceptAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateConnectAttachmentResponse&gt; CreateConnectAttachment(CreateConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a core network Connect attachment from a specified core network attachment. A core network Connect attachment is a GRE-based tunnel attachment that you can use to establish a connection between a core network and an appliance. A core network Connect attachment uses an existing VPC attachment as the underlying transport mechanism.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateConnectAttachment(new CreateConnectAttachmentRequest());
    // TODO: Handle 'response' of type CreateConnectAttachmentResponse
}
catch (ApiException<CreateConnectAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateConnectAttachmentAsResult(new CreateConnectAttachmentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConnectAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectAttachmentRequest](src/AmazonCloudWan/Requests/Operations/CreateConnectAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectAttachmentResponse](src/AmazonCloudWan/Models/CreateConnectAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateConnectAttachmentError](src/AmazonCloudWan/Errors/CreateConnectAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConnectAttachmentResponse, CreateConnectAttachmentError&gt;&gt; CreateConnectAttachmentAsResult(CreateConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateCoreNetworkPrefixListAssociationResponse&gt; CreateCoreNetworkPrefixListAssociation(CreateCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an association between a core network and a prefix list for routing control.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateCoreNetworkPrefixListAssociation(
        new CreateCoreNetworkPrefixListAssociationRequest());
    // TODO: Handle 'response' of type CreateCoreNetworkPrefixListAssociationResponse
}
catch (ApiException<CreateCoreNetworkPrefixListAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateCoreNetworkPrefixListAssociationAsResult(
    new CreateCoreNetworkPrefixListAssociationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCoreNetworkPrefixListAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCoreNetworkPrefixListAssociationRequest](src/AmazonCloudWan/Requests/Operations/CreateCoreNetworkPrefixListAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCoreNetworkPrefixListAssociationResponse](src/AmazonCloudWan/Models/CreateCoreNetworkPrefixListAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateCoreNetworkPrefixListAssociationError](src/AmazonCloudWan/Errors/CreateCoreNetworkPrefixListAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCoreNetworkPrefixListAssociationResponse, CreateCoreNetworkPrefixListAssociationError&gt;&gt; CreateCoreNetworkPrefixListAssociationAsResult(CreateCoreNetworkPrefixListAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSiteToSiteVpnAttachmentResponse&gt; CreateSiteToSiteVpnAttachment(CreateSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Web Services site-to-site VPN attachment on an edge location of a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateSiteToSiteVpnAttachment(new CreateSiteToSiteVpnAttachmentRequest());
    // TODO: Handle 'response' of type CreateSiteToSiteVpnAttachmentResponse
}
catch (ApiException<CreateSiteToSiteVpnAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateSiteToSiteVpnAttachmentAsResult(new CreateSiteToSiteVpnAttachmentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSiteToSiteVpnAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSiteToSiteVpnAttachmentRequest](src/AmazonCloudWan/Requests/Operations/CreateSiteToSiteVpnAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSiteToSiteVpnAttachmentResponse](src/AmazonCloudWan/Models/CreateSiteToSiteVpnAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateSiteToSiteVpnAttachmentError](src/AmazonCloudWan/Errors/CreateSiteToSiteVpnAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSiteToSiteVpnAttachmentResponse, CreateSiteToSiteVpnAttachmentError&gt;&gt; CreateSiteToSiteVpnAttachmentAsResult(CreateSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateTransitGatewayPeeringResponse&gt; CreateTransitGatewayPeering(CreateTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transit gateway peering connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateTransitGatewayPeering(new CreateTransitGatewayPeeringRequest());
    // TODO: Handle 'response' of type CreateTransitGatewayPeeringResponse
}
catch (ApiException<CreateTransitGatewayPeeringError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateTransitGatewayPeeringAsResult(new CreateTransitGatewayPeeringRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateTransitGatewayPeeringResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTransitGatewayPeeringRequest](src/AmazonCloudWan/Requests/Operations/CreateTransitGatewayPeeringRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTransitGatewayPeeringResponse](src/AmazonCloudWan/Models/CreateTransitGatewayPeeringResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateTransitGatewayPeeringError](src/AmazonCloudWan/Errors/CreateTransitGatewayPeeringError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateTransitGatewayPeeringResponse, CreateTransitGatewayPeeringError&gt;&gt; CreateTransitGatewayPeeringAsResult(CreateTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateTransitGatewayRouteTableAttachmentResponse&gt; CreateTransitGatewayRouteTableAttachment(CreateTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transit gateway route table attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateTransitGatewayRouteTableAttachment(
        new CreateTransitGatewayRouteTableAttachmentRequest());
    // TODO: Handle 'response' of type CreateTransitGatewayRouteTableAttachmentResponse
}
catch (ApiException<CreateTransitGatewayRouteTableAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateTransitGatewayRouteTableAttachmentAsResult(
    new CreateTransitGatewayRouteTableAttachmentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateTransitGatewayRouteTableAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTransitGatewayRouteTableAttachmentRequest](src/AmazonCloudWan/Requests/Operations/CreateTransitGatewayRouteTableAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTransitGatewayRouteTableAttachmentResponse](src/AmazonCloudWan/Models/CreateTransitGatewayRouteTableAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateTransitGatewayRouteTableAttachmentError](src/AmazonCloudWan/Errors/CreateTransitGatewayRouteTableAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateTransitGatewayRouteTableAttachmentResponse, CreateTransitGatewayRouteTableAttachmentError&gt;&gt; CreateTransitGatewayRouteTableAttachmentAsResult(CreateTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAttachmentResponse&gt; DeleteAttachment(DeleteAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an attachment. Supports all attachment types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteAttachment(new DeleteAttachmentRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAttachmentResponse
}
catch (ApiException<DeleteAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteAttachmentAsResult(new DeleteAttachmentRequest
{
    AttachmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAttachmentRequest](src/AmazonCloudWan/Requests/Operations/DeleteAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAttachmentResponse](src/AmazonCloudWan/Models/DeleteAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteAttachmentError](src/AmazonCloudWan/Errors/DeleteAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAttachmentResponse, DeleteAttachmentError&gt;&gt; DeleteAttachmentAsResult(DeleteAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCoreNetworkPolicyVersionResponse&gt; DeleteCoreNetworkPolicyVersion(DeleteCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a policy version from a core network. You can't delete the current LIVE policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteCoreNetworkPolicyVersion(new DeleteCoreNetworkPolicyVersionRequest
    {
        CoreNetworkId = "some example string",
        PolicyVersionId = 1,
    });
    // TODO: Handle 'response' of type DeleteCoreNetworkPolicyVersionResponse
}
catch (ApiException<DeleteCoreNetworkPolicyVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteCoreNetworkPolicyVersionAsResult(new DeleteCoreNetworkPolicyVersionRequest
{
    CoreNetworkId = "some example string",
    PolicyVersionId = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteCoreNetworkPolicyVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCoreNetworkPolicyVersionRequest](src/AmazonCloudWan/Requests/Operations/DeleteCoreNetworkPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCoreNetworkPolicyVersionResponse](src/AmazonCloudWan/Models/DeleteCoreNetworkPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteCoreNetworkPolicyVersionError](src/AmazonCloudWan/Errors/DeleteCoreNetworkPolicyVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteCoreNetworkPolicyVersionResponse, DeleteCoreNetworkPolicyVersionError&gt;&gt; DeleteCoreNetworkPolicyVersionAsResult(DeleteCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePeeringResponse&gt; DeletePeering(DeletePeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing peering connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeletePeering(new DeletePeeringRequest
    {
        PeeringId = "some example string",
    });
    // TODO: Handle 'response' of type DeletePeeringResponse
}
catch (ApiException<DeletePeeringError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeletePeeringAsResult(new DeletePeeringRequest
{
    PeeringId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeletePeeringResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePeeringRequest](src/AmazonCloudWan/Requests/Operations/DeletePeeringRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePeeringResponse](src/AmazonCloudWan/Models/DeletePeeringResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeletePeeringError](src/AmazonCloudWan/Errors/DeletePeeringError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeletePeeringResponse, DeletePeeringError&gt;&gt; DeletePeeringAsResult(DeletePeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ExecuteCoreNetworkChangeSet(ExecuteCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes a change set on your core network. Deploys changes globally based on the policy submitted..

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ExecuteCoreNetworkChangeSet(new ExecuteCoreNetworkChangeSetRequest
    {
        CoreNetworkId = "some example string",
        PolicyVersionId = 1,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ExecuteCoreNetworkChangeSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ExecuteCoreNetworkChangeSetAsResult(new ExecuteCoreNetworkChangeSetRequest
{
    CoreNetworkId = "some example string",
    PolicyVersionId = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteCoreNetworkChangeSetRequest](src/AmazonCloudWan/Requests/Operations/ExecuteCoreNetworkChangeSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ExecuteCoreNetworkChangeSetError](src/AmazonCloudWan/Errors/ExecuteCoreNetworkChangeSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, ExecuteCoreNetworkChangeSetError&gt;&gt; ExecuteCoreNetworkChangeSetAsResult(ExecuteCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectAttachmentResponse&gt; GetConnectAttachment(GetConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a core network Connect attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetConnectAttachment(new GetConnectAttachmentRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectAttachmentResponse
}
catch (ApiException<GetConnectAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetConnectAttachmentAsResult(new GetConnectAttachmentRequest
{
    AttachmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConnectAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectAttachmentRequest](src/AmazonCloudWan/Requests/Operations/GetConnectAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectAttachmentResponse](src/AmazonCloudWan/Models/GetConnectAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetConnectAttachmentError](src/AmazonCloudWan/Errors/GetConnectAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConnectAttachmentResponse, GetConnectAttachmentError&gt;&gt; GetConnectAttachmentAsResult(GetConnectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoreNetworkChangeEventsResponse&gt; GetCoreNetworkChangeEvents(GetCoreNetworkChangeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a core network change event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetCoreNetworkChangeEvents(new GetCoreNetworkChangeEventsRequest
    {
        CoreNetworkId = "some example string",
        PolicyVersionId = 1,
    });
    // TODO: Handle 'response' of type GetCoreNetworkChangeEventsResponse
}
catch (ApiException<GetCoreNetworkChangeEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCoreNetworkChangeEventsAsResult(new GetCoreNetworkChangeEventsRequest
{
    CoreNetworkId = "some example string",
    PolicyVersionId = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoreNetworkChangeEventsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoreNetworkChangeEventsRequest](src/AmazonCloudWan/Requests/Operations/GetCoreNetworkChangeEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoreNetworkChangeEventsResponse](src/AmazonCloudWan/Models/GetCoreNetworkChangeEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetCoreNetworkChangeEventsError](src/AmazonCloudWan/Errors/GetCoreNetworkChangeEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoreNetworkChangeEventsResponse, GetCoreNetworkChangeEventsError&gt;&gt; GetCoreNetworkChangeEventsAsResult(GetCoreNetworkChangeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoreNetworkChangeSetResponse&gt; GetCoreNetworkChangeSet(GetCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a change set between the LIVE core network policy and a submitted policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetCoreNetworkChangeSet(new GetCoreNetworkChangeSetRequest
    {
        CoreNetworkId = "some example string",
        PolicyVersionId = 1,
    });
    // TODO: Handle 'response' of type GetCoreNetworkChangeSetResponse
}
catch (ApiException<GetCoreNetworkChangeSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCoreNetworkChangeSetAsResult(new GetCoreNetworkChangeSetRequest
{
    CoreNetworkId = "some example string",
    PolicyVersionId = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoreNetworkChangeSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoreNetworkChangeSetRequest](src/AmazonCloudWan/Requests/Operations/GetCoreNetworkChangeSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoreNetworkChangeSetResponse](src/AmazonCloudWan/Models/GetCoreNetworkChangeSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetCoreNetworkChangeSetError](src/AmazonCloudWan/Errors/GetCoreNetworkChangeSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoreNetworkChangeSetResponse, GetCoreNetworkChangeSetError&gt;&gt; GetCoreNetworkChangeSetAsResult(GetCoreNetworkChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoreNetworkPolicyResponse&gt; GetCoreNetworkPolicy(GetCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about a core network policy. You can get details about your current live policy or any previous policy version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetCoreNetworkPolicy(new GetCoreNetworkPolicyRequest
    {
        CoreNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetCoreNetworkPolicyResponse
}
catch (ApiException<GetCoreNetworkPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCoreNetworkPolicyAsResult(new GetCoreNetworkPolicyRequest
{
    CoreNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoreNetworkPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoreNetworkPolicyRequest](src/AmazonCloudWan/Requests/Operations/GetCoreNetworkPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoreNetworkPolicyResponse](src/AmazonCloudWan/Models/GetCoreNetworkPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetCoreNetworkPolicyError](src/AmazonCloudWan/Errors/GetCoreNetworkPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoreNetworkPolicyResponse, GetCoreNetworkPolicyError&gt;&gt; GetCoreNetworkPolicyAsResult(GetCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkResourceCountsResponse&gt; GetNetworkResourceCounts(GetNetworkResourceCountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the count of network resources, by resource type, for the specified global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetNetworkResourceCounts(new GetNetworkResourceCountsRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetNetworkResourceCountsResponse
}
catch (ApiException<GetNetworkResourceCountsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetNetworkResourceCountsAsResult(new GetNetworkResourceCountsRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetNetworkResourceCountsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkResourceCountsRequest](src/AmazonCloudWan/Requests/Operations/GetNetworkResourceCountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkResourceCountsResponse](src/AmazonCloudWan/Models/GetNetworkResourceCountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetNetworkResourceCountsError](src/AmazonCloudWan/Errors/GetNetworkResourceCountsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetNetworkResourceCountsResponse, GetNetworkResourceCountsError&gt;&gt; GetNetworkResourceCountsAsResult(GetNetworkResourceCountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkResourceRelationshipsResponse&gt; GetNetworkResourceRelationships(GetNetworkResourceRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the network resource relationships for the specified global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetNetworkResourceRelationships(new GetNetworkResourceRelationshipsRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetNetworkResourceRelationshipsResponse
}
catch (ApiException<GetNetworkResourceRelationshipsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetNetworkResourceRelationshipsAsResult(new GetNetworkResourceRelationshipsRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetNetworkResourceRelationshipsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkResourceRelationshipsRequest](src/AmazonCloudWan/Requests/Operations/GetNetworkResourceRelationshipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkResourceRelationshipsResponse](src/AmazonCloudWan/Models/GetNetworkResourceRelationshipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetNetworkResourceRelationshipsError](src/AmazonCloudWan/Errors/GetNetworkResourceRelationshipsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetNetworkResourceRelationshipsResponse, GetNetworkResourceRelationshipsError&gt;&gt; GetNetworkResourceRelationshipsAsResult(GetNetworkResourceRelationshipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkResourcesResponse&gt; GetNetworkResources(GetNetworkResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the network resources for the specified global network. The results include information from the corresponding Describe call for the resource, minus any sensitive information such as pre-shared keys.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetNetworkResources(new GetNetworkResourcesRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetNetworkResourcesResponse
}
catch (ApiException<GetNetworkResourcesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetNetworkResourcesAsResult(new GetNetworkResourcesRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetNetworkResourcesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkResourcesRequest](src/AmazonCloudWan/Requests/Operations/GetNetworkResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkResourcesResponse](src/AmazonCloudWan/Models/GetNetworkResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetNetworkResourcesError](src/AmazonCloudWan/Errors/GetNetworkResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetNetworkResourcesResponse, GetNetworkResourcesError&gt;&gt; GetNetworkResourcesAsResult(GetNetworkResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkRoutesResponse&gt; GetNetworkRoutes(GetNetworkRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the network routes of the specified global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetNetworkRoutes(new GetNetworkRoutesRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetNetworkRoutesResponse
}
catch (ApiException<GetNetworkRoutesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetNetworkRoutesAsResult(new GetNetworkRoutesRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetNetworkRoutesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkRoutesRequest](src/AmazonCloudWan/Requests/Operations/GetNetworkRoutesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkRoutesResponse](src/AmazonCloudWan/Models/GetNetworkRoutesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetNetworkRoutesError](src/AmazonCloudWan/Errors/GetNetworkRoutesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetNetworkRoutesResponse, GetNetworkRoutesError&gt;&gt; GetNetworkRoutesAsResult(GetNetworkRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkTelemetryResponse&gt; GetNetworkTelemetry(GetNetworkTelemetryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the network telemetry of the specified global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetNetworkTelemetry(new GetNetworkTelemetryRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetNetworkTelemetryResponse
}
catch (ApiException<GetNetworkTelemetryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetNetworkTelemetryAsResult(new GetNetworkTelemetryRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetNetworkTelemetryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkTelemetryRequest](src/AmazonCloudWan/Requests/Operations/GetNetworkTelemetryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkTelemetryResponse](src/AmazonCloudWan/Models/GetNetworkTelemetryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetNetworkTelemetryError](src/AmazonCloudWan/Errors/GetNetworkTelemetryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetNetworkTelemetryResponse, GetNetworkTelemetryError&gt;&gt; GetNetworkTelemetryAsResult(GetNetworkTelemetryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRouteAnalysisResponse&gt; GetRouteAnalysis(GetRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified route analysis.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRouteAnalysis(new GetRouteAnalysisRequest
    {
        GlobalNetworkId = "some example string",
        RouteAnalysisId = "some example string",
    });
    // TODO: Handle 'response' of type GetRouteAnalysisResponse
}
catch (ApiException<GetRouteAnalysisError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetRouteAnalysisAsResult(new GetRouteAnalysisRequest
{
    GlobalNetworkId = "some example string",
    RouteAnalysisId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRouteAnalysisResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRouteAnalysisRequest](src/AmazonCloudWan/Requests/Operations/GetRouteAnalysisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRouteAnalysisResponse](src/AmazonCloudWan/Models/GetRouteAnalysisResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetRouteAnalysisError](src/AmazonCloudWan/Errors/GetRouteAnalysisError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRouteAnalysisResponse, GetRouteAnalysisError&gt;&gt; GetRouteAnalysisAsResult(GetRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSiteToSiteVpnAttachmentResponse&gt; GetSiteToSiteVpnAttachment(GetSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a site-to-site VPN attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSiteToSiteVpnAttachment(new GetSiteToSiteVpnAttachmentRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetSiteToSiteVpnAttachmentResponse
}
catch (ApiException<GetSiteToSiteVpnAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSiteToSiteVpnAttachmentAsResult(new GetSiteToSiteVpnAttachmentRequest
{
    AttachmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSiteToSiteVpnAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSiteToSiteVpnAttachmentRequest](src/AmazonCloudWan/Requests/Operations/GetSiteToSiteVpnAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSiteToSiteVpnAttachmentResponse](src/AmazonCloudWan/Models/GetSiteToSiteVpnAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetSiteToSiteVpnAttachmentError](src/AmazonCloudWan/Errors/GetSiteToSiteVpnAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSiteToSiteVpnAttachmentResponse, GetSiteToSiteVpnAttachmentError&gt;&gt; GetSiteToSiteVpnAttachmentAsResult(GetSiteToSiteVpnAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTransitGatewayPeeringResponse&gt; GetTransitGatewayPeering(GetTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a transit gateway peer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTransitGatewayPeering(new GetTransitGatewayPeeringRequest
    {
        PeeringId = "some example string",
    });
    // TODO: Handle 'response' of type GetTransitGatewayPeeringResponse
}
catch (ApiException<GetTransitGatewayPeeringError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTransitGatewayPeeringAsResult(new GetTransitGatewayPeeringRequest
{
    PeeringId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTransitGatewayPeeringResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransitGatewayPeeringRequest](src/AmazonCloudWan/Requests/Operations/GetTransitGatewayPeeringRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTransitGatewayPeeringResponse](src/AmazonCloudWan/Models/GetTransitGatewayPeeringResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetTransitGatewayPeeringError](src/AmazonCloudWan/Errors/GetTransitGatewayPeeringError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTransitGatewayPeeringResponse, GetTransitGatewayPeeringError&gt;&gt; GetTransitGatewayPeeringAsResult(GetTransitGatewayPeeringRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTransitGatewayRouteTableAttachmentResponse&gt; GetTransitGatewayRouteTableAttachment(GetTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a transit gateway route table attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTransitGatewayRouteTableAttachment(
        new GetTransitGatewayRouteTableAttachmentRequest { AttachmentId = "some example string" });
    // TODO: Handle 'response' of type GetTransitGatewayRouteTableAttachmentResponse
}
catch (ApiException<GetTransitGatewayRouteTableAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTransitGatewayRouteTableAttachmentAsResult(
    new GetTransitGatewayRouteTableAttachmentRequest { AttachmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTransitGatewayRouteTableAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransitGatewayRouteTableAttachmentRequest](src/AmazonCloudWan/Requests/Operations/GetTransitGatewayRouteTableAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTransitGatewayRouteTableAttachmentResponse](src/AmazonCloudWan/Models/GetTransitGatewayRouteTableAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetTransitGatewayRouteTableAttachmentError](src/AmazonCloudWan/Errors/GetTransitGatewayRouteTableAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTransitGatewayRouteTableAttachmentResponse, GetTransitGatewayRouteTableAttachmentError&gt;&gt; GetTransitGatewayRouteTableAttachmentAsResult(GetTransitGatewayRouteTableAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAttachmentNatConfigurationsResponse&gt; ListAttachmentNatConfigurations(ListAttachmentNatConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the NAT configurations of core network attachments. You must specify either a core network ID or an attachment ID. Only the core network owner can list NAT configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAttachmentNatConfigurations(
        new ListAttachmentNatConfigurationsRequest());
    // TODO: Handle 'response' of type ListAttachmentNatConfigurationsResponse
}
catch (ApiException<ListAttachmentNatConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAttachmentNatConfigurationsAsResult(
    new ListAttachmentNatConfigurationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAttachmentNatConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachmentNatConfigurationsRequest](src/AmazonCloudWan/Requests/Operations/ListAttachmentNatConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAttachmentNatConfigurationsResponse](src/AmazonCloudWan/Models/ListAttachmentNatConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListAttachmentNatConfigurationsError](src/AmazonCloudWan/Errors/ListAttachmentNatConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAttachmentNatConfigurationsResponse, ListAttachmentNatConfigurationsError&gt;&gt; ListAttachmentNatConfigurationsAsResult(ListAttachmentNatConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAttachmentRoutingPolicyAssociationsResponse&gt; ListAttachmentRoutingPolicyAssociations(ListAttachmentRoutingPolicyAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the routing policy associations for attachments in a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAttachmentRoutingPolicyAssociations(
        new ListAttachmentRoutingPolicyAssociationsRequest { CoreNetworkId = "some example string" });
    // TODO: Handle 'response' of type ListAttachmentRoutingPolicyAssociationsResponse
}
catch (ApiException<ListAttachmentRoutingPolicyAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAttachmentRoutingPolicyAssociationsAsResult(
    new ListAttachmentRoutingPolicyAssociationsRequest { CoreNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAttachmentRoutingPolicyAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachmentRoutingPolicyAssociationsRequest](src/AmazonCloudWan/Requests/Operations/ListAttachmentRoutingPolicyAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAttachmentRoutingPolicyAssociationsResponse](src/AmazonCloudWan/Models/ListAttachmentRoutingPolicyAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListAttachmentRoutingPolicyAssociationsError](src/AmazonCloudWan/Errors/ListAttachmentRoutingPolicyAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAttachmentRoutingPolicyAssociationsResponse, ListAttachmentRoutingPolicyAssociationsError&gt;&gt; ListAttachmentRoutingPolicyAssociationsAsResult(ListAttachmentRoutingPolicyAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAttachmentsResponse&gt; ListAttachments(ListAttachmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of core network attachments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAttachments(new ListAttachmentsRequest());
    // TODO: Handle 'response' of type ListAttachmentsResponse
}
catch (ApiException<ListAttachmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAttachmentsAsResult(new ListAttachmentsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAttachmentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachmentsRequest](src/AmazonCloudWan/Requests/Operations/ListAttachmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAttachmentsResponse](src/AmazonCloudWan/Models/ListAttachmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListAttachmentsError](src/AmazonCloudWan/Errors/ListAttachmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAttachmentsResponse, ListAttachmentsError&gt;&gt; ListAttachmentsAsResult(ListAttachmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoreNetworkPolicyVersionsResponse&gt; ListCoreNetworkPolicyVersions(ListCoreNetworkPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of core network policy versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCoreNetworkPolicyVersions(new ListCoreNetworkPolicyVersionsRequest
    {
        CoreNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type ListCoreNetworkPolicyVersionsResponse
}
catch (ApiException<ListCoreNetworkPolicyVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListCoreNetworkPolicyVersionsAsResult(new ListCoreNetworkPolicyVersionsRequest
{
    CoreNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoreNetworkPolicyVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoreNetworkPolicyVersionsRequest](src/AmazonCloudWan/Requests/Operations/ListCoreNetworkPolicyVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoreNetworkPolicyVersionsResponse](src/AmazonCloudWan/Models/ListCoreNetworkPolicyVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListCoreNetworkPolicyVersionsError](src/AmazonCloudWan/Errors/ListCoreNetworkPolicyVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoreNetworkPolicyVersionsResponse, ListCoreNetworkPolicyVersionsError&gt;&gt; ListCoreNetworkPolicyVersionsAsResult(ListCoreNetworkPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoreNetworkPrefixListAssociationsResponse&gt; ListCoreNetworkPrefixListAssociations(ListCoreNetworkPrefixListAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the prefix list associations for a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCoreNetworkPrefixListAssociations(
        new ListCoreNetworkPrefixListAssociationsRequest { CoreNetworkId = "some example string" });
    // TODO: Handle 'response' of type ListCoreNetworkPrefixListAssociationsResponse
}
catch (ApiException<ListCoreNetworkPrefixListAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListCoreNetworkPrefixListAssociationsAsResult(
    new ListCoreNetworkPrefixListAssociationsRequest { CoreNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoreNetworkPrefixListAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoreNetworkPrefixListAssociationsRequest](src/AmazonCloudWan/Requests/Operations/ListCoreNetworkPrefixListAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoreNetworkPrefixListAssociationsResponse](src/AmazonCloudWan/Models/ListCoreNetworkPrefixListAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListCoreNetworkPrefixListAssociationsError](src/AmazonCloudWan/Errors/ListCoreNetworkPrefixListAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoreNetworkPrefixListAssociationsResponse, ListCoreNetworkPrefixListAssociationsError&gt;&gt; ListCoreNetworkPrefixListAssociationsAsResult(ListCoreNetworkPrefixListAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoreNetworkRoutingInformationResponse&gt; ListCoreNetworkRoutingInformation(ListCoreNetworkRoutingInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists routing information for a core network, including routes and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCoreNetworkRoutingInformation(
        new ListCoreNetworkRoutingInformationRequest { CoreNetworkId = "some example string" });
    // TODO: Handle 'response' of type ListCoreNetworkRoutingInformationResponse
}
catch (ApiException<ListCoreNetworkRoutingInformationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListCoreNetworkRoutingInformationAsResult(
    new ListCoreNetworkRoutingInformationRequest { CoreNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoreNetworkRoutingInformationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoreNetworkRoutingInformationRequest](src/AmazonCloudWan/Requests/Operations/ListCoreNetworkRoutingInformationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoreNetworkRoutingInformationResponse](src/AmazonCloudWan/Models/ListCoreNetworkRoutingInformationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListCoreNetworkRoutingInformationError](src/AmazonCloudWan/Errors/ListCoreNetworkRoutingInformationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoreNetworkRoutingInformationResponse, ListCoreNetworkRoutingInformationError&gt;&gt; ListCoreNetworkRoutingInformationAsResult(ListCoreNetworkRoutingInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOrganizationServiceAccessStatusResponse&gt; ListOrganizationServiceAccessStatus(ListOrganizationServiceAccessStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of the Service Linked Role (SLR) deployment for the accounts in a given Amazon Web Services Organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListOrganizationServiceAccessStatus(
        new ListOrganizationServiceAccessStatusRequest());
    // TODO: Handle 'response' of type ListOrganizationServiceAccessStatusResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListOrganizationServiceAccessStatusAsResult(
    new ListOrganizationServiceAccessStatusRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListOrganizationServiceAccessStatusResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOrganizationServiceAccessStatusRequest](src/AmazonCloudWan/Requests/Operations/ListOrganizationServiceAccessStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOrganizationServiceAccessStatusResponse](src/AmazonCloudWan/Models/ListOrganizationServiceAccessStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudWan/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListOrganizationServiceAccessStatusResponse, RawError&gt;&gt; ListOrganizationServiceAccessStatusAsResult(ListOrganizationServiceAccessStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPeeringsResponse&gt; ListPeerings(ListPeeringsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the peerings for a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPeerings(new ListPeeringsRequest());
    // TODO: Handle 'response' of type ListPeeringsResponse
}
catch (ApiException<ListPeeringsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListPeeringsAsResult(new ListPeeringsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPeeringsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPeeringsRequest](src/AmazonCloudWan/Requests/Operations/ListPeeringsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPeeringsResponse](src/AmazonCloudWan/Models/ListPeeringsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListPeeringsError](src/AmazonCloudWan/Errors/ListPeeringsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPeeringsResponse, ListPeeringsError&gt;&gt; ListPeeringsAsResult(ListPeeringsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAttachmentRoutingPolicyLabelResponse&gt; PutAttachmentRoutingPolicyLabel(PutAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a routing policy label to an attachment for traffic routing decisions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutAttachmentRoutingPolicyLabel(
        new PutAttachmentRoutingPolicyLabelRequest());
    // TODO: Handle 'response' of type PutAttachmentRoutingPolicyLabelResponse
}
catch (ApiException<PutAttachmentRoutingPolicyLabelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutAttachmentRoutingPolicyLabelAsResult(
    new PutAttachmentRoutingPolicyLabelRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutAttachmentRoutingPolicyLabelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAttachmentRoutingPolicyLabelRequest](src/AmazonCloudWan/Requests/Operations/PutAttachmentRoutingPolicyLabelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAttachmentRoutingPolicyLabelResponse](src/AmazonCloudWan/Models/PutAttachmentRoutingPolicyLabelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[PutAttachmentRoutingPolicyLabelError](src/AmazonCloudWan/Errors/PutAttachmentRoutingPolicyLabelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutAttachmentRoutingPolicyLabelResponse, PutAttachmentRoutingPolicyLabelError&gt;&gt; PutAttachmentRoutingPolicyLabelAsResult(PutAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutCoreNetworkPolicyResponse&gt; PutCoreNetworkPolicy(PutCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new, immutable version of a core network policy. A subsequent change set is created showing the differences between the LIVE policy and the submitted policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutCoreNetworkPolicy(new PutCoreNetworkPolicyRequest
    {
        CoreNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type PutCoreNetworkPolicyResponse
}
catch (ApiException<PutCoreNetworkPolicyError> ex)
{
    if (ex.Error.TryGetCoreNetworkPolicyException(out var error))
    {
        // TODO: Handle 'error' of type CoreNetworkPolicyException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutCoreNetworkPolicyAsResult(new PutCoreNetworkPolicyRequest
{
    CoreNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutCoreNetworkPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCoreNetworkPolicyException(out var payload))
    {
        // TODO: Handle 'payload' of type CoreNetworkPolicyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCoreNetworkPolicyRequest](src/AmazonCloudWan/Requests/Operations/PutCoreNetworkPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutCoreNetworkPolicyResponse](src/AmazonCloudWan/Models/PutCoreNetworkPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[PutCoreNetworkPolicyError](src/AmazonCloudWan/Errors/PutCoreNetworkPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutCoreNetworkPolicyResponse, PutCoreNetworkPolicyError&gt;&gt; PutCoreNetworkPolicyAsResult(PutCoreNetworkPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RejectAttachmentResponse&gt; RejectAttachment(RejectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects a core network attachment request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RejectAttachment(new RejectAttachmentRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type RejectAttachmentResponse
}
catch (ApiException<RejectAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RejectAttachmentAsResult(new RejectAttachmentRequest
{
    AttachmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RejectAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectAttachmentRequest](src/AmazonCloudWan/Requests/Operations/RejectAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RejectAttachmentResponse](src/AmazonCloudWan/Models/RejectAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[RejectAttachmentError](src/AmazonCloudWan/Errors/RejectAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RejectAttachmentResponse, RejectAttachmentError&gt;&gt; RejectAttachmentAsResult(RejectAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveAttachmentRoutingPolicyLabelResponse&gt; RemoveAttachmentRoutingPolicyLabel(RemoveAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a routing policy label from an attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemoveAttachmentRoutingPolicyLabel(
        new RemoveAttachmentRoutingPolicyLabelRequest
        {
            CoreNetworkId = "some example string",
            AttachmentId = "some example string",
        });
    // TODO: Handle 'response' of type RemoveAttachmentRoutingPolicyLabelResponse
}
catch (ApiException<RemoveAttachmentRoutingPolicyLabelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveAttachmentRoutingPolicyLabelAsResult(
    new RemoveAttachmentRoutingPolicyLabelRequest
    {
        CoreNetworkId = "some example string",
        AttachmentId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveAttachmentRoutingPolicyLabelResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveAttachmentRoutingPolicyLabelRequest](src/AmazonCloudWan/Requests/Operations/RemoveAttachmentRoutingPolicyLabelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveAttachmentRoutingPolicyLabelResponse](src/AmazonCloudWan/Models/RemoveAttachmentRoutingPolicyLabelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[RemoveAttachmentRoutingPolicyLabelError](src/AmazonCloudWan/Errors/RemoveAttachmentRoutingPolicyLabelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveAttachmentRoutingPolicyLabelResponse, RemoveAttachmentRoutingPolicyLabelError&gt;&gt; RemoveAttachmentRoutingPolicyLabelAsResult(RemoveAttachmentRoutingPolicyLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RestoreCoreNetworkPolicyVersionResponse&gt; RestoreCoreNetworkPolicyVersion(RestoreCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores a previous policy version as a new, immutable version of a core network policy. A subsequent change set is created showing the differences between the LIVE policy and restored policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RestoreCoreNetworkPolicyVersion(new RestoreCoreNetworkPolicyVersionRequest
    {
        CoreNetworkId = "some example string",
        PolicyVersionId = 1,
    });
    // TODO: Handle 'response' of type RestoreCoreNetworkPolicyVersionResponse
}
catch (ApiException<RestoreCoreNetworkPolicyVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RestoreCoreNetworkPolicyVersionAsResult(new RestoreCoreNetworkPolicyVersionRequest
{
    CoreNetworkId = "some example string",
    PolicyVersionId = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RestoreCoreNetworkPolicyVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreCoreNetworkPolicyVersionRequest](src/AmazonCloudWan/Requests/Operations/RestoreCoreNetworkPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RestoreCoreNetworkPolicyVersionResponse](src/AmazonCloudWan/Models/RestoreCoreNetworkPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[RestoreCoreNetworkPolicyVersionError](src/AmazonCloudWan/Errors/RestoreCoreNetworkPolicyVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RestoreCoreNetworkPolicyVersionResponse, RestoreCoreNetworkPolicyVersionError&gt;&gt; RestoreCoreNetworkPolicyVersionAsResult(RestoreCoreNetworkPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartOrganizationServiceAccessUpdateResponse&gt; StartOrganizationServiceAccessUpdate(StartOrganizationServiceAccessUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the Network Manager service for an Amazon Web Services Organization. This can only be called by a management account within the organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartOrganizationServiceAccessUpdate(
        new StartOrganizationServiceAccessUpdateRequest());
    // TODO: Handle 'response' of type StartOrganizationServiceAccessUpdateResponse
}
catch (ApiException<StartOrganizationServiceAccessUpdateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartOrganizationServiceAccessUpdateAsResult(
    new StartOrganizationServiceAccessUpdateRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartOrganizationServiceAccessUpdateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartOrganizationServiceAccessUpdateRequest](src/AmazonCloudWan/Requests/Operations/StartOrganizationServiceAccessUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartOrganizationServiceAccessUpdateResponse](src/AmazonCloudWan/Models/StartOrganizationServiceAccessUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[StartOrganizationServiceAccessUpdateError](src/AmazonCloudWan/Errors/StartOrganizationServiceAccessUpdateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartOrganizationServiceAccessUpdateResponse, StartOrganizationServiceAccessUpdateError&gt;&gt; StartOrganizationServiceAccessUpdateAsResult(StartOrganizationServiceAccessUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartRouteAnalysisResponse&gt; StartRouteAnalysis(StartRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts analyzing the routing path between the specified source and destination. For more information, see Route Analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartRouteAnalysis(new StartRouteAnalysisRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type StartRouteAnalysisResponse
}
catch (ApiException<StartRouteAnalysisError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartRouteAnalysisAsResult(new StartRouteAnalysisRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartRouteAnalysisResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartRouteAnalysisRequest](src/AmazonCloudWan/Requests/Operations/StartRouteAnalysisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartRouteAnalysisResponse](src/AmazonCloudWan/Models/StartRouteAnalysisResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[StartRouteAnalysisError](src/AmazonCloudWan/Errors/StartRouteAnalysisError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartRouteAnalysisResponse, StartRouteAnalysisError&gt;&gt; StartRouteAnalysisAsResult(StartRouteAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAttachmentNatConfigurationResponse&gt; UpdateAttachmentNatConfiguration(UpdateAttachmentNatConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the NAT configuration of a core network attachment. You can enable or disable NAT gateway support, specify whether the core network installs system routes for the NAT CIDR blocks, and replace the NAT rules of the attachment. Specify at least one of NatGatewaySupport, NatSystemRouteSupport, or NatGatewayRules. Only the core network owner can update the NAT configuration of an attachment. The attachment must be in the AVAILABLE, PENDING_ATTACHMENT_ACCEPTANCE, or PENDING_TAG_ACCEPTANCE state. Changes are applied asynchronously, and the attachment is in the UPDATING state while they are applied. If the attachment is pending acceptance, the NAT configuration is stored and is applied after the attachment is accepted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateAttachmentNatConfiguration(new UpdateAttachmentNatConfigurationRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAttachmentNatConfigurationResponse
}
catch (ApiException<UpdateAttachmentNatConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateAttachmentNatConfigurationAsResult(
    new UpdateAttachmentNatConfigurationRequest { AttachmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAttachmentNatConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAttachmentNatConfigurationRequest](src/AmazonCloudWan/Requests/Operations/UpdateAttachmentNatConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAttachmentNatConfigurationResponse](src/AmazonCloudWan/Models/UpdateAttachmentNatConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateAttachmentNatConfigurationError](src/AmazonCloudWan/Errors/UpdateAttachmentNatConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAttachmentNatConfigurationResponse, UpdateAttachmentNatConfigurationError&gt;&gt; UpdateAttachmentNatConfigurationAsResult(UpdateAttachmentNatConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateNetworkResourceMetadataResponse&gt; UpdateNetworkResourceMetadata(UpdateNetworkResourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the resource metadata for the specified global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateNetworkResourceMetadata(new UpdateNetworkResourceMetadataRequest
    {
        GlobalNetworkId = "some example string",
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateNetworkResourceMetadataResponse
}
catch (ApiException<UpdateNetworkResourceMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateNetworkResourceMetadataAsResult(new UpdateNetworkResourceMetadataRequest
{
    GlobalNetworkId = "some example string",
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateNetworkResourceMetadataResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNetworkResourceMetadataRequest](src/AmazonCloudWan/Requests/Operations/UpdateNetworkResourceMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateNetworkResourceMetadataResponse](src/AmazonCloudWan/Models/UpdateNetworkResourceMetadataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateNetworkResourceMetadataError](src/AmazonCloudWan/Errors/UpdateNetworkResourceMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateNetworkResourceMetadataResponse, UpdateNetworkResourceMetadataError&gt;&gt; UpdateNetworkResourceMetadataAsResult(UpdateNetworkResourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourcePolicy

> Source: [ResourcePolicy](src/AmazonCloudWan/Api/ResourcePolicy.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a resource policy for the specified resource. This revokes the access of the principals specified in the resource policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.DeleteResourcePolicy(new DeleteResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicy.DeleteResourcePolicyAsResult(new DeleteResourcePolicyRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyRequest](src/AmazonCloudWan/Requests/ResourcePolicy/DeleteResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonCloudWan/Errors/DeleteResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteResourcePolicyError&gt;&gt; DeleteResourcePolicyAsResult(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourcePolicyResponse&gt; GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a resource policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.GetResourcePolicy(new GetResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GetResourcePolicyResponse
}
catch (ApiException<GetResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicy.GetResourcePolicyAsResult(new GetResourcePolicyRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetResourcePolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicyRequest](src/AmazonCloudWan/Requests/ResourcePolicy/GetResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourcePolicyResponse](src/AmazonCloudWan/Models/GetResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicyError](src/AmazonCloudWan/Errors/GetResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetResourcePolicyResponse, GetResourcePolicyError&gt;&gt; GetResourcePolicyAsResult(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a resource policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.PutResourcePolicy(new PutResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicy.PutResourcePolicyAsResult(new PutResourcePolicyRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyRequest](src/AmazonCloudWan/Requests/ResourcePolicy/PutResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonCloudWan/Errors/PutResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, PutResourcePolicyError&gt;&gt; PutResourcePolicyAsResult(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sites

> Source: [Sites](src/AmazonCloudWan/Api/Sites.cs)

<details>
<summary><code>Task&lt;CreateSiteResponse&gt; CreateSite(CreateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new site in a global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.CreateSite(new CreateSiteRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type CreateSiteResponse
}
catch (ApiException<CreateSiteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sites.CreateSiteAsResult(new CreateSiteRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSiteResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSiteRequest](src/AmazonCloudWan/Requests/Sites/CreateSiteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSiteResponse](src/AmazonCloudWan/Models/CreateSiteResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateSiteError](src/AmazonCloudWan/Errors/CreateSiteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSiteResponse, CreateSiteError&gt;&gt; CreateSiteAsResult(CreateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteSiteResponse&gt; DeleteSite(DeleteSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing site. The site cannot be associated with any device or link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.DeleteSite(new DeleteSiteRequest
    {
        GlobalNetworkId = "some example string",
        SiteId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteSiteResponse
}
catch (ApiException<DeleteSiteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sites.DeleteSiteAsResult(new DeleteSiteRequest
{
    GlobalNetworkId = "some example string",
    SiteId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteSiteResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSiteRequest](src/AmazonCloudWan/Requests/Sites/DeleteSiteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteSiteResponse](src/AmazonCloudWan/Models/DeleteSiteResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeleteSiteError](src/AmazonCloudWan/Errors/DeleteSiteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteSiteResponse, DeleteSiteError&gt;&gt; DeleteSiteAsResult(DeleteSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSitesResponse&gt; GetSites(GetSitesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more of your sites in a global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.GetSites(new GetSitesRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type GetSitesResponse
}
catch (ApiException<GetSitesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sites.GetSitesAsResult(new GetSitesRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSitesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSitesRequest](src/AmazonCloudWan/Requests/Sites/GetSitesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSitesResponse](src/AmazonCloudWan/Models/GetSitesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetSitesError](src/AmazonCloudWan/Errors/GetSitesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSitesResponse, GetSitesError&gt;&gt; GetSitesAsResult(GetSitesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSiteResponse&gt; UpdateSite(UpdateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the information for an existing site. To remove information for any of the parameters, specify an empty string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.UpdateSite(new UpdateSiteRequest
    {
        GlobalNetworkId = "some example string",
        SiteId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSiteResponse
}
catch (ApiException<UpdateSiteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sites.UpdateSiteAsResult(new UpdateSiteRequest
{
    GlobalNetworkId = "some example string",
    SiteId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateSiteResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSiteRequest](src/AmazonCloudWan/Requests/Sites/UpdateSiteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSiteResponse](src/AmazonCloudWan/Models/UpdateSiteResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateSiteError](src/AmazonCloudWan/Errors/UpdateSiteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateSiteResponse, UpdateSiteError&gt;&gt; UpdateSiteAsResult(UpdateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonCloudWan/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonCloudWan/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonCloudWan/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCloudWan/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonCloudWan/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCloudWan/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonCloudWan/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCloudWan/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TransitGatewayConnectPeerAssociations

> Source: [TransitGatewayConnectPeerAssociations](src/AmazonCloudWan/Api/TransitGatewayConnectPeerAssociations.cs)

<details>
<summary><code>Task&lt;AssociateTransitGatewayConnectPeerResponse&gt; AssociateTransitGatewayConnectPeer(AssociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a transit gateway Connect peer with a device, and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate transit gateway Connect peers that have been created on a transit gateway that's registered in your global network. You cannot associate a transit gateway Connect peer with more than one device and link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransitGatewayConnectPeerAssociations.AssociateTransitGatewayConnectPeer(
        new AssociateTransitGatewayConnectPeerRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type AssociateTransitGatewayConnectPeerResponse
}
catch (ApiException<AssociateTransitGatewayConnectPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TransitGatewayConnectPeerAssociations.AssociateTransitGatewayConnectPeerAsResult(
    new AssociateTransitGatewayConnectPeerRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateTransitGatewayConnectPeerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateTransitGatewayConnectPeerRequest](src/AmazonCloudWan/Requests/TransitGatewayConnectPeerAssociations/AssociateTransitGatewayConnectPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateTransitGatewayConnectPeerResponse](src/AmazonCloudWan/Models/AssociateTransitGatewayConnectPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[AssociateTransitGatewayConnectPeerError](src/AmazonCloudWan/Errors/AssociateTransitGatewayConnectPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateTransitGatewayConnectPeerResponse, AssociateTransitGatewayConnectPeerError&gt;&gt; AssociateTransitGatewayConnectPeerAsResult(AssociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateTransitGatewayConnectPeerResponse&gt; DisassociateTransitGatewayConnectPeer(DisassociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a transit gateway Connect peer from a device and link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransitGatewayConnectPeerAssociations.DisassociateTransitGatewayConnectPeer(
        new DisassociateTransitGatewayConnectPeerRequest
        {
            GlobalNetworkId = "some example string",
            TransitGatewayConnectPeerArn = "some example string",
        });
    // TODO: Handle 'response' of type DisassociateTransitGatewayConnectPeerResponse
}
catch (ApiException<DisassociateTransitGatewayConnectPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TransitGatewayConnectPeerAssociations.DisassociateTransitGatewayConnectPeerAsResult(
    new DisassociateTransitGatewayConnectPeerRequest
    {
        GlobalNetworkId = "some example string",
        TransitGatewayConnectPeerArn = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateTransitGatewayConnectPeerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateTransitGatewayConnectPeerRequest](src/AmazonCloudWan/Requests/TransitGatewayConnectPeerAssociations/DisassociateTransitGatewayConnectPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateTransitGatewayConnectPeerResponse](src/AmazonCloudWan/Models/DisassociateTransitGatewayConnectPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DisassociateTransitGatewayConnectPeerError](src/AmazonCloudWan/Errors/DisassociateTransitGatewayConnectPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateTransitGatewayConnectPeerResponse, DisassociateTransitGatewayConnectPeerError&gt;&gt; DisassociateTransitGatewayConnectPeerAsResult(DisassociateTransitGatewayConnectPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTransitGatewayConnectPeerAssociationsResponse&gt; GetTransitGatewayConnectPeerAssociations(GetTransitGatewayConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more of your transit gateway Connect peer associations in a global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransitGatewayConnectPeerAssociations.GetTransitGatewayConnectPeerAssociations(
        new GetTransitGatewayConnectPeerAssociationsRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type GetTransitGatewayConnectPeerAssociationsResponse
}
catch (ApiException<GetTransitGatewayConnectPeerAssociationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TransitGatewayConnectPeerAssociations.GetTransitGatewayConnectPeerAssociationsAsResult(
    new GetTransitGatewayConnectPeerAssociationsRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTransitGatewayConnectPeerAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransitGatewayConnectPeerAssociationsRequest](src/AmazonCloudWan/Requests/TransitGatewayConnectPeerAssociations/GetTransitGatewayConnectPeerAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTransitGatewayConnectPeerAssociationsResponse](src/AmazonCloudWan/Models/GetTransitGatewayConnectPeerAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetTransitGatewayConnectPeerAssociationsError](src/AmazonCloudWan/Errors/GetTransitGatewayConnectPeerAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTransitGatewayConnectPeerAssociationsResponse, GetTransitGatewayConnectPeerAssociationsError&gt;&gt; GetTransitGatewayConnectPeerAssociationsAsResult(GetTransitGatewayConnectPeerAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TransitGatewayRegistrations

> Source: [TransitGatewayRegistrations](src/AmazonCloudWan/Api/TransitGatewayRegistrations.cs)

<details>
<summary><code>Task&lt;DeregisterTransitGatewayResponse&gt; DeregisterTransitGateway(DeregisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters a transit gateway from your global network. This action does not delete your transit gateway, or modify any of its attachments. This action removes any customer gateway associations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransitGatewayRegistrations.DeregisterTransitGateway(new DeregisterTransitGatewayRequest
    {
        GlobalNetworkId = "some example string",
        TransitGatewayArn = "some example string",
    });
    // TODO: Handle 'response' of type DeregisterTransitGatewayResponse
}
catch (ApiException<DeregisterTransitGatewayError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TransitGatewayRegistrations.DeregisterTransitGatewayAsResult(
    new DeregisterTransitGatewayRequest
    {
        GlobalNetworkId = "some example string",
        TransitGatewayArn = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeregisterTransitGatewayResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterTransitGatewayRequest](src/AmazonCloudWan/Requests/TransitGatewayRegistrations/DeregisterTransitGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeregisterTransitGatewayResponse](src/AmazonCloudWan/Models/DeregisterTransitGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[DeregisterTransitGatewayError](src/AmazonCloudWan/Errors/DeregisterTransitGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeregisterTransitGatewayResponse, DeregisterTransitGatewayError&gt;&gt; DeregisterTransitGatewayAsResult(DeregisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTransitGatewayRegistrationsResponse&gt; GetTransitGatewayRegistrations(GetTransitGatewayRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the transit gateway registrations in a specified global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransitGatewayRegistrations.GetTransitGatewayRegistrations(
        new GetTransitGatewayRegistrationsRequest { GlobalNetworkId = "some example string" });
    // TODO: Handle 'response' of type GetTransitGatewayRegistrationsResponse
}
catch (ApiException<GetTransitGatewayRegistrationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TransitGatewayRegistrations.GetTransitGatewayRegistrationsAsResult(
    new GetTransitGatewayRegistrationsRequest { GlobalNetworkId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTransitGatewayRegistrationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransitGatewayRegistrationsRequest](src/AmazonCloudWan/Requests/TransitGatewayRegistrations/GetTransitGatewayRegistrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTransitGatewayRegistrationsResponse](src/AmazonCloudWan/Models/GetTransitGatewayRegistrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetTransitGatewayRegistrationsError](src/AmazonCloudWan/Errors/GetTransitGatewayRegistrationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTransitGatewayRegistrationsResponse, GetTransitGatewayRegistrationsError&gt;&gt; GetTransitGatewayRegistrationsAsResult(GetTransitGatewayRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterTransitGatewayResponse&gt; RegisterTransitGateway(RegisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a transit gateway in your global network. Not all Regions support transit gateways for global networks. For a list of the supported Regions, see Region Availability in the Amazon Web Services Transit Gateways for Global Networks User Guide. The transit gateway can be in any of the supported Amazon Web Services Regions, but it must be owned by the same Amazon Web Services account that owns the global network. You cannot register a transit gateway in more than one global network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransitGatewayRegistrations.RegisterTransitGateway(new RegisterTransitGatewayRequest
    {
        GlobalNetworkId = "some example string",
    });
    // TODO: Handle 'response' of type RegisterTransitGatewayResponse
}
catch (ApiException<RegisterTransitGatewayError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TransitGatewayRegistrations.RegisterTransitGatewayAsResult(new RegisterTransitGatewayRequest
{
    GlobalNetworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RegisterTransitGatewayResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterTransitGatewayRequest](src/AmazonCloudWan/Requests/TransitGatewayRegistrations/RegisterTransitGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterTransitGatewayResponse](src/AmazonCloudWan/Models/RegisterTransitGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[RegisterTransitGatewayError](src/AmazonCloudWan/Errors/RegisterTransitGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RegisterTransitGatewayResponse, RegisterTransitGatewayError&gt;&gt; RegisterTransitGatewayAsResult(RegisterTransitGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VpcAttachments

> Source: [VpcAttachments](src/AmazonCloudWan/Api/VpcAttachments.cs)

<details>
<summary><code>Task&lt;CreateVpcAttachmentResponse&gt; CreateVpcAttachment(CreateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a VPC attachment on an edge location of a core network.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VpcAttachments.CreateVpcAttachment(new CreateVpcAttachmentRequest());
    // TODO: Handle 'response' of type CreateVpcAttachmentResponse
}
catch (ApiException<CreateVpcAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VpcAttachments.CreateVpcAttachmentAsResult(new CreateVpcAttachmentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateVpcAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVpcAttachmentRequest](src/AmazonCloudWan/Requests/VpcAttachments/CreateVpcAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVpcAttachmentResponse](src/AmazonCloudWan/Models/CreateVpcAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[CreateVpcAttachmentError](src/AmazonCloudWan/Errors/CreateVpcAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateVpcAttachmentResponse, CreateVpcAttachmentError&gt;&gt; CreateVpcAttachmentAsResult(CreateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetVpcAttachmentResponse&gt; GetVpcAttachment(GetVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a VPC attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VpcAttachments.GetVpcAttachment(new GetVpcAttachmentRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetVpcAttachmentResponse
}
catch (ApiException<GetVpcAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VpcAttachments.GetVpcAttachmentAsResult(new GetVpcAttachmentRequest
{
    AttachmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetVpcAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVpcAttachmentRequest](src/AmazonCloudWan/Requests/VpcAttachments/GetVpcAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetVpcAttachmentResponse](src/AmazonCloudWan/Models/GetVpcAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[GetVpcAttachmentError](src/AmazonCloudWan/Errors/GetVpcAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetVpcAttachmentResponse, GetVpcAttachmentError&gt;&gt; GetVpcAttachmentAsResult(GetVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateVpcAttachmentResponse&gt; UpdateVpcAttachment(UpdateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a VPC attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VpcAttachments.UpdateVpcAttachment(new UpdateVpcAttachmentRequest
    {
        AttachmentId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateVpcAttachmentResponse
}
catch (ApiException<UpdateVpcAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VpcAttachments.UpdateVpcAttachmentAsResult(new UpdateVpcAttachmentRequest
{
    AttachmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateVpcAttachmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVpcAttachmentRequest](src/AmazonCloudWan/Requests/VpcAttachments/UpdateVpcAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateVpcAttachmentResponse](src/AmazonCloudWan/Models/UpdateVpcAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudWan/Core/Exceptions/ApiException.cs)&lt;[UpdateVpcAttachmentError](src/AmazonCloudWan/Errors/UpdateVpcAttachmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateVpcAttachmentResponse, UpdateVpcAttachmentError&gt;&gt; UpdateVpcAttachmentAsResult(UpdateVpcAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

