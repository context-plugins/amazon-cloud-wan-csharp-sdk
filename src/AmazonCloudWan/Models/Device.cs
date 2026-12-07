using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record Device
{
    /// <summary>
    /// The ID of the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceId")]
    public string? DeviceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceArn")]
    public string? DeviceArn { get; init; }

    /// <summary>
    /// The ID of the global network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNetworkId")]
    public string? GlobalNetworkId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AWSLocation")]
    public AwsLocation? AwsLocation { get; init; }

    /// <summary>
    /// The description of the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The device type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The device vendor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vendor")]
    public string? Vendor { get; init; }

    /// <summary>
    /// The device model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Model")]
    public string? Model { get; init; }

    /// <summary>
    /// The device serial number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SerialNumber")]
    public string? SerialNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public Location? Location { get; init; }

    /// <summary>
    /// The site ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public string? SiteId { get; init; }

    /// <summary>
    /// The date and time that the site was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The device state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAwsNetworkManagerDevicesApi? State { get; init; }

    /// <summary>
    /// The tags for the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Device? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeviceId.ValueEquals(other.DeviceId)
            && DeviceArn.ValueEquals(other.DeviceArn)
            && GlobalNetworkId.ValueEquals(other.GlobalNetworkId)
            && AwsLocation.ValueEquals(other.AwsLocation)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && Vendor.ValueEquals(other.Vendor)
            && Model.ValueEquals(other.Model)
            && SerialNumber.ValueEquals(other.SerialNumber)
            && Location.ValueEquals(other.Location)
            && SiteId.ValueEquals(other.SiteId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeviceId);
        hash.AddValue(DeviceArn);
        hash.AddValue(GlobalNetworkId);
        hash.AddValue(AwsLocation);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(Vendor);
        hash.AddValue(Model);
        hash.AddValue(SerialNumber);
        hash.AddValue(Location);
        hash.AddValue(SiteId);
        hash.AddValue(CreatedAt);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
