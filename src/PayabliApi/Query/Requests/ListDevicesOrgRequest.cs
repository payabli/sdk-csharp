using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record ListDevicesOrgRequest
{
    /// <summary>
    /// Export format for file downloads. When specified, returns data as a
    /// file instead of JSON. An export includes every matching record and
    /// ignores `fromRecord`. If more than 30,000 records match, or you send
    /// a `limitRecord` above 30,000, the request returns `400`.
    /// </summary>
    [JsonIgnore]
    public ExportFormat? ExportFormat { get; set; }

    /// <summary>
    /// The number of records to skip before starting to collect the result set.
    /// </summary>
    [JsonIgnore]
    public int? FromRecord { get; set; }

    /// <summary>
    /// Max number of records to return for the query. Defaults to 20. Use
    /// `0` or a negative value to return all matching records. A value that
    /// isn't an integer returns `400`.
    /// </summary>
    [JsonIgnore]
    public int? LimitRecord { get; set; }

    /// <summary>
    /// Collection of field names, conditions, and values used to filter
    /// the query.
    ///
    /// &lt;Info&gt;
    ///   **You must remove `parameters=` from the request before you send it, otherwise Payabli will ignore the filters.**
    ///
    ///   Because of a technical limitation, you can't make a request that includes filters from the API console on this page. The response won't be filtered. Instead, copy the request, remove `parameters=` and run the request in a different client, for example:
    ///
    ///   --url https://api-sandbox.payabli.com/api/Query/devices/org/900123?parameters=status=1&amp;limitRecord=20
    ///
    ///   should become:
    ///
    ///   --url https://api-sandbox.payabli.com/api/Query/devices/org/900123?status=1&amp;limitRecord=20
    /// &lt;/Info&gt;
    ///
    /// See [Filters and Conditions
    /// Reference](/developers/developer-guides/pay-ops-reporting-engine-overview#filters-and-conditions-reference)
    /// for more information.
    ///
    /// **Accepted field names:**
    ///
    ///
    /// - `deviceId` (eq, ne, ct, nct)
    ///
    /// - `serialNumber` (eq, ne, ct, nct)
    ///
    /// - `friendlyName` (eq, ne, ct, nct)
    ///
    /// - `description` (eq, ne, ct, nct)
    ///
    /// - `model` (eq, ne, ct, nct)
    ///
    /// - `make` (eq, ne, ct, nct)
    ///
    /// - `macAddress` (eq, ne, ct, nct)
    ///
    /// - `registrationCode` (eq, ne, ct, nct)
    ///
    /// - `status` (eq, ne, in, nin). Accepts the `deviceStatus` values: `0` (Inactive), `1` (Active), `2` (Pending), `3` (Superseded), `4` (Unregistering), or `5` (Unregistered). You can also send the status name, such as `status=Active`, in any letter case. Use `status=1` to return active devices, which are registered and eligible to process transactions. Active devices can be `online`, `busy`, or `offline`, so check each record's `operationalStatus` for `online` before you send a transaction.
    ///
    /// - `deviceType` (eq, ne, in, nin). Accepts `0` (`None`), `1` (`SemiIntegrated`), `2` (`Standalone`), or `3` (`Softpos`). You can also send the type name, such as `deviceType=Standalone`.
    ///
    /// - `deviceOs` (eq, ne, in, nin). Accepts `0` (None), `1` (iOS), or `2` (Android).
    ///
    /// - `appVersion` (eq, ne, ct, nct)
    ///
    /// - `osVersion` (eq, ne, ct, nct)
    ///
    /// - `activationAttempts` (eq, ne, gt, ge, lt, le)
    ///
    /// - `createdDate` (gt, ge, lt, le, eq, ne)
    ///
    /// - `updatedDate` (gt, ge, lt, le, eq, ne)
    ///
    /// - `lastHealthCheck` (gt, ge, lt, le, eq, ne)
    ///
    /// - `activationExpiry` (gt, ge, lt, le, eq, ne). This filter corresponds to the `activationCodeExpiry` response field.
    ///
    /// - `paypointId` (eq, ne)
    ///
    /// - `paypointDba` (eq, ne, ct, nct)
    ///
    /// - `paypointLegal` (eq, ne, ct, nct)
    ///
    /// - `paypointEntry` (eq, ne, ct, nct)
    ///
    /// - `externalPaypointId` (eq, ne, ct, nct)
    ///
    /// - `parentOrgId` (eq, ne)
    ///
    /// - `parentOrgName` (eq, ne, ct, nct)
    ///
    /// - `paypointLogo` (eq, ne, ct, nct)
    ///
    /// - `parentOrgLogo` (eq, ne, ct, nct)
    ///
    /// - `transactionCount` (eq, ne, gt, ge, lt, le)
    ///
    /// - `volumeProcessed` (eq, ne, gt, ge, lt, le)
    ///
    ///
    /// **Accepted comparison operators:**
    ///
    /// - `eq` or empty =&gt; equal
    ///
    /// - `gt` =&gt; greater than
    ///
    /// - `ge` =&gt; greater or equal
    ///
    /// - `lt` =&gt; less than
    ///
    /// - `le` =&gt; less or equal
    ///
    /// - `ne` =&gt; not equal
    ///
    /// - `ct` =&gt; contains
    ///
    /// - `nct` =&gt; not contains
    ///
    /// - `in` =&gt; inside array
    ///
    /// - `nin` =&gt; not inside array
    /// </summary>
    [JsonIgnore]
    public Dictionary<string, string?>? Parameters { get; set; }

    /// <summary>
    /// The field name to use for sorting results. Use `desc(field_name)` to
    /// sort descending by `field_name`, and use `asc(field_name)` to sort
    /// ascending by `field_name`. Use a filter field name, such as
    /// `createdDate`, not a response field name, such as `createdAt`. The
    /// query ignores a field name it doesn't recognize.
    /// </summary>
    [JsonIgnore]
    public string? SortBy { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
