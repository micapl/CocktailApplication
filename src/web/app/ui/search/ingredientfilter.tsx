"use client";

import { usePathname, useRouter, useSearchParams } from "next/navigation";
import type { ChangeEvent } from "react";

export default function Filter({ ingredients }: { ingredients: string[] }) {
  const searchParams = useSearchParams();
  const pathname = usePathname();
  const { replace } = useRouter();
  const selectedIngredient = searchParams.get("iFilter") ?? "";

  const handleFilter = (event: ChangeEvent<HTMLSelectElement>) => {
    const params = new URLSearchParams(searchParams.toString());
    const ingredient = event.currentTarget.value;

    if (ingredient) {
      params.set("iFilter", ingredient);
    } else {
      params.delete("iFilter");
    }

    const query = params.toString();
    replace(query ? `${pathname}?${query}` : pathname);
  };

  return (
    <div className="flex-1">
      Filter by ingredient:
      <select
        id="filter-select"
        className="flex-1"
        value={selectedIngredient}
        onChange={handleFilter}
      >
        <option value="">All</option>
        {ingredients.map((ingredient) => (
          <option key={ingredient} value={ingredient}>
            {ingredient}
          </option>
        ))}
      </select>
    </div>
  );
}