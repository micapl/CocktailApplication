type OptionProps = {
  name: ColorTheme;
  onClose: () => void;
};
import { ColorTheme, useColorThemeContext } from "../themes/colorThemes";

export default function Option({ name, onClose }: OptionProps) {
    const { setColorTheme } = useColorThemeContext();
    
    return(
    <li>
        <button
           className="block px-4 py-2 w-full text-sm text-fg hover:bg-accent"
           onClick={()=>{
            setColorTheme(name)
            onClose()
            }}
        >
           {name}
        </button>
    </li>
    )
}