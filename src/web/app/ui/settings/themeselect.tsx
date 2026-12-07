"use client";
import { useTheme } from "next-themes";
import { useState, useEffect } from "react";

export default function ThemeButton(){
    const [mounted, setMounted] = useState(false);
    const { resolvedTheme, setTheme } = useTheme();
    useEffect(() => setMounted(true), []);
    return(
    <button
            className="font-bold rounded-lg text-lg  w-50 h-24 bg-primary text-primary-fg border-2 justify-center"
            onClick={() =>
              setTheme(resolvedTheme === "dark" ? "light" : "dark")
            }
    >Current theme: {mounted && resolvedTheme}</button>
        )
}