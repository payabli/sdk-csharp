using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Businesses;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListBusinessAddressesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "success": true,
              "message": "Addresses retrieved successfully",
              "traceId": "0HNOF89NNTM7O:00000026",
              "data": {
                "legalAddress": {
                  "businessAddressReference": "019fed1a-84a6-7043-a6c0-e8aa2d4bec36",
                  "type": "legal",
                  "location": "office",
                  "addressLine1": "200 Sesame Blvd",
                  "addressLine2": "Suite 150",
                  "cityLocality": "New York",
                  "stateProvince": "NY",
                  "postalCode": "10001",
                  "country": "US"
                },
                "locations": [
                  {
                    "paypointReference": "019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3",
                    "dbaName": "Rose Gardens Downtown",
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
                    ]
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/businesses/019fed1a-3d6e-75d3-a81e-cba3874b0a55/addresses")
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

        var response = await Client.Businesses.ListBusinessAddressesAsync(
            "019fed1a-3d6e-75d3-a81e-cba3874b0a55"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
