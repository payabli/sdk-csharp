using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Paypoints;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetPaypointAddressesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "success": true,
              "message": "Addresses retrieved successfully",
              "traceId": "0HNP8M3LB1GJU:0000009A",
              "data": {
                "addresses": [
                  {
                    "paypointAddressReference": "01a0b2c4-5d6e-7f80-9a1b-2c3d4e5f6a7b",
                    "type": "physical",
                    "location": "retail",
                    "addressLine1": "88 Greenwich St",
                    "cityLocality": "New York",
                    "stateProvince": "NY",
                    "postalCode": "10006",
                    "country": "US"
                  }
                ],
                "locationAddress": {
                  "type": "physical",
                  "location": "retail",
                  "addressLine1": "88 Greenwich St",
                  "cityLocality": "New York",
                  "stateProvince": "NY",
                  "postalCode": "10006",
                  "country": "US"
                },
                "locationSource": "paypoint",
                "_links": {
                  "self": "/v2/paypoints/019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3/addresses",
                  "paypoint": "/v2/paypoints/019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3"
                }
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/paypoints/019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3/addresses")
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

        var response = await Client.Paypoints.GetPaypointAddressesAsync(
            "019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
