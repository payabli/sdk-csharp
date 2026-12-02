namespace PayabliApi;

public partial interface IDeviceClient
{
    /// <summary>
    /// Generates a one-time, 6-digit verification code for activating a
    /// semi-integrated card-present device in a paypoint. This endpoint is
    /// for AXIUM devices only. After calling this endpoint, an operator
    /// enters the returned code on the device's terminal, along with a
    /// device name, to register the device to the paypoint resolved from
    /// `{entry}`.
    ///
    /// A code expires 5 minutes after it's issued. A paypoint can have several
    /// codes active at once — for example, when activating a batch of devices —
    /// and a code binds to whichever device enters it first.
    ///
    /// Authenticate with an OAuth2 bearer token that has the `device_registry` scope.
    /// </summary>
    WithRawResponseTask<DeviceChallengeResponse> ChallengeAsync(
        string entry,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deactivates or activates a semi-integrated or standalone device that
    /// Payabli manages, such as an AXIUM device. Set `deviceStatus` to `0` to
    /// deactivate the device, or to `1` to activate it again.
    ///
    /// A deactivated device keeps its registration and history, but it refuses
    /// new sales and authorizations with error `E7070`. You can deactivate a
    /// device that's `Active` or `Pending`, and activate a device that's
    /// `Inactive`. Any other change returns `409`.
    ///
    /// To remove a device from its paypoint for good, unregister it instead.
    /// See [Manage AXIUM devices](/guides/pay-in-developer-devices-axium-manage).
    ///
    /// Requires one of the `device_operation`, `device_update`, or
    /// `pos_create` permissions.
    /// </summary>
    WithRawResponseTask<DeviceLifecycleResponse> UpdateStatusAsync(
        string entry,
        string deviceId,
        DeviceStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Starts unregistering a semi-integrated or standalone device that
    /// Payabli manages, such as an AXIUM device. You can unregister a device
    /// that's `Active` or `Inactive`.
    ///
    /// Payabli sends the unregister command to the device and moves it to
    /// `Unregistering` (`4`). The device can't take payments from this point.
    /// When the device next connects and confirms, it moves to `Unregistered`
    /// (`5`). If the device will never connect again, for example because it's
    /// lost, use
    /// [Force unregister a device](/developers/api-reference/device/force-unregister-device)
    /// to move it to `Unregistered`.
    ///
    /// You can't undo an unregistration. To use the device again, register it
    /// with a new activation code. Payabli adds it as a new device with a new
    /// `deviceId`.
    ///
    /// Sending this request for a device that's already `Unregistering` or
    /// `Unregistered` changes nothing and returns `200` with the device's
    /// current status.
    ///
    /// Requires one of the `device_delete` or `pos_delete` permissions.
    /// </summary>
    WithRawResponseTask<DeviceLifecycleResponse> UnregisterAsync(
        string entry,
        string deviceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Finishes unregistering a device that's stuck in `Unregistering` (`4`)
    /// without waiting for the device to confirm. Use it only for a device you
    /// no longer have, for example because it's lost. The device moves to
    /// `Unregistered` (`5`), and its credentials are revoked right away. The
    /// device can't be activated again, the same as after a normal
    /// unregistration. To use it again, register it with a new activation
    /// code. If you still have the device, keep it connected so it can confirm
    /// the unregistration instead.
    ///
    /// Start the unregistration with
    /// [Unregister a device](/developers/api-reference/device/unregister-device)
    /// first. A device in any other status returns `409`.
    ///
    /// Requires one of the `device_delete` or `pos_delete` permissions.
    /// </summary>
    WithRawResponseTask<DeviceLifecycleResponse> ForceUnregisterAsync(
        string entry,
        string deviceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
