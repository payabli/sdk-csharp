namespace PayabliApi;

public partial interface IPaymentLinkClient
{
    /// <summary>
    /// Generates a payment link for an invoice from the invoice ID.
    ///
    /// The payment page configuration blocks (`logo`, `page`, `paymentMethods`, `review`, `messageBeforePaying`, `paymentButton`, `notes`, `contactUs`, and `settings`) are optional. When you omit a block, Payabli applies a default rather than hiding it. The block is enabled at a fixed display order, so the generated page stays complete and branded. To hide a section, send the block explicitly with `enabled` set to `false`. An explicit value is always honored and is never replaced by a default. For each block's default, see its description in the request body.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> AddPayLinkFromInvoiceAsync(
        int idInvoice,
        PayLinkDataInvoice request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generates a payment link for a bill from the bill ID. The vendor receives a secure page where they can select their preferred payment method (ACH, virtual card, or check) and complete the payment.
    ///
    /// You can't generate a payment link for a recurring bill (`mode` is `1`), because its autopay pays it. The request returns `400`.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> AddPayLinkFromBillAsync(
        int billId,
        PayLinkDataBill request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a payment link by ID. Deleting is permanent.
    ///
    /// For a vendor payment link, deleting it also removes the link from its
    /// bill, if the bill is still active or approved, so you can create a new
    /// payment link for that bill. Sending `status: Deleted` to
    /// `PATCH /PaymentLink/out/{paylinkId}` does the same thing. To stop a
    /// vendor payment link but keep it on the bill, cancel it instead.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> DeletePayLinkFromIdAsync(
        string payLinkId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a payment link by ID.
    /// </summary>
    WithRawResponseTask<GetPayLinkFromIdResponse> GetPayLinkFromIdAsync(
        string paylinkId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Send a payment link to the specified email addresses or phone numbers.
    ///
    /// Requires a token with the `paymentlink_create` or
    /// `vendorpaymentlink_create` permission. A token without either one,
    /// including a public token or a payment link temporary token, gets
    /// `403 Forbidden` with an empty response body.
    ///
    /// A payment link can be sent up to 5 times in 24 hours, counted from
    /// the first send. Sends through the send and push endpoints share this
    /// limit, and only sends that go out count toward it. Further sends
    /// return `429 Too Many Requests` until the 24-hour window ends.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> PushPayLinkFromIdAsync(
        string payLinkId,
        PushPayLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Refresh a payment link's content after an update.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> RefreshPayLinkFromIdAsync(
        string payLinkId,
        RefreshPayLinkFromIdRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a payment link to the specified email addresses.
    ///
    /// Requires a token with the `paymentlink_create` or
    /// `vendorpaymentlink_create` permission. A token without either one,
    /// including a public token or a payment link temporary token, gets
    /// `403 Forbidden` with an empty response body.
    ///
    /// A payment link can be sent up to 5 times in 24 hours, counted from
    /// the first send. Sends through the send and push endpoints share this
    /// limit, and only sends that go out count toward it. Further sends
    /// return `429 Too Many Requests` until the 24-hour window ends.
    ///
    /// For a vendor payment link:
    ///
    /// - Payabli doesn't resend a link automatically. The link is emailed
    ///   only when you create it with `mail2` or call this endpoint.
    ///   `POST /PaymentLink/push/{payLinkId}` doesn't accept vendor payment
    ///   links.
    /// - You can't send an expired link. The request fails with `Payment
    ///   link is expired`. Reactivate the link with a new `expirationDate`
    ///   through `PATCH /PaymentLink/out/{paylinkId}`, then send it.
    /// - If the link has no expiration date, sending it sets the link to
    ///   expire 30 days after the send. Sending
    ///   doesn't change an expiration date that's still in the future.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> SendPayLinkFromIdAsync(
        string payLinkId,
        SendPayLinkFromIdRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates a payment link's details.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> UpdatePayLinkFromIdAsync(
        string payLinkId,
        PayLinkUpdateData request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generates a vendor payment link for a specific bill lot number. This allows you to pay all bills with the same lot number for a vendor with a single payment link.
    ///
    /// The link leaves out recurring bills (`mode` is `1`), because their autopays pay them.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> AddPayLinkFromBillLotNumberAsync(
        string lotNumber,
        PayLinkDataOut request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generates one vendor payment link that pays 2 to 50 bills from the
    /// same vendor in one paypoint. The link amount is the sum of the bills'
    /// net amounts, and the vendor page lists the bills by due date.
    ///
    /// Every bill must be Active or Approved, have a net amount above 0, and
    /// not already be covered by another active vendor link. Recurring bills
    /// can't be part of a vendor link, and the vendor must be active. A bill
    /// whose earlier vendor link has the Expired status can be included.
    ///
    /// The request stops at the first rule a bill fails and returns HTTP
    /// `400`. Fewer than 2 or more than 50 distinct bill IDs, a recurring
    /// bill, and bills from different vendors return response code `0`. A
    /// bill that doesn't exist in the paypoint or isn't Active or Approved
    /// returns `3410`, an inactive vendor returns `3409`, and a bill already
    /// on another active link returns `3413`. The reason is in
    /// `responseData.explanation`.
    ///
    /// Payabli checks the bills again each time the link is opened or sent.
    /// If a bill was deleted or changed its status, amount, or vendor, moved
    /// to another vendor link, or became a recurring bill, both fail with
    /// response code `3411`. Undoing the change makes the link work again.
    /// Otherwise, delete the link and generate a new one.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> AddPayLinkFromBillsAsync(
        PayLinkDataMultipleBills request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Partially updates one or more of a Pay Out payment link's content, expiration date, or status. Use this to modify the payment page configuration, extend or change the expiration, or cancel a link.
    ///
    /// A link can only move between statuses as follows:
    ///
    /// - `Active` can change to `Expired`, `Canceled`, or `Deleted`.
    /// - `Expired` can change to `Active`, by sending a new `expirationDate`, or to `Deleted`.
    /// - `Canceled` can only change to `Deleted`. Canceling is permanent, and the link stays tied to its bill.
    /// - `Deleted` is final. Deleting removes the link from its bill, if the bill is still active or approved, the same as `DELETE /PaymentLink/{payLinkId}`.
    ///
    /// Sending a new `expirationDate` for an expired link reactivates it to `Active`, so you don't need to send `status`. Reactivation fails if the bill already has another active payment link.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> PatchOutPaymentLinkAsync(
        string paylinkId,
        PatchOutPaymentLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates the payment page content for a Pay Out payment link. Use this to change the branding, messaging, payment methods offered, or other page configuration.
    /// </summary>
    WithRawResponseTask<PayabliApiResponsePaymentLinks> UpdatePayLinkOutFromIdAsync(
        string paylinkId,
        PaymentPageRequestBodyOut request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
