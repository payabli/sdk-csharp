namespace PayabliApi;

public partial interface ISessionClient
{
    /// <summary>
    /// Initializes an embedded component session with the specified
    /// configuration. Call it from your server right before you show the
    /// component, then send the response's `data` object to your page
    /// unchanged and pass it to the components SDK. See the
    /// [Embedded components overview](/guides/embedded-components-overview)
    /// for the full architecture.
    /// </summary>
    WithRawResponseTask<SessionInitResponse> InitSessionAsync(
        string entry,
        InitSessionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
