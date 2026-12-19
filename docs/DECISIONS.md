# Entscheidungen, Annahmen und technische Nachweise

Stand: 2026-12-19. Ein Eintrag „fest“ beschreibt eine Nutzervorgabe; er beweist keine Implementierung. „Belegt“ bezieht sich auf den ausdrücklich genannten technischen Befund. Änderungen behalten ihre Historie und begründen, welche frühere Entscheidung sie ersetzen.

## Festgelegte Entscheidungen

| ID | Status | Entscheidung | Konsequenz |
| --- | --- | --- | --- |
| D-001 | Fest | Eigenständige, wiederverwendbare 3D-Simulationsengine mit Pixel-Art-Stil | Sandbox als Verbraucher. Der Nutzer bestätigte bei v0.3 die Unabhängigkeit vom früheren RPG-Pixel-Spiel. |
| D-002 | Fest | Windows 11 zuerst; kein macOS; Linux höchstens später | Arbeitsrechner und Produktplattform trennen; keine macOS-Runtime, kein macOS-Editor oder Metal-/DesktopGL-Port für diesen Zweck |
| D-003 | Fest | C#/.NET, MonoGame, HLSL, BepuPhysics 2 | Konkrete kompatible Versionen prüfen und pinnen; nicht eigenmächtig durch andere Technologien ersetzen |
| D-004 | Fest; v0.2 verifiziert | DirectX 12 als Grafik-Backend | Reales WindowsDX12-Backend, HLSL und Render-Readback nachgewiesen |
| D-005 | Fest | Eigener Renderer, eigene prozedurale Zerstörung, eigener Engine-Editor | Bibliotheken liefern Grundlagen; Strata besitzt die anwendungsspezifischen Systeme |
| D-006 | Fest | Große handgebaute und erweiterbare Welt, Simulation außerhalb des Bildes | Regions-/Aktivitätsverwaltung planen; Sichtbarkeit nicht mit Simulationsrelevanz gleichsetzen |
| D-007 | Fest | Dynamisches Wetter, Jahreszeiten, Tag/Nacht; weiter Zoom und optionale Rotation/Neigung | Kamerafunktionen v0.2 mit D-017-Arbeitsparametern; Umweltfunktionen in späteren Phasen |
| D-008 | Fest | Fahrzeugbiegung, Reifengrip/Gewicht, zerstörbare Bäume/Objekte, Hitze/Feuer, kurzlebige Trümmer | Eigene Systeme auf Bepu-Grundlage; kein fertiges Verformungssystem voraussetzen |
| D-009 | Fest | Keine Terrain- oder Gebäudezerstörung | Keine deformierbare Landschaft oder strukturelle Gebäudezerlegung implementieren |
| D-010 | Fest | Modding vorgesehen, kein Multiplayer | Erweiterungspunkte später definieren; keine vorsorgliche Netzwerkarchitektur |
| D-011 | Fest; Messbedingungen offen | 100 gemischt aktive Objekte, Ziel 60 FPS, Mindestziel 30 FPS, Benchmark | Reproduzierbare Last und ehrliche Messdaten; keine Leistungsgarantie ohne Referenzbedingungen |

Windows 10 war nur in einer früheren Assistentenantwort als optional erwähnt. Der aktuelle Auftrag setzt Windows 11 zuerst; Windows 10 wird nicht als zusätzliche zugesagte Plattform übernommen. Frühere Vorschläge für macOS oder DesktopGL sind durch die ausdrückliche Korrektur des Nutzers aufgehoben. Konsolen und Mobilgeräte gehören nicht zum Produktumfang.

## Initiale Backend-Prüfung — 2026-12-19

### Tatsächlich belegt

