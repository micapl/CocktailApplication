import Dropdown from "@/ui/settings/colordropdown";
import ThemeButton from "@/ui/settings/themeselect";

export default function settingsPage(){
    return(
        <div className="flex">
        <ThemeButton/>
        <Dropdown/>
        </div>
    );
}