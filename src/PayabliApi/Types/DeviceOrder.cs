using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// A device order.
/// </summary>
[Serializable]
public record DeviceOrder : IJsonOnDeserialized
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
    /// The order number. Use it in the path of the other device order
    /// endpoints.
    /// </summary>
    [JsonPropertyName("orderNumber")]
    public required string OrderNumber { get; set; }

    [JsonPropertyName("status")]
    public required DeviceOrderStatus Status { get; set; }

    /// <summary>
    /// When the order was placed, in UTC.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who placed the order.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy { get; set; }

    /// <summary>
    /// When the order was last updated, in UTC.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Who last updated the order.
    /// </summary>
    [JsonPropertyName("updatedBy")]
    public required string UpdatedBy { get; set; }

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
    /// The currency of the order's amounts, for example `USD`.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// The billing address for the order.
    /// </summary>
    [JsonPropertyName("billTo")]
    public required DeviceOrderAddressDetail BillTo { get; set; }

    /// <summary>
    /// The address the devices ship to.
    /// </summary>
    [JsonPropertyName("shipTo")]
    public required DeviceOrderAddressDetail ShipTo { get; set; }

    /// <summary>
    /// The name of the contact person for the order.
    /// </summary>
    [JsonPropertyName("contactName")]
    public string? ContactName { get; set; }

    /// <summary>
    /// The contact email for the order.
    /// </summary>
    [JsonPropertyName("contactEmail")]
    public required string ContactEmail { get; set; }

    /// <summary>
    /// The contact phone number for the order.
    /// </summary>
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get; set; }

    [JsonPropertyName("payment")]
    public required DeviceOrderPayment Payment { get; set; }

    [JsonPropertyName("shipment")]
    public required DeviceOrderShipment Shipment { get; set; }

    /// <summary>
    /// The devices on the order.
    /// </summary>
    [JsonPropertyName("lines")]
    public IEnumerable<DeviceOrderLineDetail> Lines { get; set; } =
        new List<DeviceOrderLineDetail>();

    /// <summary>
    /// The order's events, oldest first.
    /// </summary>
    [JsonPropertyName("history")]
    public IEnumerable<DeviceOrderHistoryEvent> History { get; set; } =
        new List<DeviceOrderHistoryEvent>();

    /// <summary>
    /// The statuses you can move the order to from its current status. Use it
    /// to decide what to show your users, instead of building the order
    /// lifecycle into your code.
    /// </summary>
    [JsonPropertyName("allowedNextStates")]
    public IEnumerable<DeviceOrderStatus> AllowedNextStates { get; set; } =
        new List<DeviceOrderStatus>();

    /// <summary>
    /// When the person placing the order accepted the terms, in UTC.
    /// </summary>
    [JsonPropertyName("termsAcceptedAt")]
    public required DateTime TermsAcceptedAt { get; set; }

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
