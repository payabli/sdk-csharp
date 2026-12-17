using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// An invoice to associate with the payment. Applies to `pay`, `auth`, and
/// `autopay`. Not allowed for `tokenize`. Every field is optional, and an
/// empty object is allowed.
/// </summary>
[Serializable]
public record PayInSessionInvoiceData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The invoice number.
    /// </summary>
    [JsonPropertyName("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    /// <summary>
    /// The invoice date.
    /// </summary>
    [JsonPropertyName("invoiceDate")]
    public string? InvoiceDate { get; set; }

    /// <summary>
    /// The date the invoice is due.
    /// </summary>
    [JsonPropertyName("invoiceDueDate")]
    public string? InvoiceDueDate { get; set; }

    /// <summary>
    /// The end date for a recurring invoice.
    /// </summary>
    [JsonPropertyName("invoiceEndDate")]
    public string? InvoiceEndDate { get; set; }

    /// <summary>
    /// The invoice status.
    /// </summary>
    [JsonPropertyName("invoiceStatus")]
    public int? InvoiceStatus { get; set; }

    /// <summary>
    /// The invoice type.
    /// </summary>
    [JsonPropertyName("invoiceType")]
    public int? InvoiceType { get; set; }

    /// <summary>
    /// How often a recurring invoice is billed.
    /// </summary>
    [JsonPropertyName("frequency")]
    public string? Frequency { get; set; }

    /// <summary>
    /// The invoice's payment terms.
    /// </summary>
    [JsonPropertyName("paymentTerms")]
    public string? PaymentTerms { get; set; }

    /// <summary>
    /// The invoice's terms and conditions.
    /// </summary>
    [JsonPropertyName("termsConditions")]
    public string? TermsConditions { get; set; }

    /// <summary>
    /// Notes on the invoice.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// The tax amount.
    /// </summary>
    [JsonPropertyName("tax")]
    public double? Tax { get; set; }

    /// <summary>
    /// The discount amount.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// The invoice total.
    /// </summary>
    [JsonPropertyName("invoiceAmount")]
    public double? InvoiceAmount { get; set; }

    /// <summary>
    /// The freight amount.
    /// </summary>
    [JsonPropertyName("freightAmount")]
    public double? FreightAmount { get; set; }

    /// <summary>
    /// The duty amount.
    /// </summary>
    [JsonPropertyName("dutyAmount")]
    public double? DutyAmount { get; set; }

    /// <summary>
    /// The purchase order number.
    /// </summary>
    [JsonPropertyName("purchaseOrder")]
    public string? PurchaseOrder { get; set; }

    /// <summary>
    /// The first name on the invoice.
    /// </summary>
    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    /// <summary>
    /// The last name on the invoice.
    /// </summary>
    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    /// <summary>
    /// The company name on the invoice.
    /// </summary>
    [JsonPropertyName("company")]
    public string? Company { get; set; }

    /// <summary>
    /// The first line of the shipping address.
    /// </summary>
    [JsonPropertyName("shippingAddress1")]
    public string? ShippingAddress1 { get; set; }

    /// <summary>
    /// The second line of the shipping address.
    /// </summary>
    [JsonPropertyName("shippingAddress2")]
    public string? ShippingAddress2 { get; set; }

    /// <summary>
    /// The shipping city.
    /// </summary>
    [JsonPropertyName("shippingCity")]
    public string? ShippingCity { get; set; }

    /// <summary>
    /// The shipping state or province.
    /// </summary>
    [JsonPropertyName("shippingState")]
    public string? ShippingState { get; set; }

    /// <summary>
    /// The shipping ZIP or postal code.
    /// </summary>
    [JsonPropertyName("shippingZip")]
    public string? ShippingZip { get; set; }

    /// <summary>
    /// The shipping country.
    /// </summary>
    [JsonPropertyName("shippingCountry")]
    public string? ShippingCountry { get; set; }

    /// <summary>
    /// The shipping contact's email address.
    /// </summary>
    [JsonPropertyName("shippingEmail")]
    public string? ShippingEmail { get; set; }

    /// <summary>
    /// The shipping contact's phone number.
    /// </summary>
    [JsonPropertyName("shippingPhone")]
    public string? ShippingPhone { get; set; }

    /// <summary>
    /// The ZIP or postal code the order ships from.
    /// </summary>
    [JsonPropertyName("shippingFromZip")]
    public string? ShippingFromZip { get; set; }

    /// <summary>
    /// The commodity code for the invoice.
    /// </summary>
    [JsonPropertyName("summaryCommodityCode")]
    public string? SummaryCommodityCode { get; set; }

    /// <summary>
    /// The invoice's line items. Up to 200.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<PayInSessionInvoiceItem>? Items { get; set; }

    /// <summary>
    /// Files attached to the invoice. Up to 10.
    /// </summary>
    [JsonPropertyName("attachments")]
    public IEnumerable<PayInSessionInvoiceAttachment>? Attachments { get; set; }

    /// <summary>
    /// Custom key-value data to store with the invoice. Up to 100 entries.
    /// </summary>
    [JsonPropertyName("additionalData")]
    public Dictionary<string, string>? AdditionalData { get; set; }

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
