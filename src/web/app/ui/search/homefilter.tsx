"use client";

import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { useTransition, type ChangeEvent } from "react";

const categories = [
  "Beer",
  "Cocktail",
  "Cocoa",
  "Coffee / Tea",
  "Homemade Liqueur",
  "Other / Unknown",
  "Punch / Party Drink",
  "Shake",
  "Shot",
  "Soft Drink",
];

const alcoholicOptions = ["Alcoholic", "Non alcoholic", "Optional alcohol"];

const glasses = [
  "Balloon Glass",
  "Beer Glass",
  "Beer mug",
  "Beer pilsner",
  "Brandy snifter",
  "Champagne flute",
  "Cocktail glass",
  "Coffee mug",
  "Collins glass",
  "Copper Mug",
  "Cordial glass",
  "Coupe Glass",
  "Highball glass",
  "Hurricane glass",
  "Irish coffee cup",
  "Jar",
  "Margarita glass",
  "Margarita/Coupette glass",
  "Martini Glass",
  "Mason jar",
  "Nick and Nora Glass",
  "Old-fashioned glass",
  "Parfait glass",
  "Pint glass",
  "Pitcher",
  "Pousse cafe glass",
  "Punch bowl",
  "Shot glass",
  "Whiskey Glass",
  "Whiskey sour glass",
  "White wine glass",
  "Wine Glass",
];

export default function HomeFilterControls() {
  const searchParams = useSearchParams();
  const pathname = usePathname();
  const { replace } = useRouter();
  const [isFiltering, startFilterTransition] = useTransition();

  const updateFilter =
    (key: "category" | "alcoholic" | "glass") =>
    (event: ChangeEvent<HTMLSelectElement>) => {
      const params = new URLSearchParams(searchParams.toString());
      const value = event.currentTarget.value;

      if (value) {
        params.set(key, value);
      } else {
        params.delete(key);
      }

      const query = params.toString();
      startFilterTransition(() => {
        replace(query ? `${pathname}?${query}` : pathname);
      });
    };

  return (
    <>
      {isFiltering && (
        <div
          role="status"
          aria-label="Loading filtered ingredient popularity"
          className="fixed left-0 top-0 z-50 h-1 w-full overflow-hidden bg-(--theme-accent)"
        >
          <span className="home-progress-indicator block h-full w-1/3 rounded-full bg-(--theme-primary)" />
        </div>
      )}
    <div className="my-4 flex flex-wrap gap-4">
      <label>
        Category
        <select
          className="ml-2"
          value={searchParams.get("category") ?? ""}
          onChange={updateFilter("category")}
        >
          <option value="">All</option>
          {categories.map((category) => (
            <option key={category} value={category}>
              {category}
            </option>
          ))}
        </select>
      </label>

      <label>
        Alcoholic
        <select
          className="ml-2"
          value={searchParams.get("alcoholic") ?? ""}
          onChange={updateFilter("alcoholic")}
        >
          <option value="">All</option>
          {alcoholicOptions.map((option) => (
            <option key={option} value={option}>
              {option}
            </option>
          ))}
        </select>
      </label>

      <label>
        Glass
        <select
          className="ml-2"
          value={searchParams.get("glass") ?? ""}
          onChange={updateFilter("glass")}
        >
          <option value="">All</option>
          {glasses.map((glass) => (
            <option key={glass} value={glass}>
              {glass}
            </option>
          ))}
        </select>
      </label>
    </div>
    </>
  );
}
