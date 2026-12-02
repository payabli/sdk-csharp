using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The devices you can order and the options for ordering them.
/// </summary>
[Serializable]
public record DeviceOrderCatalog : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The devices you can order.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<DeviceOrderCatalogItem> Items { get; set; } =
        new List<DeviceOrderCatalogItem>();

    /// <summary>
    /// The payment options for device orders. The list can include options
    /// that aren't available, so show only the options where `enabled` is
    /// `true`.
    /// </summary>
    [JsonPropertyName("paymentOptions")]
    public IEnumerable<DeviceOrderCatalogPaymentOption> PaymentOptions { get; set; } =
        new List<DeviceOrderCatalogPaymentOption>();

    /// <summary>
    /// The URL of the device ordering terms. Show these terms to the person
    /// placing the order, and send `termsAccepted: true` only after they
    /// accept them.
    /// </summary>
    [JsonPropertyName("termsUrl")]
    public required string TermsUrl { get; set; }

    /// <summary>
    /// The shipping carriers Payabli uses to ship device orders.
    /// </summary>
    [JsonPropertyName("carriers")]
    public IEnumerable<string> Carriers { get; set; } = new List<string>();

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
