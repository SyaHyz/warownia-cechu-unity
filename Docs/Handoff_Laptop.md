# Warownia Cechu — Przekazanie Projektu i Czatu na Laptopa (Handoff)

> Ten plik służy do płynnego kontynuowania prac na drugim komputerze (laptopie) — z dowolnego nowego czatu Antigravity i dowolnego modelu (Gemini, Claude itd.). Po otwarciu repozytorium `AGENTS.md` ładuje się automatycznie jako „Wspólny Mózg Korporacji”.

---

## 1. Jak otworzyć projekt na laptopie

1. Sklonuj lub zaktualizuj repozytorium:
   ```powershell
   git clone https://github.com/SyaHyz/warownia-cechu-unity.git
   # lub jeśli już masz folder:
   git pull origin main
   ```
2. Otwórz folder w **Unity Hub** na wersji **Unity 6 (`6000.7.1f1`)** (pierwsze otwarcie odbuduje folder `Library/`, co potrwa chwilę).
3. Główna scena robocza to **`Assets/Scenes/TestWioska.unity`** (nie ruszamy `MainWorld.unity`).
4. Jeśli chcesz, by agent na laptopie sterował Unity przez MCP, uruchom w Unity lokalny serwer `unityMCP` (`http://127.0.0.1:8080/mcp`) i upewnij się, że masz go dodanego w konfiguracji MCP Antigravity na laptopie.

---

## 2. Gdzie dokładnie skończyliśmy (Stan na tym commicie)

### ✅ Gotowe i działające w `TestWioska.unity`
- **Klimat i oprawa:** URP 2D (słowiański półmrok, migoczące ognisko, okna, spadające liście, winieta), woda z falami i odbiciami (`SlavicWater.shader`, `WaterReflection.shader`), 3-odcieniowa trawa + ścieżki + błoto + trzciny, zrujnowane budynki bez zielonych obwódek, dynamiczne cienie od ogniska (`CampfireDynamicShadow.cs`).
- **System Wyboru 4 Klas Postaci (uGUI + ScriptableObjects):**
  1. **Wiedźmin** (`#8B1E1E`, *Warsztat Cechu*)
  2. **Czarodziejka** (`#4A154B`, *Wieża & Pracownia*)
  3. **Zwiadowca** (`#1E4620`, *Obóz Zwiadowców*)
  4. **Rycerz / Strażnik** (`#1A365D`, *Garnizon / Wartownia*)
- **Bazowe mechaniki (`Assets/Scripts/TestWioska/`):** chodzenie `WASD`, kolizje, Y-sorting, ścinanie drzew `[E]` z odrastaniem, noszenie drewna do magazynu, 3-etapowa budowa chaty, pracownik AI.
- **Wspólny Mózg Korporacji:** `AGENTS.md` + `Docs/GDD_Core.md`, `Docs/TechTree_Mechanizmy.md`, `Docs/ArtBible.md`, `Docs/Architecture.md`, `Docs/Korporacja_Dzialy.md`, `Docs/Board.md`.
- **Akceptacja stylu:** użytkownik zaakceptował ręcznie rysowany styl 2D (próbki Wiedźmina i Tartaku Wodnego) oraz wdrożenie mechanizmów „Wiedźmińskiego Create”.

### 🚧 W trakcie — Etap 2 („Wiedźmiński Create”: Koło Wodne + Tartak + Mielerz)
**Gotowe na dysku i skompilowane (0 błędów):**
- **Skrypty C# (`Assets/Scripts/Systems/`):**
  - `ResourceType.cs`, `ResourceManager.cs` (zintegrowany z `VillageGameManager.ConsumeStoredWood()`),
  - `HeroStartingInventory.cs` (zapis JSON ekwipunku startowego klasy),
  - `MachineRecipeData.cs` (ScriptableObject receptur),
  - `KineticNetwork.cs` (sieć napędu kinetycznego `SU` — produkcja, popyt, współczynnik `Satisfaction`),
  - `WaterwheelGenerator.cs` (obracające się Koło Wodne `+32 SU` + rozbryzgi),
  - `MachineBuildSite.cs` (3-etapowa budowa maszyn przez `[E]` po zebraniu drewna),
  - `ProcessingMachine.cs` (automatyczna obróbka: Tartak `Drewno -> Deski`, Mielerz `Drewno -> Węgiel`, z animacją piły, kół zębatych, cząsteczkami i synergią klas),
  - `FloatingWorldText.cs` (pływające napisy `+2 Deski` nad maszyną),
  - `MachineHudController.cs` (HUD: `Deski`, `Węgiel`, `Napęd SU` + dolny pasek 4 slotów ekwipunku startowego klasy).
- **Grafiki 2D (`Assets/ArtWarownia/Machines/`):**
  - `waterwheel.png`, `sawmill_shed.png`, `sawmill_stage1.png`, `sawmill_stage2.png`, `saw_frame.png`, `cogwheel.png`, `kiln.png`, `kiln_stage1.png`, `kiln_stage2.png` (wycięte z tła, ręcznie rysowany styl 2D, z `.meta`).

### ⏭️ Dokładny następny krok do wykonania
Napisać edytorowy builder `Assets/Editor/TestWioskaMachinesBuilder.cs`, który:
1. Skonfiguruje ustawienia importu sprite'ów w `Assets/ArtWarownia/Machines/*.png` (Sprite 2D, bez kompresji, odpowiedni PPU i pivot).
2. Utworzy 2 zasoby `ScriptableObject`:
   - `Assets/ArtWarownia/Data/Recipes/Recipe_Sawmill.asset` (`1 Wood -> 2 Planks`, `5s`, `-12 SU`),
   - `Assets/ArtWarownia/Data/Recipes/Recipe_CharcoalKiln.asset` (`2 Wood -> 2 Charcoal`, `10s`, `0 SU`).
3. W scenie `Assets/Scenes/TestWioska.unity` doda `ResourceManager`, `HeroStartingInventory`, `MachineHudController` oraz 3 place budowy (`MachineBuildSite`) z pełną animacją po ukończeniu 3 etapów:
   - **Koło Wodne** (`+32 SU`) przy zatoce SE,
   - **Tartak Wodny** (obracające się koła zębate + pracująca piła + trociny) obok Koła Wodnego,
   - **Mielerz** (dym + żar) w pobliżu tartaku/ogniska.
4. Przetestuje całość w **Play Mode** (0 błędów, 0 ostrzeżeń z nowych skryptów), zrobi zrzut ekranu Game View i zaktualizuje `Docs/Board.md`.

---

## 3. Gotowy prompt do wklejenia w nowym czacie na laptopie

Skopiuj poniższą wiadomość do nowego czatu w Antigravity po otwarciu folderu `warownia-cechu-unity`:

```text
Kontynuujemy projekt Warownia Cechu z laptopa.
Przeczytaj najpierw AGENTS.md, Docs/Board.md oraz Docs/Handoff_Laptop.md.
Wszystkie skrypty C# (Assets/Scripts/Systems/) i grafiki 2D maszyn (Assets/ArtWarownia/Machines/) do Etapu 2 są już gotowe w repo.
Dokończ Etap 2: stwórz Assets/Editor/TestWioskaMachinesBuilder.cs, utwórz receptury Recipe_Sawmill i Recipe_CharcoalKiln, podepnij Koło Wodne (+32 SU), Tartak Wodny, Mielerz oraz HUD (Deski/Węgiel/SU + 4 sloty ekwipunku) w scenie TestWioska.unity, przetestuj wszystko w Play Mode (0 błędów), pokaż zrzut i zaktualizuj Docs/Board.md.
```
