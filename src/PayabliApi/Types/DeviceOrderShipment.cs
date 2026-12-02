using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The order's shipping and tracking details.
/// </summary>
[Serializable]
public record DeviceOrderShipment : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The shipping carrier. `null` until Payabli ships the order.
    /// </summary>
    [JsonPropertyName("trackingCarrier")]
    public string? TrackingCarrier { get; set; }

    /// <summary>
    /// The carrier's tracking number. `null` until Payabli ships the order.
    /// </summary>
    [JsonPropertyName("trackingNumber")]
    public string? TrackingNumber { get; set; }

    /// <summary>
    /// When Payabli expects to ship the order, in UTC.
    /// </summary>
    [JsonPropertyName("expectedShipAt")]
    public DateTime? ExpectedShipAt { get; set; }

    /// <summary>
    /// When Payabli shipped the order, in UTC.
    /// </summary>
    [JsonPropertyName("dispatchedAt")]
    public DateTime? DispatchedAt { get; set; }

    /// <summary>
    /// When the order was delivered, in UTC.
    /// </summary>
    [JsonPropertyName("deliveredAt")]
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// When the order was canceled, in UTC.
    /// </summary>
    [JsonPropertyName("canceledAt")]
    public DateTime? CanceledAt { get; set; }

    /// <summary>
    /// The reason sent when the order was canceled.
    /// </summary>
    [JsonPropertyName("cancelReason")]
    public string? CancelReason { get; set; }

    /// <summary>
    /// A link to the carrier's tracking page. `null` until Payabli ships the order.
    /// </summary>
    [JsonPropertyName("trackingUrl")]
    public string? TrackingUrl { get; set; }

    /// <summary>
    /// The carrier's tracking scans. Empty before the carrier's first scan.
    /// </summary>
    [JsonPropertyName("events")]
    public IEnumerable<DeviceOrderTrackingEvent> Events { get; set; } =
        new List<DeviceOrderTrackingEvent>();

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
