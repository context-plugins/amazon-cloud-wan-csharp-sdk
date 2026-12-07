using AmazonCloudWan.Models;

namespace AmazonCloudWan.Requests.Operations;

/// <summary>
/// The inputs of the StartOrganizationServiceAccessUpdate operation.
/// </summary>
public sealed record StartOrganizationServiceAccessUpdateRequest
{
    public OrganizationsServiceAccessRequest? Body { get; init; }
}
