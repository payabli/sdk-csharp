using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.DeviceOrder;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CancelDeviceOrderTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "reason": "Ordered the wrong device"
            }
            """;

        const string mockResponse = """
            {
              "responseCode": 1,
              "roomId": 0,
              "isSuccess": true,
              "responseText": "Success",
              "responseData": {
                "id": 36,
                "orderNumber": "DO-000036",
                "status": "Canceled",
                "createdAt": "2026-10-16T15:28:48.972Z",
                "createdBy": "900123",
                "updatedAt": "2026-10-16T15:31:21.821Z",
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
                  "invoiceId": 3675,
                  "invoiceNumber": "INV-2346"
                },
                "shipment": {
                  "canceledAt": "2026-10-16T15:31:21.821Z",
                  "cancelReason": "Ordered the wrong device",
                  "events": []
                },
                "lines": [
                  {
                    "id": 36,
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
                    "at": "2026-10-16T15:28:49.071Z",
                    "event": "DeviceOrderPlaced",
                    "toStatus": "Placed",
                    "actingUser": "900123"
                  },
                  {
                    "at": "2026-10-16T15:31:21.847Z",
                    "event": "DeviceOrderCanceled",
                    "fromStatus": "Placed",
                    "toStatus": "Canceled",
                    "actingUser": "900123",
                    "note": "Ordered the wrong device"
                  }
                ],
                "allowedNextStates": [],
                "termsAcceptedAt": "2026-10-16T15:28:48.972Z"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/DeviceOrder/DO-000036/cancel")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.DeviceOrder.CancelDeviceOrderAsync(
            "DO-000036",
            new CancelDeviceOrderRequest { Reason = "Ordered the wrong device" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
