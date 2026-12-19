# Strata Engine

Strata Engine wird eine eigenständige, wiederverwendbare **3D-Simulationsengine mit stilisierter Pixel-Art-Darstellung**. Sie verbindet eine von Hand gestaltete, erweiterbare große Welt mit Physik, prozeduralen Fahrzeugverformungen und zerstörbaren Bäumen und Objekten. Rendering, Simulation, Editor und anwendungsspezifische Logik bleiben getrennt.

**Stand: 19. Dezember 2026 — v0.1 abgenommen.** Core, Bepu-Adapter, Windows-Sandbox, DX12-Renderer, Test- und Benchmarkcode sind implementiert. Windows-11-Release-Build, zehn Logiktests, beide DX12/HLSL-Readback-Prüfungen, Sandbox-Sicht- und Kontrolltest sowie drei grafische 100-Boxen-Basisläufe sind erfolgreich nachgewiesen. Die weiterführenden Funktionen im Zielbild sind geplante Meilensteine.

## Plattform und Technologie

| Bereich | Vorgabe |
| --- | --- |
| Zielplattform | Windows 11 zuerst |
| macOS | Ausgeschlossen; auch kein macOS-Editor |
| Linux | Optional später, außerhalb des aktuellen Umfangs |
| Sprache / Laufzeit | C# / .NET 10 LTS; SDK 10.0.405 |
| Grafikframework | MonoGame Native 3.8.6.1 |
| Grafik-Backend | DirectX 12 (WindowsDX12), für v0.1 auf Windows 11 mit Hardware-GPU verifiziert |
| Shader | HLSL |
| Physik | BepuPhysics 2.4.0 |
| Eigene Systeme | Renderer, prozedurale Zerstörung, Engine-Editor |
| Erweiterbarkeit | Modding vorgesehen, kein Multiplayer |

MonoGame führt ein eigenes WindowsDX12-Ziel und entsprechende Pakete. Konkrete Quellen, Paketversionen und der erfolgreiche Windows-11-Laufzeitnachweis stehen in [DECISIONS.md](docs/DECISIONS.md).

## Zielbild

- Handgebaute große Welt mit Streaming und Simulation außerhalb des Bildausschnitts.
- Dynamisches Wetter, Jahreszeiten und Tag-Nacht-Wechsel.
- Weitreichender Zoom sowie optional zuschaltbare Kameradrehung und Neigung.
- Fahrzeuge mit Gewicht, Reifengrip und prozeduraler Biegung; zerstörbare Bäume und geeignete Objekte.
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

## Entwicklung und v0.1-Abnahme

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

