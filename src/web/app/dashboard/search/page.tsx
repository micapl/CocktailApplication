import DataDisplay from "@/ui/search/displayer";
import { getIngredients } from "@/daos/cocktailDao";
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
  const ingredients = await getIngredients();
  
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