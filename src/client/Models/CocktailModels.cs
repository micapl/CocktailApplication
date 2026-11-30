using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace client.Models;

public class CocktailSearchResponse
{
    [JsonPropertyName("drinks")]
    public List<CocktailDto>? Drinks { get; set; }
}

public class CocktailDto
{
    [JsonPropertyName("idDrink")]
    public string IdDrink { get; set; } = string.Empty;

    [JsonPropertyName("strDrink")]
    public string StrDrink { get; set; } = string.Empty;

    [JsonPropertyName("strCategory")]
    public string? StrCategory { get; set; }

    [JsonPropertyName("strAlcoholic")]
    public string? StrAlcoholic { get; set; }

    [JsonPropertyName("strGlass")]
    public string? StrGlass { get; set; }

    [JsonPropertyName("strInstructions")]
    public string? StrInstructions { get; set; }

    [JsonPropertyName("strDrinkThumb")]
    public string? StrDrinkThumb { get; set; }
}