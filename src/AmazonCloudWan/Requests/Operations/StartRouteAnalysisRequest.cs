using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the StartRouteAnalysis operation.
/// </summary>
public sealed record StartRouteAnalysisRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    public GlobalNetworksRouteAnalysesRequest? Body { get; init; }
}
