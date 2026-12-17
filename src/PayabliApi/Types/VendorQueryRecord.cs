using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record VendorQueryRecord : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("VendorNumber")]
    public required string VendorNumber { get; set; }

    [JsonPropertyName("Name1")]
    public required string Name1 { get; set; }

    [JsonPropertyName("Name2")]
    public string? Name2 { get; set; }

    [JsonPropertyName("EIN")]
    public string? Ein { get; set; }

    [JsonPropertyName("Phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("Email")]
    public string? Email { get; set; }

    [JsonPropertyName("RemitEmail")]
    public string? RemitEmail { get; set; }

    /// <summary>
    /// The address.
    /// </summary>
    [JsonPropertyName("Address1")]
    public string? Address1 { get; set; }

    /// <summary>
    /// Additional line for the address.
    /// </summary>
    [JsonPropertyName("Address2")]
    public string? Address2 { get; set; }

    /// <summary>
    /// The city.
    /// </summary>
    [JsonPropertyName("City")]
    public string? City { get; set; }

    /// <summary>
    /// The state or province.
    /// </summary>
    [JsonPropertyName("State")]
    public string? State { get; set; }

    [JsonPropertyName("Zip")]
    public string? Zip { get; set; }

    [JsonPropertyName("Country")]
    public string? Country { get; set; }

    [JsonPropertyName("Mcc")]
    public string? Mcc { get; set; }

    [JsonPropertyName("LocationCode")]
    public string? LocationCode { get; set; }

    [JsonPropertyName("Issue1099")]
    public required bool Issue1099 { get; set; }

    /// <summary>
    /// Array of objects describing the vendor's contacts.
    /// </summary>
    [JsonPropertyName("Contacts")]
    public IEnumerable<ContactsResponse>? Contacts { get; set; }

    [JsonPropertyName("BillingData")]
    public BillingDataResponse? BillingData { get; set; }

    [JsonPropertyName("PaymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonPropertyName("VendorStatus")]
    public required int VendorStatus { get; set; }

    /// <summary>
    /// The name of the `VendorStatus`: `Inactive`, `Active`, or `Deleted`. Returns `null` for
    /// an unrecognized code.
    /// </summary>
    [JsonPropertyName("VendorStatusLabel")]
    public string? VendorStatusLabel { get; set; }

    [JsonPropertyName("VendorId")]
    public required int VendorId { get; set; }

    [JsonPropertyName("EnrollmentStatus")]
    public string? EnrollmentStatus { get; set; }

    [JsonPropertyName("Summary")]
    public VendorSummary? Summary { get; set; }

    [JsonPropertyName("PaypointLegalname")]
    public required string PaypointLegalname { get; set; }

    /// <summary>
    /// The paypoint's ID. This is different from the entryname.
    /// </summary>
    [JsonPropertyName("PaypointId")]
    public long? PaypointId { get; set; }

    [JsonPropertyName("PaypointDbaname")]
    public required string PaypointDbaname { get; set; }

    [JsonPropertyName("PaypointEntryname")]
    public required string PaypointEntryname { get; set; }

    [JsonPropertyName("ParentOrgName")]
    public required string ParentOrgName { get; set; }

    [JsonPropertyName("ParentOrgId")]
    public required long ParentOrgId { get; set; }

    [JsonPropertyName("CreatedDate")]
    public required DateTime CreatedDate { get; set; }

    /// <summary>
    /// Date and time the vendor record was last updated. This includes enrichment runs that write data to the vendor, which set `LastUpdated` to the same time as `EnrichedAt`. Enrichment runs with `applyEnrichmentData` set to `false` don't change it.
    /// </summary>
    [JsonPropertyName("LastUpdated")]
    public required DateTime LastUpdated { get; set; }

    [JsonPropertyName("remitAddress1")]
    public string? RemitAddress1 { get; set; }

    [JsonPropertyName("remitAddress2")]
    public string? RemitAddress2 { get; set; }

    [JsonPropertyName("remitCity")]
    public string? RemitCity { get; set; }

    [JsonPropertyName("remitState")]
    public string? RemitState { get; set; }

    [JsonPropertyName("remitZip")]
    public string? RemitZip { get; set; }

    [JsonPropertyName("remitCountry")]
    public string? RemitCountry { get; set; }

    [JsonPropertyName("payeeName1")]
    public string? PayeeName1 { get; set; }

    [JsonPropertyName("payeeName2")]
    public string? PayeeName2 { get; set; }

    [JsonPropertyName("customField1")]
    public string? CustomField1 { get; set; }

    [JsonPropertyName("customField2")]
    public string? CustomField2 { get; set; }

    [JsonPropertyName("customerVendorAccount")]
    public string? CustomerVendorAccount { get; set; }

    [JsonPropertyName("InternalReferenceId")]
    public required long InternalReferenceId { get; set; }

    /// <summary>
    /// URL for the vendor's online payment portal, if known. Populated by the vendor enrichment pipeline.
    /// </summary>
    [JsonPropertyName("PaymentPortalUrl")]
    public string? PaymentPortalUrl { get; set; }

    /// <summary>
    /// Whether the vendor accepts card payments. Values are `yes`, `no`, or `unable to determine`. Populated by the vendor enrichment pipeline.
    /// </summary>
    [JsonPropertyName("CardAccepted")]
    public string? CardAccepted { get; set; }

    /// <summary>
    /// Whether the vendor accepts ACH payments. Values are `yes`, `no`, or `unable to determine`. Populated by the vendor enrichment pipeline.
    /// </summary>
    [JsonPropertyName("AchAccepted")]
    public string? AchAccepted { get; set; }

    /// <summary>
    /// Whether the vendor accepts check payments. Values are `yes`, `no`, or `unable to determine`. Populated by the vendor enrichment pipeline.
    /// </summary>
    [JsonPropertyName("CheckAccepted")]
    public string? CheckAccepted { get; set; }

    /// <summary>
    /// Current enrichment state of the vendor. Values are `not_enriched`, `partially_enriched`, `fully_enriched`, or `fallback_applied`.
    /// </summary>
    [JsonPropertyName("EnrichmentStatus")]
    public required string EnrichmentStatus { get; set; }

    /// <summary>
    /// Which enrichment method resolved the vendor's payment acceptance info. Values are `invoice_scan`, `web_search`, `vendor_network`, or `manual`.
    /// </summary>
    [JsonPropertyName("EnrichedBy")]
    public string? EnrichedBy { get; set; }

    /// <summary>
    /// When the vendor was last enriched (UTC).
    /// </summary>
    [JsonPropertyName("EnrichedAt")]
    public DateTime? EnrichedAt { get; set; }

    /// <summary>
    /// Identifier for the enrichment request that last updated this vendor.
    /// </summary>
    [JsonPropertyName("EnrichmentId")]
    public string? EnrichmentId { get; set; }

    [JsonPropertyName("additionalData")]
    public Dictionary<string, string>? AdditionalData { get; set; }

    [JsonPropertyName("externalPaypointID")]
    public string? ExternalPaypointId { get; set; }

    [JsonPropertyName("StoredMethods")]
    public IEnumerable<VendorStoredMethod>? StoredMethods { get; set; }

    [JsonPropertyName("VendorPortal")]
    public VendorPortalAccess? VendorPortal { get; set; }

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
