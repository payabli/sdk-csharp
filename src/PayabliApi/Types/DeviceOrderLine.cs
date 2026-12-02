using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// One device in the order and how many units to order.
/// </summary>
[Serializable]
public record DeviceOrderLine : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The ID of the device, from the device catalog.
    /// </summary>
    [JsonPropertyName("deviceProfileId")]
    public required long DeviceProfileId { get; set; }

    /// <summary>
    /// The number of units to order.
    /// </summary>
    [JsonPropertyName("quantity")]
    public required int Quantity { get; set; }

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
