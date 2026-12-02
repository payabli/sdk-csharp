using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Query;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListDeviceOrdersOrgTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "Summary": {
                "totalRecords": 2,
                "totalAmount": 0,
                "totalNetAmount": 0,
                "totalPages": 1,
                "pageSize": 5
              },
              "Records": [
                {
                  "id": 36,
                  "orderNumber": "DO-000036",
                  "status": "Placed",
                  "orderDate": "2026-10-16T15:28:48.972Z",
                  "organizationId": 900123,
                  "organizationName": "Pilgrim Planner",
                  "paypointId": 3040,
                  "paypointName": "Sunshine Gutters",
                  "entryName": "8cfec329267",
                  "units": 1,
                  "deviceSummary": "1 × Ingenico DX6000",
                  "deviceSubtotal": 416,
                  "shippingTotal": 18,
                  "total": 434,
                  "currency": "USD",
                  "paymentOption": "PayNow",
                  "paymentStatus": "Pending",
                  "invoiceNumber": "INV-2346",
                  "billTo": "123 Main St, Austin, TX 78701, US",
                  "shipTo": "123 Main St, Austin, TX 78701, US",
                  "createdBy": "900123",
                  "updatedBy": "900123",
                  "updatedAt": "2026-10-16T15:28:48.972Z"
                },
                {
                  "id": 35,
                  "orderNumber": "DO-000035",
                  "status": "Placed",
                  "orderDate": "2026-10-16T15:28:47.475Z",
                  "organizationId": 900123,
                  "organizationName": "Pilgrim Planner",
                  "paypointId": 3040,
                  "paypointName": "Sunshine Gutters",
                  "entryName": "8cfec329267",
                  "units": 1,
                  "deviceSummary": "1 × Ingenico DX6000",
                  "deviceSubtotal": 416,
                  "shippingTotal": 18,
                  "total": 434,
                  "currency": "USD",
                  "paymentOption": "PayNow",
                  "paymentStatus": "Pending",
                  "invoiceNumber": "INV-2345",
                  "billTo": "123 Main St, Austin, TX 78701, US",
                  "shipTo": "123 Main St, Austin, TX 78701, US",
                  "createdBy": "900123",
                  "updatedBy": "900123",
                  "updatedAt": "2026-10-16T15:28:47.475Z"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/Query/deviceOrders/org/900123")
                    .WithParam("limitRecord", "5")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Query.ListDeviceOrdersOrgAsync(
            900123,
            new ListDeviceOrdersOrgRequest { LimitRecord = 5 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
