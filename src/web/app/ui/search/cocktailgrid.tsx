"use client"
import { RawCocktail } from "@/types/cocktail";
import { usePathname, useRouter, useSearchParams } from "next/navigation";


export default function GridElement({cocktail} : {cocktail:RawCocktail}) {
    const searchParams = useSearchParams();
    const pathname = usePathname();
    const { replace } = useRouter();
    const handleClick = () => {
      const params = new URLSearchParams(searchParams.toString());
          if (cocktail.idDrink) {
            params.set("drinkID", cocktail.idDrink);
          } else {
            params.delete("drinkID");
          }
      const query = params.toString();
      replace(query ? `${pathname}?${query}` : pathname, {scroll: false});
    }

    return(
    <div className="bg-primary text-primary-fg w-55 h-95 shadow-md rounded m-3">
      <div className="h-2/3 w-full">
        <img className="w-full h-full object-cover rounded-t" src={cocktail.strDrinkThumb === null ? undefined : cocktail.strDrinkThumb} alt="piña"/>
      </div>
      <button className="w-full h-1/3" onClick={handleClick}>
        <div className="w-full h-full p-3 hover:bg-primary-hover">
          <span className="text-lg font-semibold uppercase tracking-wide ">{cocktail.strDrink}</span>
        <p className="text-sm leading-5 mt-1">{cocktail.strCategory}</p>
      </div>
      </button>
    </div>
    );
}