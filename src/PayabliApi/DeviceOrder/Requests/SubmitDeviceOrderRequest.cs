using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record SubmitDeviceOrderRequest
{
    /// <summary>
    /// A unique ID that you generate for each order, 1 to 100 characters
    /// long. If you send a request again with the same key, Payabli
    /// returns the original order instead of creating a duplicate.
    /// </summary>
    [JsonIgnore]
    public required string IdempotencyKey { get; set; }

    /// <summary>
    /// The ID of the organization the devices are for. Required for an
    /// organization-level order. When you send `entryName`, you can omit it,
    /// and Payabli uses the paypoint's parent organization.
    /// </summary>
    [JsonPropertyName("organizationId")]
    public long? OrganizationId { get; set; }

    /// <summary>
    /// The entry name of the paypoint the devices are for. Omit it for an
    /// organization-level order. Payabli matches the entry name without regard
    /// to letter case or leading and trailing spaces. The request returns `400`
    /// with the message `Recipient not found.` when the entry name doesn't
    /// exist or belongs to someone else, matches more than one paypoint, isn't
    /// in the organization you sent in `organizationId`, or is longer than 255
    /// characters.
    /// </summary>
    [JsonPropertyName("entryName")]
    public string? EntryName { get; set; }

    /// <summary>
    /// The devices and quantities to order. Each device can appear only once,
    /// so use `quantity` to order more than one unit. An order can include up
    /// to 100 units in total.
    /// </summary>
    [JsonPropertyName("lines")]
    public IEnumerable<DeviceOrderLine> Lines { get; set; } = new List<DeviceOrderLine>();

    /// <summary>
    /// The billing address for the order.
    /// </summary>
    [JsonPropertyName("billTo")]
    public required DeviceOrderAddress BillTo { get; set; }

    /// <summary>
    /// The address to ship the devices to.
    /// </summary>
    [JsonPropertyName("shipTo")]
    public required DeviceOrderAddress ShipTo { get; set; }

    /// <summary>
    /// The name of the contact person for the order.
    /// </summary>
    [JsonPropertyName("contactName")]
    public string? ContactName { get; set; }

    /// <summary>
    /// The contact email for the order. Payabli sends the order
    /// confirmation and the payment receipt to this address.
    /// </summary>
    [JsonPropertyName("contactEmail")]
    public required string ContactEmail { get; set; }

    /// <summary>
    /// The contact phone number for the order. When you send a value, it
    /// must contain 7 to 15 digits, optionally starting with `+`. Spaces,
    /// parentheses, periods, and hyphens are ignored.
    /// </summary>
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get; set; }

    [JsonPropertyName("paymentOption")]
    public DeviceOrderPaymentOption? PaymentOption { get; set; }

    /// <summary>
    /// Confirms that the person placing the order accepted the terms at the
    /// catalog's `termsUrl`. Must be `true`. Show the terms to that person and
    /// send `true` only after they accept. Payabli records who placed the
    /// order and when.
    /// </summary>
    [JsonPropertyName("termsAccepted")]
    public required bool TermsAccepted { get; set; }

    /// <summary>
    /// Set to `true` when you pay for the order with
    /// `POST /DeviceOrder/{orderNumber}/pay` right after you place it. Payabli
    /// then sends the order confirmation email after the payment is approved,
    /// instead of when you place the order. When it's `false` or omitted,
    /// Payabli sends the confirmation email when you place the order.
    ///
    /// If you set this to `true` and the order is paid some other way,
    /// Payabli sends only the payment receipt and no confirmation email.
    /// </summary>
    [JsonPropertyName("payInline")]
    public bool? PayInline { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
