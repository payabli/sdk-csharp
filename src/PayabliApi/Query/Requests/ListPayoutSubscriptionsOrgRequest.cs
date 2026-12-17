using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record ListPayoutSubscriptionsOrgRequest
{
    /// <summary>
    /// Export format for file downloads. When specified, returns data as a file instead of JSON.
    /// </summary>
    [JsonIgnore]
    public ExportFormat? ExportFormat { get; set; }

    /// <summary>
    /// The number of records to skip before starting to collect the result set.
    /// </summary>
    [JsonIgnore]
    public int? FromRecord { get; set; }

    /// <summary>
    /// Max number of records to return for the query. Use `0` or negative value to return all records.
    /// </summary>
    [JsonIgnore]
    public int? LimitRecord { get; set; }

    /// <summary>
    /// Collection of field names, conditions, and values used to filter the query.
    /// &lt;Info&gt;
    ///   **You must remove `parameters=` from the request before you send it, otherwise Payabli will ignore the filters.**
    ///
    ///   Because of a technical limitation, you can't make a request that includes filters from the API console on this page. The response won't be filtered. Instead, copy the request, remove `parameters=` and run the request in a different client, for example:
    ///
    ///   --url https://api-sandbox.payabli.com/api/Query/payoutsubscriptions/org/900123?parameters=totalAmount(gt)=1000&amp;limitRecord=20
    ///
    ///   should become:
    ///
    ///   --url https://api-sandbox.payabli.com/api/Query/payoutsubscriptions/org/900123?totalAmount(gt)=1000&amp;limitRecord=20
    /// &lt;/Info&gt;
    /// See [Filters and Conditions Reference](/developers/developer-guides/pay-ops-reporting-engine-overview#filters-and-conditions-reference) for more information.
    /// **Accepted field names:**
    ///
    /// - `startDate` (gt, ge, lt, le, eq, ne)
    /// - `endDate` (gt, ge, lt, le, eq, ne)
    /// - `nextDate` (gt, ge, lt, le, eq, ne)
    /// - `frequency` (in, nin, ne, eq)
    /// - `method` (in, nin, eq, ne)
    /// - `totalAmount` (gt, ge, lt, le, eq, ne)
    /// - `netAmount` (gt, ge, lt, le, eq, ne)
    /// - `feeAmount` (gt, ge, lt, le, eq, ne)
    /// - `status` (in, nin, eq, ne)
    /// - `untilcancelled` (eq, ne)
    /// - `payaccountLastfour` (ct, nct)
    /// - `payaccountType` (ne, eq, in, nin)
    /// - `payaccountCurrency` (ne, eq, in, nin)
    /// - `paypointId` (ne, eq)
    /// - `paypointLegal` (ne, eq, ct, nct)
    /// - `paypointDba` (ne, eq, ct, nct)
    /// - `orgName` (ne, eq, ct, nct, nin, in)
    /// - `parentOrgId` (ne, eq, nin, in)
    /// - `subscriptionId` (eq, ne)
    /// - `billId` (eq, ne)
    /// - `orderDescription` (ct, nct)
    /// - `cycles` (eq, ne, gt, ge, lt, le)
    /// - `leftcycles` (eq, ne, gt, ge, lt, le)
    /// - `createdAt` (eq, ne, gt, ge, lt, le)
    /// - `updatedOn` (eq, ne, gt, ge, lt, le)
    /// - `vendorNumber` (ne, eq, ct, nct)
    /// - `name` (ne, eq, ct, nct)
    /// - `phone` (ne, eq, ct, nct)
    /// - `email` (ne, eq, ct, nct)
    /// - `address` (ne, eq, ct, nct)
    /// - `remitAddress` (ct, nct)
    /// - `city` (ne, eq, ct, nct)
    /// - `state` (ne, eq, ct, nct)
    /// - `country` (ne, eq, ct, nct)
    /// - `zip` (ne, eq, ct, nct)
    ///
    /// **Accepted comparison operators:**
    /// - `eq` or empty =&gt; equal
    /// - `gt` =&gt; greater than
    /// - `ge` =&gt; greater or equal
    /// - `lt` =&gt; less than
    /// - `le` =&gt; less or equal
    /// - `ne` =&gt; not equal
    /// - `ct` =&gt; contains
    /// - `nct` =&gt; not contains
    /// - `in` =&gt; inside array
    /// - `nin` =&gt; not inside array
    /// </summary>
    [JsonIgnore]
    public Dictionary<string, string?>? Parameters { get; set; }

    /// <summary>
    /// The field name to use for sorting results. Use `desc(field_name)` to sort descending by `field_name`, and use `asc(field_name)` to sort ascending by `field_name`.
    /// </summary>
    [JsonIgnore]
    public string? SortBy { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
