using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.DeviceOrder;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class PayDeviceOrderTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "storedMethodId": "5084e643-a817-438c-adce-aed156326aae-854468"
            }
            """;

        const string mockResponse = """
            {
              "responseCode": 1,
              "roomId": 0,
              "isSuccess": true,
              "responseText": "Success",
              "responseData": {
                "id": 35,
                "orderNumber": "DO-000035",
                "status": "Paid",
                "createdAt": "2026-10-16T15:28:47.475Z",
                "createdBy": "900123",
                "updatedAt": "2026-10-16T15:30:12.347Z",
                "updatedBy": "system",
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
                  "paymentStatus": "Paid",
                  "invoiceId": 3674,
                  "invoiceNumber": "INV-2345",
                  "paidAt": "2026-10-16T15:30:12.347Z",
                  "method": "card",
                  "lastFour": "1111",
                  "transactionId": "3040-477b678cf236404fb37ac868503dddf2"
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
                  },
                  {
                    "at": "2026-10-16T15:30:12.412Z",
                    "event": "DeviceOrderPaid",
                    "fromStatus": "Placed",
                    "toStatus": "Paid",
                    "actingUser": "system",
                    "note": "via hook"
                  }
                ],
                "allowedNextStates": [],
                "termsAcceptedAt": "2026-10-16T15:28:47.475Z"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/DeviceOrder/DO-000035/pay")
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

        var response = await Client.DeviceOrder.PayDeviceOrderAsync(
            "DO-000035",
            new PayDeviceOrderRequest
            {
                StoredMethodId = "5084e643-a817-438c-adce-aed156326aae-854468",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
