"use client";

import { createContext, useEffect, useState, useContext } from "react";
export const COLOR_THEMES = ["Ocean", "Forest", "Sunset", "Rose", "Slate"] as const;
export type ColorTheme = (typeof COLOR_THEMES)[number];
const STORAGE_KEY = "data-theme";

type ColorThemeContextValue = {
  colorTheme: ColorTheme;
  setColorTheme: (theme: ColorTheme) => void;
  colorThemes: readonly ColorTheme[];
};

const ColorThemeContext = createContext<ColorThemeContextValue | undefined>(
  undefined
);


export function ColorThemeProvider({
  children,
  defaultTheme = "Ocean",
}: {
  children: React.ReactNode;
  defaultTheme?: ColorTheme;
}) {
  const [colorTheme, setColorThemeState] = useState<ColorTheme>(defaultTheme);

  useEffect(() => {
    const saved = window.localStorage.getItem(STORAGE_KEY) as ColorTheme | null;
    const initial = saved && COLOR_THEMES.includes(saved) ? saved : defaultTheme;
    setColorThemeState(initial);
    document.documentElement.setAttribute("data-theme", initial);
  }, [defaultTheme]);

  const setColorTheme = (nextTheme: ColorTheme) => {
    setColorThemeState(nextTheme);
    window.localStorage.setItem(STORAGE_KEY, nextTheme);
    document.documentElement.setAttribute("data-theme", nextTheme);
  };

  return (
    <ColorThemeContext.Provider
      value={{ colorTheme, setColorTheme, colorThemes: COLOR_THEMES }}
    >
      {children}
    </ColorThemeContext.Provider>
  );
}

export function useColorThemeContext() {
  const ctx = useContext(ColorThemeContext);
  if (!ctx) {
    throw new Error(
      "useColorThemeContext must be used inside a ColorThemeProvider"
    );
  }
  return ctx;
}