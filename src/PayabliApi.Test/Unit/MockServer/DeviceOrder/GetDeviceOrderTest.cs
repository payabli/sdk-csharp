using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.DeviceOrder;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetDeviceOrderTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "responseCode": 1,
              "roomId": 0,
              "isSuccess": true,
              "responseText": "Success",
              "responseData": {
                "id": 35,
                "orderNumber": "DO-000035",
                "status": "Placed",
                "createdAt": "2026-10-16T15:28:47.475Z",
                "createdBy": "900123",
                "updatedAt": "2026-10-16T15:28:47.475Z",
                "updatedBy": "900123",
                "organizationId": 900123,
                "organizationName": "Pilgrim Planner",
                "paypointId": 3040,
                "paypointName": "Sunshine Gutters",
                "entryName": "8cfec329267",
                "deviceSubtotal": 416,
                "shippingTotal": 18,
                "total": 434,
                "currency": "USD",
                "billTo": {
                  "line1": "123 Main St",
                  "city": "Austin",
                  "state": "TX",
                  "zip": "78701",
                  "country": "US"
                },
                "shipTo": {
                  "line1": "123 Main St",
                  "city": "Austin",
                  "state": "TX",
                  "zip": "78701",
                  "country": "US"
                },
                "contactName": "Jordan Smith",
                "contactEmail": "jordan.smith@example.com",
                "contactPhone": "5555550100",
                "payment": {
                  "paymentOption": "PayNow",
                  "paymentStatus": "Pending",
                  "invoiceId": 3674,
                  "invoiceNumber": "INV-2345"
                },
                "shipment": {
                  "events": []
                },
                "lines": [
                  {
                    "id": 35,
                    "deviceProfileId": 67,
                    "profileCode": "ingenico-ingenico-dx6000",
                    "name": "Ingenico DX6000",
                    "make": "Ingenico",
                    "model": "DX6000",
                    "quantity": 1,
                    "unitPrice": 416,
                    "unitShipping": 18,
                    "shippingDays": 3,
                    "lineTotal": 434,
                    "serials": []
                  }
                ],
                "history": [
                  {
                    "at": "2026-10-16T15:28:47.761Z",
                    "event": "DeviceOrderPlaced",
                    "toStatus": "Placed",
                    "actingUser": "900123"
                  }
                ],
                "allowedNextStates": [
                  "Canceled"
                ],
                "termsAcceptedAt": "2026-10-16T15:28:47.475Z"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/DeviceOrder/DO-000035")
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

        var response = await Client.DeviceOrder.GetDeviceOrderAsync("DO-000035");
        JsonAssert.AreEqual(response, mockResponse);
    }
}
