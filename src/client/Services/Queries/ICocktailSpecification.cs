using System;
using System.Collections.Generic;
using System.Linq;
using client.Models;

namespace client.Services.Queries;

public interface ICocktailSpecification
{
    bool IsSatisfiedBy(CocktailDto cocktail);
}

public sealed class AndCocktailSpecification : ICocktailSpecification
{
    private readonly IReadOnlyList<ICocktailSpecification> _specs;

    public AndCocktailSpecification(params ICocktailSpecification[] specs)
        => _specs = specs;

    public bool IsSatisfiedBy(CocktailDto cocktail)
        => _specs.All(s => s.IsSatisfiedBy(cocktail));
}

public sealed class SearchTextSpecification(string? term) : ICocktailSpecification
{
    public bool IsSatisfiedBy(CocktailDto cocktail)
    {
        if (string.IsNullOrWhiteSpace(term))
            return true;

        var trimmed = term.Trim();
        return !string.IsNullOrWhiteSpace(cocktail.StrDrink)
               && cocktail.StrDrink.Contains(trimmed, StringComparison.OrdinalIgnoreCase);
    }
}

public sealed class EqualsFieldSpecification(Func<CocktailDto, string?> selector, string? expected) : ICocktailSpecification
{
    public bool IsSatisfiedBy(CocktailDto cocktail)
    {
        if (string.IsNullOrWhiteSpace(expected) || expected.Equals("All", StringComparison.OrdinalIgnoreCase))
            return true;

        return string.Equals(selector(cocktail), expected, StringComparison.OrdinalIgnoreCase);
    }
}

public sealed class MinRatingSpecification(int minRating) : ICocktailSpecification
{
    public bool IsSatisfiedBy(CocktailDto cocktail)
        => minRating <= 0 || cocktail.Rating >= minRating;
}

public sealed class FavouritesOnlySpecification(bool favouritesOnly) : ICocktailSpecification
{
    public bool IsSatisfiedBy(CocktailDto cocktail)
        => !favouritesOnly || cocktail.IsFavourite;
}