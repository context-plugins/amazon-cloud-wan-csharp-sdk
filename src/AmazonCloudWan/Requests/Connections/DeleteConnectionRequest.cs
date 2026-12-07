namespace AmazonCloudWan.Requests.Connections;

/// <summary>
/// The inputs of the DeleteConnection operation.
/// </summary>
public sealed record DeleteConnectionRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the connection.
    /// </summary>
    public required string ConnectionId { get; init; }
}
