# Fortschritt

Stand: 2026-12-19. **v0.2 in Abnahme.** Renderer und Kamera sind implementiert und auf Windows 11 mit Hardware-GPU funktional geprüft. Grafische Basisbenchmark-Wiederholungen folgen. Die ursprüngliche Dokumentationsbestandsaufnahme und die v0.1-Abnahme bleiben als Historie erhalten.

## Bestandsaufnahme

- Ziel: `LiquidPat/StrataEngine`, Beschreibung „Pixel-Game-Engine“.
- GitHub meldete `isEmpty: true`; `git ls-remote` lieferte keine Referenzen. Der frische Klon enthielt keine getrackten Dateien und keine Commits; lokaler Startbranch war `main`.
- Damit gab es im Zielrepository keine bestehenden Projektdokumente, Anweisungen oder Implementierung zu überschreiben. Es wurden keine fremden Arbeitsstände entfernt.
- GitHub-Zugriff über das vorhandene Konto `LiquidPat` ist authentifiziert; gemeldetes Repository-Recht: `ADMIN`. Das ist ein Zugriffsprüfergebnis, noch kein Nachweis eines Pushs.
- Der Referenzchat lieferte fünf zugängliche neuere Gesprächsschritte und keine Anhänge bzw. keinen weiteren Seitencursor. Frühere Inhalte wurden nicht als vollständig gelesen ausgegeben.
- `Engine_Konzept_v0.1.md` war im Repository, in diesem Gesprächsausschnitt und bei der lokalen Suche unter Documents/Downloads nicht verfügbar. Grundlage sind deshalb der aktuelle Auftrag und der zugängliche Gesprächsausschnitt.

## Erledigt

| Bereich | Ergebnis |
| --- | --- |
| Arbeitsanweisungen | AGENTS.md mit Plattformgrenzen, Umfangskontrolle, Bestandserhalt, Verifikation und Fortschrittspflege |
| Einstieg | README.md mit ehrlichem Dokumentationsstatus und Verweisen; keine erfundenen Build-Befehle |
| Konzept/Architektur | Engine-Zielbild, Modulverantwortlichkeiten, Simulations-/Rendergrenze und Schadenslebenszyklen beschrieben |
| Anforderungen | Nachweisbare Anforderungen und Benchmark-Vorschlag; einfache v0.1-Körper von vollständiger gemischter Last getrennt |
| Roadmap | Begrenztes v0.1 und spätere Phasen bis v1.0; Reihenfolge als initialen Vorschlag gekennzeichnet |
| Entscheidungen | Feste Vorgaben, unbestätigte Annahmen, Quellen und offene Fragen getrennt |
| Backend-Recherche | Offizielles WindowsDX12-Ziel und veröffentlichte Native-/DX12-Pakete 3.8.6.1 belegt; Strata-Integration ausdrücklich unverifiziert |

## Durchgeführte Prüfungen

| Prüfung | Tatsächliches Ergebnis |
| --- | --- |
| Repository-Zustand / Zugriff | Leeres Repository bestätigt, frischer Klon erfolgreich, Zugriff vorhanden |
| Gespräch und frühere Konzeptdatei | Zugänglichen Verlauf gelesen; Originalkonzeptdatei nicht gefunden |
| MonoGame-Verfügbarkeit | Offizielle Release-/API-/Paketquellen geprüft; genaue Belege in DECISIONS.md |
| Paketindizes | Beide offiziellen NuGet-Indizes enthalten stabile Version 3.8.6.1; kein Paket-Restore durchgeführt |
| Bepu-Versionen | Offiziellen Quellstand und stabiles Paket unterschieden; Kombination mit Strata noch nicht getestet |
| Lokales SDK: `dotnet --info` | Nicht verfügbar, Befehl endete mit „command not found“ (Exit 127) |
| Dokumentationskonsistenz | Acht erwartete Markdown-Dateien vorhanden; Plattformgrenzen, Umfang, Annahmen und Statusangaben gegengeprüft |
| Lokale Links und Dateihygiene | 18 lokale Verweise erfolgreich geprüft; keine fehlenden Ziele, Konfliktmarker oder unerwarteten Projektdateien |
| Git-Diff | Acht neue Dokumentationsdateien; `git diff --cached --check` ohne Befund (Exit 0); Inhalte vor Commit geprüft |

## Beim Dokumentationsstart nicht ausgeführte Prüfungen

- Kein Engine-Build oder automatisierter Engine-Test: noch kein Quellcode, keine Projektdateien und kein lokal verfügbares .NET SDK.
- Kein Windows-11-/DX12-/HLSL-Lauf: aktuelle Arbeitsumgebung ist ein Mac, keine Windows-GPU-Testumgebung in diesem Auftrag verwendet.
- Kein Performance-Benchmark: Implementierung, Referenzhardware und bestätigte Messbedingungen fehlen.
- Kein CI-Lauf: es wurde in diesem Dokumentationsauftrag kein Workflow angelegt.

