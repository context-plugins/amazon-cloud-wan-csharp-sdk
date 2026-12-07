namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the ListOrganizationServiceAccessStatus operation.
/// </summary>
public sealed record ListOrganizationServiceAccessStatusRequest
{
    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
