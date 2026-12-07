namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the GetRouteAnalysis operation.
/// </summary>
public sealed record GetRouteAnalysisRequest
{
    /// <summary>
    /// The ID of the global network.
    /// </summary>
    public required string GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the route analysis.
    /// </summary>
    public required string RouteAnalysisId { get; init; }
}
