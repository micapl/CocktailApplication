using System.Collections.Generic;
using System.Threading.Tasks;

namespace client.Services.DAOs;

public interface ICocktailPreferencesDao
{
    Task EnsureLoadedAsync();
    IReadOnlyDictionary<string, CocktailUserPreference> GetAllSnapshot();
    CocktailUserPreference GetPreference(string? drinkId);
    Task SavePreferenceAsync(string? drinkId, bool isFavourite, int rating);
}