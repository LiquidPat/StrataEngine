# Strata Engine

Strata Engine wird eine eigenständige, wiederverwendbare **3D-Simulationsengine mit stilisierter Pixel-Art-Darstellung**. Sie verbindet eine von Hand gestaltete, erweiterbare große Welt mit Physik, prozeduralen Fahrzeugverformungen und zerstörbaren Bäumen und Objekten. Rendering, Simulation, Editor und anwendungsspezifische Logik bleiben getrennt.

**Stand: 20. Dezember 2026 — v0.4 abgenommen, v0.4.1 Renderstil-Studie umgesetzt.** Die Engine unterstützt authored Weltregionen, unabhängige volle/reduzierte Simulation, eine DX12-Pixelkamera sowie Fahrzeuge mit masse- und materialabhängigen Reifenkräften und prozeduraler Karosserieverformung. 49 Logiktests, Windows-11-Release, DX12-Prüfungen, CPU-Messungen und vier grafische 20-Fahrzeug-Läufe sind nachgewiesen, davon drei durchgehend im Vordergrund. Die zusätzliche Renderstudie demonstriert materialstrukturierte und beschattete 3D-Pixelgrafik. Details in [PROGRESS.md](docs/PROGRESS.md).

## Plattform und Technologie

| Bereich | Vorgabe |
| --- | --- |
| Zielplattform | Windows 11 zuerst |
| macOS | Ausgeschlossen; auch kein macOS-Editor |
| Linux | Optional später, außerhalb des aktuellen Umfangs |
| Sprache / Laufzeit | C# / .NET 10 LTS; SDK 10.0.405 |
| Grafikframework | MonoGame Native 3.8.6.1 |
| Grafik-Backend | DirectX 12 (WindowsDX12), für v0.4 auf Windows 11 mit Hardware-GPU verifiziert |
| Shader | HLSL |
| Physik | BepuPhysics 2.4.0 |
| Eigene Systeme | Renderer, prozedurale Zerstörung, Engine-Editor |
| Erweiterbarkeit | Modding vorgesehen, kein Multiplayer |

MonoGame führt ein eigenes WindowsDX12-Ziel und entsprechende Pakete. Konkrete Quellen, Paketversionen und der erfolgreiche Windows-11-Laufzeitnachweis stehen in [DECISIONS.md](docs/DECISIONS.md).

## Zielbild

- Handgebaute große Welt mit Streaming und Simulation außerhalb des Bildausschnitts.
- Dynamisches Wetter, Jahreszeiten und Tag-Nacht-Wechsel.
- Weitreichender Zoom sowie optional zuschaltbare Kameradrehung und Neigung.
- Fahrzeuge mit Gewicht, untergrundabhängigem Reifengrip und prozeduraler Biegung; zerstörbare Bäume und geeignete Objekte.
- Hitze, Feuer und begrenzte, kurzlebige Trümmer; keine Terrain- oder Gebäudezerstörung.
- Reproduzierbarer Benchmark mit 100 gemischt aktiven Objekten; Ziel 60 FPS, Mindestziel 30 FPS unter festzulegenden Referenzbedingungen.

## Dokumentation

| Datei | Zweck |
| --- | --- |
| [AGENTS.md](AGENTS.md) | Arbeitsregeln und Verifikationspflichten für Codex |
| [ENGINE_CONCEPT.md](docs/ENGINE_CONCEPT.md) | Vision, Quellenlage und Grenzen |
| [ARCHITECTURE.md](docs/ARCHITECTURE.md) | Geplante Modulgrenzen und Datenflüsse |
| [REQUIREMENTS.md](docs/REQUIREMENTS.md) | Anforderungen und überprüfbare Abnahme |
| [ROADMAP.md](docs/ROADMAP.md) | Abgegrenzte Meilensteine, beginnend mit v0.1 |
| [DECISIONS.md](docs/DECISIONS.md) | Entscheidungen, Annahmen, Backend-Nachweise und offene Fragen |
| [PROGRESS.md](docs/PROGRESS.md) | Tatsächlicher Fortschritt, Prüfungen und nächste Schritte |

## Entwicklung und Abnahme

