import { fetchFromApi } from "@/server/importer";
import { CocktailSearchResponse, RawCocktail } from "@/types/cocktail";
import GridElement from "@/ui/search/cocktailgrid"
import DisplayLargeCard from "./largecard";
function searchCocktail(query : string) {
    return fetchFromApi<CocktailSearchResponse>("/search.php?s=" + query)
}

export default async function DataDisplay({ name,iFilter,drinkID }: { name: string, iFilter : string, drinkID : string }) {
  if (name === "") {
    return null;
  }
  const data = await searchCocktail(name);
  
    function hasIngredient(drink : RawCocktail, targetIngredient : string) {
      const target = targetIngredient.trim().toLowerCase();
      if(targetIngredient === ""){
        return true;
      }
    
      for (let i = 1; i <= 15; i++) {
        const key = `strIngredient${i}` as keyof RawCocktail;
        const ingredient = drink[key];
        if (ingredient && ingredient.trim().toLowerCase() === target) {
          return true;
        }
      }
      return false;
}

  if (!data.drinks) {
    return <div>No results found</div>;
  }
  if (!drinkID){
  return (
    <div className="items-center justify-center flex flex-wrap">
      {data.drinks.map((drink) => (
        hasIngredient(drink, iFilter) ? <GridElement cocktail={drink} key={drink.idDrink}/> : ""
      ))}
    </div>
  );
  }else{
    return(
    <div className="items-center justify-center flex flex-wrap">
      {data.drinks.map((drink) => (
        drink.idDrink == drinkID ? <DisplayLargeCard cocktail={drink} key={drink.idDrink}/> : ""
      ))}
    </div>
  )
  }
}
