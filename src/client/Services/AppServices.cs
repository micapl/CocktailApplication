using System.Net.Http;
using client.Services.DAOs;

namespace client.Services;

public sealed class AppServices
{
    public static AppServices Instance { get; } = new();

    public HttpClient HttpClient { get; } = new();

    public ICocktailPreferencesDao PreferencesDao { get; }

    public CocktailPreferencesService PreferencesService { get; }

    private AppServices()
    {
        var service = new CocktailPreferencesService();
        PreferencesService = service;
        PreferencesDao = service;
    }
}