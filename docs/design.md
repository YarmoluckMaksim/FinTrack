DESIGN SPEC — FinTrack (ASP.NET Core MVC, Razor, Bootstrap 5 + site.css, Bootstrap Icons, Chart.js). UI text in Czech.
Style: Revolut/Mercury — strict monochrome, flat, airy. No shadows, no gradients, few boxes: use dividers instead of bordered cards. Light theme only.
Colors (CSS variables in :root, override Bootstrap --bs-*): --ink #191C1F (text, primary buttons, hero card); --muted #555B61; --border #E2E4E6; --surface #F4F5F6 (icon circles, active nav, subtle bg); --bg #FFFFFF; --positive #067647 (only for income amounts "+"); --danger #C4262E (only errors, delete, over-budget); --danger-bg #FDECEC. No other hues, no accent color.
Font: Inter (400/500/600); base 14px; page title 20px/600, letter-spacing -0.02em; hero number 34px/500 with decimals+currency in lighter gray; numbers font-variant-numeric: tabular-nums.
Layout: white sidebar 220px (border-right, offcanvas <lg), nav = icon + text, active = gray pill (#F4F5F6) + ink text; no colored blocks. Header: title left; right = month picker (outline pill) + ONE primary pill "Nová transakce". Content max-width 1200px, 8px grid, generous whitespace.
Dashboard order: hero card (dark #191C1F, radius 16px, white text: "Celkový zůstatek" big number, income/expense small below, white line chart of balance via Chart.js on the right) → two columns: "Poslední transakce" list (left), "Rozpočty" (right) → optional cash-flow chart.
Transactions: list/table without card border; rows separated by 1px #E2E4E6; 32px gray circle with category icon (monochrome, no category colors); title + muted "Kategorie · datum"; amount right-aligned, tabular. Expense = ink text with "−" (NOT red); income = green with "+".
Charts (Chart.js): ink/white lines and bars + grays only; no multicolor; legend/labels always present; aria-label.
Buttons: pills (radius 999px), height 40px. Primary = ink fill + white text; secondary = white + 1px #C9CDD1 border; ghost = underlined text; danger = white + red text/border (delete only, with confirm). Focus ring: 3px rgba(25,28,31,.3).
Forms: label above, input 40px, radius 12px, border #8B9197; error = red border + icon + red text below (asp-validation-for).
Alerts: success = #F4F5F6 bg + check icon, no green; error = #FDECEC bg + red icon + Czech text ("Import se nezdařil. Zkontrolujte formát CSV souboru.").
Budget: 4px track #E2E4E6, ink fill; >=100% red fill + alert icon; always text "72 %" and "zbývá X Kč" / "Překročeno o X Kč".
Money: cs-CZ "12 345,00 Kč"; dates "8. 12. 2026".
Empty states: icon + headline + one pill CTA. A11y: text contrast >=4.5:1, aria-label on icon-only buttons.
Don't: shadows, gradients, emoji, extra colors, Title Case in labels, red for ordinary expenses.
