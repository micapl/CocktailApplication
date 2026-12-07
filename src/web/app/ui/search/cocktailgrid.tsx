import { RawCocktail } from "@/types/cocktail";



export default function GridElement({cocktail} : {cocktail:RawCocktail}) {
    return(
    <div className="bg-primary text-primary-fg w-55 h-95 shadow-md rounded m-3">
      <div className="h-2/3 w-full">
        <img className="w-full h-full object-cover rounded-t" src={cocktail.strDrinkThumb === null ? undefined : cocktail.strDrinkThumb} alt="piña"/>
      </div>
      <a href="#">
        <div className="w-full h-1/3 p-3 hover:bg-primary-hover">
          <span className="text-lg font-semibold uppercase tracking-wide ">{cocktail.strDrink}</span>
        <p className="text-sm leading-5 mt-1">{cocktail.strCategory}</p>
      </div>
      </a>
    </div>
    );
}