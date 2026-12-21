"use client";

import { useMemo, useState } from "react";
import {
  Bar,
  BarChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import type { IngredientPopularityPoint } from "@/utils/ingredientPopularity";

interface IngredientPopularityChartProps {
  data: IngredientPopularityPoint[];
}

export default function IngredientPopularityChart({
  data,
}: IngredientPopularityChartProps) {
  const [useMilliliters, setUseMilliliters] = useState(false);
  const chartData = useMemo(
    () =>
      data
        .filter((point) => !useMilliliters || point.milliliters > 0)
        .sort(
          (left, right) =>
            (useMilliliters ? right.milliliters - left.milliliters : right.value - left.value) ||
            left.name.localeCompare(right.name)
        ),
    [data, useMilliliters]
  );
  const dataKey = useMilliliters ? "milliliters" : "value";

  return (
    <div>
      <label className="mb-3 inline-flex items-center gap-2">
        <input
          type="checkbox"
          checked={useMilliliters}
          onChange={(event) => setUseMilliliters(event.currentTarget.checked)}
        />
        Sort and show amounts in ml
      </label>

      <div
        role="img"
        aria-label={
          useMilliliters
            ? "Ingredient amounts in milliliters"
            : "Ingredient popularity by cocktail count"
        }
        className="h-500 w-full"
      >
        <ResponsiveContainer width="100%" height="100%">
          <BarChart
            data={chartData}
            layout="vertical"
            margin={{ top: 10, right: 20, bottom: 20, left: 100 }}
          >
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis type="number" allowDecimals={useMilliliters} />
            <YAxis type="category" dataKey="name" width={100} />
            <Tooltip
              cursor={{ fill: "var(--theme-accent)", fillOpacity: 0.35 }}
              contentStyle={{
                backgroundColor: "var(--theme-surface)",
                border: "1px solid var(--theme-border)",
                borderRadius: "0.375rem",
                color: "var(--theme-fg)",
                boxShadow: "0 8px 24px rgba(0, 0, 0, 0.15)",
              }}
              itemStyle={{ color: "var(--theme-fg)" }}
              labelStyle={{ color: "var(--theme-fg)" }}
              formatter={(value) => [
                useMilliliters
                  ? `${Number(value).toFixed(2)} ml`
                  : `${value} cocktails`,
                useMilliliters ? "Estimated amount" : "Cocktails",
              ]}
            />
            <Bar
              dataKey={dataKey}
              fill="var(--theme-primary)"
              isAnimationActive={true}
            />
          </BarChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}
