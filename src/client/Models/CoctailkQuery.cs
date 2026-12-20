using System;
using System.Collections.Generic;

namespace client.Models;

public enum CocktailLayoutMode
{
    Grid,
    CompactList
}

public sealed class CocktailQuery
{
    public string? SearchText { get; set; }
    public string? Category { get; set; }
    public string? Glass { get; set; }
    public string? AlcoholicFilter { get; set; }
    public int MinRating { get; set; }
    public bool FavouritesOnly { get; set; }
    public CocktailLayoutMode LayoutMode { get; set; } = CocktailLayoutMode.Grid;

    public IEnumerable<CocktailDto> Apply(IEnumerable<CocktailDto> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return Services.Queries.CocktailQueryBuilder.Execute(source, this);
    }
}