import DataDisplay from "@/ui/search/displayer";
import { fetchFromApi } from "@/server/importer";
import type { IngredientListResponse } from "@/types/cocktail";
import Filter from "@/ui/search/ingredientfilter";
import Search from "@/ui/search/searchBar";

export default async function searchPage({
  searchParams,
}: {
  searchParams: Promise<{
    name?: string | string[];
    iFilter?: string | string[];
    drinkID?: string | string[];
  }>;
}) {
  const { name, iFilter, drinkID } = await searchParams;
  const nameTerm = typeof name === "string" ? name.trim() : "";
  const ingrTerm = typeof iFilter === "string" ? iFilter.trim() : "";
  const idTerm = typeof drinkID === "string" ? drinkID.trim() : "";
  const ingredientList = await fetchFromApi<IngredientListResponse>(
    "list.php?i=list",
    { cache: "force-cache" }
  );
  const ingredients = ingredientList.drinks
    ?.map((ingredient) => ingredient.strIngredient1)
    .filter((ingredient): ingredient is string => ingredient !== null) ?? [];
  
  if(!idTerm){
  return (
    <div>
      <Filter ingredients={ingredients} />
      <Search placeholder="cocktail name" />
      <DataDisplay name={nameTerm} iFilter={ingrTerm} drinkID={idTerm} />
    </div>
  );
  }
  else{
    return (
    <div>
        <DataDisplay name={nameTerm} iFilter={ingrTerm} drinkID={idTerm} />
    </div>
    )
  }
}