'use client'
import { BarsArrowDownIcon} from '@heroicons/react/24/outline';
import { useState } from 'react'
import Option from './dropdown-option';
import { COLOR_THEMES } from '../themes/colorThemes';

export default function Dropdown(){
    const [isOpen, setIsOpen] = useState(false);
    const toggleDropdown = () => {
        setIsOpen(!isOpen);
    };

    return (
            <div>
                <div className="font-bold rounded-lg text-lg w-50 bg-primary text-primary-fg border-2 justify-center flex align-middle">
                <button className={isOpen ? "h-12 w-40" : "h-24 w-40"}
                    type="button"
                    
                    onClick={toggleDropdown}
                >
                    Color scheme
                </button>
                <BarsArrowDownIcon className={isOpen ? "h-12 w-6" : "h-24 w-6"} />
                
                </div>
                {isOpen && (
                    <div className=" w-50 rounded-lg shadow-lg bg-border ring-1 ring-border ring-opacity-5">
                        <ul role="menu" aria-orientation="vertical" aria-labelledby="options-menu">
                            {COLOR_THEMES.map((theme)=>(
                                <Option key={theme} name={theme} onClose={() => setIsOpen(false)}/>
                            )
                        )}
                        </ul>
                    </div>
                )}
            </div>
    )
}
