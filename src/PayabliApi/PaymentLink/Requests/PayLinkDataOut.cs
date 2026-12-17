using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record PayLinkDataOut
{
    /// <summary>
    /// The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    /// </summary>
    [JsonIgnore]
    public required string EntryPoint { get; set; }

    /// <summary>
    /// The vendor number for the vendor being paid with this payment link.
    /// </summary>
    [JsonIgnore]
    public required string VendorNumber { get; set; }

    /// <summary>
    /// List of recipient email addresses. When there is more than one, separate them by a semicolon (;).
    /// </summary>
    [JsonIgnore]
    public string? Mail2 { get; set; }

    /// <summary>
    /// Indicates whether customer can modify the payment amount. A value of `true` means the amount isn't modifiable, a value `false` means the payor can modify the amount to pay.
    /// </summary>
    [JsonIgnore]
    public string? AmountFixed { get; set; }

    /// <summary>
    /// The date the payment link expires, in `YYYY-MM-DD` format. It must be
    /// after today (UTC), or the request fails with `Expiration date must be
    /// in the future.` The link expires at the start of that day, so a vendor can
    /// use it through the day before. To keep a link open through a given
    /// day, set `expirationDate` to the day after.
    ///
    /// If you leave it out and Payabli emails the link, Payabli sets the
    /// link to expire 30 days after the send. If
    /// you leave it out and Payabli never emails the link, the link doesn't
    /// expire.
    /// </summary>
    [JsonIgnore]
    public string? ExpirationDate { get; set; }

    [JsonIgnore]
    public required PaymentPageRequestBodyOut Body { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
