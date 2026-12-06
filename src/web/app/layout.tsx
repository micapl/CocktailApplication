import '@/ui/global.css';
import { ThemeProvider } from 'next-themes';
import { ColorThemeProvider } from './ui/themes/colorThemes';
export default function DashboardLayout({ children } : { children:React.ReactNode }) {
  return (
    <html lang="en" suppressHydrationWarning>
      <body>
        <script>
            const COLOR_THEMES = ["Ocean", "Forest", "Sunset", "Rose", "Slate"];
            const saved = window.localStorage.getItem("data-theme");
            const initial = saved && COLOR_THEMES.includes(saved) ? saved : "Ocean";
            document.documentElement.setAttribute("data-theme", initial);
        </script>
        <ColorThemeProvider>
          <ThemeProvider attribute="class">
            <main className='bg-accent w-full h-full'>{children}</main>
          </ThemeProvider>
        </ColorThemeProvider>
      </body>
    </html>
  )
}