"use server";

import { fetchFromApi } from "@/server/importer";
import { CocktailSearchResponse } from "@/types/cocktail";

export async function getOptionsForPath(endpoint: string): Promise<CocktailSearchResponse> {
  endpoint = endpoint === "list.php?i=list" ? endpoint : ''
  return fetchFromApi<CocktailSearchResponse>(endpoint, { cache: "force-cache" });
}