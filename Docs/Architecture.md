# Warownia Cechu — Architektura Techniczna i Kontrakty

> Ten dokument opisuje **kontrakty kodu, strukturę folderów i zdarzenia**, dzięki którym 5 działów „Korporacji” może rozwijać grę równolegle bez konfliktów w scenie i bez psucia istniejących mechanik.

---

## 1. Mapa Folderów Projektu

```text
Assets/
├── ArtWarownia/
│   ├── Buildings/          # Budynki, ruiny, warianty 4 frakcji
│   ├── Characters/         # Bohaterowie (4 frakcje + pracownik)
│   ├── Data/               # Wszystkie ScriptableObjects (Klasy, Budynki, Przedmioty, NPC, Wrogowie)
│   │   ├── Classes/        # ClassData_Witcher, Sorceress, Scout, Knight (.asset)
│   │   ├── Buildings/      # (przyszłe) BuildingData_*.asset
│   │   ├── Items/          # (przyszłe) ItemData_*.asset
│   │   └── Story/          # (przyszłe) Dialogi, questy, wydarzenia (.json / .asset)
│   ├── Environment/        # Drzewa, skały, trawa, ścieżki, brzeg
│   ├── Materials/          # Materiały URP 2D (Sprite-Lit, Woda, Odbicia, Cienie, Mgła)
│   ├── NPC/                # Postacie niezależne i potwory
│   ├── Shaders/            # Autorskie shadery URP 2D HLSL (SRP-Batcher safe!)
│   ├── UI/                 # Ekran wyboru klas, portrety, ikony, pergamin
│   ├── URP/                # WarowniaURP2D.asset, Renderer2D, WitcherAtmosphereProfile
│   └── VFX/                # Tekstury cząsteczek, cienie, mgła, iskry
├── Audio/                  # Muzyka (medieval_overworld.wav) i SFX/
├── Editor/                 # Skrypty Builderów i narzędzia edytora (nigdy nie trafiają do buildu)
├── Prefabs/TestWioska/     # Prefaby gotowe do postawienia na scenie
├── Scenes/
│   ├── TestWioska.unity    # AKTYWNA SCENA ROBOCZA (edytuje wyłącznie Dział 1: Integrator!)
│   └── MainWorld.unity     # ARCHIWUM — NIE MODYFIKOWAĆ
└── Scripts/
    ├── Core/               # GameModels, ProceduralAudio, przyszły SaveSystem & EventBus
    ├── TestWioska/         # Aktualne działające rdzenie (ChoppableTree, WoodStorage, ConstructionSite, Hero, Worker, HUD)
    │   └── Classes/        # HeroClassData, HeroClassCardView, HeroClassSelectionController
    ├── Systems/            # (Dział 4) Rozbudowa, Ekwipunek, Surowce, Produkcja, Zapis
    ├── NPC/                # (Dział 5) NPC, Dialogi, Karczma, Handel
    └── Combat/             # (Dział 5) Cykl dnia/nocy, Zima, Najazdy, Walka
```

---

## 2. Architektura Oparta o Dane (ScriptableObjects) i Zdarzenia (Events)

Zasada główna: **Dział A nigdy nie modyfikuje wewnętrznego kodu Działu B, jeśli wystarczy podpiąć się pod `ScriptableObject` lub zdarzenie C#.**

### Istniejące kontrakty (już działają):
- **`HeroClassData`** (`Assets/Scripts/TestWioska/Classes/HeroClassData.cs`):
  - Źródło prawdy o klasie (`Witcher`, `Sorceress`, `Scout`, `Knight`), jej kolorach, statystykach, ekwipunku startowym, animacjach i wyglądzie domku.
- **`HeroClassSelectionController.OnClassConfirmed`** (`static event Action<HeroClassData>`):
  - Emitowane w momencie kliknięcia `ZATWIERDŹ WYBÓR`. Przyszłe systemy (ekwipunek startowy, bonusy zbiorów, premie walki, bonusy HP budynków) podpinają się tutaj!
- **`VillageGameManager`**, **`ChoppableTree`**, **`WoodStorage`**, **`ConstructionSite`**, **`VillageHeroController`**, **`VillageWorkerAI`**:
  - Sprawdzona, działająca pętla ścinania, noszenia, budowania i pracy AI — traktowana jako stabilny rdzeń.

### Planowane kontrakty (do założenia w kolejnych sprintach):
- **`WarowniaEventBus`** (`Assets/Scripts/Core/WarowniaEventBus.cs`):
  - `OnResourceChanged(ResourceType type, int newAmount, int delta)`
  - `OnBuildingStageChanged(string buildingId, int stage, int maxStage)`
  - `OnTimeOfDayChanged(bool isNight, int dayNumber)`
  - `OnWinterCountdownChanged(int daysLeft)`
  - `OnInventoryChanged()`
- **`ItemData` (`ScriptableObject`)**: dla 16 przedmiotów startowych klas i surowców/eliksirów.
- **`BuildingData` (`ScriptableObject`)**: koszt w surowcach, 3 etapy wizualne + opcjonalne 4 warianty frakcyjne, produkowany zasób, HP budynku (skalowane cechą Rycerza!).
- **`DialogueData` / `QuestData` (`ScriptableObject` lub JSON)**: dialogi karczmarki, kowala, zielarza i wybory fabularne z opcjami unikalnymi dla wybranej klasy!

---

## 3. Twarde Zasady Techniczne Unity 6 (`6000.7.1f1`)

1. **Żadnych przestarzałych API:**
   - Używamy `Object.FindObjectsByType<T>()` i `Object.FindAnyObjectByType<T>()` (bez przestarzałego `FindObjectsSortMode` ani `FindObjectOfType`).
   - Nigdy nie używamy `GetInstanceID()` (CS0619 w Unity 6).
2. **2D SRP Batcher w własnych shaderach URP 2D (`Universal2D`):**
   - Nie dodajemy `float4 _MainTex_ST` w `CBUFFER_START(UnityPerMaterial)` (wyłącza batching i generuje ostrzeżenia).
   - Kolor tintu przekazujemy przez właściwość materiału `_Color`, a nie przez `Attributes.color` (bo 2D SRP Batcher ignoruje `SpriteRenderer.color` w niestandardowym HLSL).
3. **ParticleSystem w Unity 6:**
   - W `velocityOverLifetime` wszystkie 3 osie (`x`, `y`, `z`) muszą mieć ten sam tryb krzywej (`MinMaxCurve(min, max)` również dla `z = (0, 0)`).
4. **TextMeshPro:**
   - W Unity 6 `TextMeshPro` jest wbudowane w `com.unity.ugui@2.0.0` (`using TMPro;`) — nie instalujemy starego pakietu `com.unity.textmeshpro`.
5. **Pakiety 2D Hand-Drawn:**
   - `com.unity.2d.animation` (kości i animacja szkieletowa 2D),
   - `com.unity.2d.psdimporter` (import warstw `.psb`/`.psd`),
   - `com.unity.cinemachine` (kamera 2D, zoom, granice, drgania).
6. **Git na Windows:**
   - `git` wywołujemy przez `& 'C:\Program Files\Git\cmd\git.exe'` z `-c user.name="SyaHyz" -c user.email="185590884+SyaHyz@users.noreply.github.com"`.
   - Zawsze commitujemy PRZED rozpoczęciem kolejnego dużego etapu.
