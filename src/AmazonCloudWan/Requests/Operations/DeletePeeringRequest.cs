namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the DeletePeering operation.
/// </summary>
public sealed record DeletePeeringRequest
{
    /// <summary>
    /// The ID of the peering connection to delete.
    /// </summary>
    public required string PeeringId { get; init; }
}
