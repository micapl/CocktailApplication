using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using client.Models;

namespace client.Services;

public class CocktailApiService
{
    private static readonly HttpClient HttpClient = new()
    {
        BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/")
    };

    public async Task<List<CocktailDto>> SearchCocktailsByNameAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        string encodedQuery = Uri.EscapeDataString(query.Trim());
        string url = $"search.php?s={encodedQuery}";

        var response = await HttpClient.GetFromJsonAsync<CocktailSearchResponse>(
            url,
            cancellationToken);

        return response?.Drinks ?? [];
    }
}