Der Build übersetzt `Content/PixelScene.fx` über MGCB mit dem Ziel `WindowsDX12` und legt `Content/PixelScene.xnb` sowie `mgruntime.dll` neben der ausführbaren Sandbox ab. Der [abschließende Windows-Workflow](https://github.com/LiquidPat/StrataEngine/actions/runs/50540439472) hat Restore, Build, XNB-/MGFX-Format, Logiktests und CPU-Basislauf erfolgreich geprüft. Der frische Windows-11-Zielcheckout und die GPU-Abnahme wurden ebenfalls erfolgreich ausgeführt. Die Prüfergebnisse stehen in [PROGRESS.md](docs/PROGRESS.md).

Für isolierte Core-/Physikprüfungen gibt es folgenden grafikunabhängigen Befehl. Die Tests laufen ohne Engine-Fenster und verwenden die originale Physikbibliothek.

```powershell
dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release
```

### Start und Bedienung

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build
```

Die Sandbox zeigt eine orthografische 3D-Szene aus 24 fallenden, kollidierenden Boxen (mit `-- --bodies 100` bis zu 100) und einer statischen Bodenbox. Die Simulation läuft mit 60 Hz und maximal acht Nachholschritten pro Update. Rückstand und Tickzahl stehen im Fenstertitel. Der Renderer zeichnet in ein 480 × 270 Render-Target mit Tiefenpuffer, quantisiert die Farben im eigenen SM6-HLSL-Effekt und skaliert per Point-Sampling. Die Ausgabe verwendet ganzzahlige Vergrößerung mit schwarzen Rändern, unterhalb der internen Auflösung eine proportionale Verkleinerung.

| Eingabe | Funktion |
| --- | --- |
| Leertaste | Pause / Fortsetzen |
| N | Einzelschritt (während Pause) |
| R | Box-Szene zurücksetzen |
| Mausrad oder + / − | Grundzoom 0,7 bis 2,5 |
| Esc | Beenden |

### Windows-11-Grafikprüfung

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-renderer
```

Beim Start werden tatsächliche Backend-Kennung, Geräte-/Adapter-/Queue-Verfügbarkeit und Adaptername von MonoGame protokolliert. Erwartet werden `Backend=DirectX12`, `device=True`, `physicalDevice=True`, `queue=True` und ein Hardwareadapter. Der native Pfad wird geprüft, bevor der Effekt geladen wird. Der automatische Grafiktest verwendet denselben Renderer und den gleichen Effekt wie die Szene. Er zeichnet zwei überlappende Boxen in absichtlich ungünstiger Reihenfolge und liest das Ergebnis aus dem Render-Target aus. Erwartet werden die quantisierten HLSL-Farben für nahe und entfernte Box, anschließend pixelgenaues Point-Upscaling einschließlich schwarzer Ränder. Der zweite Durchlauf prüft den Wechsel von 960 × 540 auf 720 × 405. Erfolg wird erst bei zwei `PASS`-Meldungen und Exitcode 0 gewertet. Der Test ist auf dem Windows-11-Rechner mit Hardware-GPU durchzuführen.

Zusätzlich die normale Szene starten, ruhende Stapel und Bodenkontakt, Zoom in beide Richtungen und manuelle Fenstergrößenwechsel beobachten. Der folgende Kontrolltest führt Pause, Einzelschritt, Reset, Zoom und Fortsetzung im laufenden DX12-Host über dieselben gepufferten Eingabe-Handler aus und prüft feste Ticks sowie ruhende Boxen am Boden:

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-controls
```

Der Kontrolltest erzeugt kurze Eingabeereignisse programmgesteuert und bestätigt fünf Prüfungen bei Exitcode 0. Die manuelle Bedienprüfung und die Ergebnisdaten, Windows-Version, GPU und Treiber werden in [PROGRESS.md](docs/PROGRESS.md) festgehalten.

### Basisbenchmark (Release)

```powershell
.\scripts\run-benchmark.ps1 -Bodies 100 -Warmup 10 -Seconds 60
```

Das Skript prüft Windows 11 und das SDK, führt den Release-Build aus und startet den Benchmark in einem 960 × 540 Fenster (480 × 270 intern, VSync deaktiviert). Nach 10 s Aufwärmen beginnen Szene und Zeitsteuerung von vorn. Die Messung dauert mindestens 60 s; ein fester Aufbau von bis zu 5 × 5 Spalten mit bis zu vier Boxebenen wird alle 300 Simulations-Ticks erneuert. Für Vergleichsläufe das Fenster im Vordergrund lassen; drei Wiederholungen mit passenden Bedingungen sind sinnvoll. Auflösung, Anzahl und Zeiten im Bericht überprüfen. Das Skript schreibt pro Lauf in einen eigenen Unterordner von `benchmarks/`:

- `environment.json` mit Commit/Arbeitsbaum, SDK, Betriebssystem, CPU, GPU/Treiber, RAM und Energieprofil.
- CSV mit Frameintervallen, Update-, Simulations- und Draw-Zeiten (CPU-seitige verstrichene Zeit), Ticks und Rückstand, Überlastzähler, Körper-/Shape-Zahlen und Reset-Zähler.
- JSON mit Durchschnitts-FPS aus gesamter Framezeit, p50/p95/p99 und schlechtester Framezeit, Subsystem-Mittelwerten, Wach-/Schlafzahlen, Allokationen, GC und Prozessspeicher. GPU-Zeit ist ausdrücklich als nicht gemessen erfasst. Draw-Zeit beinhaltet kein Present; Frameintervalle erfassen auch Present und Scheduling.

Für eine zusätzliche CPU-Messung mit derselben Szene, 300 Aufwärm-Ticks und 3.000 gemessenen Ticks (50 s Simulationszeit) steht auf Windows folgender Befehl bereit. Dieser führt auf dem Windows-CI-Runner den Physikanteil aus und schreibt CSV und JSON mit Takt-, Aktivitäts- und Simulationszeiten. GPU- und Framezeiten fehlen bei diesem CPU-Lauf.

```powershell
dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --physics-baseline benchmarks/physics
```

Dieser einfache Boxenlauf bildet v0.1 ab. Die spätere gemischte 100-Objekte-Last und die Ziele 60/30 FPS bleiben erst mit dem vollständigen Szenario und bestätigter Referenzhardware abnahmefähig.

Die drei Windows-11-Abnahmeläufe vom 19. Dezember 2026 mit je 100 Boxen, 10 s Aufwärmen und 60 s Messdauer sind erfolgreich. Die gemessenen CPU-seitigen Frameintervalle bei 960 × 540 Ausgabe, 480 × 270 intern und Immediate Present ergaben 3.048–3.103 FPS, p95 0,594–0,605 ms und 0 überlastete Updates. GPU-Zeit wurde nicht gemessen. Ausführliche Messwerte und die Rohdatenprüfung stehen in [PROGRESS.md](docs/PROGRESS.md).

Die Annahmen **10 × 10 km**, **20 Fahrzeuge / 10 Bäume / 70 sonstige Objekte** und **persistente Schäden am Originalobjekt** sind noch zu bestätigen; Details in DECISIONS.md. Eine Projektlizenz wurde noch nicht festgelegt.
