using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Paypoints;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ReplacePaypointAddressesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "addresses": [
                {
                  "type": "physical",
                  "location": "retail",
                  "addressLine1": "88 Greenwich St",
                  "cityLocality": "New York",
                  "stateProvince": "NY",
                  "postalCode": "10006",
                  "country": "US"
                },
                {
                  "type": "mailing",
                  "addressLine1": "PO Box 1234",
                  "cityLocality": "New York",
                  "stateProvince": "NY",
                  "postalCode": "10008",
                  "country": "US"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "success": true,
              "message": "Addresses replaced successfully",
              "traceId": "0HNP8M3LB1GJU:0000009B",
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
                  },
                  {
                    "paypointAddressReference": "01a0b2c4-5d70-7a12-8b3c-4d5e6f708192",
                    "type": "mailing",
                    "addressLine1": "PO Box 1234",
                    "cityLocality": "New York",
                    "stateProvince": "NY",
                    "postalCode": "10008",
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
                    .WithHeader("Content-Type", "application/json")
                    .UsingPut()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Paypoints.ReplacePaypointAddressesAsync(
            "019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3",
            new ReplacePaypointAddressesRequest
            {
                Addresses = new List<PaypointAddressRequest>()
                {
                    new PaypointAddressRequest
                    {
                        Type = PaypointAddressType.Physical,
                        Location = BusinessAddressLocation.Retail,
                        AddressLine1 = "88 Greenwich St",
                        CityLocality = "New York",
                        StateProvince = "NY",
                        PostalCode = "10006",
                        Country = "US",
                    },
                    new PaypointAddressRequest
                    {
                        Type = PaypointAddressType.Mailing,
                        AddressLine1 = "PO Box 1234",
                        CityLocality = "New York",
                        StateProvince = "NY",
                        PostalCode = "10008",
                        Country = "US",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
