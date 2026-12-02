using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record ExportBatchDetailsOrgRequest
{
    [JsonIgnore]
    public string? ColumnsExport { get; set; }

    /// <summary>
    /// The number of records to skip before starting to collect the result set.
    /// </summary>
    [JsonIgnore]
    public int? FromRecord { get; set; }

    /// <summary>
    /// The number of records to return for the query. The maximum is 30,000 records. When this parameter isn't sent, the API returns up to 25,000 records.
    /// </summary>
    [JsonIgnore]
    public int? LimitRecord { get; set; }

    /// <summary>
    /// Collection of field names, conditions, and values used to filter the query
    ///
    /// &lt;Info&gt;
    ///   **You must remove `parameters=` from the request before you send it, otherwise Payabli will ignore the filters.**
    ///
    ///   Because of a technical limitation, you can't make a request that includes filters from the API console on this page. The response won't be filtered. Instead, copy the request, remove `parameters=` and run the request in a different client, for example:
    ///
    ///   --url https://api-sandbox.payabli.com/api/Query/transactions/org/900123?parameters=totalAmount(gt)=1000&amp;limitRecord=20
    ///
    ///   should become:
    ///
    ///   --url https://api-sandbox.payabli.com/api/Query/transactions/org/900123?totalAmount(gt)=1000&amp;limitRecord=20
    /// &lt;/Info&gt;
    ///
    /// See [Filters and Conditions Reference](/developers/developer-guides/pay-ops-reporting-engine-overview#filters-and-conditions-reference) for help.
    ///
    /// **Accepted field names:**
    ///
    ///   - `settlementDate` (gt, ge, lt, le, eq, ne)
    ///   - `depositDate` (gt, ge, lt, le, eq, ne): the date the funds were deposited. A released payment matches the deposit date of the batch it's funded in, not its original batch. See [Held and released payments](/guides/pay-in-batches-funding-overview#held-and-released-payments).
    ///   - `transId`  (ne, eq, ct, nct)
    ///   - `gatewayTransId`  (ne, eq, ct, nct)
    ///   - `method`   (in, nin, eq, ne)
    ///   - `settledAmount`  (gt, ge, lt, le, eq, ne)
    ///   - `operation`    (in, nin, eq, ne)
    ///   - `source`   (in, nin, eq, ne)
    ///   - `batchNumber`  (ct, nct, eq, ne)
    ///   - `payaccountLastfour`   (nct, ct)
    ///   - `payaccountType`   (ne, eq, in, nin)
    ///   - `customerFirstname`   (ct, nct, eq, ne)
    ///   - `customerLastname`    (ct, nct, eq, ne)
    ///   - `customerName`   (ct, nct)
    ///   - `customerId`  (eq, ne)
    ///   - `customerNumber`  (ct, nct, eq, ne)
    ///   - `customerCompanyname`    (ct, nct, eq, ne)
    ///   - `customerAddress` (ct, nct, eq, ne)
    ///   - `customerCity`    (ct, nct, eq, ne)
    ///   - `customerZip` (ct, nct, eq, ne)
    ///   - `customerState` (ct, nct, eq, ne)
    ///   - `customerCountry` (ct, nct, eq, ne)
    ///   - `customerPhone` (ct, nct, eq, ne)
    ///   - `customerEmail` (ct, nct, eq, ne)
    ///   - `customerShippingAddress` (ct, nct, eq, ne)
    ///   - `customerShippingCity`    (ct, nct, eq, ne)
    ///   - `customerShippingZip` (ct, nct, eq, ne)
    ///   - `customerShippingState` (ct, nct, eq, ne)
    ///   - `customerShippingCountry` (ct, nct, eq, ne)
    ///   - `orgId`  (eq) *mandatory when entry=org*
    ///   - `isHold` (eq, ne)
    ///   - `paypointId`  (ne, eq)
    ///   - `paypointLegal`  (ne, eq, ct, nct)
    ///   - `paypointDba`  (ne, eq, ct, nct)
    ///   - `orgName`  (ne, eq, ct, nct)
    ///   - `batchId` (ct, nct, eq, neq)
    ///   - `additional-xxx`  (ne, eq, ct, nct) where xxx is the additional field name
    ///
    /// Accepted parameters:
    /// - limitRecord: max number of records for query (default="20", "0" or negative value for all)
    /// - fromRecord: initial record in query
    ///
    /// Example: `amount(gt)=20` return all records with amount greater than 20.00
    /// </summary>
    [JsonIgnore]
    public Dictionary<string, string?>? Parameters { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