Diese Punkte waren beim Dokumentationsstart **offen**. Die neueren Abschnitte halten den tatsächlichen Prüfstand fest. v0.1 bleibt bis zu seinen Windows-11-Nachweisen offen.

## Nächster Schritt beim Dokumentationsstart

Nach der Dokumentationsprüfung und Veröffentlichung mit **v0.1 gemäß ROADMAP.md** beginnen: vorhandenen Stand prüfen, Toolchain konkretisieren und pinnen, dann das kleinste WindowsDX12-/HLSL-/Bepu-Gerüst mit Basisdiagnose bauen. Fehlende Windows-Prüfungen separat offen halten. Keine vorgezogene Fahrzeug-, Feuer-, Editor-, Modding- oder Plattformarbeit.

Die Annahmen 10 × 10 km, 20/10/70-Verteilung und persistente Originalobjektschäden bleiben unbestätigt. Sie sind vor den jeweils abhängigen späteren Arbeiten zu klären, kein Grund zum Stillstand der unabhängigen Grundlage.

## Versionsverwaltung beim Dokumentationsstart

Diese Fassung entsteht vor dem ersten Dokumentationscommit. Commit und Push werden im Abschlussbericht durch tatsächliche Git-/Remote-Ergebnisse bestätigt; ein noch nicht ausgeführter Push wird hier nicht vorweggenommen.

## Pflegeformat für folgende Schritte

Neue Einträge nennen Datum, Meilenstein/Anforderungs-IDs, Änderung, genaue Prüfungen samt Ergebnis, nicht ausgeführte Prüfungen mit Grund, verbleibende Entscheidungen und den nächsten begrenzten Schritt. Gemessene Werte nur mit Bedingungen und reproduzierbaren Belegen eintragen. Commit-IDs können im nächsten Fortschrittseintrag ergänzt werden; keine selbstreferenzielle Commit-ID erfinden.

## v0.1 — 2026-12-19, Toolchain und Bestandsprüfung (P-02/P-03/P-04)

- Frischer Klon des Dokumentationsstands `d2ae8fd` auf `main`; Arbeitsbaum sauber, `origin` zeigt auf LiquidPat/StrataEngine. GitHub-Recht `ADMIN`, Actions aktiviert, keine selbst gehosteten Runner registriert.
- Alle acht Projektdokumente gelesen. macOS 27.2 (arm64), Git 2.50.1, GitHub CLI vorhanden; zunächst kein ausführbares `dotnet`. Offizielles SDK 10.0.405 (Runtime 10.0.16) temporär für isolierte Logiktests installiert und per `dotnet --info` bestätigt.
- Offizielle Paketindizes, tatsächliche NUPKG-Metadaten und MonoGame-Quellstand `v3.8.6.1` geprüft. Stabiler Bepu-Stand 2.4.0; MonoGame Native/DX12/MGCB 3.8.6.1 mit DXC 1.9.2607.1 im Content-Tool. WindowsDX12 ist eigenes Content-Ziel; `GetNativeHandles()` liefert den tatsächlichen Backend-Wert. Details in DECISIONS.md.
- SDK/Projekt-/Abhängigkeitskonfiguration angelegt. Windows-11- und GPU-Prüfung weiterhin offen. Nächster Schritt: Zeitsteuerung und Physikadapter mit Tests, danach Renderer und Windows-CI.

## v0.1 — 2026-12-19, Zeitsteuerung und Physik (S-01/P-03)

- Core enthält feste, konfigurierbare Zeitschritte (60 Hz, maximal 8 pro Update, verbleibende Zeit und Überlastzähler), Einzelschritt und unveränderliche Box-Snapshots. Physik nutzt Bepu mit Schwerkraft, Reibkontakt, gemeinsam genutzten Shapes und einer statischen Bodenbox. Körper werden über eigene IDs verwaltet; Entfernen, Zurücksetzen und Dispose geprüft.
- `dotnet restore tests/Strata.Tests/Strata.Tests.csproj` und `dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-restore`: auf dem Arbeits-Mac mit dem temporären SDK erfolgreich, **7 Tests bestanden**, 0 fehlgeschlagen/übersprungen. Geprüft: unregelmäßige Ticks, Rückstand, Einzelschritt, Eingabegrenzen, Fall/Boden/Box-Kollision, gleichwertiger Zustand bei zwei Frameplänen, drei Zyklen mit je 100 Boxen und Lebenszyklus.
- Dies ist eine isolierte Logikprüfung. Windows-Produktbuild und Grafik-/Benchmarklauf folgen; Renderer und Sandbox sind der nächste Schritt.

## v0.1 — 2026-12-19, Sandbox, HLSL und Basisbenchmark (R-01/S-01/B-04)

