using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Devices;

/// <summary>
/// The inputs of the UpdateDevice operation.
/// </summary>
public sealed record UpdateDeviceRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the device.
    /// </summary>
    public required string DeviceId { get; init; }

    public GlobalNetworksDevicesRequestUpdateDevice? Body { get; init; }
}
