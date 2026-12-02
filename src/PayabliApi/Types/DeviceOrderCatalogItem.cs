using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// A device you can order.
/// </summary>
[Serializable]
public record DeviceOrderCatalogItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The device ID. Send it as `deviceProfileId` in the order's `lines`.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    /// <summary>
    /// A text identifier for the device.
    /// </summary>
    [JsonPropertyName("profileCode")]
    public required string ProfileCode { get; set; }

    /// <summary>
    /// The device's display name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The device manufacturer.
    /// </summary>
    [JsonPropertyName("make")]
    public required string Make { get; set; }

    /// <summary>
    /// The device model.
    /// </summary>
    [JsonPropertyName("model")]
    public required string Model { get; set; }

    /// <summary>
    /// A description of the device.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Images of the device.
    /// </summary>
    [JsonPropertyName("images")]
    public IEnumerable<string> Images { get; set; } = new List<string>();

    /// <summary>
    /// The device's specifications, as pairs of names and values.
    /// </summary>
    [JsonPropertyName("specifications")]
    public Dictionary<string, string?>? Specifications { get; set; }

    /// <summary>
    /// The price of one unit of the device.
    /// </summary>
    [JsonPropertyName("retailCost")]
    public required double RetailCost { get; set; }

    /// <summary>
    /// The shipping cost for the device.
    /// </summary>
    [JsonPropertyName("shippingRate")]
    public required double ShippingRate { get; set; }

    /// <summary>
    /// The estimated number of days to ship the device.
    /// </summary>
    [JsonPropertyName("shippingDays")]
    public required int ShippingDays { get; set; }

    /// <summary>
    /// Reserved for future use. Ignore this field.
    /// </summary>
    [JsonPropertyName("supportsBillToPaypoint")]
    public required bool SupportsBillToPaypoint { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