- Der offizielle MonoGame-Beitrag zu [Version 3.8.5](https://monogame.net/blog/2026-07-15-3.8.5-release-2026/) führt WindowsDX12 als eigenes Ziel ein und nennt `MonoGame.Framework.Native`, `MonoGame.Runtime.Windows.DX12` sowie `MonoGamePlatform=WindowsDX12`.
- Die offizielle [GraphicsBackend-Referenz](https://docs.monogame.net/api/MonoGame.Framework.Utilities.GraphicsBackend.html) unterscheidet `DirectX` (DX11) und `DirectX12`. Der Name WindowsDX allein belegt folglich kein DX12.
- Die GitHub-Release-Abfrage meldete [v3.8.6.1 vom 2026-11-04](https://github.com/MonoGame/MonoGame/releases/tag/v3.8.6.1) als neueste stabile Veröffentlichung. Die dortigen Hinweise umfassen weitere DX12-Korrekturen. Dies ist ein datierter Recherchebefund, keine dauerhafte Versionsgarantie.
- Die offiziellen NuGet-Indizes für [MonoGame.Framework.Native](https://api.nuget.org/v3-flatcontainer/monogame.framework.native/index.json) und [MonoGame.Runtime.Windows.DX12](https://api.nuget.org/v3-flatcontainer/monogame.runtime.windows.dx12/index.json) wurden abgerufen; beide listen die stabile Version `3.8.6.1`. Die [Native-Paketseite](https://www.nuget.org/packages/MonoGame.Framework.Native/3.8.6.1) bestätigt den Paketstand. Der Abruf der DX12-Webseite über das Recherchewerkzeug scheiterte; der direkte offizielle Paketindex war erfolgreich.
- Die allgemeine [Plattformübersicht](https://docs.monogame.net/articles/getting_started/platforms.html) enthält noch eine ältere Ankündigung zu DX12. Für den Verfügbarkeitsbefund wurden deshalb die konkreteren Release-, API- und Paketnachweise herangezogen.

**Ergebnis:** Ein offizieller MonoGame-DX12-Pfad und veröffentlichte Pakete sind verfügbar. Die Aussage „MonoGame bietet nur DX11“ wäre nach diesen Quellen falsch. `3.8.6.1` ist ein geprüfter Paketkandidat, noch keine installierte oder für Strata validierte Abhängigkeit.

### Ursprüngliche Abnahmeschritte für v0.1

1. Konkrete .NET-SDK-, MonoGame-/Content-Tool- und Bepu-Versionen gemeinsam wiederherstellen und bauen. Der Windows-CI-Nachweis steht im neuen Prüfabschnitt unten.
2. Unter Windows 11 native Laufzeit und erforderliche Komponenten prüfen; keine Voraussetzungen des alten WindowsDX-Pfads ungeprüft auf WindowsDX12 übertragen.
3. Ein eigenes HLSL-Programm für WindowsDX12 bauen und sichtbar nutzen; Shaderprofile und erforderliche Compiler anhand der ausgewählten Toolchain prüfen.
4. Tatsächliches Laufzeit-Backend belegen, 3D-Tiefentest, Pixel-Render-Target, Skalierung und Größenwechsel testen.
5. Beobachtungen mit Hardware, Treiber, Versionen, Befehlen und Fehlern dokumentieren. GPU-Funktion und Leistung sind separat zu prüfen.

Bei der initialen Dokumentation wurde auf dem Mac-Arbeitsrechner kein Windows-Grafiktest durchgeführt. `dotnet --info` scheiterte, weil `dotnet` nicht installiert bzw. nicht im Suchpfad verfügbar war. Es wurden keine SDKs, Pakete oder Ersatzbackends installiert. **Strata-DX12-Integration: UNVERIFIZIERT.** Das blockiert nicht die Dokumentation, aber einen Abschluss von v0.1 ohne nachgeholten Nachweis.

### BepuPhysics- und .NET-Befund

Das [offizielle BepuPhysics-Repository](https://github.com/bepu/bepuphysics2) beschreibt eine C#-Starrkörperbibliothek; dessen aktueller Quellstand nennt .NET 8. Das stabile [NuGet-Paket BepuPhysics 2.4.0](https://www.nuget.org/packages/BepuPhysics/2.4.0) zielt hingegen auf .NET 6 und verweist auf BepuUtilities. Quellstand und veröffentlichter Paketstand dürfen nicht verwechselt werden. Für v0.1 sind die konkrete stabile 2.x-Version, das unterstützte SDK und die Integration gemeinsam zu prüfen; keine Vorabversion ohne begründete Entscheidung übernehmen. Diese Bibliotheksbefunde belegen keine Strata-Fahrzeug- oder Verformungsfunktion.

## Unbestätigte Annahmen

| ID | Annahme | Status und Umgang |
| --- | --- | --- |
| A-001 | Planungswelt von 10 × 10 km | Unbestätigt. Dient als späteres Testszenario, nicht als feste Kartengröße oder Obergrenze. Vor Großwelt-/Präzisionsabnahme klären. |
| A-002 | Benchmark: 20 Fahrzeuge / 10 Bäume / 70 sonstige Objekte | Unbestätigte Auslegung der 20/10/70-Aufteilung. 100 gemischt aktive Originalobjekte sind fest; Kategorien, Verhältnis und Szenario vor vollständigem Benchmark bestätigen. |
| A-003 | Schäden am Originalobjekt überleben Entladen/Laden und Speichern/Laden | Unbestätigt. Kurzlebige Trümmer sind fest vorgesehen; daraus folgt keine bereits zugesagte dauerhafte Schadensspeicherung. Vor Implementierung des Speichervertrags klären. |
| A-004 | Orthografische Startkamera für v0.1 und v0.2 | Technische Arbeitsentscheidung D-017, keine endgültige Projektionsentscheidung für die Großwelt. Weiter Zoom und Rotation/Neigung für v0.2 geprüft. |
| A-005 | Simulation zunächst mit 60 Hz | Technischer Arbeitsvorschlag. Konfigurierbar machen und Stabilität/Überlast messen; keine gesicherte Leistungsannahme. |
| A-006 | Benchmark-Protokoll aus REQUIREMENTS.md: Referenzauflösungen, 10 s Aufwärmen, 3 × 60 s und konkrete Mindestwertauswertung | Technischer Vorschlag. Hardware und Abnahmeregeln sind noch nicht bestätigt; bis dahin keine endgültige 60/30-FPS-Erfüllung behaupten. |

Routineentscheidungen innerhalb des aktuellen Meilensteins dürfen begründet getroffen werden. Annahmen mit Folgen für Produktumfang, dauerhafte Datenformate oder verbindliche Leistungsabnahme werden vor der abhängigen Arbeit geklärt. Sie verhindern nicht die unabhängige v0.1-Grundlage.

## Offene Entscheidungen und Risiken

| Punkt | Wann benötigt | Nächster Nachweis |
| --- | --- | --- |
| Unterstütztes .NET SDK, Architektur/RID und genaue Paket-/Content-Versionen | v0.1 | Windows-Restore/Build und Laufzeitprüfung; keine Versionsnummer nur aus Erinnerung wählen |
| Zugang zu Windows 11 mit DX12-fähiger GPU | v0.1-Abnahme, erledigt | Hardware und tatsächlicher Funktionstest in PROGRESS.md protokolliert |
| Fenster-/Content-/Shader-Besonderheiten des nativen Backends | v0.1 | Minimalversuch vor Ausbau des Renderers |
| Kameraparameter und Pixelstabilität | v0.2, erledigt | D-017, Nah-/Fernansicht, GPU-Readback, Eingabe- und Benchmarkprüfungen in PROGRESS.md |
| Licht-, Schatten- und LOD-Parameter | Mit späteren repräsentativen Weltinhalten | Geometrie-/Material- und Sichtweitenbudgets messen |
| Regionsgröße, Koordinatenpräzision, Offscreen-Näherungen | v0.3 | D-020 bis D-022, Positions- und Zustandsübergangstests; Kosten messen |
| Verformungsalgorithmus und Kollisionsapproximation | v0.4 | Kontakt-/Impulsprototyp, Stabilität und Zeitbudget |
| Materialmodell, Feuer- und Trümmerbudgets | v0.5 | Wiederholte Stresszyklen einschließlich Bereinigung |
| Editor-Toolkit und Mod-Format/-Sprache | v0.7/v0.8 | Anforderungen und Alternativen vor Abhängigkeitsentscheidung |
| Referenzhardware und Messauswertung | Vor verbindlicher Leistungsabnahme | A-002/A-006 bestätigen und reproduzierbar festhalten |
| Projektlizenz | Vor einer lizenzpflichtigen Weitergabe/Übernahme klären | Nutzerentscheidung; aktuell keine Lizenz zugesagt |
| Frühere Datei Engine_Konzept_v0.1.md | Falls später zugänglich | Anforderungen vergleichen und Abweichungen dokumentieren |

## Änderungshistorie

- **2026-12-19:** Anforderungen aus aktuellem Auftrag und zugänglichem Gespräch konsolidiert. Expliziten Ausschluss von macOS übernommen; ältere gegenteilige Assistentenvorschläge nicht übernommen. Fehlende Originalkonzeptdatei offengelegt. DX12-Verfügbarkeit mit offiziellen Quellen und Paketindizes belegt; Integration bleibt offen. Annahmen A-001 bis A-006 und initiale Roadmap erfasst.

## Toolchain für v0.1 — 2026-12-19

- **D-012 (gewählt):** .NET 10 LTS, SDK `10.0.405` (Runtime 10.0.16), `net10.0` für Core/Physik/Tests, `net10.0-windows` und `win-x64` für die Sandbox. SDK-Rollforward deaktiviert. Microsoft führt [.NET 10 als unterstützt](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) und den [SDK-Stand](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) vom 8. Dezember 2026. x64 ist die erste Abnahmekonfiguration, passend zum Runtime-Paket. Die temporäre SDK-Installation auf dem Arbeits-Mac dient isolierten Tests.
- **D-013 (gewählt):** [MonoGame 3.8.6.1](https://github.com/MonoGame/MonoGame/releases/tag/v3.8.6.1) mit `MonoGame.Framework.Native` (.NET Standard 2.1), `MonoGame.Runtime.Windows.DX12` (native DLLs für win-x64/win-arm64), `MonoGame.Content.Builder.Task` und [dotnet-mgcb](https://www.nuget.org/packages/dotnet-mgcb/3.8.6.1) jeweils exakt 3.8.6.1. MGCB zielt auf net8.0, erlaubt laut ausgelieferter `mgcb.runtimeconfig.json` Major-Rollforward auf den installierten .NET-10-Runtime; die CI installiert das gepinnte SDK in einem separaten Verzeichnis. Der [Compiler im Release-Quellstand](https://github.com/MonoGame/MonoGame/blob/v3.8.6.1/Tools/MonoGame.Effect.Compiler/Effect/ShaderProfile.DirectX12.cs) verlangt `vs_6_0`/`ps_6_0`; [Content Pipeline](https://github.com/MonoGame/MonoGame/blob/v3.8.6.1/MonoGame.Framework.Content.Pipeline/MonoGame.Framework.Content.Pipeline.csproj) bindet `MonoGame.Tool.Dxc` 1.9.2607.1 ein. DXC wird vom gepinnten Tool mitgeliefert. Kein separates SDK zum Shaderkompilieren angenommen.
- **D-014 (gewählt):** [BepuPhysics 2.4.0](https://www.nuget.org/packages/BepuPhysics/2.4.0) (net6.0; BepuUtilities 2.4.0 transitiv). Die nächste 2.5-Version ist laut Paketindex noch Beta. Tests mit xUnit 2.9.3, Runner 3.1.5, Microsoft.NET.Test.Sdk 18.13.0, alle stabil und zentral fixiert. Lockfiles halten transitive Paketauflösungen fest. Paket-Restore, isolierte Tests und Windows-CI sind erfolgreich ausgeführt worden.
- **DX12-Nachweis:** [GraphicsDevice.GetNativeHandles](https://github.com/MonoGame/MonoGame/blob/v3.8.6.1/MonoGame.Framework/Platform/Native/GraphicsDevice.Native.cs#L637) ruft die native API auf; [MGG_DX12.cpp](https://github.com/MonoGame/MonoGame/blob/v3.8.6.1/native/monogame/directx12/MGG_DX12.cpp#L2492) meldet `DirectX12`, `IDXGIAdapter1`, `ID3D12Device` und `ID3D12CommandQueue`. `Instance` ist dort für DX12 null. Die Sandbox prüft diese Angaben beim Start und bricht bei Abweichung ab. Windows-11-Nachweis steht aus.

- **D-015 (v0.1-Arbeitsparameter, A-004/A-005):** 60 Hz, maximal acht Schritte pro Update und erhaltene Simulationsschuld; orthografische Kamera mit Zoom 0,7–2,5; 480 × 270 intern, initial 960 × 540 im Fenster, PointClamp mit ganzzahligen Vergrößerungsstufen. 1 m große Boxen (1 kg), statischer Boden 24 × 1 × 24 m, Gravitation 9,81 m/s², 8 Solveriterationen/1 Substep. Diese Parameter dienen der Testszene.
- **D-016 (Basislauf):** 1–100 einfache Boxen in einem festen, je nach Körperzahl kleineren Raster bis 5 × 5 Spalten mit bis zu vier Ebenen; Benchmark-Reset nach 300 Ticks. Keine Zufallsquelle. Start mit frischer Szene und Uhr nach Warmup, standardmäßig 10 s + 60 s, VSync aus, Ausgabe 960 × 540. Framezeiten und CPU-seitige Subsystemzeiten, GC/Allokationen, Rückstand und dynamische Wach-/Schlafzahlen getrennt erfassen. GPU-Zeit bleibt ohne Messung null. Diese Entscheidungen konkretisieren nur die v0.1-Messgrundlage; die späteren Annahmen A-001/A-002/A-003/A-006 bleiben unverändert.

### Verifiziert am Windows-CI-Build, 2026-12-19 (historischer Prüfstand)

- Die offiziellen [.NET-Windows-Voraussetzungen](https://learn.microsoft.com/en-us/dotnet/articles/core/windows-prerequisites) führen .NET 10 auf unterstützten Windows-11-x64-Ausgaben. Die tatsächliche `mgruntime.dll` für win-x64 aus NuGet wurde als PE32+ erkannt; die Importtabelle enthält unter anderem `d3d12.dll`, `dxgi.dll` und `XAudio2_9.dll`. Letztere ist laut [Microsoft](https://learn.microsoft.com/en-us/windows/win32/xaudio2/xaudio2-redistributable) Bestandteil von Windows 11. Die Importprüfung ist ein Bibliotheksnachweis; der native Geräte-/Queue-Nachweis steht aus. Die [Microsoft-Shaderanforderungen](https://learn.microsoft.com/en-us/windows/win32/direct3d12/hardware-feature-levels) begründen zusätzlich die SM6-fähige Hardware-/Treiberanforderung.
- [Windows-CI 50535506359](https://github.com/LiquidPat/StrataEngine/actions/runs/50535506359) bestätigte den Restore/Release-Build der fixierten Kombination, MGCB mit .NET 10.0.16, `XNBG` und `MGFX 11/2` (DX12-Profil), die zehn automatisierten Tests und den CPU-Basislauf. DX12-Backend und HLSL zur Laufzeit unter Windows 11 bleiben unverifiziert. Keine alternative Grafiktechnologie wurde eingebunden.
- [Wiederholung 50535850803](https://github.com/LiquidPat/StrataEngine/actions/runs/50535850803) bestätigt den Build und CPU-Lauf nach den Diagnosekorrekturen. Der CI-Rechner meldete Microsoft Hyper-V Video (Treiber 10.0.26100.1150), Windows Server 2025; daher steht ein Windows-11-GPU-Abnahmelauf weiterhin aus.

### Verifiziert am Windows-11-Zielrechner, 2026-12-19

- **D-004, D-012 bis D-014:** Die fixierte Kombination wurde auf Windows 11 Pro x64 (Build 26200), .NET SDK 10.0.405 / Runtime 10.0.16 und AMD Radeon RX 9070 XT (Treiber 32.0.31021.5001) aus einem frischen Checkout erfolgreich wiederhergestellt und gebaut. Die Runtime meldete `DirectX12`, Hardwareadapter `vendor=0x1002`, `adapterId=0x7550`, gültige Adapter-, Device- und Queue-Handles. Der eigene SM6-HLSL-Effekt wurde geladen; GPU-Readbacks für Tiefentest, Palette, Render-Target und Point-Upscaling bei 960 × 540 und 720 × 405 bestanden.
- **D-015:** Normales Fenster mit Box-Physik, Rückstandsdiagnose, Grundzoom und Fensterwechsel geprüft. Die gepufferten MonoGame-`GameWindow.KeyDown`-/`KeyUp`-Ereignisse werden für diskrete Sandbox-Aktionen genutzt; wiederholte Down-Ereignisse derselben gehaltenen Taste werden unterdrückt. Die Kontrollprobe `--verify-controls` bestätigt den gemeinsamen Eingabepfad, Festzeit, Pause/Einzelschritt, Reset, Zoom und Bodenkontakt im DX12-Host.
- **D-016:** Drei grafische Basisläufe mit exakt 100 einfachen Boxen, 480 × 270 intern, 960 × 540 Ausgabe, Immediate Present, 10 s Aufwärmen und je 60 s Messdauer wurden auf derselben Hardware durchgeführt und anhand der Rohdaten geprüft. Die Abnahme gilt für die v0.1-Messgrundlage. A-002/A-006 bleiben auf den späteren vollständigen Referenzbenchmark bezogen.
- Damit ist die tatsächliche Strata-DX12-Integration für v0.1 nachgewiesen. Kein anderes Grafik-Backend und keine neue Abhängigkeit wurden für die Abnahme eingeführt. Konkrete Ergebnisse und weiter geltende Messgrenzen stehen in [PROGRESS.md](PROGRESS.md).

## v0.2 — Kamera und Renderablauf, 2026-12-19

- **D-017 (Arbeitsparameter, A-004):** Orthografische Kamera, Standardzoom 0,125–8 (64-fache Spannweite), vertikale Bildhöhe 13 / Zoom Welteinheiten (104–1,625), Yaw 38,29° und Pitch 24,82° im festen Modus. Yaw optional umlaufend, Pitch separat optional 10–75°. Beim Ausschalten einer Achse wird ihr Standardwinkel wiederhergestellt. Zoom- und Pitch-Grenzen werden über `CameraSettings` konfiguriert. Distanz 48, Near 0,1, Far 128 Welteinheiten für die aktuelle Testszene. Pan in der Bildebene, Zielposition in voller Genauigkeit; View-Translation wird bei gegebener Projektion auf das interne 480 × 270 Pixelraster gerundet. Orthografische Projektion, Auflösung und Werte sind technische Arbeitsentscheidungen für diese Phase. Die Präzision und Tiefenreichweite für die Großwelt werden in v0.3 überprüft.
- **D-018 (Rendergrenze):** Eigener Szenen- und Ausgabepass, reiner Zeichenvertrag `RenderBox` plus View-Projection-Matrix; Entfernung der Core-Referenz aus Rendering, Umwandlung von Simulationszuständen im Host. Die Kamera kann unabhängig von Szene und Physik konfiguriert werden. Der eigene SM6-HLSL-Effekt und die bestehende Tiefen-/Point-Ausgabe bleiben Teil des Pfads. Der Testcode verwendet denselben Renderablauf. Keine neue Drittanbieterabhängigkeit.
- **D-019 (Basisbenchmark):** Feste Kamera als Vergleich mit v0.1. Zusätzlich ein reproduzierbarer 900-Tick-Sweep mit exponentiellem Zoomverlauf zwischen den Grenzen, linearer Neigung und umlaufender Drehung. Pro Frame sind die Kamerawerte in CSV und ihre beobachteten Grenzen im JSON-Bericht enthalten. GPU-Zeit bleibt ohne Messung null. Die öffentliche [MonoGame GraphicsMetrics-API](https://docs.monogame.net/api/Microsoft.Xna.Framework.Graphics.GraphicsMetrics.html) stellt Renderzähler bereit. Die verwendeten CPU-Messpunkte erfassen verstrichene Zeit und keine getrennte GPU-Zeit.
- **Abnahme D-017 bis D-019:** Windows 11 und DX12-Hardwareadapter, 25 Logiktests, erfolgreiche GPU-Pixelvergleiche und sechs identische reproduzierte PNG-Ansichten, normales Fenster mit beiden Zoomgrenzen, programmgesteuerte Eingabeprüfung und fünf Release-Benchmarkläufe einschließlich eines dokumentierten Framezeit-Ausreißers. Der saubere Arbeitsbaum und Implementierungscommit `8166ef8` sind für alle Messungen belegt. Die Arbeitsparameter sind für den Prototyp verifiziert. Die spätere gemischte 100-Objekte-Leistungsabnahme bleibt eigenständig.

## v0.3 — Welt und Simulationszustand, 2026-12-19

- **D-020 (Arbeitsparameter, A-001 bleibt offen):** Quadratische XZ-Regionen mit 32 Welteinheiten Kantenlänge, ganzzahlige Regions-IDs und globale horizontale `double`-Koordinaten. Negative Grenzen werden per Abrunden bestimmt. Vertikale Koordinaten und lokale Positionen für Bepu/MonoGame verwenden `float`. Physik und Darstellung haben eigene lokale Ursprünge. Die Kameraprojektion rundet um das globale Pixelraster, sodass ein Wechsel des Renderursprungs bei gleichbleibender Ansicht reproduzierbar ist. Der Punkt (10000, 10000) wird als entfernter Präzisionsprüfpunkt mit Regionskoordinate (312,312) verwendet. Die Szene ist ein kleiner von Hand definierter Ausschnitt plus entferntes Testgelände und bildet keine vollständig gefüllte Welt dieser Größe ab.
- **D-021 (Daten und Streaming):** Regionale statische Boxgeometrie und Bodenfarbe in `World/regions/<x>_<z>.json`. Ein Katalog indexiert Dateien und liest die Geometrie bei Bedarf synchron aus dem lokalen Dateisystem. `objects.json` enthält die stabilen IDs und Startzustände dynamischer Weltobjekte, die unabhängig von sichtbarer Geometrie initialisiert werden. Räumliche Abfragen über Regions-IDs und einen Objektindex. Sicht- und Physik-Residency sind unabhängig und halten ihre jeweils benötigten Regionendaten im Speicher. Die Sicht verwendet einen Kamerafrustum-Test und räumliche Vorauswahl. Ein zusätzlicher Autorenbereich wird beim nächsten Katalogaufbau erkannt. Das in v0.3 eingeführte JSON ist ein interner Prototyp für Regionen, keine zugesagte öffentliche Modding- oder Persistenzschnittstelle.
- **D-022 (Simulation):** Volle Bepu-Physik im 3 × 3-Raster (Radius 1) um einen expliziten spielbezogenen Simulationsfokus, bei 60 Hz. Bewegte Körper wechseln ihren Index anhand der tatsächlichen Weltposition. Innerhalb des aktiven Gebiets behalten sie denselben Physikkörper. Bei einem Fokuswechsel wird die begrenzte Physikwelt am neuen lokalen Ursprung aus ihren vollständigen Posen, linearen und angularen Geschwindigkeiten sowie dem Schlafzustand aufgebaut. Welt-IDs bleiben stabil. Bepu-Solver-/Kontaktcaches werden bei diesem Neuaufbau verworfen. Entfernte wache Boxen werden über sechs ID-Buckets verteilt mit 10 Hz aktualisiert. Die ballistische Bewegung summiert diskrete Festzeitschritte analytisch. Bodenkontakt wird über die vereinfachte Ebene der Autorenregion mit Orientierungsstützhöhe und Schlafen behandelt. Box-Box- und Hinderniskollisionen sind für reduzierte Körper approximiert und erst bei voller Physik vollständig. Schlafende entfernte Objekte behalten die Pose und benötigen keine laufende Bewegungsauswertung. Bei Wiederaktivierung wird höchstens die verbleibende Zeit eines 6-Tick-Intervalls analytisch fortgeschrieben. Ein globales Budget für beliebig viele gleichzeitig wache Objekte ist noch nicht validiert.
- **D-023 (Sandbox und Messung):** Acht handdefinierte Regionen (sieben angrenzende Bereiche und ein entfernter Testbereich) mit 100 einfachen dynamischen Boxen insgesamt. Die Sandbox demonstriert unabhängige Kameranavigation und expliziten Simulationsfokus. Bisherige Boxenszene bleibt als Vergleich verfügbar. Der Weltbenchmark ändert den Simulationsfokus alle 300 Ticks, setzt für eine feste ID-Auswahl alle 180 Ticks vertikale Geschwindigkeiten und bewegt die Kamera unabhängig über die Regionen und den Zoom-/Winkelbereich. Zwei authored Startkörper bewegen sich über Regionsgrenzen. Frame-/Tickberichte enthalten zusätzlich Physikkörper, aktive, reduzierte, schlafende und sichtbare Objekte, aktuelle residente Regionen, Lade-/Entladezähler, Körperübergänge, Regionsübertritte, reduzierte Arbeit, Sichtaufbereitungs-/Fokuszeit und Fensteraktivität. Die Messung umfasst synchrones Laden und Geometrieaufbereitung. Der Paketstand ist unverändert. Für Bepu-Zustandsübergabe wurde die [BodyReference-Quelle v2.4.0](https://github.com/bepu/bepuphysics2/blob/v2.4.0/BepuPhysics/BodyReference.cs) herangezogen.
