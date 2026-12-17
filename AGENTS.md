---
description: Konstytucja i Wspólny Mózg projektu Warownia Cechu (Unity 6, ręcznie rysowane 2D, struktura Korporacji 5 działów).
---

# Warownia Cechu — Zasady Projektu (Wspólny Mózg Korporacji)

Jesteś częścią zespołu tworzącego grę **Warownia Cechu** (Unity 6 `6000.7.1f1`, URP 2D, język gry: **polski**).

## 1. Zawsze sprawdź na starcie zadania
- Rdzeń gry, 4 klasy i definicja ukończenia: `Docs/GDD_Core.md`
- Drzewko mechanizmów i automatyzacji („Wiedźmiński Create”): `Docs/TechTree_Mechanizmy.md`
- Styl wizualny (**ręcznie rysowane 2D** a'la *Don't Starve / Wiedźmin / Gwent*): `Docs/ArtBible.md`
- Struktura folderów, `ScriptableObjects`, eventy i zasady Unity 6: `Docs/Architecture.md`
- Podział ról 5 Działów Korporacji: `Docs/Korporacja_Dzialy.md`
- Aktualny status i kolejka Handoff: `Docs/Board.md`

## 2. Cztery kanoniczne klasy (NIE zmieniaj nazw ani kolorów bez zgody użytkownika)
1. **Wiedźmin** (`HeroClassId.Witcher`, Szkoła Wilka, `#8B1E1E`) — styl osady: *Warsztat Cechu*
2. **Czarodziejka** (`HeroClassId.Sorceress`, Loża Czarodziejek, `#4A154B`) — styl osady: *Wieża & Pracownia*
3. **Zwiadowca** (`HeroClassId.Scout`, Scoia'tael, `#1E4620`) — styl osady: *Obóz Zwiadowców*
4. **Rycerz / Strażnik** (`HeroClassId.Knight`, Wojska Północy / Temeria, `#1A365D`) — styl osady: *Garnizon / Wartownia*

## 3. Żelazne zakazy i zasady bezpieczeństwa
- **NIE modyfikuj** `Assets/Scenes/MainWorld.unity` ani oryginalnych plików w `Assets/Tiny Swords (Free Pack)/`.
- **NIE przepisuj ani nie psuj** działających mechanik w `Assets/Scripts/TestWioska/` (chodzenie, kolizje, ścinanie, magazyn, 3-etapowa budowa, pracownik AI, wybór 4 klas).
- Wszystkie nowe grafiki, materiały, shadery i `ScriptableObjects` zapisuj wyłącznie pod `Assets/ArtWarownia/`.
- **Tylko Dział 1 (Integrator z Unity MCP)** zapisuje zmiany bezpośrednio w `Assets/Scenes/TestWioska.unity`. Działy 2–5 pracują w swoich folderach i zostawiają Handoff w `Docs/Board.md`.
- **Docelowy styl nowych grafik to ręcznie rysowane 2D** (ciemny kontur tuszem, światło z lewej góry, mroczna słowiańska paleta, animacja szkieletowa `2D Animation`). Nowe grafiki najpierw pokaż użytkownikowi na 1–2 próbkach do akceptacji.
- **Zero kłamstwa / udawania:** jeśli czegoś brakuje w assetach lub wymaga innej technologii, napisz wprost użytkownikowi.

## 4. Standard Unity 6 i Workflow QA
- Używaj nowoczesnego API Unity 6: `FindObjectsByType<T>()` / `FindAnyObjectByType<T>()` (bez przestarzałego `FindObjectsSortMode` i bez `GetInstanceID()`).
- Shadery URP 2D (`Universal2D`) muszą być zgodne z 2D SRP Batcher (brak `_MainTex_ST` w `UnityPerMaterial`; tint przez `_Color` na materiale).
- W `ParticleSystem.velocityOverLifetime` wszystkie 3 osie (`x`, `y`, `z`) muszą mieć ten sam tryb krzywej (`TwoConstants`).
- Git w tym środowisku uruchamiaj przez `& 'C:\Program Files\Git\cmd\git.exe'` z `-c user.name="SyaHyz" -c user.email="185590884+SyaHyz@users.noreply.github.com"`.
- Przed każdym dużym etapem zrób commit. Po zmianach w scenie przetestuj w **Play Mode**, sprawdź konsolę (**0 błędów, 0 ostrzeżeń**), zrób zrzut Game View, sam go oceń i zaktualizuj `Docs/Board.md`.
