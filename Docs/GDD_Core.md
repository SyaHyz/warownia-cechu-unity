# Warownia Cechu — GDD Core (Rdzeń Gry)

> **Wersja:** 1.0 • **Silnik:** Unity 6 (`6000.7.1f1`, URP 2D) • **Język gry:** Polski  
> **Styl wizualny:** Ręcznie rysowane 2D, mroczne słowiańskie fantasy (*Don't Starve / Wiedźmin / Gwent / Thronebreaker*)  
> **Aktywna scena robocza:** `Assets/Scenes/TestWioska.unity` (`MainWorld.unity` — archiwalna, nie modyfikować)

---

## 1. Wizja i Pętla Rozgrywki (Core Loop)

**Warownia Cechu** to 2D gra typu **idle / zarządzanie osadą + przetrwanie + RPG** osadzona w mrocznym słowiańskim świecie fantasy.
Gracz zaczyna niemal z niczym w zrujnowanej przystani/osadzie i własnymi rękami zbiera surowce, odbudowuje ruiny, zatrudnia pracowników (automatyzacja), a następnie broni warowni przed nocnymi najazdami potworów i nadchodzącą zimą.

### Główna pętla:
1. **Wybór Klasy / Frakcji** → determinuje bohatera, startowy ekwipunek, bonusy pasywne i styl architektoniczny osady.
2. **Ręczne Zbieranie i Odbudowa** → gracz chodzi (`WASD`), ścina drzewa / kosi zboże / zbiera zioła (`[E]`), zanosi surowce do magazynu i wpłaca je na place budowy (3 etapy wzrostu).
3. **Wiedźmińskie Mechanizmy i Automatyzacja („Wiedźmiński Create”)** → gracz stawia **koła wodne, wiatraki, drewniane wały, tartaki, mielerze, młyny, dymarki z miechami, alembiki i rynny** (szczegóły: `Docs/TechTree_Mechanizmy.md`), łącząc je z pracownikami AI w widoczne na ekranie łańcuchy produkcyjne!
4. **Życie Osady i Aktywności** → karczma (handel z karczmarką, gra w kości, karcianka), NPC, dialogi, łowienie, polowanie, kopanie, alchemia, żegluga statkiem z przystani.
5. **Zagrożenia i Zima** → cykl dnia i nocy, zapowiadane nocne ataki potworów (utopiec, wilk, strzyga, leszy, bies), obrona (palisada, wieże, pułapki zasilane z linii produkcyjnych) oraz odliczanie do zimy i licznik zapasów.

---

## 2. Cztery Grywalne Klasy i Frakcje (Oficjalny Kanon)

| Klasa (`HeroClassId`) | Frakcja | Kolor Wiodący | Statystyki (1–5) | Cecha Specjalna | Styl Osady | Wyposażenie Startowe |
|---|---|---|---|---|---|---|
| **Wiedźmin** (`Witcher`) | Szkoła Wilka | Karmazyn `#8B1E1E` | Walka wręcz 5, Znaki 4, Alchemia 4, Przetrwanie 3 | **Pogromca Potworów** (+obrażenia na potwory, warzenie eliksirów, premie w nocy) | **Warsztat Cechu** (czerwone dachy, sztandary z wilkiem, warzelnia, paleniska) | Srebrny miecz, Eliksir Jaskółka, Petardy, Znak Igni |
| **Czarodziejka** (`Sorceress`) | Loża Czarodziejek | Fiolet `#4A154B` | Magia 5, Badania 5, Alchemia 4, Obrona 2 | **Arkanum Magii** (leczenie, portale, szybsze badania, zaklęcia obszarowe) | **Wieża & Pracownia** (fioletowe dachy, kapliczki, portale, świecące kryształy) | Kostur/Amulet, Eliksir many, Magiczny zwój, Kamień runiczny |
| **Zwiadowca** (`Scout`) | Scoia'tael | Leśna zieleń `#1E4620` | Łucznictwo 5, Mobilność 5, Przetrwanie 4, Pułapki 4 | **Leśny Kamuflaż** (+zbiory drewna i ziół, skradanie, szybkie pułapki) | **Obóz Zwiadowców** (zielone dachy z mchu, zamaskowane chaty, pnącza, trofea) | Łuk refleksyjny, Strzały myśliwskie, Sidła/Pułapka, Zioła lecznicze |
| **Rycerz / Strażnik** (`Knight`) | Wojska Północy (Temeria) | Głęboki błękit `#1A365D` | Pancerz 5, Budownictwo 5, Dowodzenie 4, Walka wręcz 4 | **Fortyfikacje** (+HP budynków, szybsza budowa murów, bonusy do obrony przed oblężeniem) | **Garnizon / Wartownia** (niebieskie dachy, murowane wieżyczki, tarcze, proporce Temerii) | Stalowy miecz, Tarcza herbowa, Racje polowe, Zestaw naprawczy |

---

## 3. Surowce i Ekonomia (Kanon Nazw)

- **Oreny (`gold`)** — główna waluta (handel w karczmie, ulepszenia, rekrutacja).
- **Drewno (`wood`)** — podstawowy surowiec budowlany (ścinanie drzew, tartak -> deski).
- **Zboże / Zapasy (`wheat` / `food`)** — żywność dla osady i zapas na zimę (pola pszenicy, młyn, karczma).
- **Kamień i Ruda (`stone`, `ore`)** — fortyfikacje, kuźnia, broń i pancerze (przyszły etap).
- **Zioła (`herbs`)** — alchemia, eliksiry i leczenie (przyszły etap).

---

## 4. Zasady Jakości („Definition of Done”)

Każda funkcja jest uznana za ukończoną dopiero wtedy, gdy:
1. Działa fizycznie w **Play Mode** bez błędów i ostrzeżeń w konsoli Unity.
2. Ma spójną grafikę zgodną z `Docs/ArtBible.md` (zero zastępczych kwadratów/kolorowych bloków).
3. Wszystkie teksty widoczne dla gracza są po **polsku**, czytelne i nieskolidowane z innymi elementami UI.
4. Posiada oddzielny, czysty commit w Git przed przejściem do kolejnego etapu.
