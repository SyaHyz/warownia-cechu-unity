# Warownia Cechu — Tablica Operacyjna Korporacji (Board)

> Wspólna tablica statusu wszystkich 5 działów. Każdy dział aktualizuje swoją sekcję po zakończeniu zadania.

---

## ✅ Zrealizowane i Działające w `TestWioska.unity` (Stabilny Rdzeń)

- **URP 2D & Klimat:** słowiański półmrok, ognisko z migoczącym `Light2D`, okna, spadające liście, winieta, neutral tonemapping.
- **Woda (`e25998b`):** shader `SlavicWater.shader` (powolne fale + blask ognia), falujące odbicia drzew i ogniska (`WaterReflection.shader`), smugi mgły nad brzegiem, nieregularna linia brzegowa z trzciną.
- **Teren (`ec0b7b3`):** 3 odcienie trawy, wydeptane ścieżki (ognisko ↔ magazyn ↔ plac budowy), błoto z kałużami, kępy wysokiej trawy, kamyki.
- **Budynki i Ruiny (`43552ea`):** zrujnowany magazyn i zawalone ruiny chaty (Etap 0), brak zielonych obwódek.
- **Cienie (`1757292`):** dynamiczne miękkie cienie pod drzewami, budynkami, skałami i bohaterem zależne od położenia ogniska (`CampfireDynamicShadow.cs`).
- **System Wyboru 4 Klas Postaci:** 4 `ScriptableObjects` (`Wiedźmin`, `Czarodziejka`, `Zwiadowca`, `Rycerz/Strażnik`), ekran uGUI w stylu Gwent/Wiedźmin (`HeroClassSelectionController.cs`), realistyczne proporcje postaci, 4 warianty domków frakcji i sztandary na warowni.
- **Mechaniki bazowe:** chodzenie `WASD`, kolizje, Y-sorting, ścinanie drzew `[E]` z odrastaniem, noszenie drewna do magazynu, 3-etapowa budowa chaty, autonomiczny pracownik AI.
- **Wspólny Mózg Korporacji (`a5abc18`):** `AGENTS.md`, `Docs/GDD_Core.md`, `Docs/ArtBible.md`, `Docs/Architecture.md`, `Docs/Korporacja_Dzialy.md`, pakiety Unity 6 (`2D Animation`, `PSD Importer`, `Cinemachine`).
- **Etap 1 „Wiedźmińskiego Create” (`75c09dc`):**
  - `Docs/TechTree_Mechanizmy.md` — pełne drzewko Tier 1–3 (Napęd `SU`, Koło Wodne, Wiatrak, Kierat, Wały, Tartak, Mielerz, Młyn, Kruszarka, Dymarka, Alembik + synergie 4 klas).
  - Fundament Działu 4 (0 błędów kompilacji): `WarowniaEventBus.cs`, `ResourceType.cs`, `ResourceManager.cs`, `HeroStartingInventory.cs` (z zapisem JSON), `MachineRecipeData.cs`.
  - 2 próbki stylu ręcznie rysowanego 2D (Dział 3): **Wiedźmin** + **Tartak z Kołem Wodnym** — **ZAAKCEPTOWANE przez użytkownika**.
- **Etap 2 WIP — Logika i Grafiki 2D Maszyn (skompilowane, 0 błędów w `Systems/`, czekają na spięcie w scenie):**
  - **Dział 4 (Skrypty C#):** `KineticNetwork.cs`, `WaterwheelGenerator.cs`, `MachineBuildSite.cs`, `ProcessingMachine.cs`, `FloatingWorldText.cs`, `MachineHudController.cs`, poprawione `ResourceManager.cs` + `VillageGameManager.ConsumeStoredWood()`.
  - **Dział 3 (Grafiki 2D w `Assets/ArtWarownia/Machines/`):** `waterwheel.png`, `sawmill_shed.png`, `sawmill_stage1.png`, `sawmill_stage2.png`, `saw_frame.png`, `cogwheel.png`, `kiln.png`, `kiln_stage1.png`, `kiln_stage2.png` (wycięte tło, ręcznie rysowany styl 2D).

---

## 📥 Kolejka Handoff (Gotowe od Działów 2–5 do podpięcia przez Dział 1)

1. **[Dział 3 + Dział 4 → Dział 1] Pierwsza Linia Produkcyjna Etapu 2 (GOTOWE DO PODPIĘCIA W SCENIE!):**
   - **Skrypty:** `Assets/Scripts/Systems/KineticNetwork.cs`, `WaterwheelGenerator.cs`, `MachineBuildSite.cs`, `ProcessingMachine.cs`, `FloatingWorldText.cs`, `MachineHudController.cs`, `ResourceManager.cs`, `HeroStartingInventory.cs`, `MachineRecipeData.cs`.
   - **Grafiki:** `Assets/ArtWarownia/Machines/*.png` (9 plików z `.meta`).
   - **Następny krok Działu 1 (zobacz też `Docs/Handoff_Laptop.md`):** napisać `Assets/Editor/TestWioskaMachinesBuilder.cs`, utworzyć `Recipe_Sawmill.asset` (`1 Wood -> 2 Planks, 5s, -12 SU`) i `Recipe_CharcoalKiln.asset` (`2 Wood -> 2 Charcoal, 10s, 0 SU`), ustawić 3 place budowy (Koło Wodne `+32 SU` w zatoce SE, Tartak Wodny z obracającymi się kołami zębatymi + pracującą piłą + trocinami, Mielerz z dymem/żarem), podpiąć `ResourceManager`, `HeroStartingInventory` i `MachineHudController` w `TestWioska.unity`, przetestować w Play Mode i zrobić zrzuty.

---

## 🎯 Najbliższe Zadania według Działów (Etap 2 — Pierwsza Linia „Wiedźmińskiego Create”)

### Dział 1 (Integrator Sceny) + Dział 4 (Mechaniki)
- [x] Zaimplementować `KineticNetwork`, `WaterwheelGenerator`, `MachineBuildSite`, `ProcessingMachine`, `FloatingWorldText` i `MachineHudController` (0 błędów kompilacji).
- [ ] Stworzyć `Assets/Editor/TestWioskaMachinesBuilder.cs`, podpiąć maszyny i HUD w `TestWioska.unity` oraz zweryfikować w **Play Mode** (0 błędów, zrzut Game View).

### Dział 3 (Studio Graficzne 2D)
- [x] Wyciąć tło i przygotować osobne ruchome części **Koła Wodnego**, **Tartaku** (etapy 1–2, szopa, piła, koła zębate) i **Mielerza** (etapy 1–2, kopiec) w `Assets/ArtWarownia/Machines/`.
- [ ] Kolejny krok (Etap 3): przygotować warstwowy rig **Wiedźmina** (i pozostałych 3 klas) pod `Unity 2D Animation`.

### Dział 2 (Fabuła, Klasy i Balans) & Dział 5 (NPC, Walka, Zima)
- [ ] Przygotować dialogi karczmarki + 4 unikalne kwestie klasowe i projekt cyklu dnia/nocy z nadchodzącą zimą.
