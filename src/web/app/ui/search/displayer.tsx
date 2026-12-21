import { getCocktailbyId, searchCocktails } from "@/daos/cocktailDao";
import type { RawCocktail } from "@/types/cocktail";
import GridElement from "@/ui/search/cocktailgrid"
import DisplayLargeCard from "./largecard";
import SearchResultsChart from "@/ui/visualizations/searchresultschart";

export default async function DataDisplay({ name,iFilter,drinkID }: { name: string, iFilter : string, drinkID : string }) {
  if (name === "" && iFilter === "" && drinkID === "") {
    return null;
  }
  if (!drinkID) {
    const data = await searchCocktails(name);
      function hasIngredient(drink: RawCocktail, targetIngredient: string) {
      const target = targetIngredient.trim().toLowerCase();
        if (!target) {
        return true;
      }

      for (let i = 1; i <= 15; i++) {
        const key = `strIngredient${i}` as keyof RawCocktail;
        const ingredient = drink[key];
          if (typeof ingredient === "string" && ingredient.trim().toLowerCase() === target) {
          return true;
        }
      }
      return false;
      }

      const drinks = data.drinks ?? [];
      const filteredDrinks = drinks.filter((drink) =>
        hasIngredient(drink, iFilter)
      );
      const visualization = name
        ? (
            <SearchResultsChart
              searchedCount={drinks.length}
              filteredCount={filteredDrinks.length}
              hasIngredientFilter={Boolean(iFilter)}
            />
          )
        : null;

      return (
        <>
          {visualization}
          {!data.drinks ? (
            <div>No results found</div>
          ) : (
            <div className="items-center justify-center flex flex-wrap">
              {filteredDrinks.map((drink) => (
                <GridElement cocktail={drink} key={drink.idDrink} />
              ))}
            </div>
          )}
        </>
      );
    } else {
      const selectedCocktail = (await getCocktailbyId(drinkID)).drinks;
      if (selectedCocktail !== null) {
        return (
          <div className="items-center justify-center flex flex-wrap">
            <DisplayLargeCard cocktail={selectedCocktail[0]} key={drinkID} />
          </div>
        );
      } else {
        return (
          <div className="items-center justify-center flex flex-wrap">
            Invalid Cocktail ID!
          </div>
        );
      }
  }
}
