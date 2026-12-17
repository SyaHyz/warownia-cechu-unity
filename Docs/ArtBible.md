# Warownia Cechu — Art Bible (Biblia Stylu 2D)

> **Oficjalna decyzja stylistyczna:** Przechodzimy docelowo na **ręcznie rysowane 2D** w klimacie mrocznego słowiańskiego fantasy — wzór referencyjny to styl ekranu wyboru klas (*Don't Starve / Wiedźmin / Gwent / Thronebreaker*).

---

## 1. Filary Stylu Wizualnego

1. **Ręcznie rysowana kreska tuszem:** wyrazisty, organiczny ciemny kontur (`#14161A` – `#1E1A18`), delikatne kreskowanie/fakturowanie cieni (cross-hatching / pociągnięcia pędzla), ZERO sterylnych wektorów ani neonowych kolorów.
2. **Kierunek światła i klimat URP 2D:**
   - Światło dzienne/zmierzchowe pada z **lewej góry**,
   - Scena ma chłodny słowiański półmrok (`Global Light 2D` ok. `0.85`, chłodny niebiesko-stalowy cień),
   - Akcenty ciepła budują wyłącznie źródła ognia: ognisko, okna, pochodnie, paleniska (`Point Light 2D` w bursztynie/pomarańczu) oraz magia frakcji (fiolet Loży, zieleń Alchemii, błękit Run).
3. **Paleta bazowa świata (mroczna słowiańska):**
   - Trawa i las: przygaszona zieleń mchu (`#3B4C32`, `#52643E`), sucha ochra (`#8F7D4A`).
   - Ziemia, błoto, drewno: ciemny brąz torfowy (`#3B2D20`), ubita ziemia (`#634E36`), postarzały dąb (`#4A3F36`).
   - Woda: ciemny stalowy granat (`#121E2A` – `#2B4454`), powolne fale, odbicia drzew i ognia, smugi mgły nad brzegiem.
   - Kamień i ruiny: chłodny łupek (`#4B525A`) i postarzały piaskowiec (`#9B8C6E`) — **bezwzględny zakaz jaskrawych zielonych/miętowych obwódek**.
4. **Paleta 4 Frakcji (akcenty na dachach, płaszczach, sztandarach i UI):**
   - **Wiedźmin (Szkoła Wilka):** Karmazyn `#8B1E1E`, akcent żaru `#D64538`.
   - **Czarodziejka (Loża):** Purpura / Fiolet `#4A154B`, akcent magii `#A84AC4`.
   - **Zwiadowca (Scoia'tael):** Leśna zieleń `#1E4620`, akcent mchu `#4B9C4D`.
   - **Rycerz / Strażnik (Temeria):** Głęboki błękit `#1A365D`, akcent stali/lilii `#3E74BA`.

---

## 2. Standardy Techniczne Assetów (Ręcznie Rysowane 2D)

- **Lokalizacja:** Wszystkie nowe i przerobione zasoby trafiają WYŁĄCZNIE do `Assets/ArtWarownia/`:
  - `Assets/ArtWarownia/Characters/` — postacie i animacje (docelowo rozbite warstwy `.psb`/`.png` pod `Unity 2D Animation`),
  - `Assets/ArtWarownia/NPC/` — mieszkańcy, handlarze, karczmarka, wrogowie/potwory,
  - `Assets/ArtWarownia/Buildings/` — budynki, ruiny, 3 etapy budowy i 4 warianty frakcyjne,
  - `Assets/ArtWarownia/Environment/` — drzewa, pola, skały, krzewy, ścieżki, błoto, detale brzegowe,
  - `Assets/ArtWarownia/UI/` — karty pergaminowe, drewniane ramy, portrety, ikony surowców i ekwipunku,
  - `Assets/ArtWarownia/VFX/` & `Shaders/` — woda, odbicia, mgła, cienie od ogniska, liście, iskry.
- **Zasada nietykalności:** Nigdy nie modyfikujemy oryginalnych plików w `Assets/Tiny Swords (Free Pack)/` — podczas migracji stopniowo zastępujemy je naszymi ręcznie rysowanymi assetami z `Assets/ArtWarownia/`.
- **Postacie i NPC (Animacja 2D):**
  - Proporcje **realistyczne / lekko stylizowane (ok. 4–5 głów wysokości, jak na kartach i w Don't Starve / Darkest Dungeon)** — ZERO chibi-fasolek.
  - Nowe ręcznie rysowane postacie projektujemy jako **zestaw oddzielnych części** (głowa, tułów, płaszcz, ramię L/P, noga L/P, broń/ekwipunek) pod kości w **Unity `2D Animation` (`com.unity.2d.animation`)** oraz opcjonalnie `.psb` przez `2D PSD Importer`.
- **Import grafik ręcznie rysowanych w Unity:**
  - `Filter Mode: Bilinear` (dla miękkich, wysokorozdzielczych grafik ręcznie rysowanych 2D, `256–1024 px`), `Compression: None` lub `High Quality`, `Generate Mip Maps: Off`.
  - Dla zachowanych tymczasowych elementów pixel-artowych z etapu prototypu nadal obowiązuje `Filter Mode: Point`, `64 PPU`.
- **Każdy obiekt na mapie to osobny Prefab:** posiada `Collider2D`, sortowanie po osi Y (`VillageYSort`) oraz miękki cień (`CampfireDynamicShadow`). Obiekty zbieralne i blokujące NIGDY nie są namalowane na płaskim tle.

---

## 3. UI (Pergamin, Drewno i Żelazo)

- **Tła kart i paneli:** postarzany pergamin (`#E5D3AE` – `#D4BC8B`) z ciemnym obramowaniem tuszem (`#241A14`) i drewnianymi belkami nagłówków (`#4C3725`).
- **Czcionki:** docelowo `TextMeshPro` (wbudowane w `com.unity.ugui` w Unity 6) z elegancką szeryfową/średniowieczną czcionką z pełnymi polskimi znakami (np. *Cinzel*, *Cormorant Garamond*, *EB Garamond*).
- **Minimalizm HUD:** u góry ekranu tylko kluczowe zasoby (Oreny, Drewno, Zboże) + przycisk klasy `[K]`; podpowiedź `[E]` pływa bezpośrednio nad obiektem w świecie.

---

## 4. Szablon Promptu dla Generatora Obrazów (Nano Banana / `image-generator`)

Każdy agent z **Działu 3 (Grafika)** używa tej samej bazy stylistycznej, żeby wszystkie grafiki tworzyły jedną spójną grę:

> *"Hand-drawn 2D dark Slavic fantasy game art in the style of Don't Starve, Witcher Thronebreaker and Gwent; bold dark ink outlines, subtle hand-inked cross-hatching, painted painterly shading, muted earthy palette (ochre, weathered timber brown, dark moss green, cold slate), top-left directional lighting, isolated on solid transparent/clean background, top-down 3/4 RPG perspective, no modern UI, no text, no neon."*
