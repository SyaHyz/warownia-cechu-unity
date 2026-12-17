# Warownia Cechu — Drzewko Technologii i Mechanizmów („Wiedźmiński Create”)

> **Filozofia rozgrywki:** Automatyzacja inspirowana modami *Minecraft Create*, osadzona w mrocznym świecie średniowieczno-wiedźmińskim. Gracz buduje **fizycznie kręcące się mechanizmy** (koła wodne, wiatraki, drewniane wały, zębatki, rynny, wózki, dymarki, alembiki), a wyprodukowane zasoby zasilają rozbudowę Warowni, handel w karczmie oraz obronę przed nocnymi atakami potworów i zimą.

---

## 1. System Napędu Mechanicznego (Siła Obrotowa — `SU`, *Siła Uciągu*)

Każda maszyna rzemieślnicza zużywa **Napęd (`SU`)**, a generatory napędu dostarczają go do sieci połączonej **Drewnianymi Wałami**, **Kołami Zębatymi** lub **Kieratem**:

| Generator Napędu | Gdzie stawiany | Generuje `SU` | Warunek / Klimat |
|---|---|---|---|
| **Koło Wodne** (`Waterwheel`) | Brzeg zatoki / rzeki (`WaterTilemap`) | **+32 SU** | Ciągły, niezawodny obrót od nurtu wody; idealne na start przy zatoce SE! |
| **Wiatrak Słowiański** (`Windmill`) | Otwarta polana (min. 2 kafelki od drzew) | **+48 SU** (zmienne z wiatrem) | Wysoka drewniana wieża z płóciennymi skrzydłami; napędza Młyn i duże warsztaty. |
| **Kierat Koński / Golem** (`Treadmill`) | Dowolne miejsce na lądzie | **+24 SU** (Kierat) / **+64 SU** (Golem Czarodziejki) | Wymaga paszy (Zboże) lub Kryształu Many; działa nawet w bezwietrzny mróz. |

### Przesył Napędu i Logistyka:
- **Drewniany Wał (`WoodenShaft`)** i **Skrzynia Przekładniowa (`Gearbox`)** — przenoszą obrót z koła wodnego/wiatraka na odległość do sąsiednich maszyn (zasięg widoczny w trybie budowy).
- **Drewniana Rynna (`WoodChute`)** — zsuwa gotowe przedmioty (np. deski z tartaku, mąkę z młyna) prosto do skrzyni/magazynu lub na kolejną maszynę.
- **Wózek na Drewnianych Szynach (`MinecartTrack`)** / **Tragarz AI (`WorkerPawn`)** — transportuje surowce na dłuższe dystanse przez wioskę.
- **Kryształowy Przekaźnik (`ArcaneRelay`, specjalność Czarodziejki)** — przesyła napęd lub surowce bezprzewodowo między dwoma punktami (fioletowy promień energii).

---

## 2. Pełny Wykaz Surowców (Surowe → Przetworzone)

| Kategoria | Surowiec surowy | Przetworzony I | Przetworzony II / Produkt Końcowy |
|---|---|---|---|
| **Drewno & Opał** | `Wood` (Kłody) | `Planks` (Deski — Tartak), `Charcoal` (Węgiel drzewny — Mielerz) | Palisady, Wieże, Opał na zimę |
| **Żywność & Handel** | `Wheat` (Pszenica) | `Flour` (Mąka — Młyn Wiatrakowy) | `Bread` (Chleb / Zapasy — Piec), Miód pitny (Karczma → Oreny) |
| **Kamień & Metalurgia** | `Stone` (Kamień), `IronOre` (Ruda żelaza/srebra) | `CrushedOre` (Kruszona ruda — Kruszarka) | `SteelIngot` (Sztaba stali), `SilverIngot` (Sztaba srebra — Dymarka + Kuźnia) |
| **Alchemia & Obrona** | `Herbs` (Zioła) | `HerbExtract` (Miazga — Moździerz) | `Elixir` (Jaskółka, Grom, Oleje, Petardy — Alembik) |
| **Waluta** | `Gold` (Oreny) | — | Handel w karczmie, rekrutacja, schematy Tier 2–3 |

---

## 3. Drzewko Technologii (Tier 1 → Tier 2 → Tier 3)

