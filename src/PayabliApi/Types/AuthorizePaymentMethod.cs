using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Payment method object for vendor payouts.
/// - `{ method: "managed" }` - Managed payment method
/// - `{ method: "vcard" }` - Virtual card payment method
/// - `{ method: "check" }` - Check payment method
/// - `{ method: "ach", achHolder: "...", achRouting: "...", achAccount: "...", achAccountType: "..." }` - ACH payment method with bank details
/// - `{ method: "ach", storedMethodId: "..." }` - ACH payment method using stored method ID
/// - `{ method: "ach" }` - ACH payment method using the vendor's existing ACH details
/// - `{ method: "wire", achHolder: "...", achRouting: "...", achAccount: "...", achAccountType: "..." }` - Wire transfer payment method (US only, irrevocable)
/// - `{ method: "rtp", achHolder: "...", achRouting: "...", achAccount: "...", achAccountType: "..." }` - Real-Time Payments method (US only, irrevocable)
/// </summary>
[Serializable]
public record AuthorizePaymentMethod : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Payment method type - "managed", "vcard", "check", "ach", "wire", or "rtp"
    /// </summary>
    [JsonPropertyName("method")]
    public required string Method { get; set; }

    /// <summary>
    /// Account holder name for ACH payments. Required when you send a new bank account instead of `storedMethodId`. To pay an account the vendor already has, leave out the bank details. See `storedMethodId`.
    /// </summary>
    [JsonPropertyName("achHolder")]
    public string? AchHolder { get; set; }

    /// <summary>
    /// Bank routing number for ACH payments. Required when you send a new bank account instead of `storedMethodId`. To pay an account the vendor already has, leave out the bank details. See `storedMethodId`.
    /// </summary>
    [JsonPropertyName("achRouting")]
    public string? AchRouting { get; set; }

    /// <summary>
    /// Bank account number for ACH payments. Required when you send a new bank account instead of `storedMethodId`. To pay an account the vendor already has, leave out the bank details. See `storedMethodId`.
    /// </summary>
    [JsonPropertyName("achAccount")]
    public string? AchAccount { get; set; }

    /// <summary>
    /// Account type for ACH payments ("checking" or "savings"). Required when you send a new bank account instead of `storedMethodId`. To pay an account the vendor already has, leave out the bank details. See `storedMethodId`.
    /// </summary>
    [JsonPropertyName("achAccountType")]
    public string? AchAccountType { get; set; }

    [JsonPropertyName("achCode")]
    public string? AchCode { get; set; }

    [JsonPropertyName("achHolderType")]
    public AchHolderType? AchHolderType { get; set; }

    /// <summary>
    /// ID of the stored ACH payment method. Only applicable when method is `ach`. Use this to pay a specific saved ACH method instead of providing bank details directly. If you leave out both `storedMethodId` and bank details, Payabli uses the vendor's existing ACH details: bank details still in the vendor's `billingData`, then the vendor's default stored method, then the ACH method stored last. The payout fails with `3731` only when the vendor has no ACH method.
    /// </summary>
    [JsonPropertyName("storedMethodId")]
    public string? StoredMethodId { get; set; }

    [JsonPropertyName("initiator")]
    public string? Initiator { get; set; }

    [JsonPropertyName("storedMethodUsageType")]
    public string? StoredMethodUsageType { get; set; }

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