- WindowsDX12-Sandbox und eigener 3D-Renderer mit SM6-HLSL, Tiefenpuffer, 480 × 270 Render-Target, PointClamp und Grundzoom. Der native Backend-Check setzt gültige DX12-Adapter-/Geräte-/Queue-Handles voraus. Automatisierter Readback-Prüfpfad für Überdeckung, HLSL-Farben, Skalierung und Größenwechsel vorbereitet.
- Reproduzierbare Box-Szene, Diagnose mit Pause/Einzelschritt und 1–100 dynamischen Körpern. Benchmark-Skript erfasst Umgebung, Rohdaten und Statistiken in Release; feste Anordnung und periodischer Reset, gemessene CPU-seitige Zeiten und Aktivitätszahlen. Ein eigener Test prüft Framezeitstatistiken sowie ein 100-Körper-Szenario über 300 Physikschritte.
- `dotnet restore StrataEngine.slnx --locked-mode` erfolgreich (Paketauflösung aller fünf Projekte einschließlich WindowsDX12). `dotnet tool restore` und `dotnet mgcb /help` erfolgreich mit SDK 10.0.405; MGCB meldet Version 3.8.6.1. Dies ist noch kein HLSL-Build. Isolierter Release-Testlauf nach Ergänzungen: **10 Tests bestanden**, 0 fehlgeschlagen, 0 übersprungen (macOS-ARM64-Arbeitsrechner, keine Produktabnahme).
- Windows-Workflow und reproduzierbare Befehle in README angelegt. Nächster Schritt: vollständigen Diff prüfen, auf `main` committen/pushen und Windows-CI-Ergebnis auswerten. Windows-11-GPU-Funktionstest, visuelle Physik-/Zoomprüfung und grafischer Benchmark bleiben ohne Zielrechner offen.
- Für den Windows-Runner ohne GPU wurde zusätzlich ein CPU-Basislauf der identischen Testszene (100 Boxen, 300 Aufwärmticks, 3.000 gemessene Ticks) vorbereitet, der Rohdaten der Physik und Wach-/Schlafzahlen liefert. Dessen tatsächlicher Lauf folgt mit CI.

## v0.1 — 2026-12-19, erster Windows-CI-Versuch

