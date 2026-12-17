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
- **Wspólny Mózg Korporacji:** `AGENTS.md`, `Docs/GDD_Core.md`, `Docs/ArtBible.md`, `Docs/Architecture.md`, `Docs/Korporacja_Dzialy.md`, pakiety Unity pod ręcznie rysowane 2D (`2D Animation`, `PSD Importer`, `Cinemachine`).

---

## 📥 Kolejka Handoff (Gotowe od Działów 2–5 do podpięcia przez Dział 1)

*(Brak oczekujących paczek — startujemy na czysto!)*

---

## 🎯 Najbliższe Zadania według Działów (Backlog Sprintu 1)

### Dział 2 (Fabuła, Klasy i Balans)
- [ ] Rozpisać szczegółowe drzewko budynków osady (Tartak, Młyn, Karczma, Kuźnia, Warzelnia, Palisada, Wieża) z kosztami w Orenach/Drewnie/Zbożu.
- [ ] Napisać pierwsze dialogi karczmarki + 4 unikalne kwestie klasowe (Wiedźmin / Czarodziejka / Zwiadowca / Rycerz).
- [ ] Zdefiniować dokładne działanie 16 przedmiotów startowych (po 4 na klasę).

### Dział 3 (Studio Graficzne 2D — Ręcznie Rysowane 2D)
- [ ] Próbka (1–2 grafiki do akceptacji): ręcznie rysowany Wiedźmin rozbity na warstwy pod `Unity 2D Animation` (głowa, tułów, płaszcz, ręce, nogi, miecz/topór).
- [ ] Próbka: ręcznie rysowany zestaw terenu/drzewa/ruin w stylu ekranu wyboru klas (*Don't Starve / Gwent*).
- [ ] Elegancka czcionka szeryfowa/gotycka (TMP Font Asset z polskimi znakami) do całego UI.

### Dział 4 (Mechaniki Osady i Rozbudowy)
- [ ] Założyć `WarowniaEventBus` + `ResourceManager` (Oreny, Drewno, Zboże, Zioła, Kamień) i zintegrować z obecnym `VillageGameManager`.
- [ ] Zaimplementować realny **Ekwipunek Startowy Klas** (4 sloty aktywne po `OnClassConfirmed`) i zapis gry (`SaveSystem` JSON).
- [ ] Rozszerzyć budowanie o wybór typu budynku i pole pszenicy (koszenie + odrastanie).

### Dział 5 (NPC, Dialogi, Walka i Zagrożenia)
- [ ] System NPC + proste okno dialogowe na pergaminie (Karczmarka + 1 mieszkaniec).
- [ ] Cykl dnia i nocy (zmiana `TwilightGlobalLight2D`, premia nocna Wiedźmina) + licznik dni do zimy.
- [ ] Prototyp nocnego zagrożenia (wilk / utopiec) i obrony osady.
