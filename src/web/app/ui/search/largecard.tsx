"use client"

import { RawCocktail } from "@/types/cocktail"
import { ArrowUturnLeftIcon } from "@heroicons/react/24/outline";
import { usePathname, useSearchParams } from "next/navigation";
import { useState } from "react";

import Link from 'next/link';
import { parseMeasureToMl } from "@/utils/converter";

export default function DisplayLargeCard({cocktail} : {cocktail:RawCocktail}){
    const pathname = usePathname();
    const searchParams = useSearchParams();

    const params = new URLSearchParams(searchParams.toString());
    params.delete("drinkID");

    const queryString = params.toString();
    const href = queryString ? `${pathname}?${queryString}` : pathname;
    const [drinkMulti, setDrinkMulti] = useState(1);
    var ingredients = [];
    var amount: (string | null)[] = [];
    for (let i = 1; i <= 15; i++) {
      const keying = `strIngredient${i}` as keyof RawCocktail;
      const keymeas = `strMeasure${i}` as keyof RawCocktail;
      ingredients[i] = cocktail[keying];
      amount[i] = cocktail[keymeas];
    }    

  const link = { name: 'Back', href: href, icon: ArrowUturnLeftIcon }
  const LinkIcon = link.icon;
  return(
    <div className="flex w-full h-full bg-primary text-primary-fg shadow-md rounded overflow-hidden m-3">
      {/* Left side: 1/3rd width for the image */}
      <div className="w-1/3 h-full shrink-0">
        <img
          className="w-full h-full object-cover"
          src={cocktail.strDrinkThumb ?? undefined}
          alt={cocktail.strDrink || "Cocktail"}
        />
      </div>

      {/* Right side: 2/3rds width for data */}
      <div className="w-2/3 h-full p-4 flex flex-col justify-between text-left transition-colors">
      <Link
            key={link.name}
            href={link.href}
            className="self-end">
            <LinkIcon className="w-6" />
      </Link>
        <div>
          <span className="block text-lg font-semibold uppercase tracking-wide truncate">
            {cocktail.strDrink}
          </span>
          <p className="text-sm leading-5 mt-1 opacity-90">
            {cocktail.strCategory}
          </p>
        </div>

        <div className="mt-2 pt-2 border-t border-current/15 space-y-1 text-xs align-right">
          
            <p className="truncate">
              <span className="font-semibold">Glass:</span> {cocktail.strGlass}
            </p>
          
            <p className="truncate">
              <span className="font-semibold">Type:</span> {cocktail.strAlcoholic}
            </p>
          <span className="font-semibold">Ingredients:</span>
            {ingredients.map((element, index) => {
              const parsed = parseMeasureToMl(amount[index],drinkMulti)
              if(element){
              return(<p key={element}>
                {index}. {parsed === null ? "" : parsed} {element}
              </p>);
              }
            })}
            <p>
            <button onClick={() => setDrinkMulti(current => Math.min(99, current + 1))} disabled={drinkMulti >= 99} className="items-center justify-center rounded-md p-3 font-medium hover:bg-primary-hover border-2 disabled:opacity-50">Make more</button>
            <span className="px-2">Servings: {drinkMulti}</span>
            <button onClick={() => setDrinkMulti(current => Math.max(1, current - 1))} disabled={drinkMulti <= 1} className="items-center justify-center rounded-md p-3 font-medium hover:bg-primary-hover border-2 disabled:opacity-50">Make less</button>
            </p>
            <span className="font-semibold">Instructions:</span>
            <p className="line-clamp-2 opacity-85">
              
              {cocktail.strInstructions}
            </p>
          
        </div>
    </div>
    </div>
  );
}


        