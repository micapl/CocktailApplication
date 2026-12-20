namespace client.Models;

public sealed record CocktailWheelSlice(
    string Label,
    int Count,
    double Percentage,
    string ColorHex);