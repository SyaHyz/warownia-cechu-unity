# Warownia Cechu — Projekt Unity 2D (styl Thronebreaker)

Kompletny projekt gry **Warownia Cechu** przepisany na silnik **Unity (C#)** — zawiera ręcznie rysowane ilustracje, wszystkie 9 lokacji fabularnych z wyborami moralnymi, 3 ścieżki szkolenia, interaktywny Obóz Cechu, proceduralne audio, zapis JSON oraz Zysk Offline.

## Jak uruchomić grę w Unity (3 kroki)

1. Otwórz **Unity Hub** → kliknij **Add → Add project from disk** i wskaż folder `warownia-cechu-unity`.
   *(Projekt działa w **Unity 6** oraz **Unity 2022.3 LTS+** — jeśli Unity zapyta o dopasowanie wersji edytora, kliknij **Continue / Change version**).*
2. Po otwarciu projektu w górnym menu Unity kliknij:
   **`Warownia Cechu` → `Zbuduj Scenę Gry (1 Klik)`**
   Skrypt automatycznie skonfiguruje wszystkie tekstury jako `Sprite`, ustawi kamerę 2D, mapę doliny, Wiedźmina, 9 lokacji, 9 skarbów, dymy z kominów/świetliki oraz pełny interfejs HUD i zapisze scenę `Assets/Scenes/MainWorld.unity`.
3. Naciśnij **Play (▶)** u góry edytora i graj!

## Sterowanie
- **LPM na mapie** lub **WASD / Strzałki** — poruszanie się postacią
- **Kliknięcie na lokację** lub **E / Enter** (będąc blisko) — otwarcie wydarzenia / placówki
- **C** — otwarcie ilustrowanego Obozu Cechu
- **J** — Kronika i lista lokacji (z szybkim wyznaczaniem trasy)
- **Kółko myszy** — przybliżenie/oddalenie kamery, **PPM / ŚPM** — swobodne przesuwanie kamery
- **Esc** — zamknięcie otwartego okna

## Eksport na PC / WebGL / Android
W menu **File → Build Profiles / Build Settings** scena `Assets/Scenes/MainWorld.unity` jest już dodana — wystarczy wybrać platformę (Windows/macOS, WebGL lub Android) i kliknąć **Build**.
