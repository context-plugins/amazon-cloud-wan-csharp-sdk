namespace AmazonCloudWan.Requests.Devices;

/// <summary>
/// The inputs of the DeleteDevice operation.
/// </summary>
public sealed record DeleteDeviceRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the device.
    /// </summary>
    public required string DeviceId { get; init; }
}
