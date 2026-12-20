using System;
using client.Models;
using client.Services;
using client.Services.DAOs;

namespace client.Factories;

public sealed class CocktailFactory
{
    private readonly ICocktailPreferencesDao _preferencesDao;

    public CocktailFactory() : this(AppServices.Instance.PreferencesDao)
    {
    }

    public CocktailFactory(ICocktailPreferencesDao preferencesDao)
    {
        _preferencesDao = preferencesDao;
    }

    public CocktailDto Hydrate(CocktailDto cocktail, bool? forceFavourite = null)
    {
        ArgumentNullException.ThrowIfNull(cocktail);

        var pref = _preferencesDao.GetPreference(cocktail.IdDrink);
        cocktail.IsFavourite = forceFavourite ?? pref.IsFavourite;
        cocktail.Rating = Math.Clamp(pref.Rating, 0, 5);

        if (string.IsNullOrWhiteSpace(cocktail.StrDrink))
            cocktail.StrDrink = "Unknown Cocktail";

        return cocktail;
    }
}