using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Enrichment result details.
/// </summary>
[Serializable]
public record VendorEnrichResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for this enrichment run. Format: `enrich-{vendorId}-{8-char hex}`.
    /// </summary>
    [JsonPropertyName("enrichmentId")]
    public string? EnrichmentId { get; set; }

    /// <summary>
    /// Final enrichment status. Values are `completed` (vendor is payout-ready), `completed_from_network` (vendor was already enriched in the Payabli vendor network, no AI processing needed; with `overwriteExistingData`, the requested stages ran but none succeeded, so the response uses the network data), or `insufficient` (all stages ran but the vendor still lacks sufficient payment data).
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>
    /// Stages that ran successfully. A stage is only listed here if it returned a successful response. Failed stages are excluded.
    /// </summary>
    [JsonPropertyName("stagesTriggered")]
    public IEnumerable<string>? StagesTriggered { get; set; }

    /// <summary>
    /// `true` if the vendor now has sufficient payment data to process a payout (ACH, card email, or check remit address).
    /// </summary>
    [JsonPropertyName("vendorPayoutReady")]
    public bool? VendorPayoutReady { get; set; }

    /// <summary>
    /// Raw extraction results from the enrichment stages that ran.
    /// </summary>
    [JsonPropertyName("enrichmentData")]
    public VendorEnrichmentData? EnrichmentData { get; set; }

    /// <summary>
    /// Vendor fields that this run wrote to the vendor record. Possible values are `Address1`, `Address2`, `City`, `State`, `Zip`, `Country`, `Phone`, and `Email`. A field written by any stage of the run appears only here, not in `fieldsSkipped`.
    ///
    /// `null` when the run didn't apply data: when `applyEnrichmentData` is `false`, or when `status` is `completed_from_network`.
    /// </summary>
    [JsonPropertyName("fieldsUpdated")]
    public IEnumerable<string>? FieldsUpdated { get; set; }

    /// <summary>
    /// Vendor fields where enrichment found a different value but didn't write it. This happens when the field already had a value and `overwriteExistingData` was `false`, when the enriched address was incomplete, or when the invoice scan in the same run wrote the field. Uses the same values as `fieldsUpdated`.
    ///
    /// An enriched value that matches the value on file appears in neither list. Matching ignores case and surrounding spaces, and phone numbers match when their digits match. `null` in the same cases as `fieldsUpdated`.
    /// </summary>
    [JsonPropertyName("fieldsSkipped")]
    public IEnumerable<string>? FieldsSkipped { get; set; }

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
