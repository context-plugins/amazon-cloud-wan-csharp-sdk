using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record RouteAnalysisCompletion
{
    /// <summary>
    /// The result of the analysis. If the status is NOT_CONNECTED, check the reason code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultCode")]
    public ResultCode? ResultCode { get; init; }

    /// <summary>
    /// The reason code. Available only if a connection is not found. BLACKHOLE_ROUTE_FOR_DESTINATION_FOUND - Found a black hole route with the destination CIDR block. CYCLIC_PATH_DETECTED - Found the same resource multiple times while traversing the path. INACTIVE_ROUTE_FOR_DESTINATION_FOUND - Found an inactive route with the destination CIDR block. MAX_HOPS_EXCEEDED - Analysis exceeded 64 hops without finding the destination. ROUTE_NOT_FOUND - Cannot find a route table with the destination CIDR block. TGW_ATTACH_ARN_NO_MATCH - Found an attachment, but not with the correct destination ARN. TGW_ATTACH
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReasonCode")]
    public ReasonCode? ReasonCode { get; init; }

    /// <summary>
    /// Additional information about the path. Available only if a connection is not found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReasonContext")]
    public IReadOnlyDictionary<string, string>? ReasonContext
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteAnalysisCompletion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResultCode.ValueEquals(other.ResultCode)
            && ReasonCode.ValueEquals(other.ReasonCode)
            && ReasonContext.ValueEquals(other.ReasonContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResultCode);
        hash.AddValue(ReasonCode);
        hash.AddValue(ReasonContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
