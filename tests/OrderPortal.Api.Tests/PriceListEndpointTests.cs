using System.Net;
using System.Net.Http.Json;
using OrderPortal.Api.Contracts;

namespace OrderPortal.Api.Tests;

public class PriceListEndpointTests : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client;

    public PriceListEndpointTests(SqliteApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPriceList_ForCrescentTraders_ReturnsTheirOwnPrices()
    {
        var response = await _client.GetAsync("/api/customers/1/price-list");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var priceList = await response.Content.ReadFromJsonAsync<List<PriceListItem>>();

        Assert.NotNull(priceList);
        Assert.Equal(
        [
            new PriceListItem("RICE-5KG", "Basmati Rice", "5 kg bag", 2450m),
            new PriceListItem("OIL-3L", "Cooking Oil", "3 litre tin", 1890m),
            new PriceListItem("SUGAR-1KG", "White Sugar", "1 kg pack", 165m),
            new PriceListItem("TEA-950G", "Black Tea", "950 g box", 1320m),
            new PriceListItem("FLOUR-10KG", "Wheat Flour", "10 kg bag", 1150m),
        ], priceList);
    }

    [Fact]
    public async Task GetPriceList_NeverContainsAnotherCustomersPrice()
    {
        var response = await _client.GetAsync("/api/customers/1/price-list");
        var priceList = await response.Content.ReadFromJsonAsync<List<PriceListItem>>();

        Assert.NotNull(priceList);

        // Blue Harbor Mart's and Northside Supplies' prices for the same products.
        decimal[] otherCustomersPrices =
        [
            2390m, 1850m, 160m, 1290m, 1120m,
            2500m, 1920m, 170m, 1350m, 1180m,
        ];

        foreach (var item in priceList)
        {
            Assert.DoesNotContain(item.Price, otherCustomersPrices);
        }
    }

    [Fact]
    public async Task GetPriceList_UnknownCustomer_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/customers/999/price-list");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
