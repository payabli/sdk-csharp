using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record VendorEnrichRequest
{
    /// <summary>
    /// ID of the vendor to enrich. Must be active and belong to the given entrypoint.
    /// </summary>
    [JsonPropertyName("vendorId")]
    public required long VendorId { get; set; }

    /// <summary>
    /// Enrichment stages to run. Valid values are `invoice_scan` and `web_search`. Stages run in order: invoice scan first, then web search. If the vendor becomes payout-ready after invoice scan, web search is skipped.
    /// </summary>
    [JsonPropertyName("scope")]
    public IEnumerable<string>? Scope { get; set; }

    /// <summary>
    /// When `true` (the default), extracted data is automatically written to the vendor record. By default, only empty fields are populated. To replace existing values, set `overwriteExistingData` to `true`. When `false`, the vendor record isn't modified. In both cases, `enrichmentData` in the response contains the extracted results. Use `false` for UI flows where users review and confirm changes before applying them with the update vendor endpoint.
    ///
    /// Enrichment never writes the vendor's remit fields (`remitAddress1`, `remitAddress2`, `remitCity`, `remitState`, `remitZip`, `remitCountry`, and `RemitEmail`). Use the update vendor endpoint to set them.
    /// </summary>
    [JsonPropertyName("applyEnrichmentData")]
    public bool? ApplyEnrichmentData { get; set; }

    /// <summary>
    /// When `true` and `applyEnrichmentData` is `true`, enriched values replace the vendor's existing general address, phone, and email. When `false` (the default), enrichment only fills empty fields. Ignored when `applyEnrichmentData` is `false`.
    ///
    /// When `true`:
    /// - The address is replaced as a whole, and only when the enriched address is complete (street, city, state, and ZIP code). `Address1`, `City`, `State`, `Zip`, and `Country` are replaced together, and `Address2` is cleared. If the enriched address has no country, the existing country is cleared. An incomplete enriched address only fills empty fields.
    /// - When `scope` includes both `invoice_scan` and `web_search`, web search doesn't overwrite a field that the invoice scan wrote in the same request. If the invoice scan wrote any address field, web search doesn't change the address.
    /// - The requested stages run even if the vendor matches an enriched vendor in the Payabli vendor network, and they're billed like any other request. If none of the stages succeeds, the response returns the network data with `status` set to `completed_from_network`.
    /// </summary>
    [JsonPropertyName("overwriteExistingData")]
    public bool? OverwriteExistingData { get; set; }

    /// <summary>
    /// When `true`, Payabli schedules an AI outreach call to the vendor if the enrichment stages return insufficient payment acceptance info. The call collects the vendor's preferred payment method and contact email. This is the third enrichment stage and is opt-in at the org level. See the schedule outreach call endpoint for behavior and requirements.
    /// </summary>
    [JsonPropertyName("scheduleCallIfNeeded")]
    public bool? ScheduleCallIfNeeded { get; set; }

    /// <summary>
    /// PDF invoice file, Base64-encoded. Required when `scope` includes `invoice_scan`.
    /// </summary>
    [JsonPropertyName("invoiceFile")]
    public FileContent? InvoiceFile { get; set; }

    /// <summary>
    /// Bill ID to associate with this enrichment request.
    /// </summary>
    [JsonPropertyName("billId")]
    public long? BillId { get; set; }

    /// <summary>
    /// Payment method to apply if enrichment can't find payment details. Values are `check`, `ach`, or `card`.
    /// </summary>
    [JsonPropertyName("fallbackMethod")]
    public string? FallbackMethod { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
