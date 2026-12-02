using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.DeviceOrder;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class SubmitDeviceOrderTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "entryName": "8cfec329267",
              "lines": [
                {
                  "deviceProfileId": 67,
                  "quantity": 1
                }
              ],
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
              "paymentOption": "PayNow",
              "termsAccepted": true,
              "payInline": true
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
                    .WithPath("/DeviceOrder")
                    .WithHeader("Idempotency-Key", "a3f1c9e2-order-2026-10-16")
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

        var response = await Client.DeviceOrder.SubmitDeviceOrderAsync(
            new SubmitDeviceOrderRequest
            {
                IdempotencyKey = "a3f1c9e2-order-2026-10-16",
                EntryName = "8cfec329267",
                Lines = new List<DeviceOrderLine>()
                {
                    new DeviceOrderLine { DeviceProfileId = 67, Quantity = 1 },
                },
                BillTo = new DeviceOrderAddress
                {
                    Line1 = "123 Main St",
                    City = "Austin",
                    State = "TX",
                    Zip = "78701",
                    Country = "US",
                },
                ShipTo = new DeviceOrderAddress
                {
                    Line1 = "123 Main St",
                    City = "Austin",
                    State = "TX",
                    Zip = "78701",
                    Country = "US",
                },
                ContactName = "Jordan Smith",
                ContactEmail = "jordan.smith@example.com",
                ContactPhone = "5555550100",
                PaymentOption = DeviceOrderPaymentOption.PayNow,
                TermsAccepted = true,
                PayInline = true,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
