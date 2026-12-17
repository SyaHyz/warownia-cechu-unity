# Struktura „Korporacji” — Podział na 5 Działów (Czatów)

Aby uniknąć konfliktów w plikach `.unity` i rozjechanych nazw, projekt **Warownia Cechu** działa jak małe studio podzielone na **5 działów** korzystających z jednego **Wspólnego Mózgu** (`AGENTS.md` + folder `Docs/`).

---

## Zasada Złota Korporacji

1. **Tylko DZIAŁ 1 (Integrator) zapisuje zmiany w głównej scenie `Assets/Scenes/TestWioska.unity`.**
2. **Pozostałe działy (2–5)** pracują na swoich dedykowanych folderach (dokumentacja, `ScriptableObjects`, JSON, grafiki, niezależne moduły C# i prefaby) i zostawiają krótki wpis w **`Docs/Board.md`** („Co gotowe do podpięcia przez Dział 1”).
3. **Każdy nowy czat automatycznie wczytuje `AGENTS.md`**, więc od pierwszej wiadomości zna kanon gry, styl ręcznie rysowanego 2D, 4 klasy i zasady Unity 6.

---

## Mapa 5 Działów i Własność Folderów

| Dział (Czat) | Rola | Własne foldery (wolno edytować) | Czego NIE dotyka |
|---|---|---|---|
| **DZIAŁ 1: CEO / Integrator Sceny** | Składanie sceny przez Unity MCP, Play Mode QA, kamera, oświetlenie, łączenie paczek z działów 2–5, commity | `Assets/Scenes/TestWioska.unity`, `Assets/Editor/`, `Docs/Board.md` | `MainWorld.unity`, `Tiny Swords/` |
| **DZIAŁ 2: Fabuła, Klasy i Balans** | Lore, questy, dialogi, 4 frakcje, drzewka rozwoju, balans kosztów i statystyk | `Docs/Story/`, `Assets/ArtWarownia/Data/` (`.json` / specyfikacje `.asset`) | Scen `.unity`, skryptów fizyki/UI |
| **DZIAŁ 3: Studio Graficzne 2D** | Ręcznie rysowane 2D: postacie (warstwy pod 2D Animation), NPC, budynki 4 frakcji, teren, portrety, ikony UI | `Assets/ArtWarownia/` (grafiki, shadery, materiały), `Docs/ArtBible.md` | Scen `.unity`, logiki gameplayu |
| **DZIAŁ 4: Mechaniki Osady i Rozbudowy** | Surowce, ekwipunek startowy klas, system budowy/ulepszeń, pracownicy, automatyzacja, zapis gry | `Assets/Scripts/Systems/`, `Assets/Scripts/Core/` | Scen `.unity` (dostarcza komponenty + Builder), grafik |
| **DZIAŁ 5: NPC, Dialogi, Walka i Zagrożenia** | NPC w wiosce/karczmie, dialogi, handel, kości, cykl dnia/nocy, zima, potwory, walka | `Assets/Scripts/NPC/`, `Assets/Scripts/Combat/` | Scen `.unity` (dostarcza komponenty + Builder), ekonomii Działu 4 |

---

## Gotowe Prompty Startowe (Kopiuj-Wklej przy otwieraniu nowego czatu!)

### Czat 1 — Integrator Sceny (główny czat z Unity MCP)
> *„Pracujesz jako **DZIAŁ 1 (Integrator Sceny)** projektu Warownia Cechu. Przeczytaj `Docs/Board.md` i `Docs/Architecture.md`. Sprawdź, jakie paczki od innych działów czekają na integrację w `TestWioska.unity`, połącz je przez Unity MCP, przetestuj w Play Mode (0 błędów w konsoli), zrób zrzut Game View i zaktualizuj `Docs/Board.md`.”*

### Czat 2 — Fabuła, Świat, Klasy i Balans
> *„Pracujesz jako **DZIAŁ 2 (Fabuła, Klasy i Balans)** projektu Warownia Cechu. Przeczytaj `Docs/GDD_Core.md` i `Docs/Board.md`. Nie edytuj scen `.unity`. Zajmuj się wyłącznie lore, dialogami, drzewkiem rozwoju 4 klas (Wiedźmin, Czarodziejka, Zwiadowca, Rycerz) oraz balansem ekonomii — zapisuj gotowe dane w `Docs/Story/` lub JSON w `Assets/ArtWarownia/Data/Story/` i wpisz status w `Docs/Board.md`. Dzisiejsze zadanie: [WPISZ ZADANIE].”*

### Czat 3 — Studio Graficzne 2D (Ręcznie rysowane 2D)
> *„Pracujesz jako **DZIAŁ 3 (Studio Graficzne 2D)** projektu Warownia Cechu. Przeczytaj `Docs/ArtBible.md` i `Docs/Board.md`. Tworzymy wyłącznie **ręcznie rysowane 2D** w stylu Don't Starve / Wiedźmin / Gwent (z ciemnym konturem tuszem i światłem z lewej góry). Zapisuj assety wyłącznie w `Assets/ArtWarownia/`, nie dotykaj `Tiny Swords/` ani scen `.unity`. Najpierw pokaż 1–2 próbki do akceptacji. Dzisiejsze zadanie: [WPISZ ZADANIE].”*

### Czat 4 — Mechaniki Osady i Rozbudowy
> *„Pracujesz jako **DZIAŁ 4 (Mechaniki Osady i Rozbudowy)** projektu Warownia Cechu. Przeczytaj `Docs/GDD_Core.md`, `Docs/Architecture.md` i `Docs/Board.md`. Pisz czyste, modularne skrypty C# (Unity 6) w `Assets/Scripts/Systems/` i `ScriptableObjects`, podpinając się pod zdarzenia takie jak `HeroClassSelectionController.OnClassConfirmed`. Nie psuj istniejących skryptów w `TestWioska/` ani sceny `.unity` — przygotuj skrypt i instrukcję podpięcia w `Docs/Board.md`. Dzisiejsze zadanie: [WPISZ ZADANIE].”*

### Czat 5 — NPC, Dialogi, Walka i Zagrożenia
> *„Pracujesz jako **DZIAŁ 5 (NPC, Dialogi, Walka i Zagrożenia)** projektu Warownia Cechu. Przeczytaj `Docs/GDD_Core.md`, `Docs/Architecture.md` i `Docs/Board.md`. Pracuj wyłącznie w `Assets/Scripts/NPC/` i `Assets/Scripts/Combat/`, opierając się o `ScriptableObjects` i eventy z architektury. Nie edytuj głównej sceny `.unity` bezpośrednio — przygotuj gotowe komponenty i raport Handoff w `Docs/Board.md`. Dzisiejsze zadanie: [WPISZ ZADANIE].”*

---

## Protokół Przekazania Pracy („Handoff”) między Działami

Kiedy dowolny dział (2–5) kończy zadanie, dopisuje w **`Docs/Board.md`** 4 linijki:
1. **Co powstało** (ścieżki do nowych plików/assetów),
2. **Z jakich kontraktów korzysta** (np. `OnClassConfirmed`, `HeroClassData`),
3. **Co ma podpiąć Dział 1 (Integrator)** w `TestWioska.unity`,
4. **Jak przetestować w Play Mode**.
