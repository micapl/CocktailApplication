"use server";

import { searchCocktails } from "@/daos/cocktailDao";
import type { CocktailSearchResponse } from "@/types/cocktail";

export async function getOptionsForPath(query: string): Promise<CocktailSearchResponse> {
  return searchCocktails(query, { cache: "force-cache" });
}