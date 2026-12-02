using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.DeviceOrder;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetDeviceOrderCatalogTest : BaseMockServerTest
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
                "items": [
                  {
                    "id": 67,
                    "profileCode": "ingenico-ingenico-dx6000",
                    "name": "Ingenico DX6000",
                    "make": "Ingenico",
                    "model": "DX6000",
                    "images": [],
                    "specifications": {
                      "RAM": "32 GB",
                      "Wifi": "Yes",
                      "Printer": "Yes",
                      "Barcode Reader": "No"
                    },
                    "retailCost": 416,
                    "shippingRate": 18,
                    "shippingDays": 3,
                    "supportsBillToPaypoint": false
                  }
                ],
                "paymentOptions": [
                  {
                    "code": "PayNow",
                    "enabled": true,
                    "comingSoon": false
                  },
                  {
                    "code": "BillToPartner",
                    "enabled": false,
                    "comingSoon": true
                  },
                  {
                    "code": "BillToPaypoint",
                    "enabled": false,
                    "comingSoon": true
                  }
                ],
                "termsUrl": "https://payabli.com/terms-and-conditions/",
                "carriers": [
                  "UPS",
                  "FedEx",
                  "USPS",
                  "DHL"
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/DeviceOrder/catalog")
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

        var response = await Client.DeviceOrder.GetDeviceOrderCatalogAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }
}
