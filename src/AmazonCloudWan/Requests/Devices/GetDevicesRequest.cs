using System.Collections.Generic;

namespace AmazonCloudWan.Requests.Devices;

/// <summary>
/// The inputs of the GetDevices operation.
/// </summary>
public sealed record GetDevicesRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// One or more device IDs. The maximum is 10.
    /// </summary>
    public IReadOnlyList<string>? DeviceIds { get; init; }

    /// <summary>
    /// The ID of the site.
    /// </summary>
    public string? SiteId { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
