namespace PayabliApi;

public partial interface ISubscriptionClient
{
    /// <summary>
    /// Retrieves a single subscription's details. With a public API token or a temporary token, personal fields return `null`. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
    /// </summary>
    WithRawResponseTask<SubscriptionQueryRecords> GetSubscriptionAsync(
        int subId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates a subscription's details.
    ///
    /// Any update that doesn't send `setPause: true` resumes a paused subscription. When you resume a subscription without `scheduleDetails` and its `NextDate` is today or earlier, Payabli moves `NextDate` forward by whole cycles until it's after today (UTC), and doesn't charge the skipped cycles. See [Resume a subscription](/guides/pay-in-developer-subscriptions-manage#resume-a-subscription) for details.
    /// </summary>
    WithRawResponseTask<UpdateSubscriptionResponse> UpdateSubscriptionAsync(
        int subId,
        RequestUpdateSchedule request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a subscription, autopay, or recurring payment and prevents future charges.
    /// </summary>
    WithRawResponseTask<RemoveSubscriptionResponse> RemoveSubscriptionAsync(
        int subId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a subscription or scheduled payment to run at a specified time and frequency. You can use stored payment method tokens for card, ACH, and digital wallets by passing them into the `paymentMethod.storedMethodId` field.
    /// </summary>
    WithRawResponseTask<AddSubscriptionResponse> NewSubscriptionAsync(
        RequestSchedule request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
