using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// One device on an order.
/// </summary>
[Serializable]
public record DeviceOrderLineDetail : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The line's internal ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    /// <summary>
    /// The ID of the device, from the device catalog.
    /// </summary>
    [JsonPropertyName("deviceProfileId")]
    public required long DeviceProfileId { get; set; }

    /// <summary>
    /// The device's code in the catalog.
    /// </summary>
    [JsonPropertyName("profileCode")]
    public required string ProfileCode { get; set; }

    /// <summary>
    /// The device's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The device's manufacturer.
    /// </summary>
    [JsonPropertyName("make")]
    public required string Make { get; set; }

    /// <summary>
    /// The device's model.
    /// </summary>
    [JsonPropertyName("model")]
    public required string Model { get; set; }

    /// <summary>
    /// The number of units ordered.
    /// </summary>
    [JsonPropertyName("quantity")]
    public required int Quantity { get; set; }

    /// <summary>
    /// The price of one unit.
    /// </summary>
    [JsonPropertyName("unitPrice")]
    public required double UnitPrice { get; set; }

    /// <summary>
    /// The shipping cost for one unit.
    /// </summary>
    [JsonPropertyName("unitShipping")]
    public required double UnitShipping { get; set; }

    /// <summary>
    /// The estimated number of days to ship the device.
    /// </summary>
    [JsonPropertyName("shippingDays")]
    public required int ShippingDays { get; set; }

    /// <summary>
    /// The line total, including shipping.
    /// </summary>
    [JsonPropertyName("lineTotal")]
    public required double LineTotal { get; set; }

    /// <summary>
    /// The serial numbers of the units shipped for this line. Empty until
    /// Payabli ships the order.
    /// </summary>
    [JsonPropertyName("serials")]
    public IEnumerable<string> Serials { get; set; } = new List<string>();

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
