using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Bill payload sent when creating or updating a bill.
/// </summary>
[Serializable]
public record BillOutData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("accountingField1")]
    public string? AccountingField1 { get; set; }

    [JsonPropertyName("accountingField2")]
    public string? AccountingField2 { get; set; }

    [JsonPropertyName("additionalData")]
    public Dictionary<string, string>? AdditionalData { get; set; }

    /// <summary>
    /// An array of bill images. Attachments aren't required, but we strongly
    /// recommend including them. Including a bill image can make payouts
    /// smoother and prevent delays. You can include either the Base64-encoded
    /// file content, or you can include a `furl` to a public file. The maximum
    /// file size for image uploads is 30 MB.
    ///
    /// When vendor enrichment is enabled and the first attachment is a PDF,
    /// the invoice is scanned and extracted vendor contact information and
    /// bill details (invoice number, amount due, due date) are merged into
    /// the request. Fields in the request body take precedence over extracted
    /// data. If the scan fails, bill creation proceeds with the original
    /// request data. See the
    /// [vendor enrichment guide](/guides/pay-out-vendor-enrichment-overview)
    /// for details. Contact Payabli to enable this feature.
    /// </summary>
    [JsonPropertyName("attachments")]
    public IEnumerable<FileContent>? Attachments { get; set; }

    /// <summary>
    /// Date of bill. Send the date in YYYY-MM-DD format. The API also accepts ISO 8601 date-time values but keeps only the date.
    /// </summary>
    [JsonPropertyName("billDate")]
    public DateOnly? BillDate { get; set; }

    [JsonPropertyName("billItems")]
    public IEnumerable<BillItem>? BillItems { get; set; }

    /// <summary>
    /// Unique identifier for the bill. Required when adding a bill.
    /// </summary>
    [JsonPropertyName("billNumber")]
    public string? BillNumber { get; set; }

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }

    /// <summary>
    /// Discount amount applied to the bill.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// Due date of bill. Send the date in YYYY-MM-DD format. The API also accepts ISO 8601 date-time values but keeps only the date.
    /// </summary>
    [JsonPropertyName("dueDate")]
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// End date for recurring bills. Applied only when `mode` is `1`. When
    /// it's not sent, the end date is 20 years after the day the bill is
    /// created. Accepted formats: YYYY-MM-DD, MM/DD/YYYY.
    /// </summary>
    [JsonPropertyName("endDate")]
    public DateOnly? EndDate { get; set; }

    [JsonPropertyName("frequency")]
    public Frequency? Frequency { get; set; }

    /// <summary>
    /// Lot number associated with the bill.
    /// </summary>
    [JsonPropertyName("lotNumber")]
    public string? LotNumber { get; set; }

    /// <summary>
    /// Bill mode: value `0` for one-time bills, `1` for recurring bills. A
    /// recurring bill is paid by an autopay that Payabli creates with the
    /// bill. See [Recurring bills](/guides/pay-out-autopays-overview#recurring-bills).
    /// </summary>
    [JsonPropertyName("mode")]
    public int? Mode { get; set; }

    /// <summary>
    /// Net amount owed in bill. Required when adding a bill.
    /// </summary>
    [JsonPropertyName("netAmount")]
    public double? NetAmount { get; set; }

    [JsonPropertyName("scheduledOptions")]
    public BillOutDataScheduledOptions? ScheduledOptions { get; set; }

    [JsonPropertyName("status")]
    public int? Status { get; set; }

    [JsonPropertyName("terms")]
    public Terms? Terms { get; set; }

    /// <summary>
    /// Total amount of the bill.
    /// </summary>
    [JsonPropertyName("totalAmount")]
    public double? TotalAmount { get; set; }

    /// <summary>
    /// The vendor associated with the bill. Although you can create a vendor
    /// in a create bill request, Payabli recommends creating a vendor
    /// separately and passing a valid `vendorNumber` here. At minimum, the
    /// `vendorNumber` is required.
    /// </summary>
    [JsonPropertyName("vendor")]
    public BillOutDataVendor? Vendor { get; set; }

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