### TIER 1 — Przetrwanie i Ręczna Praca *(start gry)*
1. **Ognisko & Ruiny Magazynu** *(już działa)* — centrum ciepła, skład drewna.
2. **Chata Drwala / Osadnika** *(już działa — 3 etapy, wariant frakcyjny)* — spawnuje autonomicznego pracownika zbierającego drewno.
3. **Mielerz (Kopcowy Piec Węglowy)** — *Koszt:* 6 Drewna, 4 Kamienia • *Napęd:* 0 SU • *Przepis:* `2 Wood → 2 Charcoal` (10 s) • Dymi i żarzy się; węgiel zasila Dymarkę, Alembik i ogrzewa osadę zimą!
4. **Pole Pszenicy** — *Koszt:* 4 Drewna • Gracz lub pracownik kosi zboże, pole odrasta jak drzewa.

### TIER 2 — Pierwsze Mechanizmy Wodne i Wiatrowe *(„Wiedźmiński Create”)*
5. **Koło Wodne (`Waterwheel`)** — *Koszt:* 8 Drewna, 4 Kamienia • *Generuje:* **+32 SU** przy brzegu wody.
6. **Tartak Wodny (`Sawmill`)** — *Koszt:* 6 Drewna, 4 Kamienia • *Pobiera:* **-12 SU** • *Przepis:* `1 Wood → 2 Planks` (5 s) • Animowana piła ramowa; deski odblokowują budynki Tier 2–3 i palisady!
7. **Drewniana Rynna / Podajnik (`WoodChute`)** — *Koszt:* 3 Deski • Automatycznie podaje wyrób z wyjścia maszyny do magazynu lub następnej maszyny.
8. **Wiatrak / Młyn (`Windmill`)** — *Koszt:* 10 Desek, 6 Kamienia • *Generuje:* **+48 SU** + miele `2 Wheat → 2 Flour` (6 s).
9. **Piec Chlebowy & Karczma (`Bakery / Tavern`)** — *Koszt:* 12 Desek, 8 Kamienia • *Przepis:* `2 Flour + 1 Charcoal → 3 Bread` (zapasy na zimę + sprzedaż za Oreny u karczmarki).
10. **Ogród Ziół & Moździerz Wodny (`HerbMill`)** — *Koszt:* 6 Desek, 4 Kamienia • *Pobiera:* **-8 SU** • *Przepis:* `2 Herbs → 2 HerbExtract`.

### TIER 3 — Zaawansowane Rzemiosło, Stal, Srebro i Obrona Warowni
11. **Kruszarka Wodna (`OreCrusher`)** — *Koszt:* 12 Desek, 10 Kamienia • *Pobiera:* **-16 SU** • *Przepis:* `2 IronOre → 3 CrushedOre` (zwiększa wydajność wytopu o 50%!).
12. **Dymarka z Miechem Wodnym (`BloomeryFurnace`)** — *Koszt:* 10 Desek, 14 Kamienia • *Pobiera:* **-12 SU** • *Przepis:* `2 CrushedOre + 2 Charcoal → 1 SteelIngot` (lub `SilverIngot`).
13. **Kuźnia z Młotem Wodnym (`WaterHammerSmithy`)** — *Koszt:* 14 Desek, 12 Kamienia, 4 Stali • *Pobiera:* **-20 SU** • Kuje broń, okucia wież i sidła/pułapki na potwory.
14. **Alembik Alchemiczny (`AlchemicalAlembic`)** — *Koszt:* 10 Desek, 6 Kamienia, 2 Stali • *Pobiera:* **-8 SU** + 1 Węgiel • Destyluje `2 HerbExtract → 1 Elixir` (Jaskółka / Olej na potwory / Petardy).
15. **Palisada, Wieża Strażnicza i Pułapki Mechaniczne** — zasilane Deskami, Stalą, Strzałami i Petardami z Twoich linii produkcyjnych!

---

## 4. Synergie 4 Klas z Mechanizmami

| Klasa | Unikalna Premia w Systemie Mechanizmów |
|---|---|
| **Wiedźmin (Szkoła Wilka)** | Alembik działa **+35% szybciej**, wytwarza dodatkowe Petardy i Oleje przeciw nocnym potworom. |
| **Czarodziejka (Loża)** | Odblokowuje **Kryształowy Przekaźnik** (przesył SU bez wałów) oraz **+25% wydajności** wszystkich maszyn w zasięgu Wieży. |
| **Zwiadowca (Scoia'tael)** | Drwale i Tartak dają **+25% drewna/desek**, a Moździerz i Pułapki kosztują o 30% mniej. |
| **Rycerz / Strażnik (Temeria)** | Dymarka i Kuźnia działają **+25% szybciej**, a Palisady/Wieże/Maszyny mają **+50% wytrzymałości** podczas nocnych oblężeń. |
