using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// One device order in a list.
/// </summary>
[Serializable]
public record DeviceOrderQueryRecord : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The order's internal ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    /// <summary>
    /// The order number.
    /// </summary>
    [JsonPropertyName("orderNumber")]
    public required string OrderNumber { get; set; }

    [JsonPropertyName("status")]
    public required DeviceOrderStatus Status { get; set; }

    /// <summary>
    /// When the order was placed, in UTC.
    /// </summary>
    [JsonPropertyName("orderDate")]
    public required DateTime OrderDate { get; set; }

    /// <summary>
    /// The ID of the organization the order is for.
    /// </summary>
    [JsonPropertyName("organizationId")]
    public required long OrganizationId { get; set; }

    /// <summary>
    /// The name of the organization the order is for.
    /// </summary>
    [JsonPropertyName("organizationName")]
    public required string OrganizationName { get; set; }

    /// <summary>
    /// The ID of the paypoint the devices are for. `null` for an organization-level order.
    /// </summary>
    [JsonPropertyName("paypointId")]
    public long? PaypointId { get; set; }

    /// <summary>
    /// The name of the paypoint the devices are for. `null` for an organization-level order.
    /// </summary>
    [JsonPropertyName("paypointName")]
    public string? PaypointName { get; set; }

    /// <summary>
    /// The entry name of the paypoint the devices are for. `null` for an organization-level order.
    /// </summary>
    [JsonPropertyName("entryName")]
    public string? EntryName { get; set; }

    /// <summary>
    /// The total number of units on the order.
    /// </summary>
    [JsonPropertyName("units")]
    public required int Units { get; set; }

    /// <summary>
    /// A summary of the devices on the order, for example `1 × Ingenico DX6000`.
    /// </summary>
    [JsonPropertyName("deviceSummary")]
    public required string DeviceSummary { get; set; }

    /// <summary>
    /// The total price of the devices, before shipping.
    /// </summary>
    [JsonPropertyName("deviceSubtotal")]
    public required double DeviceSubtotal { get; set; }

    /// <summary>
    /// The total shipping cost.
    /// </summary>
    [JsonPropertyName("shippingTotal")]
    public required double ShippingTotal { get; set; }

    /// <summary>
    /// The order total, including shipping.
    /// </summary>
    [JsonPropertyName("total")]
    public required double Total { get; set; }

    /// <summary>
    /// The currency of the order's amounts.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    [JsonPropertyName("paymentOption")]
    public required DeviceOrderPaymentOption PaymentOption { get; set; }

    [JsonPropertyName("paymentStatus")]
    public required DeviceOrderPaymentStatus PaymentStatus { get; set; }

    /// <summary>
    /// When the order was paid, in UTC.
    /// </summary>
    [JsonPropertyName("paidAt")]
    public DateTime? PaidAt { get; set; }

    /// <summary>
    /// The number of the invoice Payabli created for the order.
    /// </summary>
    [JsonPropertyName("invoiceNumber")]
    public required string InvoiceNumber { get; set; }

    /// <summary>
    /// The billing address, as one line of text.
    /// </summary>
    [JsonPropertyName("billTo")]
    public required string BillTo { get; set; }

    /// <summary>
    /// The shipping address, as one line of text.
    /// </summary>
    [JsonPropertyName("shipTo")]
    public required string ShipTo { get; set; }

    /// <summary>
    /// The shipping carrier.
    /// </summary>
    [JsonPropertyName("trackingCarrier")]
    public string? TrackingCarrier { get; set; }

    /// <summary>
    /// The carrier's tracking number.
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
    /// Who placed the order.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy { get; set; }

    /// <summary>
    /// Who last updated the order.
    /// </summary>
    [JsonPropertyName("updatedBy")]
    public required string UpdatedBy { get; set; }

    /// <summary>
    /// When the order was last updated, in UTC.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTime UpdatedAt { get; set; }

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
