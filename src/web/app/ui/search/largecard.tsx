"use client"

import { RawCocktail } from "@/types/cocktail"
import { ArrowUturnLeftIcon } from "@heroicons/react/24/outline";
import { usePathname, useSearchParams } from "next/navigation";
import { useState } from "react";

import Link from 'next/link';
import { parsedToNumber, parseMeasureToMl } from "@/utils/converter";
import PieChartWithCustomizedLabel from "../visualizations/piechart";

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
    var piedata = [];
    for (let i = 1; i <= 15; i++) {
      const keying = `strIngredient${i}` as keyof RawCocktail;
      const keymeas = `strMeasure${i}` as keyof RawCocktail;
      ingredients[i] = cocktail[keying];
      amount[i] = cocktail[keymeas];
      if(cocktail[keymeas]){
        const numbercandidate = parsedToNumber(parseMeasureToMl(cocktail[keymeas],drinkMulti))
        if (numbercandidate){
          piedata.push({ name: cocktail[keying], value : numbercandidate })
        }
      }
    }
    console.log(piedata)
    

  const link = { name: 'Back', href: href, icon: ArrowUturnLeftIcon }
  const LinkIcon = link.icon;
  return(
    <div className="flex flex-col md:flex-row w-full h-auto md:h-full bg-primary text-primary-fg shadow-md rounded overflow-hidden m-3 min-w-0 md:min-w-180">
      {/* Image appears above the details on narrow screens. */}
      <div className="w-full md:w-1/3 h-56 md:h-full shrink-0">
        <img
          className="w-full h-full object-cover"
          src={cocktail.strDrinkThumb ?? undefined}
          alt={cocktail.strDrink || "Cocktail"}
        />
      </div>

      <div className="w-full md:w-2/3 md:h-full p-4 flex flex-col justify-between text-left transition-colors">
        <div className="flex items-start justify-between gap-2">
          <div className="min-w-0">
            <span className="block text-lg font-semibold uppercase tracking-wide truncate">
              {cocktail.strDrink}
            </span>
            <p className="text-sm leading-5 mt-1 opacity-90">
              {cocktail.strCategory}
            </p>
          </div>
          <Link
            key={link.name}
            href={link.href}
            className="shrink-0">
            <LinkIcon className="w-6" />
          </Link>
        </div>

        <div className="mt-2 pt-2 border-t border-current/15 space-y-1 text-xs">
          <div className="flex flex-col md:flex-row items-start justify-between gap-4">
            <div className="min-w-0 flex-1">
            <p className="truncate">
              <span className="font-semibold">Glass:</span> {cocktail.strGlass}
            </p>
          
            <p className="truncate">
              <span className="font-semibold">Type:</span> {cocktail.strAlcoholic}
            </p>
              <div className="min-w-0 flex-1">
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
                  <button onClick={() => setDrinkMulti(current => Math.min(20, current + 1))} disabled={drinkMulti >= 20} className="items-center justify-center rounded-md p-3 font-medium hover:bg-primary-hover border-2 disabled:opacity-50">Make more</button>
                  <span className="px-2">Servings: {drinkMulti}</span>
                  <button onClick={() => setDrinkMulti(current => Math.max(1, current - 1))} disabled={drinkMulti <= 1} className="items-center justify-center rounded-md p-3 font-medium hover:bg-primary-hover border-2 disabled:opacity-50">Make less</button>
                </p>
                  <span className="font-semibold">Instructions:</span>
                <p className="line-clamp-2 opacity-85">
                    {cocktail.strInstructions}
                  </p>
              </div>
            </div>
            <div className="w-full md:w-60 shrink-0">
                <PieChartWithCustomizedLabel isAnimationActive={true} data={piedata}/>
            </div>
          </div>
        </div>
    </div>
    </div>
  );
}


        