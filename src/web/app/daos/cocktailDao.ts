import "server-only";

import { ApiClient } from "@/utils/importer";
import type {
  CocktailSearchResponse,
  IngredientListResponse,
  RawCocktail,
} from "@/types/cocktail";

export interface HomeCocktailFilters {
  category?: string;
  alcoholic?: string;
  glass?: string;
}

const LIST_LOOKUP_DELAY_MS = 5;
const DETAIL_BATCH_DELAY_MS = 10;
const detailCache = new Map<string, Promise<CocktailSearchResponse>>();

function wait(milliseconds: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, milliseconds));
}

export async function getHydratedHomeCocktails(
  filters: HomeCocktailFilters
): Promise<RawCocktail[]> {
  const filterValues: Array<{
    filter: "category" | "alcoholic" | "glass";
    value: string;
  }> = [
    { filter: "category", value: filters.category?.trim() ?? "" },
    { filter: "alcoholic", value: filters.alcoholic?.trim() ?? "" },
    { filter: "glass", value: filters.glass?.trim() ?? "" },
  ].filter(
    (entry): entry is { filter: "category" | "alcoholic" | "glass"; value: string } =>
      Boolean(entry.value)
  );

  let uniqueIds = new Set<string>();

  if (filterValues.length > 0) {
    for (let index = 0; index < filterValues.length; index++) {
      const { filter, value } = filterValues[index];
      const searchResponse = await searchCocktails(
        value,
        { next: { revalidate: 300 } },
        filter
      );
      const matchingIds = new Set(
        (searchResponse.drinks ?? [])
          .map((drink) => drink.idDrink)
          .filter((id) => Boolean(id))
      );

      uniqueIds =
        index === 0
          ? matchingIds
          : new Set(
              Array.from(uniqueIds).filter((id) => matchingIds.has(id))
            );

      if (index < filterValues.length - 1) {
        await wait(LIST_LOOKUP_DELAY_MS);
      }
    }
  } else {
    const alphabet = [
      ...Array.from({ length: 26 }, (_element, index) =>
        String.fromCharCode(97 + index)
      ),
      ...Array.from({ length: 10 }, (_element, index) =>
        index.toString()
      ),
    ];

    for (let index = 0; index < alphabet.length; index++) {
      const searchResponse = await searchCocktails(`${alphabet[index]}`, {
        next: { revalidate: 300 },
      });

      for (const drink of searchResponse.drinks ?? []) {
        if (drink.idDrink) {
          uniqueIds.add(drink.idDrink);
        }
      }

      if (index < alphabet.length - 1) {
        await wait(LIST_LOOKUP_DELAY_MS);
      }
    }
  }

  const ids = Array.from(uniqueIds);
  const detailResults: PromiseSettledResult<CocktailSearchResponse>[] = [];

  for (let index = 0; index < ids.length; index++) {
    const id = ids[index];
    let lookup = detailCache.get(id);

    if (!lookup) {
      const request = getCocktailbyId(id, {
        next: { revalidate: 300 },
      });
      lookup = request;
      detailCache.set(id, lookup);
      void request.catch(() => {
        if (detailCache.get(id) === request) {
          detailCache.delete(id);
        }
      });
    }

    const [result] = await Promise.allSettled([lookup]);
    detailResults.push(result);

    if (index < ids.length - 1) {
      await wait(DETAIL_BATCH_DELAY_MS);
    }
  }

  const hydrated = detailResults.flatMap((result) =>
    result.status === "fulfilled" ? result.value.drinks ?? [] : []
  );

  return hydrated;
}

export function searchCocktails(
  query?: string,
  options?: RequestInit,
  filter?: "category" | "alcoholic" | "glass"
): Promise<CocktailSearchResponse> {
  const searchTerm = query?.trim();
  const searchParams = new URLSearchParams();
  if (searchTerm) {
    searchParams.set("q", searchTerm);
  }
  if (filter) {
    searchParams.set("filter", filter);
  }
  const endpoint = searchParams.size
    ? `/cocktails?${searchParams}`
    : "/cocktails";

  return ApiClient.getInstance().request<CocktailSearchResponse>(
    endpoint,
    options
  );
}

export function getCocktailbyId(
  id? : string, 
  options?: RequestInit

): Promise<CocktailSearchResponse>{
  const endpoint = `/cocktails/${id === undefined ? "" : id}`
  return ApiClient.getInstance().request<CocktailSearchResponse>(
      endpoint,
      options
    );
}

export function getIngredients(
  options?: RequestInit
): Promise<string[]> {
  return ApiClient.getInstance()
    .request<IngredientListResponse>("/ingredients", options)
    .then((response) => {
      return (
        response.drinks?.flatMap(({ strIngredient1 }) => {
          const trimmedIngredient = strIngredient1.trim();
          return trimmedIngredient ? [trimmedIngredient] : [];
        }) ?? []
      );
    });
}
