using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// How to save the payment method. Required for `tokenize`, and not allowed
/// for other operations.
/// </summary>
[Serializable]
public record PayInSessionTokenization : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// How long the saved payment method is valid.
    ///
    /// - `temporary`: valid for 12 hours.
    /// - `permanent`: doesn't expire.
    /// </summary>
    [JsonPropertyName("lifetime")]
    public required PayInSessionTokenizationLifetime Lifetime { get; set; }

    /// <summary>
    /// Whether the saved payment method belongs to a customer.
    ///
    /// - `customer`: links the payment method to the customer in
    ///   `customerData`, which is required.
    /// - `anonymous`: saves the payment method without a customer.
    ///   `customerData` isn't allowed.
    ///
    /// Apple Pay and Google Pay require `customer`.
    /// </summary>
    [JsonPropertyName("customerMode")]
    public required PayInSessionTokenizationCustomerMode CustomerMode { get; set; }

    /// <summary>
    /// When `true`, creates a customer record from `customerData` if no
    /// matching customer exists. Defaults to `false`. Requires
    /// `customerMode` to be `customer`.
    /// </summary>
    [JsonPropertyName("forceCustomerCreation")]
    public bool? ForceCustomerCreation { get; set; }

    /// <summary>
    /// When `true`, validates the bank account when it's saved. Defaults to
    /// `false`. Requires `methods` to include `ach`.
    /// </summary>
    [JsonPropertyName("achValidation")]
    public bool? AchValidation { get; set; }

    /// <summary>
    /// A description of the saved payment method, 1 to 255 characters.
    /// </summary>
    [JsonPropertyName("methodDescription")]
    public string? MethodDescription { get; set; }

    /// <summary>
    /// The token type to create. If you leave it out, Payabli uses the
    /// default for the paypoint.
    ///
    /// - `0`: single use
    /// - `1`: universal
    /// - `2`: network token
    /// </summary>
    [JsonPropertyName("methodType")]
    public int? MethodType { get; set; }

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
