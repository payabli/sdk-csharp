namespace PayabliApi;

public partial interface IBillClient
{
    /// <summary>
    /// Creates a bill in an entrypoint.
    /// </summary>
    WithRawResponseTask<BillResponse> AddBillAsync(
        string entry,
        AddBillRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a bill by ID from an entrypoint.
    /// </summary>
    WithRawResponseTask<GetBillResponse> GetBillAsync(
        int idBill,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates a bill by ID. Only unpaid bills with an Active status can be updated.
    ///
    /// When the bill is a recurring bill (`mode` is `1`), changing its total amount (`totalAmount`), due date, frequency, or end date also updates its autopay. Changing only `netAmount` doesn't change the autopay's amount. A paused autopay stays paused. Other changes, such as comments, don't affect the autopay. A schedule change needs a due date after today and an end date after the due date, or the request returns error `3211`. An end date that isn't after today returns error `3408`.
    ///
    /// Changing `mode` has these effects:
    ///
    /// - Setting `mode` to `1` creates the bill's autopay and removes the bill's own vendor links. If the bill is part of a vendor link that covers other payable bills, the request returns `400`. Delete that vendor link first.
    /// - Setting `mode` to `0` deletes the bill's autopay. Canceling the bill by setting `status` to `-99` also deletes it.
    ///
    /// You can't change the vendor of a recurring bill. Sending a different vendor returns `400`. To pay a different vendor, delete the bill and create a new one.
    ///
    /// If the autopay can't be updated, the request returns an error and the bill isn't saved. See [Recurring bills](/guides/pay-out-autopays-overview#recurring-bills).
    /// </summary>
    WithRawResponseTask<EditBillResponse> EditBillAsync(
        int idBill,
        BillOutData request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a bill by ID.
    ///
    /// When the bill is a recurring bill (`mode` is `1`), Payabli deletes its autopay first. If the autopay can't be deleted, the bill isn't deleted either.
    /// </summary>
    WithRawResponseTask<BillResponse> DeleteBillAsync(
        int idBill,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a file attached to a bill, either as a binary file or as a Base64-encoded string.
    /// </summary>
    WithRawResponseTask<FileContent> GetAttachedFromBillAsync(
        int idBill,
        string filename,
        GetAttachedFromBillRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a file attached to a bill.
    /// </summary>
    WithRawResponseTask<BillResponse> DeleteAttachedFromBillAsync(
        int idBill,
        string filename,
        DeleteAttachedFromBillRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Send a bill to a user or list of users to approve.
    /// </summary>
    WithRawResponseTask<BillResponse> SendToApprovalBillAsync(
        int idBill,
        SendToApprovalBillRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Modify the list of users the bill is sent to for approval.
    /// </summary>
    WithRawResponseTask<ModifyApprovalBillResponse> ModifyApprovalBillAsync(
        int idBill,
        IEnumerable<string> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Approve or disapprove a bill by ID.
    /// </summary>
    WithRawResponseTask<SetApprovedBillResponse> SetApprovedBillAsync(
        int idBill,
        string approved,
        SetApprovedBillRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a list of bills for an entrypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
    /// </summary>
    WithRawResponseTask<BillQueryResponse> ListBillsAsync(
        string entry,
        ListBillsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a list of bills for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
    /// </summary>
    WithRawResponseTask<BillQueryResponse> ListBillsOrgAsync(
        int orgId,
        ListBillsOrgRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
