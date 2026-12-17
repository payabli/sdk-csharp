using OneOf;

namespace PayabliApi;

public partial interface IPaypointsClient
{
    /// <summary>
    /// Lists paypoints with optional filtering and pagination.
    /// </summary>
    WithRawResponseTask<ListPaypointsEnvelope> ListPaypointsAsync(
        ListPaypointsPaypointsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a paypoint. New paypoints start in `pending`. Provide exactly
    /// one of `businessReference` (an existing business) or `business` (to
    /// create the business inline).
    ///
    /// To give the location its own addresses, such as the `physical`
    /// address where it operates, send `addresses`. A location without its
    /// own `physical` address uses the business's legal address.
    /// </summary>
    WithRawResponseTask<PaypointCreatedEnvelope> CreatePaypointAsync(
        OneOf<
            CreatePaypointWithBusinessReference,
            CreatePaypointWithInlineBusiness,
            CreatePaypointAllFields
        > request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a paypoint by reference.
    /// </summary>
    WithRawResponseTask<PaypointDetailEnvelope> GetPaypointAsync(
        string paypointReference,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Applies a partial update to a paypoint. Send only the fields you want to change.
    /// </summary>
    WithRawResponseTask<PaypointUpdatedEnvelope> UpdatePaypointAsync(
        string paypointReference,
        UpdatePaypointRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a location's own addresses and the address Payabli uses for
    /// the location. `locationAddress` is the location's own complete
    /// `physical` address, or else the business's complete legal address.
    /// `locationSource` says which one it is.
    /// </summary>
    WithRawResponseTask<PaypointAddressSetEnvelope> GetPaypointAddressesAsync(
        string paypointReference,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replaces all of a location's own addresses with the `addresses` you
    /// send. Send an empty array to remove them all. Sending the same set
    /// again changes nothing.
    ///
    /// A location can have from 0 to 5 addresses, with at most one of each
    /// type, and each address must be complete. A location can't have a
    /// `legal` address, because the legal address belongs to the business.
    ///
    /// Changing the location's `physical` address changes the address
    /// Payabli uses for the location, including on printed checks and for
    /// payouts. If the location's business is deactivated, the request
    /// returns `409`.
    /// </summary>
    WithRawResponseTask<PaypointAddressSetEnvelope> ReplacePaypointAddressesAsync(
        string paypointReference,
        ReplacePaypointAddressesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Removes all of a location's own addresses. The location then uses the
    /// business's legal address. If the location's business is deactivated,
    /// the request returns `409`.
    /// </summary>
    WithRawResponseTask<PaypointAddressSetEnvelope> DeletePaypointAddressesAsync(
        string paypointReference,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