- Implementierungscommit `6dbc031` erfolgreich nach `origin/main` gepusht; vollständigen Diff, Dateihygiene und 20 lokale Dokumentationslinks geprüft.
- [CI-Lauf 50535361627](https://github.com/LiquidPat/StrataEngine/actions/runs/50535361627) startete auf Windows Server 2025, Build 26100. Er brach im Job-Setup ab: Die beim ersten Commit eingetragene SHA-Referenz `26b0ec14cb23fa6904739307f278c14c95bf1` von `actions/setup-dotnet` war unvollständig; GitHub Actions konnte sie nicht auflösen. Restore, Build, Tests und CPU-Basislauf wurden in diesem Versuch nicht ausgeführt.
- Die erste Retry-Änderung `009f557` korrigierte die fehlerhafte Referenz noch nicht. Vollständigen SHA `26b0ec14cb23fa6904739307f278c14f94c95bf1` anhand des offiziellen Release-Tags v5.4.0 erneut abgerufen und eingesetzt; alle drei Actions auf vollständige Release-SHAs geprüft. Erneuter CI-Lauf folgt.

## v0.1 — 2026-12-19, erfolgreicher Windows-Build und CPU-Basislauf

Der [CI-Lauf 50535506359](https://github.com/LiquidPat/StrataEngine/actions/runs/50535506359) für Commit `2c54dbe` endete erfolgreich auf dem GitHub-Runner Windows Server 2025 Datacenter, Build 26100, x64, Image `windows-2025-vs2026` 20261213.340.1. SDK 10.0.405 und .NET Runtime 10.0.16 waren in der isolierten Installation bestätigt.

| Prüfung | Tatsächliches Ergebnis |
| --- | --- |
| `dotnet tool restore`, `dotnet mgcb /help` | Erfolg; MGCB 3.8.6.1 mit Major-Rollforward |
| `dotnet restore StrataEngine.slnx --locked-mode` | Alle fünf Projekte erfolgreich wiederhergestellt |
| `dotnet build StrataEngine.slnx -c Release --no-restore` | Erfolg, 0 Warnungen / 0 Fehler; `PixelScene.fx` tatsächlich verarbeitet |
| Content-/Runtime-Paket | `mgruntime.dll` (2.630.144 Bytes), `PixelScene.xnb` (10.273 Bytes), `Strata.Sandbox.exe` vorhanden; XNB `XNBG`, MGFX 11, Profil 2 = DirectX12 anhand des Release-Quellstands bestätigt |
| `dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-build --no-restore` | 10 bestanden, 0 fehlgeschlagen, 0 übersprungen (475 ms; TRX kontrolliert) |
| PowerShell-Benchmarkskript | Syntax erfolgreich geparst |
| `dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --physics-baseline benchmarks/ci` | Erfolg, 3.000 Ticks, jede Stichprobe 100 Boxen, eine statische Bodenbox, zwei Shapes, 9 Resets. Rohdaten und JSON in CI-Artefakt heruntergeladen, Zahlen gegengeprüft |

CPU-Basislauf (19.12.2026, 21:25 MEZ, virtueller Intel64 Family 6 Model 106 Stepping 6, 4 logische Prozessoren, 300 Aufwärmticks, 3.000 Mess-Ticks bei 60 Hz = 50 s Simulationszeit):

| Messwert | Ergebnis |
| --- | ---: |
| Simulationszeit pro Tick, Mittel | 0,202563 ms |
| p50 / p95 / p99 | 0,0847 / 0,5263 / 0,6797 ms |
| Schlechtester Tick | 2,0513 ms |
| Wache Körper min. / Mittel / max. | 0 / 41,48 / 100 |

[CPU-Rohdaten und Auswertung](https://github.com/LiquidPat/StrataEngine/actions/runs/50535506359/artifacts/17328553384), [Testresultate](https://github.com/LiquidPat/StrataEngine/actions/runs/50535506359/artifacts/17328757636). Diese Zeitmessung umfasst feste Physikschritte inklusive geplanter Resets; sie enthält keine Darstellung, keine GPU-Zeit und keine FPS. Der grafische Windows-11-Basislauf bleibt offen. Der Windows-Runner verwendet Windows Server, und ein Windows-11-System mit Hardware-GPU ist hier nicht zugänglich. Die nativen DX12-Handles, automatisierte Render-Readback-Prüfung, manuelle Sichtprüfung und grafischer Benchmark wurden deshalb nicht ausgeführt.

- Nach dem erfolgreichen Lauf wurden die Diagnose für Adapter-IDs und die CI-Hardwareausgabe präzisiert. Kleinere Boxzahlen nutzen nun gestapelte Spalten, damit auch die Standard-Szene Box-Box-Kollisionen zeigt. Das 100-Boxen-Szenario behält seine festen Positionen. Beim Fortsetzen nach Pause wird die Zeit des pausierten Intervalls nicht in die Simulationsuhr übernommen. Lokal erneut Locked-Restore und isolierte Tests: 10/10 bestanden. Neuer Windows-Build und Wiederholung des CPU-Laufs folgen.

## v0.1 — 2026-12-19, abschließender Windows-CI-Wiederholungslauf

[CI-Lauf 50535850803](https://github.com/LiquidPat/StrataEngine/actions/runs/50535850803) für den letzten Quellcode-Commit `ac3377e` war vollständig erfolgreich. Wiederholter Locked-Restore, Release-Build (0 Warnungen / 0 Fehler), WindowsDX12-Content-Header `XNBG` / MGFX 11 Profil 2, PowerShell-Parser und 10/10 Tests (480 ms). Alle CI-Schritte erfolgreich. Der CPU-Basislauf reproduzierte 3.000 Ticks mit 100 Boxen, 1 statischem Körper, 2 Shapes und 9 Szenenresets. Ausgelieferte CSV und JSON erneut auf Zeilenzahl, Ticks, Box-/Aktivitätszahlen und Zeitstatistiken geprüft. TRX enthält 10 bestandene Tests.

Messumgebung des Wiederholungslaufs (19.12.2026, 21:28 MEZ): Windows Server 2025 Datacenter, Build 26100, .NET 10.0.16 / SDK 10.0.405, AMD EPYC 7763 (virtuelle CPU mit 2 Kernen und 4 logischen Prozessoren), 17.174.360.064 Bytes RAM. Als Videocontroller wurde Microsoft Hyper-V Video, Treiber 10.0.26100.1150, erfasst. Der Lauf verwendete keine Grafikgeräte. Die beiden CPU-Zeitmessungen stammen von unterschiedlichen Runner-CPUs.

| Messwert | Ergebnis |
| --- | ---: |
| Simulationszeit pro Tick, Mittel | 0,241344 ms |
| p50 / p95 / p99 | 0,1083 / 0,7379 / 0,9909 ms |
| Schlechtester Tick | 2,0670 ms |
| Wache Körper min. / Mittel / max. | 0 / 41,48 / 100 |

[CPU-Rohdaten und Auswertung](https://github.com/LiquidPat/StrataEngine/actions/runs/50535850803/artifacts/17329445232), [Testresultate](https://github.com/LiquidPat/StrataEngine/actions/runs/50535850803/artifacts/17328808698).

### Historischer Abnahmestand v0.1 vor Windows-11-Zugriff

| ROADMAP-Abnahme | Status / verbleibender Nachweis |
| --- | --- |
| Gepinnter Stack, Restore und Build | Windows-CI Release nachgewiesen. Frischer Windows-11-Zielcheckout ohne CI-Image noch unverifiziert. |
| 3D-Szene und tatsächliches DX12-Backend | Implementiert, HLSL-Content für DX12 kompiliert. Windows-11-GPU-Start mit `--verify-renderer` und Backend-/Readback-Ergebnis fehlt. |
| Tiefentest, Pixel-Ausgabe, Fensterwechsel, Grundzoom | Implementierter Prüfpfad; Windows-11-GPU-Readback und visuelle Funktionsprüfung fehlen. |
| Bepu-Kollisionen und Festzeit | Isolierte Logik/Integration unter Windows und auf dem Arbeitsrechner erfolgreich. Beobachtung im Windows-11-Fenster offen. |
| Basislauf mit Messwerten | CPU-Läufe auf Windows reproduziert. Grafik-Frame-/Subsystem-Benchmark mit dokumentiertem Hardwareadapter fehlt. |
| Befehle und Dokumentation | README, DECISIONS, PROGRESS aktualisiert; Restore, Build, Test, CPU-Basislauf sowie Skript-Syntax tatsächlich geprüft. Grafische Start-/Benchmarkbefehle sind ausführbar vorbereitet und noch nicht gelaufen. |

Zu diesem Zeitpunkt blieb v0.1 offen. Konkreter Blocker war der fehlende Zugang zu Windows 11 mit DX12-/SM6-fähiger Hardware-GPU. Der damalige Arbeitsrechner war macOS ARM64; für CI wurde ausschließlich Windows Server mit Hyper-V-Videoadapter bereitgestellt. Die späteren Windows-11-Nachweise sind in den folgenden Abschnitten dokumentiert.

## v0.1 — 2026-12-19, frischer Windows-11-Zielcheckout und DX12-Funktionstest (P-02/P-03/P-04/R-01/S-01)

- Frischen lokalen Klon von `origin/main` (`65db3c7`) auf `E:\StrataEngine` angelegt. Arbeitsbaum vor der Abnahme sauber; alle acht Projektdokumente gelesen. Windows 11 Pro x64, Build 26200, AMD Ryzen 9 5950X (16 Kerne / 32 logische Prozessoren), 34.279.645.184 Bytes RAM, AMD Radeon RX 9070 XT, Treiber 32.0.31021.5001, 1920 × 1080 Desktop und Energieprofil Ausbalanciert. Das vorhandene SDK 10.0.405 und die Runtime 10.0.16 wurden mit `dotnet --info` bestätigt.
- `dotnet tool restore` (MGCB 3.8.6.1), `dotnet restore StrataEngine.slnx --locked-mode`, `dotnet build StrataEngine.slnx -c Release --no-restore` erfolgreich. Release-Build einschließlich HLSL-Content: 0 Warnungen / 0 Fehler. Ausgeliefert: `mgruntime.dll` (2.630.144 Bytes), `PixelScene.xnb` (10.273 Bytes), `Strata.Sandbox.exe` (162.304 Bytes). Header geprüft: `XNBG`, MGFX 11, Profil 2 (DX12).
- `dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-build --no-restore`: **10 bestanden / 0 fehlgeschlagen / 0 übersprungen**, 526 ms. Der produktive Windows-11-Checkout und die isolierten Festzeit-/Physiktests sind damit nachgewiesen.
- `dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-renderer`: Exitcode 0. Tatsächlicher Adapter AMD Radeon RX 9070 XT (`vendor=0x1002`, `adapterId=0x7550`); `Backend=DirectX12`, `device=True`, `physicalDevice=True`, `queue=True`. HLSL-Effekt PixelScene (WindowsDX12, SM6) geladen. Beide Readback-Prüfungen **PASS** (Farben, 3D-Tiefe, Render-Target und Point-Upscaling bei 960 × 540 und 720 × 405). Lokales Protokoll `benchmarks/acceptance/verify-renderer.log`.
- Keine Code- oder Paketänderung für diesen Nachweis erforderlich. Nächster Schritt: normale Sandbox-Sicht- und Eingabeprüfung einschließlich Pause, Einzelschritt, Zoom und Fensterwechsel, danach grafischer Basisbenchmark.

## v0.1 — 2026-12-19, Sandbox-Bedienung und Kontrollprobe (S-01/R-01)

- Normale Release-Sandbox auf dem Windows-11-Zielrechner gestartet; tatsächliches DX12-Backend und HLSL-Effekt bestätigt. Farbige Boxen ruhten als gestapelte Körper auf der Bodenfläche (`0/24 awake`). Manuelles Mausrad vergrößerte die Darstellung von Zoom 1,00 auf 1,75 und verkleinerte sie auf 0,76. Maximieren und Wiederherstellen per Fensterbedienung zeigten die pixelgenaue Skalierung mit passenden schwarzen Rändern, ohne Bildverlust. Die normalen Fensterläufe endeten per Schließen mit Exitcode 0.
- Kurze synthetische Tastendrücke der Windows-Automation wurden von der ursprünglichen Frame-Abfrage nicht erkannt. Die Sandbox verwendet nun die gepufferten `GameWindow.KeyDown`-/`KeyUp`-Ereignisse des offiziellen MonoGame Native 3.8.6.1 (siehe [NativeGamePlatform.PollEvents im Release-Quellstand](https://github.com/MonoGame/MonoGame/blob/v3.8.6.1/MonoGame.Framework/Platform/Native/GamePlatform.Native.cs)); Wiederholungen eines gehaltenen Schlüssels werden unterdrückt, der Eingang bei Fokusverlust bereinigt, der anfängliche Mausradstand übernommen. Keine Änderung an Grafik-Stack oder Physik.
- Da die externe synthetische Tastatur auch nach der Umstellung nicht im SDL-Fenster beobachtet werden konnte, ergänzt `--verify-controls` einen reproduzierbaren gleichwertigen Kontrollnachweis im tatsächlichen DX12-Host (dieselben gepufferten Handler, künstlich erzeugte KeyDown-/KeyUp-Ereignisse; keine Behauptung einer geprüften physischen Tastatur).
- `dotnet build StrataEngine.slnx -c Release --no-restore`: 0 Warnungen / 0 Fehler. `dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-build --no-restore`: 10/10 bestanden, 591 ms. `dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --verify-controls`: Exitcode 0. Fünf PASS-Meldungen: Pause hielt Tick 0 für 350 ms, kurzer N-Tastendruck mit wiederholtem KeyDown führte exakt zu Tick 1, Reset stellte 24 aktive Boxen ab 2,00 m wieder her, Zoom hinein/zurück korrekt, Fortsetzung brachte alle Boxen in Ruhe auf den Boden (minimale Mittelpunktshöhe 0,499 m, Tick 91). Log: `benchmarks/acceptance/verify-controls.log`.
- Der Renderer-Readback wurde nach den Änderungen erneut erfolgreich bei 960 × 540 und 720 × 405 ausgeführt (Exitcode 0). Nächster Schritt: reproduzierbare Release-Benchmarkläufe auf demselben Zielrechner und Auswertung der Rohdaten.

## v0.1 — 2026-12-19, Windows-11-GPU-Basisbenchmark und Abnahme (B-04/P-02/P-04/R-01/S-01)

Drei Wiederholungen von `./scripts/run-benchmark.ps1 -Bodies 100 -Warmup 10 -Seconds 60 -Output benchmarks/win11-v01` erfolgreich (jeweils Locked-Restore, Release-Build mit 0 Warnungen / 0 Fehlern, kompletter 60-s-Messlauf). Alle drei Umgebungsdateien nennen Quellcode-Commit `6f9acb3ea8dd840b168cc049aa7717b05054e584` und einen sauberen Arbeitsbaum.

Messbedingungen am 19.12.2026, 22:05–22:09 MEZ:

- Windows 11 Pro x64, Build 26200, SDK 10.0.405, .NET 10.0.16, MonoGame Native / DX12 / MGCB 3.8.6.1, BepuPhysics 2.4.0.
- AMD Ryzen 9 5950X (16 Kerne / 32 logische Prozessoren), 34.279.645.184 Bytes RAM, AMD Radeon RX 9070 XT, Treiber 32.0.31021.5001, Energieprofil Ausbalanciert.
- Native DX12-Geräte-/Adapter-/Queue-Handles vorhanden. Ausgabe 960 × 540 im Fenster, intern 480 × 270, Immediate Present (VSync aus). 100 einfache dynamische Boxen in fester Anordnung, eine statische Bodenbox, zwei Shapes, Reset alle 300 Simulations-Ticks. 10 s Aufwärmen pro Lauf, danach neue Szene und Uhr.

| Lauf (Start MEZ) | Dauer (s) | Frame-Stichproben | FPS (Frameintervalle) | p50 (ms) | p95 (ms) | p99 (ms) | Schlechtester Frame (ms) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 22:05:09 | 60,000190 | 183.635 | 3.060,57 | 0,2955 | 0,6050 | 0,7389 | 1,7106 |
| 22:06:25 | 60,000259 | 186.164 | 3.102,72 | 0,2921 | 0,5978 | 0,7276 | 1,7484 |
| 22:07:40 | 60,000121 | 182.910 | 3.048,49 | 0,2981 | 0,5943 | 0,7297 | 1,8471 |

| Lauf | Update-Mittel (ms) | Simulation pro Update, Mittel (ms) | Draw-Mittel (ms) | Wache Boxen, Mittel | Peak Working Set (MiB) |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 0,002821 | 0,001425 | 0,075907 | 41,81 | 271,27 |
| 2 | 0,002580 | 0,001202 | 0,058495 | 41,46 | 271,80 |
| 3 | 0,002834 | 0,001418 | 0,069953 | 41,97 | 271,48 |

In jedem Lauf: 3.599 Simulationsschritte, 11 Resets, 0 überlastete Updates, maximaler Simulationsrückstand 16,6666 ms (unter einem 60-Hz-Tick), wache Körper 0–100, Boxenzahl durchgehend 100, eine statische Bodenbox, zwei Shapes. Jeweils 38.738.272 allokierte Bytes einschließlich Recorder, GC Gen0/1/2 je 1. Die Frameintervalle erfassen auch Present und Scheduling; die Subsystemzeiten sind CPU-seitig gemessen, Draw ohne Present. GPU-Zeitstempel fehlen (`gpuTimeMs: null`). Die gemischte Endlast und das verbindliche spätere 60/30-FPS-Ziel bleiben eigene Abnahmen.

Die drei CSV-Dateien wurden unabhängig mit ihren JSON-Berichten und Umgebungsdateien abgeglichen. Über **552.709 Frame-Stichproben** bestätigt: fortlaufende Frame-/Ticknummern, positive finite Zeiten, berechnete FPS, p50/p95/p99 und Maxima, Subsystem-Mittelwerte, vollständige Box-/Shape-/Aktivitätszahlen, Resets und Überlastzähler. Prüfergebnis Exitcode 0. Lokale Rohdaten in `benchmarks/win11-v01/` (je Lauf CSV, Bericht und `environment.json`), SHA-256 und abgeleitete Prüfdaten in `benchmarks/acceptance/benchmark-verification.json`. Die Rohdaten bleiben gemäß Repository-Ignore-Regeln lokal.

Zusätzlicher CPU-Basislauf: `dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --physics-baseline benchmarks/acceptance/physics` (Exitcode 0, derselbe saubere Checkout). 300 Aufwärmticks, 3.000 Mess-Ticks bei 60 Hz, 100 Boxen, 1 statischer Körper, 2 Shapes, 9 Resets. Simulationszeit pro Tick: Mittel 0,133404 ms, p50 0,0649 ms, p95 0,4738 ms, p99 0,5198 ms, Maximum 1,3292 ms. Wache Körper 0 / 41,48 / 100 (min. / Mittel / max.). CSV und JSON erneut erfolgreich abgeglichen.

### Abschließender Abnahmestand v0.1

| ROADMAP-Abnahme | Ergebnis |
| --- | --- |
| Gepinnter Stack, frischer Windows-11-Checkout | Bestanden – Tool-/Locked-Restore und Release-Build inklusive HLSL-Content |
| 3D-Szene und tatsächliches DX12-Backend | Bestanden – AMD-Hardwareadapter, native DX12-Handles, eigener SM6-HLSL-Effekt |
| Tiefentest, Pixel-Ausgabe, Fensterwechsel, Grundzoom | Bestanden – zwei GPU-Readbacks und interaktiver Mausrad-/Fensterwechsel |
| Bepu-Kollisionen und Festzeit | Bestanden – zehn Logiktests, sichtbare Ruheposition und gleichwertige Kontrollprobe mit Pause, genau einem Tick, Reset, Zoom und Fortsetzung |
| Reproduzierbarer Basislauf und Messdaten | Bestanden – drei grafische 60-s-Läufe, zusätzlicher CPU-Basislauf und unabhängiger Rohdatenabgleich |
| Befehle und Dokumentation | Bestanden – README, DECISIONS, PROGRESS, ROADMAP, REQUIREMENTS und ARCHITECTURE auf den nachgewiesenen Stand gebracht |

**v0.1 ist abgeschlossen.** Der zuvor fehlende Windows-11-GPU-Nachweis liegt vor. Der Kontrollnachweis arbeitet mit programmgesteuerten Ereignissen desselben Eingabepfads; eine physische Tastaturbetätigung wurde nicht gemessen. Die späteren Produktfunktionen und offenen Annahmen bleiben den dafür vorgesehenen Meilensteinen zugeordnet. Der nächste Meilenstein laut Roadmap ist v0.2 (Renderer und Kamera).

## v0.1 — 2026-12-19, abschließender GitHub-CI-Lauf

- Implementierungscommit `6f9acb3` und Abnahmedokumentation `0bce7b3` nach `origin/main` gepusht; Remote-HEAD per `git ls-remote` als `0bce7b3` bestätigt.
- [Windows-CI 50540439472](https://github.com/LiquidPat/StrataEngine/actions/runs/50540439472) für `0bce7b3` erfolgreich abgeschlossen. Alle Job-Schritte meldeten Erfolg, darunter Toolchain, Locked-Restore, Release-/HLSL-Build, Runtime-/Content-Header-Prüfung, Tests, Benchmarkskript-Syntax, CPU-Basislauf und beide Artifact-Uploads. [Testresultate](https://github.com/LiquidPat/StrataEngine/actions/runs/50540439472/artifacts/17330956624) und [CPU-Basislauf](https://github.com/LiquidPat/StrataEngine/actions/runs/50540439472/artifacts/17330568122) vorhanden. Der CI-Lauf ergänzt die bereits auf Windows 11 erfolgreich ausgeführte Hardware-GPU-Abnahme.
- Acht Markdown-Dateien und 26 lokale Dokumentationsverweise geprüft; keine fehlenden Ziele. Vollständigen Diff und `git diff --check` geprüft. Die nachfolgende reine Dokumentation dieses CI-Ergebnisses kann ohne erneuten Build-Workflow veröffentlicht werden.

## v0.2 — 2026-12-19, Implementierung und Windows-11-Grafikprüfung (R-01/R-02/S-01)

- Ausgangspunkt `b8d74cd` auf `main`, sauberer Arbeitsbaum, `origin` LiquidPat/StrataEngine. Alle acht Projektdokumente gelesen. Der bisher verifizierte WindowsDX12-/HLSL-/Bepu-Stack und alle Paketversionen bleiben erhalten. Engineversion 0.2.0; Testprojekt nun `net10.0-windows` aufgrund der Rendering-Referenz.
- `PixelRenderer` nimmt Renderinstanzen und View-Projection-Matrix entgegen. Sandbox überführt Physik-Snapshots und Boden in Zeicheninstanzen; Rendering braucht Core und Physik für diesen Pfad nicht. `PixelCamera` hat konfigurierbare Grenzen, ortho 0,125–8, unabhängig zuschaltbares Yaw/Pitch, Pan mit erhaltenem Subpixelziel und pixelgerundeter Sichttranslation. Arbeitsparameter und Grenzen in D-017/D-018. Zusätzlich zum festen Benchmarkmodus gibt es den 900-Tick-Sweep mit pro Frame protokolliertem Zoom, Yaw und Pitch (D-019).
- `dotnet restore StrataEngine.slnx --force-evaluate` nach Änderung der Projektverweise und danach Locked-Restore erfolgreich. Release-Build 0 Warnungen / 0 Fehler. `dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-build --no-restore`: **25 bestanden, 0 fehlgeschlagen, 0 übersprungen**, davon 15 neue Fälle für Grenzen, unabhängige Modi, Projektion, Pixelpan und Ausgabegrößen. Alle zehn v0.1-Tests bleiben erfolgreich.
- `--verify-renderer`: Exitcode 0 auf Windows 11 Build 26200, AMD Radeon RX 9070 XT (`vendor=0x1002`, `adapterId=0x7550`), .NET 10.0.16. `Backend=DirectX12`, tatsächliche Geräte-/Adapter-/Queue-Handles vorhanden und PixelScene-HLSL (SM6) geladen. Tiefenüberdeckung, quantisierte Palette und Backbuffer-Pixel bei 960 × 540 (2×), 720 × 405 (1× mit Rändern), 384 × 216 (Point-Verkleinerung) vollständig erfolgreich.
- `--verify-camera benchmarks/acceptance-v02/camera`: Exitcode 0, identisches internes GPU-Bild bei 0,25 Pixel Pan, danach exakt um einen Pixel auf beiden Achsen verschoben. 16 Kombinationen aus Nah-/Fernzoom, Pitchgrenzen und 0°/90°/180°/270° Yaw zeigten den erwarteten sichtbaren Würfel in der Mitte. Abschalten beider Orbitachsen stellte das feste GPU-Bild wieder her. Sechs 480 × 270 PNGs aus dem echten Render-Target geprüft (Standard, Nah, Fern, Drehung, steil und flach). Alle zeigten erwartete Ausschnitte, Geometrie, Tiefe und Pixelstil. Bei der Nahansicht ist der Ausschnitt am Rand bewusst beschnitten. Dateien und Logs lokal in `benchmarks/acceptance-v02/`.
- `--verify-controls`: Exitcode 0, sechs PASS-Meldungen. Pause hält Tick 0 für 350 ms, N führt trotz wiederholtem KeyDown nur einen Schritt aus, Reset stellt 24 wache Boxen ab 2 m wieder her, Zoom hinein/zurück, ausgeschaltete Achsen ignorieren Dreh-/Neigungseingaben, separate Q-/E-Freigaben, Pan per kurzem und gehaltenem D samt Stopp nach KeyUp, Home-Reset sowie Fortsetzung bis alle 24 Boxen am Boden ruhen (Minimum Y 0,499 m, Tick 91). Eingabeereignisse stammen von der Kontrollprobe im DX12-Host. Physische Tasten wurden nicht betätigt.
- Nächster Schritt: reproduzierbare Release-Messläufe mit statischer Kamera und Kamerafahrt, unabhängige Rohdatenkontrolle und abschließender Windows-CI-Lauf. Die Hardware-GPU-Zeit ist weiterhin nicht separat gemessen.