Voraussetzungen sind Windows 11 x64, für die Grafikausführung eine DX12- und Shader-Model-6-fähige GPU mit geeignetem Treiber sowie das [.NET-10-SDK 10.0.405](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Die Windows-Sandbox nutzt die festgelegten offiziellen MonoGame Native-/Runtime-Pakete und MGCB 3.8.6.1 mit DXC (SM6), BepuPhysics 2.4.0 und transitive Lockfiles. MGCB erlaubt Major-Rollforward. Für die reproduzierbare Toolchain empfiehlt sich eine .NET-Installation mit ausschließlich der .NET-10-Runtime; die CI installiert das SDK isoliert. Bei fehlenden nativen Voraussetzungen sind die Fehlermeldungen des DX12-Pfads maßgeblich. Diese Kombination wurde unter Windows 11 Pro (Build 26200) mit AMD Radeon RX 9070 XT, Treiber 32.0.31021.5001, verifiziert.

### Restore, Build und Tests

Aus dem Repository-Stamm in PowerShell:

```powershell
dotnet --info
dotnet tool restore
dotnet restore StrataEngine.slnx --locked-mode
dotnet build StrataEngine.slnx -c Release --no-restore
dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-build --no-restore
```

Der Build übersetzt `Content/PixelScene.fx` über MGCB mit dem Ziel `WindowsDX12` und legt `Content/PixelScene.xnb` sowie `mgruntime.dll` neben der ausführbaren Sandbox ab. Der [Windows-Workflow für v0.4](https://github.com/LiquidPat/StrataEngine/actions/runs/50550508212) hat Restore, Build, XNB-/MGFX-Format, 49 Logiktests, drei CPU-Basisläufe und kontrollierte Fahrzeugmessungen erfolgreich geprüft. Die Prüfergebnisse stehen in [PROGRESS.md](docs/PROGRESS.md).

Für isolierte Core-, Physik-, Welt- und Kameraprüfungen gibt es folgenden grafikunabhängigen Befehl. Die Tests laufen unter Windows ohne Engine-Fenster und verwenden die originale Physikbibliothek und MonoGame-Mathematik.

```powershell
dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release
```

### Fahrzeug-Sandbox (v0.4)

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --vehicles
```

Die Teststrecke hat drei befahrbare Materialien mit eigenen Grip-Koeffizienten (Asphalt 1,0, Schotter 0,55, Eis 0,18). Die vier Räder bestimmen ihr jeweils tatsächlich kontaktiertes Material, Federungslänge und Radlast. Ein 1.100-kg-Fahrzeug mit standardmäßig 150 kg Ladung reagiert auf Lenkung, Antrieb, Bremse und Kollisionen. Bei einem Aufprall verformen gelöste Bepu-Impulse die Karosserie lokal und aktualisieren ihre kollidierenden Boxsegmente. Der Fenstertitel meldet Geschwindigkeit, Masse, Radkontaktmaterialien, maximale Delle und Tick.

| Eingabe | Funktion |
| --- | --- |
| W / S | Gas / Rückwärtsfahrt |
| A / D | Lenken |
| Leertaste | Bremsen |
| R / Tab | Fahrzeug zurücksetzen / Startbelag wechseln |
| P / N | Pause / Einzelschritt |
| Q / E, Pfeile, Mausrad, + / − | Kamera drehen, neigen und zoomen |
| Pos1 / Esc | Kamera zurücksetzen / Beenden |

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --vehicle-check benchmarks/vehicle-check
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-vehicles benchmarks/vehicle-graphics
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --vehicle-baseline benchmarks/vehicle-cpu
.\scripts\run-benchmark.ps1 -Scene vehicles -Vehicles 20 -Warmup 10 -Seconds 60 -Output benchmarks/vehicles
```

Die kontrollierten Fahrzeugprüfungen protokollieren Radkräfte, Radlasten und Kollisionsimpulse in CSV/JSON; die DX12-Probe exportiert Vorher-/Nachher-Bilder mit identischer Prüfkamera und prüft tatsächliche veränderte GPU-Pixel. Der 20-Fahrzeug-Basislauf wiederholt Fahr-, Brems-, Lenk- und Kollisionsereignisse alle 300 Ticks. Festzeit, Reifenabfragen, Körper-/Shape-Zahlen, Verformungen und Mesh-Uploads werden mitgemessen. Die Fahrzeuge laufen in einer eigenen Testphysikszene. Die Reifen sind federnde RayCast-Kontakte, die Karosserie verwendet unterteilte plastisch verformte Geometrie und umhüllende Boxsegmente.

Die drei vollständig aktiven DX12-Fahrzeugmessungen ergaben auf Ryzen 9 5950X / Radeon RX 9070 XT 5.337–5.844 FPS, p95 0,295–0,345 ms bei 960 × 540 Ausgabe, 480 × 270 intern, je 10 s Aufwärmen und 60 s Messung. Je 20 aktiv simulierte Fahrzeuge, 287.920 Reifenabfragen und Kontakte, 1.992 Impulsschäden und 1.152 Shape-Aktualisierungen. Separat gemessene CPU-Ticks mit derselben Last im Mittel 0,358 ms (p99 0,985 ms). Alle Läufe einschließlich zeitweilig inaktiver Fenster sind dokumentiert. Die gemischte 100-Objekte-Gesamtlast folgt später.

### Renderstil-Studie (Zwischenschritt v0.4.1)

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --style-study
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-style benchmarks/style-study
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --style-budget benchmarks/style-budget
```

Auf Nutzerwunsch demonstriert eine eigene handarrangierte Wald- und Werkstattstudie die nächste grafische Ausbaustufe. Die Geometrie ist 3D; beide Renderpfade verwenden die gleiche orthografische Kamera, Renderauflösung und Point-Ausgabe. Der experimentelle Pfad berechnet gerichtet beleuchtete Oberflächen, ortsfeste Gras-/Laub-/Stein- und Pflastermaterialien und Schlagschatten über eine 1.024 × 1.024 Shadow Map. Die Szene verwendet eigene Meshes und die v0.4-Karosserie-/Radgeometrie. Leertaste vergleicht den klassischen und neuen Stil, `L` schaltet die Schatten, `Tab` wechselt zwischen Übersicht und Fahrzeug-Nahansicht, Pfeile drehen/neigen, W/A/S/D verschieben die Kamera, +/− zoomen, Pos1 setzt die Ansicht zurück. Die GPU-Probe exportiert sechs PNGs und testet Schatten, Materialwechsel und exakt reproduzierbare Pixel nach Kamerarückkehr. Der kurze Budgetlauf vergleicht beide Renderpfade an derselben statischen Szene.

Unter Windows 11 / RX 9070 XT erreichte die Renderstudie 6.404 FPS im klassischen und 5.331 FPS im neuen Pfad (p95 0,215 / 0,230 ms, je 15 s Messdauer nach 3 s Aufwärmen). Die GPU-Abnahme des ersten lokalen Prototyps prüft 17.069 durch Lichtverdeckung abgedunkelte Pixel und 38.526 durch Materialmuster veränderte Pixel. Die gestreamte Welt nutzt weiterhin den bisherigen Renderer; Beleuchtung und Schatten großer Regionen erfordern weitere Iterationen.

### Welt-Sandbox (v0.3)

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --world
```

Die authored Demo enthält acht Regionen mit statischen Boxgeometrien und 100 dynamischen Boxen. Der Kameraausschnitt bestimmt die grafisch residenten Regionen. Der Simulationsfokus bestimmt unabhängig davon, welche Körper in der 3 × 3-Nachbarschaft mit 60 Hz vollständiger Bepu-Physik laufen. Entfernte wache Boxen werden in 10-Hz-Intervallen analytisch bewegt, entfernte schlafende Objekte behalten ihren Zustand. Detailkontakte mit Hindernissen und Boxen stehen im vollen Modell zur Verfügung. Die Kamera kann den Fokus verlassen, ohne die Simulation anzuhalten. Der Fenstertitel meldet Kamera- und Fokusregion, Tick, Aktivitäts- und Sichtbarkeitszahlen.

| Eingabe | Funktion in der Welt-Sandbox |
| --- | --- |
| W / A / S / D | Kamerapan auf der horizontalen Weltebene |
| F | Vollsimulationsfokus auf aktuelle Kameraregion setzen |
| Tab | Nächste authored Region mit Kamera und Fokus besuchen |
| Pos1 / Home | Kamera am Simulationsfokus zentrieren |
| R | Welt mit den authored Startzuständen zurücksetzen |
| Q / E und Pfeile | Optionale Drehung / Neigung wie in der Boxenszene |
| Mausrad oder + / − | Zoom 0,125–8 |
| Leertaste / N / Esc | Pause, Einzelschritt, Beenden |

Die Inhalte liegen unter [World](src/Strata.Sandbox/World). Jede `regions/<x>_<z>.json` definiert Name, Bodenfarbe (`#RRGGBB`) und ein `statics`-Array (Position, Größe, Farbe). Die lokalen X/Z-Koordinaten nehmen Werte von 0 bis 32 an, statische Boxen liegen vollständig in ihrer Region und oberhalb der Bodenebene. Einträge in `objects.json` benötigen eine eindeutige ID, `regionX`, `regionZ`, lokale Position und Farbe. `velocity` ist optional. Ein individueller authored Ordner kann über `--world <Verzeichnis>` geöffnet werden. Neue Regionsdateien werden beim nächsten Start automatisch indexiert. Die weit entfernte Region (312,312) testet lokale Ursprünge um 10.000 Welteinheiten. Die Datei enthält keine flächendeckende 10 × 10 km Welt.

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-world benchmarks/world-check
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --world-baseline benchmarks/world-cpu
.\scripts\run-benchmark.ps1 -Scene world -Warmup 10 -Seconds 60 -Output benchmarks/world
```

Der GPU-Welttest prüft normale Weltbedienung über die gepufferten Handler, gleiche Objektzustände bei sichtbarer und entfernter Kamera, getrennte Residency, Rückkehr zur vorherigen Region und identische GPU-Pixel beim Wechsel des lokalen Ursprungs am entfernten Prüfort. Die Weltkamera passt ihre Tiefenreichweite dem sichtbaren Höhenbereich (−2 bis 48 Welteinheiten) an, damit Straßen und Objekte beim weiten Zoom und flachen Blick am nahen und fernen Bildrand sichtbar bleiben. Die Probe reproduziert die frühere Tiefenbegrenzung und prüft die Korrektur. Sie exportiert neun Bilder einschließlich Vorher-/Nachher-Ansichten der authored Testwelt. Der CPU-Basislauf verwendet denselben festen Spiel-Fokuswechsel und dieselben geskripteten Ereignisse wie der Weltbenchmark. CSV/JSON enthalten die Regions-, Aktivitäts-, Zustandsübergangs- und Streamingzahlen sowie Zeitmessungen. Die Weltbenchmark-Kamera wird unabhängig von der Simulation bewegt. Die Legacy-Boxenszene bleibt als Vergleichsbenchmark verfügbar.

Die drei v0.3-Weltläufe auf Ryzen 9 5950X / Radeon RX 9070 XT mit 100 einfachen Originalobjekten, 960 × 540 Ausgabe, 480 × 270 intern, 10 s Aufwärmen und je 60 s Messdauer lieferten 6.883–7.108 FPS bei p95 0,231–0,253 ms. Jeder Lauf umfasst 11 Fokuswechsel, 363 Körperübergänge und 2 echte Regionsübertritte. Höchstens 49 vollständige Physikkörper, 52 reduzierte Objekte und 7 sichtseitig geladene Regionen wurden beobachtet. Keine überlasteten Updates und keine inaktiven Fensterframes. Im zweiten Lauf lagen drei längere Frameintervalle bis 88,846 ms vor, der Festzeittakt blieb vollständig erhalten. Die separaten GPU-Zeiten wurden nicht gemessen. Alle Details einschließlich des festen 100-Boxen-Vergleichslaufs und der früheren Messungen stehen in [PROGRESS.md](docs/PROGRESS.md).

### Start und Bedienung der Boxen-Testszene

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build
```

Die Sandbox zeigt eine orthografische 3D-Szene aus 24 fallenden, kollidierenden Boxen (mit `-- --bodies 100` bis zu 100) und einer statischen Bodenbox. Die Simulation läuft mit 60 Hz und maximal acht Nachholschritten pro Update. Rückstand und Tickzahl stehen im Fenstertitel. Der Renderer zeichnet in ein 480 × 270 Render-Target mit Tiefenpuffer, quantisiert die Farben im eigenen SM6-HLSL-Effekt und skaliert per Point-Sampling. Die Ausgabe verwendet ganzzahlige Vergrößerung mit schwarzen Rändern, unterhalb der internen Auflösung eine proportionale Verkleinerung.

| Eingabe | Funktion |
| --- | --- |
| Leertaste | Pause / Fortsetzen |
| N | Einzelschritt (während Pause) |
| R | Box-Szene zurücksetzen |
| Mausrad oder + / − | Zoom 0,125 bis 8 |
| W / A / S / D | Kamera in der Bildebene verschieben (auch gehalten) |
| Q | Horizontale Drehung freigeben / festen Winkel wiederherstellen |
| E | Neigung freigeben / festen Winkel wiederherstellen |
| ← / → | Horizontal drehen, wenn Q aktiv ist (auch gehalten) |
| ↑ / ↓ | Neigung 10–75° ändern, wenn E aktiv ist (auch gehalten) |
| Pos1 / Home | Kamera zurücksetzen (Zoom 1, feste Winkel, Startposition) |
| Esc | Beenden |

Die Kamera startet mit festen Winkeln (Yaw 38,29°, Pitch 24,82°). Die orthografische Bildhöhe beträgt 13 / Zoom Welteinheiten, also 104 bis 1,625. `CameraSettings` erlaubt abweichende Zoom- und Neigungsgrenzen. Bei fester Orientierung und festem Zoom wird die Ansicht in der Bildebene auf das interne Pixelraster gerundet. Die ungerundete Zielposition bleibt dabei erhalten. Drehung und Zoom verändern die Projektion kontinuierlich und können die Geometrie auf neue Pixel abbilden.

### Windows-11-Grafikprüfung

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-renderer
```

Beim Start werden tatsächliche Backend-Kennung, Geräte-/Adapter-/Queue-Verfügbarkeit und Adaptername von MonoGame protokolliert. Erwartet werden `Backend=DirectX12`, `device=True`, `physicalDevice=True`, `queue=True` und ein Hardwareadapter. Der native Pfad wird geprüft, bevor der Effekt geladen wird. Der automatische Grafiktest verwendet denselben Renderer und den gleichen Effekt wie die Szene. Er zeichnet zwei überlappende Boxen in absichtlich ungünstiger Reihenfolge und liest das Ergebnis aus dem Render-Target und Backbuffer aus. Drei erfolgreiche Durchläufe bei 960 × 540, 720 × 405 und 384 × 216 belegen Tiefentest, HLSL-Farben, ganzzahlige Vergrößerung mit Rändern sowie Point-Verkleinerung. Der Test ist auf dem Windows-11-Rechner mit Hardware-GPU durchzuführen.

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-camera benchmarks/camera
```

Der Kameratest vergleicht interne GPU-Pixel nach einer Verschiebung um einen Viertelpixel und einen ganzen Pixel auf beiden Achsen, prüft sichtbare Geometrie in 16 Kombinationen aus Zoom-, Neigungs- und Drehgrenzen und exportiert sechs PNG-Referenzansichten (fest, nah, fern, gedreht, steil, flach). Alle `PASS`-Meldungen und Exitcode 0 belegen die automatisierten Prüfungen. Die PNGs dienen der ergänzenden Sichtprüfung.

Der folgende Kontrolltest führt Pause, Einzelschritt, Reset, Zoom, Drehung, Neigung, Kameraverschiebung und Fortsetzung im laufenden DX12-Host über dieselben gepufferten Eingabe-Handler aus und prüft feste Ticks sowie ruhende Boxen am Boden:

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-controls
```

Der Kontrolltest erzeugt kurze sowie gehaltene und losgelassene Eingabeereignisse programmgesteuert und bestätigt sechs Prüfungen bei Exitcode 0. Die Ergebnisdaten, Windows-Version, GPU und Treiber werden in [PROGRESS.md](docs/PROGRESS.md) festgehalten.

### Basisbenchmark (Release)

```powershell
.\scripts\run-benchmark.ps1 -Bodies 100 -Warmup 10 -Seconds 60
.\scripts\run-benchmark.ps1 -Bodies 100 -Warmup 10 -Seconds 60 -Camera sweep
```

Das Skript prüft Windows 11 und das SDK, führt den Release-Build aus und startet den Benchmark in einem 960 × 540 Fenster (480 × 270 intern, VSync deaktiviert). Nach 10 s Aufwärmen beginnen Szene und Zeitsteuerung von vorn. Die Messung dauert mindestens 60 s. Ein fester Aufbau von bis zu 5 × 5 Spalten mit bis zu vier Boxebenen wird alle 300 Simulations-Ticks erneuert. Der Standardmodus `fixed` verwendet Zoom 1 und feste Winkel. `sweep` durchläuft alle 900 Ticks (15 s) den vollständigen Zoombereich und die Neigungsgrenzen mit einer vollen horizontalen Drehung. Für Vergleichsläufe das Fenster im Vordergrund lassen. Auflösung, Anzahl, Kamerawerte und Zeiten im Bericht überprüfen. Das Skript schreibt pro Lauf in einen eigenen Unterordner von `benchmarks/`:

- `environment.json` mit Commit/Arbeitsbaum, SDK, Betriebssystem, CPU, GPU/Treiber, RAM und Energieprofil.
- CSV mit Frameintervallen, Update-, Simulations- und Draw-Zeiten (CPU-seitige verstrichene Zeit), Ticks und Rückstand, Überlastzähler, Körper-/Shape-Zahlen, Reset-Zähler und Zoom, Yaw, Pitch je Frame.
- JSON mit Durchschnitts-FPS aus gesamter Framezeit, p50/p95/p99 und schlechtester Framezeit, Subsystem-Mittelwerten, Wach-/Schlafzahlen, Allokationen, GC, Prozessspeicher und beobachteten Kamerawertebereichen. GPU-Zeit ist als nicht gemessen erfasst. Draw-Zeit beinhaltet kein Present. Frameintervalle erfassen auch Present und Scheduling.

Für eine zusätzliche CPU-Messung mit derselben Szene, 300 Aufwärm-Ticks und 3.000 gemessenen Ticks (50 s Simulationszeit) steht auf Windows folgender Befehl bereit. Dieser führt auf dem Windows-CI-Runner den Physikanteil aus und schreibt CSV und JSON mit Takt-, Aktivitäts- und Simulationszeiten. GPU- und Framezeiten fehlen bei diesem CPU-Lauf.

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --physics-baseline benchmarks/physics
```

Dieser einfache Boxenlauf bildet die frühe Messgrundlage ab. Die spätere gemischte 100-Objekte-Last und die Ziele 60/30 FPS bleiben erst mit dem vollständigen Szenario und bestätigter Referenzhardware abnahmefähig.

Die v0.1-Windows-11-Basisläufe ergaben 3.048–3.103 FPS. Bei v0.2 wurden mit identischer Hardware (Ryzen 9 5950X / Radeon RX 9070 XT), 100 Boxen, 10 s Aufwärmen, 60 s Messdauer, 960 × 540 Ausgabe, 480 × 270 intern und Immediate Present ein fester Referenzlauf mit 3.118 FPS und drei stabile Sweep-Läufe mit 3.087–3.120 FPS gemessen. Diese vier Läufe hatten keine überlasteten Updates. Ein zusätzlicher Sweep enthielt lange Frameintervalle bis 998,729 ms und 19 überlastete Updates, deren Rückstand wieder auf unter einen Simulationstick abgebaut wurde. Der Ausreißer ist mit allen Rohdaten dokumentiert. GPU-Zeit wurde nicht separat gemessen. Ausführliche Messwerte und die unabhängige Prüfung aller fünf Läufe stehen in [PROGRESS.md](docs/PROGRESS.md).

Die Annahmen **10 × 10 km**, **20 Fahrzeuge / 10 Bäume / 70 sonstige Objekte** und **persistente Schäden am Originalobjekt** sind noch zu bestätigen; Details in DECISIONS.md. Eine Projektlizenz wurde noch nicht festgelegt.
