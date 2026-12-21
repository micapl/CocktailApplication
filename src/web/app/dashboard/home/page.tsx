import HomeFilterControls from "@/ui/search/homefilter";
import IngredientPopularityChart from "@/ui/visualizations/ingredientpopularity";
import { getHydratedHomeCocktails } from "@/daos/cocktailDao";
import { aggregateIngredientPopularity } from "@/utils/ingredientPopularity";

function readSearchParam(value: string | string[] | undefined): string {
  return typeof value === "string" ? value.trim() : "";
}

export default async function HomePage({
  searchParams,
}: {
  searchParams: Promise<{
    category?: string | string[];
    alcoholic?: string | string[];
    glass?: string | string[];
  }>;
}) {
  const params = await searchParams;
  const category = readSearchParam(params.category);
  const alcoholic = readSearchParam(params.alcoholic);
  const glass = readSearchParam(params.glass);

  const drinks = await getHydratedHomeCocktails({
    category,
    alcoholic,
    glass,
  });
  const chartData = aggregateIngredientPopularity(drinks);

  return (
    <main>
      <h1 className="text-2xl font-semibold">Ingredient popularity</h1>
      <HomeFilterControls />
      {chartData.length > 0 ? (
        <IngredientPopularityChart data={chartData} />
      ) : (
        <p role="status">No ingredient data matches these filters.</p>
      )}
    </main>
  );
}