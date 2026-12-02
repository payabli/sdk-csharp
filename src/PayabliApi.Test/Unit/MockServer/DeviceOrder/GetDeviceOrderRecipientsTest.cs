using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.DeviceOrder;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetDeviceOrderRecipientsTest : BaseMockServerTest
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
                "organizations": [
                  {
                    "id": 900123,
                    "name": "Pilgrim Planner",
                    "entryName": "pilgrim-planner",
                    "parentId": 2,
                    "deviceOrderingEnabled": true
                  }
                ],
                "paypoints": [
                  {
                    "id": 3040,
                    "name": "Sunshine Gutters",
                    "entryName": "8cfec329267",
                    "organizationId": 900123
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/DeviceOrder/recipients")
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

        var response = await Client.DeviceOrder.GetDeviceOrderRecipientsAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }
}
