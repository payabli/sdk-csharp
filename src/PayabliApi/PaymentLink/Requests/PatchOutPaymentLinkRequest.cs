using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record PatchOutPaymentLinkRequest
{
    /// <summary>
    /// Updated payment link page configuration.
    /// </summary>
    [JsonPropertyName("billPageData")]
    public PaymentPageRequestBodyOut? BillPageData { get; set; }

    /// <summary>
    /// New expiration date for the payment link, in `YYYY-MM-DD` format. It must be after today (UTC), or the request fails with `Expiration date must be in the future.` The link expires at the start of that day, so a vendor can use it through the day before.
    ///
    /// Sending a new date for an expired link reactivates it to `Active`. Reactivation fails if the bill already has another active payment link. If you leave this field out, the expiration date doesn't change.
    /// </summary>
    [JsonPropertyName("expirationDate")]
    public string? ExpirationDate { get; set; }

    /// <summary>
    /// Updated status for the payment link.
    /// </summary>
    [JsonPropertyName("status")]
    public PaymentLinkStatus? Status { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
