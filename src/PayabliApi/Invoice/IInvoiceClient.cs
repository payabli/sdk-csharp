namespace PayabliApi;

public partial interface IInvoiceClient
{
    /// <summary>
    /// Creates an invoice in an entrypoint.
    /// </summary>
    WithRawResponseTask<InvoiceResponseWithoutData> AddInvoiceAsync(
        string entry,
        AddInvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a file attached to an invoice. A public API token or a temporary token gets HTTP `403 Forbidden` with no file. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
    /// </summary>
    WithRawResponseTask<FileContent> GetAttachedFileFromInvoiceAsync(
        int idInvoice,
        string filename,
        GetAttachedFileFromInvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a file attached to an invoice.
    /// </summary>
    WithRawResponseTask<InvoiceResponseWithoutData> DeleteAttachedFromInvoiceAsync(
        int idInvoice,
        string filename,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a single invoice by ID. With a public API token or a temporary token, personal fields return `null`. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
    /// </summary>
    WithRawResponseTask<GetInvoiceRecord> GetInvoiceAsync(
        int idInvoice,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates details for a single invoice in an entrypoint.
    /// </summary>
    WithRawResponseTask<InvoiceResponseWithoutData> EditInvoiceAsync(
        int idInvoice,
        EditInvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a single invoice from an entrypoint.
    /// </summary>
    WithRawResponseTask<InvoiceResponseWithoutData> DeleteInvoiceAsync(
        int idInvoice,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the next available invoice number for a paypoint.
    /// </summary>
    WithRawResponseTask<InvoiceNumberResponse> GetInvoiceNumberAsync(
        string entry,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a list of invoices for an entrypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
    /// </summary>
    WithRawResponseTask<QueryInvoiceResponse> ListInvoicesAsync(
        string entry,
        ListInvoicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a list of invoices for an org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
    /// </summary>
    WithRawResponseTask<QueryInvoiceResponse> ListInvoicesOrgAsync(
        int orgId,
        ListInvoicesOrgRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends an invoice from an entrypoint via email.
    ///
    /// Requires a token with the `invoices_update` permission. A token
    /// without it gets `403 Forbidden` with an empty response body.
    ///
    /// An invoice can be sent up to 5 times in 24 hours, counted from the
    /// first send. Only sends that go out count toward the limit. Further
    /// sends return `429 Too Many Requests` until the 24-hour window ends.
    /// </summary>
    WithRawResponseTask<SendInvoiceResponse> SendInvoiceAsync(
        int idInvoice,
        SendInvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Export a single invoice in PDF format.
    /// </summary>
    WithRawResponseTask<Dictionary<string, object?>> GetInvoicePdfAsync(
        int idInvoice,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
