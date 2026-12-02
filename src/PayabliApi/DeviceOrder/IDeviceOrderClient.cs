namespace PayabliApi;

public partial interface IDeviceOrderClient
{
    /// <summary>
    /// Checks whether device ordering is enabled for an organization or
    /// paypoint. Call this first, and hide device ordering from your users
    /// when `enabled` is `false`.
    ///
    /// This endpoint always returns `200`. If you aren't authorized for the
    /// entry, it returns `false`, so you can't use it to check whether an
    /// entry exists.
    ///
    /// This endpoint requires one of the `deviceorder_read` or `pos_read` permissions.
    /// </summary>
    WithRawResponseTask<DeviceOrderEnabledResponse> GetDeviceOrderingEnabledAsync(
        string entry,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the devices you can order, the available payment options, the
    /// shipping carriers Payabli uses, and the URL of the terms the buyer must
    /// accept before you submit an order.
    ///
    /// This endpoint requires the `deviceorder_read` permission.
    /// </summary>
    WithRawResponseTask<DeviceOrderCatalogResponse> GetDeviceOrderCatalogAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the organizations and paypoints you can order devices for.
    /// Partners see their own organizations and everything beneath them.
    ///
    /// This endpoint requires the `deviceorder_read` permission.
    /// </summary>
    WithRawResponseTask<DeviceOrderRecipientsResponse> GetDeviceOrderRecipientsAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Places a device order. Payabli prices every line from the device
    /// catalog, so the request carries no amounts and no card data.
    ///
    /// After you place the order, its `payment.paymentStatus` is `Pending`.
    /// Collect the card with the embedded component and pay for the order
    /// with `POST /DeviceOrder/{orderNumber}/pay`.
    ///
    /// This endpoint requires an `Idempotency-Key` header. If you send the
    /// same key again, Payabli returns the original order instead of creating
    /// a new one.
    ///
    /// This endpoint requires the `deviceorder_create` permission.
    /// </summary>
    WithRawResponseTask<DeviceOrderResponse> SubmitDeviceOrderAsync(
        SubmitDeviceOrderRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a device order, including its lines, payment details,
    /// shipment tracking, and history.
    ///
    /// Every order response includes `allowedNextStates`, the statuses you can
    /// move the order to from its current status. Use it to decide what to
    /// show your users, instead of building the order lifecycle into your code.
    ///
    /// This endpoint requires the `deviceorder_read` permission.
    /// </summary>
    WithRawResponseTask<DeviceOrderResponse> GetDeviceOrderAsync(
        string orderNumber,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Pays a `PayNow` order by card. First, load the embedded component with
    /// your own public token and `temporaryToken: true` to collect the card.
    /// Then send the temporary token ID it returns as `storedMethodId`. This
    /// endpoint accepts cards only.
    ///
    /// A temporary token can be used only once, even when the card is
    /// declined. If the card is declined, this endpoint returns `402` and the
    /// order isn't affected. Tokenize the card again and call this endpoint
    /// with the new ID. Don't place the order again.
    ///
    /// This endpoint requires the `deviceorder_create` permission.
    /// </summary>
    WithRawResponseTask<DeviceOrderResponse> PayDeviceOrderAsync(
        string orderNumber,
        PayDeviceOrderRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Cancels a device order that's still `Placed`, meaning it isn't paid
    /// yet. For any other status, this endpoint returns `409`.
    ///
    /// To cancel an order that's already paid, contact Payabli. Payabli
    /// reverses the charge before it cancels a paid order. If Payabli can't
    /// reverse the charge, the order stays `Paid`.
    ///
    /// This endpoint requires the `deviceorder_update` permission.
    /// </summary>
    WithRawResponseTask<DeviceOrderResponse> CancelDeviceOrderAsync(
        string orderNumber,
        CancelDeviceOrderRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
