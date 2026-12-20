using System;
using System.Collections.Generic;
using System.Linq;
using client.Models;

namespace client.Services.Queries;

public enum CocktailSortOption
{
    NameAsc,
    NameDesc,
    RatingDesc,
    FavouritesFirst
}

public static class CocktailQueryBuilder
{
    public static ICocktailSpecification BuildSpecification(CocktailQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);

        return new AndCocktailSpecification(
            new SearchTextSpecification(query.SearchText),
            new EqualsFieldSpecification(c => c.StrCategory, query.Category),
            new EqualsFieldSpecification(c => c.StrGlass, query.Glass),
            new EqualsFieldSpecification(c => c.StrAlcoholic, query.AlcoholicFilter),
            new MinRatingSpecification(query.MinRating),
            new FavouritesOnlySpecification(query.FavouritesOnly)
        );
    }

    public static IEnumerable<CocktailDto> Execute(
        IEnumerable<CocktailDto> source,
        CocktailQuery query,
        CocktailSortOption sort = CocktailSortOption.NameAsc)
    {
        var spec = BuildSpecification(query);
        var filtered = source.Where(spec.IsSatisfiedBy);

        return sort switch
        {
            CocktailSortOption.NameDesc => filtered.OrderByDescending(c => c.StrDrink, StringComparer.OrdinalIgnoreCase),
            CocktailSortOption.RatingDesc => filtered
                .OrderByDescending(c => c.Rating)
                .ThenBy(c => c.StrDrink, StringComparer.OrdinalIgnoreCase),
            CocktailSortOption.FavouritesFirst => filtered
                .OrderByDescending(c => c.IsFavourite)
                .ThenByDescending(c => c.Rating)
                .ThenBy(c => c.StrDrink, StringComparer.OrdinalIgnoreCase),
            _ => filtered.OrderBy(c => c.StrDrink, StringComparer.OrdinalIgnoreCase)
        };
    }
}