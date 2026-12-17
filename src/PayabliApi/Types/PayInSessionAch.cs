using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Bank account options. Applies to `pay` and `tokenize` when `methods`
/// includes `ach`. Not available for `auth` or `autopay`.
/// </summary>
[Serializable]
public record PayInSessionAch : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The bank account types the customer can choose. Defaults to both.
    /// </summary>
    [JsonPropertyName("allowedAccountTypes")]
    public IEnumerable<PayInSessionAchAllowedAccountTypesItem>? AllowedAccountTypes { get; set; }

    /// <summary>
    /// When `true`, the component asks the customer to enter the account number twice. Defaults to `false`.
    /// </summary>
    [JsonPropertyName("confirmAccountNumber")]
    public bool? ConfirmAccountNumber { get; set; }

    /// <summary>
    /// When `true`, the component asks the customer to enter the routing number twice. Defaults to `false`.
    /// </summary>
    [JsonPropertyName("confirmRoutingNumber")]
    public bool? ConfirmRoutingNumber { get; set; }

    /// <summary>
    /// When `true`, validates the bank account before the payment runs.
    /// Defaults to `false`. Applies to `pay` only. For `tokenize`, use
    /// `tokenization.achValidation`.
    /// </summary>
    [JsonPropertyName("validation")]
    public bool? Validation { get; set; }

    /// <summary>
    /// When `true`, requests same-day ACH processing. Defaults to `false`. Applies to `pay` only.
    /// </summary>
    [JsonPropertyName("sameDay")]
    public bool? SameDay { get; set; }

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
