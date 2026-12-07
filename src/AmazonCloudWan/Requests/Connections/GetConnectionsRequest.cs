using System.Collections.Generic;

namespace AmazonCloudWan.Requests.Connections;

/// <summary>
/// The inputs of the GetConnections operation.
/// </summary>
public sealed record GetConnectionsRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// One or more connection IDs.
    /// </summary>
    public IReadOnlyList<string>? ConnectionIds { get; init; }

    /// <summary>
    /// The ID of the device.
    /// </summary>
    public string? DeviceId { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
