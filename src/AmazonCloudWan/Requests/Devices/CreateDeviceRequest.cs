using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Devices;

/// <summary>
/// The inputs of the CreateDevice operation.
/// </summary>
public sealed record CreateDeviceRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksDevicesRequest? Body { get; init; }
}
