using System.Net.Http.Headers;
using System.Text.Json;

namespace WarrantyTracker.Services;

public interface IShopPlaceService
{
    Task<IReadOnlyList<ShopPlaceSuggestion>> SearchAsync(string query, CancellationToken cancellationToken);
}

public sealed record ShopPlaceSuggestion(string Name, string Address, float Latitude, float Longitude);

public sealed class OpenStreetMapPlaceService : IShopPlaceService
{
    private static readonly HttpClient HttpClient = CreateHttpClient();
    private const string ApiBaseUrl = "https://photon.komoot.io/api/";

    public async Task<IReadOnlyList<ShopPlaceSuggestion>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        string url = $"{ApiBaseUrl}?q={Uri.EscapeDataString(query)}&limit=10&lang=en";
        using HttpResponseMessage response = await HttpClient.GetAsync(url, cancellationToken);
        string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"OpenStreetMap place search failed ({(int)response.StatusCode}): {responseBody}", null, response.StatusCode);

        using JsonDocument document = JsonDocument.Parse(responseBody);
        var results = new List<ShopPlaceSuggestion>();
        if (!document.RootElement.TryGetProperty("features", out JsonElement features))
            return results;

        foreach (JsonElement feature in features.EnumerateArray())
        {
            if (!feature.TryGetProperty("geometry", out JsonElement geometry) ||
                !geometry.TryGetProperty("coordinates", out JsonElement coordinates) ||
                coordinates.GetArrayLength() < 2 ||
                !coordinates[0].TryGetSingle(out float longitude) ||
                !coordinates[1].TryGetSingle(out float latitude) ||
                !feature.TryGetProperty("properties", out JsonElement properties))
                continue;

            string name = GetProperty(properties, "name");
            string address = FormatAddress(properties);
            if (string.IsNullOrWhiteSpace(name))
                name = address;
            if (string.IsNullOrWhiteSpace(name))
                continue;

            results.Add(new ShopPlaceSuggestion(name, address, latitude, longitude));
        }

        return results;
    }

    private static string FormatAddress(JsonElement properties)
    {
        string postcode = GetProperty(properties, "postcode");
        string city = GetProperty(properties, "city");
        if (string.IsNullOrWhiteSpace(city))
            city = GetProperty(properties, "district");
        string street = GetProperty(properties, "street");
        string houseNumber = GetProperty(properties, "housenumber");

        string cityLine = string.Join(" ", new[] { postcode, city }.Where(value => !string.IsNullOrWhiteSpace(value)));
        string streetLine = string.Join(" ", new[] { street, houseNumber }.Where(value => !string.IsNullOrWhiteSpace(value)))+".";
        return string.Join(", ", new[] { cityLine, streetLine }.Where(value => !string.IsNullOrWhiteSpace(value)));
    }

    private static string GetProperty(JsonElement properties, string name) =>
        properties.TryGetProperty(name, out JsonElement value) ? value.GetString() ?? string.Empty : string.Empty;

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("WarrantyTracker", "1.0"));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/geo+json"));
        return client;
    }
}
