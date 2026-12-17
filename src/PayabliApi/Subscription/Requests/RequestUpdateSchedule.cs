using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record RequestUpdateSchedule
{
    /// <summary>
    /// Object describing an invoice linked to the subscription. Replaces the subscription's existing invoice data entirely. Send `null` to remove it, or leave it out to keep the current invoice data. See [Update a subscription](/guides/pay-in-developer-subscriptions-manage#update-a-subscription) for details.
    /// </summary>
    [JsonPropertyName("invoiceData")]
    public BillData? InvoiceData { get; set; }

    /// <summary>
    /// Object describing details of the payment. For Regular subscriptions, skip a payment by setting `totalAmount` to 0; payments pause until you update it to a non-zero value, and `serviceFee` must also be 0 when `totalAmount` is 0. For BalanceDriven subscriptions, any `totalAmount` you send is accepted but ignored at run time. Each run charges the payor's live balance, and a zero balance is skipped.
    /// </summary>
    [JsonPropertyName("paymentDetails")]
    public PaymentDetail? PaymentDetails { get; set; }

    /// <summary>
    /// Object describing the schedule for subscription
    /// </summary>
    [JsonPropertyName("scheduleDetails")]
    public ScheduleDetail? ScheduleDetails { get; set; }

    /// <summary>
    /// Send `true` to pause the subscription. No payments are processed while it's paused.
    ///
    /// Any update that doesn't send `setPause: true` resumes a paused subscription, including an update that only changes the payment method. When you resume a subscription without `scheduleDetails` and its `NextDate` is today or earlier, Payabli moves `NextDate` forward by whole cycles until it's after today (UTC). The skipped cycles aren't charged. Each one reduces `LeftCycles`, and `EndDate` doesn't change. If no cycle is left before `EndDate`, the request fails with `400 Bad Request` and the subscription stays paused. The `responseData.explanation` is `Subscription has no remaining cycles. Send scheduleDetails with a new schedule to resume it.`
    /// </summary>
    [JsonPropertyName("setPause")]
    public bool? SetPause { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
