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
- **Etap 1 „Wiedźmińskiego Create” (NOWE):**
  - `Docs/TechTree_Mechanizmy.md` — pełne drzewko Tier 1–3 (Napęd `SU`, Koło Wodne, Wiatrak, Kierat, Wały, Tartak, Mielerz, Młyn, Kruszarka, Dymarka, Alembik + synergie 4 klas).
  - Fundament Działu 4 (0 błędów kompilacji): `WarowniaEventBus.cs`, `ResourceType.cs`, `ResourceManager.cs`, `HeroStartingInventory.cs` (z zapisem JSON), `MachineRecipeData.cs`.
  - 2 próbki stylu ręcznie rysowanego 2D (Dział 3): **Wiedźmin** + **Tartak z Kołem Wodnym** — czekają na akceptację użytkownika przed produkcją właściwych assetów!

---

## 📥 Kolejka Handoff (Gotowe od Działów 2–5 do podpięcia przez Dział 1)

1. **[Dział 4 → Dział 1] Fundament Systemów (`ResourceManager`, `HeroStartingInventory`, `MachineRecipeData`):**
   - **Pliki:** `Assets/Scripts/Core/WarowniaEventBus.cs`, `Assets/Scripts/Systems/ResourceType.cs`, `ResourceManager.cs`, `HeroStartingInventory.cs`, `MachineRecipeData.cs`.
   - **Kontrakty:** `HeroClassSelectionController.OnClassConfirmed`, `WarowniaEventBus.OnResourceChanged`.
   - **Do podpięcia w Etapie 2:** dodać `ResourceManager` i `HeroStartingInventory` na `VillageGameManager`, utworzyć `Recipe_Sawmill.asset` (`1 Wood -> 2 Planks, 5s, -12 SU`) i `Recipe_CharcoalKiln.asset` (`2 Wood -> 2 Charcoal, 10s, 0 SU`), oraz postawić pierwsze **Koło Wodne + Tartak Wodny** przy zatoce SE.
2. **[Dział 3 → Użytkownik] 2 Próbki Stylu Ręcznie Rysowanego 2D:**
   - Do akceptacji wizualnej przed rozbiciem na warstwy pod `2D Animation` i wycięciem przezroczystości (alpha) do `Assets/ArtWarownia/`.

---

## 🎯 Najbliższe Zadania według Działów (Etap 2 — Pierwsza Linia „Wiedźmińskiego Create”)

### Dział 1 (Integrator Sceny) + Dział 4 (Mechaniki)
- [ ] Zaimplementować `KineticNetworkManager` (generatory `SU` + odbiorniki + zasięg wałów), `WaterwheelGenerator` (kręcące się koło wodne nad zatoką SE) i `ProcessingMachine` (Tartak Wodny z animowaną piłą: `Wood -> Planks` + Mielerz: `Wood -> Charcoal`).
- [ ] Dodać pasek startowego ekwipunku (4 sloty z ikonami wybranej klasy) oraz licznik `Deski` / `Węgiel` w HUD.

### Dział 3 (Studio Graficzne 2D — po akceptacji 2 próbek!)
- [ ] Wyciąć tło i rozdzielić **Tartak z Kołem Wodnym** na osobne ruchome części (korpus tartaku + obracające się Koło Wodne + kręcące się Koła Zębate + poruszająca się Piła) do `Assets/ArtWarownia/Machines/`.
- [ ] Przygotować warstwowy rig **Wiedźmina** (i pozostałych 3 klas) pod `Unity 2D Animation`.

### Dział 2 (Fabuła, Klasy i Balans) & Dział 5 (NPC, Walka, Zima)
- [ ] Przygotować dialogi karczmarki + 4 unikalne kwestie klasowe i projekt cyklu dnia/nocy z nadchodzącą zimą.
