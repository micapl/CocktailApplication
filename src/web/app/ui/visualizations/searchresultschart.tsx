"use client";

import {
  Bar,
  BarChart,
  ResponsiveContainer,
  XAxis,
  YAxis,
} from "recharts";

const CATALOGUE_COCKTAIL_COUNT = 637;

interface SearchResultsChartProps {
  searchedCount: number;
  filteredCount: number;
  hasIngredientFilter: boolean;
}

export default function SearchResultsChart({
  searchedCount,
  filteredCount,
  hasIngredientFilter,
}: SearchResultsChartProps) {
  const chartData = [
    {
      label: "Cocktails",
      catalogueCount: CATALOGUE_COCKTAIL_COUNT,
      searchedCount,
      filteredCount,
    },
  ];

  return (
    <div
      role="img"
      aria-label="Cocktail search results compared with the catalogue and ingredient filter."
      className="my-2 h-6 w-full"
    >
      <ResponsiveContainer width="100%" height="100%">
        <BarChart
          data={chartData}
          layout="vertical"
          barSize={16}
          barGap={-16}
          margin={{ top: 0, right: 0, bottom: 0, left: 0 }}
        >
          <XAxis type="number" domain={[0, CATALOGUE_COCKTAIL_COUNT]} hide />
          <YAxis type="category" dataKey="label" hide />
          <Bar
            dataKey="catalogueCount"
            fill="var(--theme-muted)"
            fillOpacity={0.25}
            radius={0}
            isAnimationActive={false}
          />
          <Bar
            dataKey="searchedCount"
            fill={
              hasIngredientFilter
                ? "var(--theme-accent)"
                : "var(--theme-primary)"
            }
            radius={0}
            isAnimationActive={false}
          />
          {hasIngredientFilter && (
            <Bar
              dataKey="filteredCount"
              fill="var(--theme-primary)"
              radius={0}
              isAnimationActive={false}
            />
          )}
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
}
