import type { RawCocktail } from "@/types/cocktail";
import { parseMeasureToMl, parsedToNumber } from "@/utils/converter";

export interface IngredientPopularityPoint {
  name: string;
  value: number;
  milliliters: number;
}

function normalizeIngredientName(name: string): string {
  const normalized = name.trim().replace(/\s+/g, " ");
  if (!normalized) {
    return "";
  }
  return normalized
    .toLowerCase()
    .replace(/\b[a-z]/g, (letter) => letter.toUpperCase());
}

export function aggregateIngredientPopularity(
  drinks: RawCocktail[]
): IngredientPopularityPoint[] {
  const counts = new Map<string, number>();
  const volumeTotals = new Map<string, number>();

  for (const drink of drinks) {
    const cocktailIngredients = new Set<string>();
    const cocktailVolumes = new Map<string, number>();

    for (let index = 1; index <= 15; index++) {
      const ingredientKey = `strIngredient${index}` as keyof RawCocktail;
      const measureKey = `strMeasure${index}` as keyof RawCocktail;
      const ingredient = drink[ingredientKey];
      if (typeof ingredient !== "string") {
        continue;
      }

      const name = normalizeIngredientName(ingredient);
      if (name) {
        cocktailIngredients.add(name);
        const measure = drink[measureKey];
        const convertedMeasure = parseMeasureToMl(
          typeof measure === "string" ? measure : null,
          1
        );
        const milliliters =
          typeof convertedMeasure === "string" && /\bml\b/i.test(convertedMeasure)
            ? parsedToNumber(convertedMeasure) ?? 0
            : 0;
        if (milliliters > 0) {
          cocktailVolumes.set(
            name,
            (cocktailVolumes.get(name) ?? 0) + milliliters
          );
        }
      }
    }

    for (const name of cocktailIngredients) {
      counts.set(name, (counts.get(name) ?? 0) + 1);
      volumeTotals.set(
        name,
        (volumeTotals.get(name) ?? 0) + (cocktailVolumes.get(name) ?? 0)
      );
    }
  }

  return Array.from(counts, ([name, value]) => ({
    name,
    value,
    milliliters: volumeTotals.get(name) ?? 0,
  })).sort(
    (left, right) => right.value - left.value || left.name.localeCompare(right.name)
  );
}
