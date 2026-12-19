# Fortschritt

Stand: 2026-12-20. **v0.4 abgenommen.** Das Fahrzeugmodul mit Radlast, untergrund- und reifenabhängigen Kräften, gelösten Kontaktimpulsen und dynamischer Karosserie-/Collider-Verformung ist implementiert. 49 Tests, DX12-Fahrzeug-/Renderer-/Weltprüfungen, drei CPU- und fünf grafische Messläufe sowie Windows-CI sind erfolgreich. Die vorherigen Meilensteine bleiben als Historie erhalten.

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
- `PixelRenderer` nimmt Renderinstanzen und View-Projection-Matrix entgegen. Sandbox überführt Physik-Snapshots und Boden in Zeicheninstanzen. Rendering ist für diesen Pfad unabhängig von Core und Physik. `PixelCamera` hat konfigurierbare Grenzen, orthografischen Zoom 0,125–8, unabhängig zuschaltbares Yaw/Pitch, Pan mit erhaltenem Subpixelziel und gerundeter Sichttranslation. Arbeitsparameter und Grenzen in D-017/D-018. Zusätzlich zum festen Benchmarkmodus gibt es den 900-Tick-Sweep mit pro Frame protokolliertem Zoom, Yaw und Pitch (D-019).
- `dotnet restore StrataEngine.slnx --force-evaluate` nach Änderung der Projektverweise und danach Locked-Restore erfolgreich. Release-Build 0 Warnungen / 0 Fehler. `dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-build --no-restore`: **25 bestanden, 0 fehlgeschlagen, 0 übersprungen**, davon 15 neue Fälle für Grenzen, unabhängige Modi, Projektion, Pixelpan und Ausgabegrößen. Alle zehn v0.1-Tests bleiben erfolgreich.
- `--verify-renderer`: Exitcode 0 auf Windows 11 Build 26200, AMD Radeon RX 9070 XT (`vendor=0x1002`, `adapterId=0x7550`), .NET 10.0.16. `Backend=DirectX12`, tatsächliche Geräte-/Adapter-/Queue-Handles vorhanden und PixelScene-HLSL (SM6) geladen. Tiefenüberdeckung, quantisierte Palette und Backbuffer-Pixel bei 960 × 540 (2×), 720 × 405 (1× mit Rändern), 384 × 216 (Point-Verkleinerung) vollständig erfolgreich.
- `--verify-camera benchmarks/acceptance-v02/camera`: Exitcode 0, identisches internes GPU-Bild bei 0,25 Pixel Pan, danach exakt um einen Pixel auf beiden Achsen verschoben. 16 Kombinationen aus Nah-/Fernzoom, Pitchgrenzen und 0°/90°/180°/270° Yaw zeigten den erwarteten sichtbaren Würfel in der Mitte. Abschalten beider Orbitachsen stellte das feste GPU-Bild wieder her. Sechs 480 × 270 PNGs aus dem echten Render-Target geprüft (Standard, Nah, Fern, Drehung, steil und flach). Alle zeigten erwartete Ausschnitte, Geometrie, Tiefe und Pixelstil. Bei der Nahansicht ist der Ausschnitt am Rand bewusst beschnitten. Dateien und Logs lokal in `benchmarks/acceptance-v02/`.
- `--verify-controls`: Exitcode 0, sechs PASS-Meldungen. Pause hält Tick 0 für 350 ms, N führt trotz wiederholtem KeyDown nur einen Schritt aus, Reset stellt 24 wache Boxen ab 2 m wieder her, Zoom hinein/zurück, ausgeschaltete Achsen ignorieren Dreh-/Neigungseingaben, separate Q-/E-Freigaben, Pan per kurzem und gehaltenem D samt Stopp nach KeyUp, Home-Reset sowie Fortsetzung bis alle 24 Boxen am Boden ruhen (Minimum Y 0,499 m, Tick 91). Eingabeereignisse stammen von der Kontrollprobe im DX12-Host. Physische Tasten wurden nicht betätigt.
- Nächster Schritt: reproduzierbare Release-Messläufe mit statischer Kamera und Kamerafahrt, unabhängige Rohdatenkontrolle und abschließender Windows-CI-Lauf. Die Hardware-GPU-Zeit ist weiterhin nicht separat gemessen.

## v0.2 — 2026-12-19, Windows-11-Benchmark und abschließende Abnahme (B-04/P-02/P-04/R-01/R-02/S-01)

Implementierungscommit `8166ef89b96d6c8a9017e0c0a43f0a06f359d478` auf `origin/main` veröffentlicht, Remote-HEAD danach mit `git ls-remote` bestätigt. Alle fünf Messläufe erfolgreich beendet und ihre Umgebungsdateien belegen denselben Commit und einen sauberen Arbeitsbaum. Befehl für den festen Vergleichslauf und die Kamerafahrten:

```powershell
.\scripts\run-benchmark.ps1 -Bodies 100 -Warmup 10 -Seconds 60 -Camera fixed -Output benchmarks/win11-v02
.\scripts\run-benchmark.ps1 -Bodies 100 -Warmup 10 -Seconds 60 -Camera sweep -Output benchmarks/win11-v02
```

Messbedingungen am 19.12.2026, 22:35–22:43 MEZ, wie bei v0.1: Windows 11 Pro x64 Build 26200, SDK 10.0.405, .NET 10.0.16, MonoGame Native / DX12 / MGCB 3.8.6.1, BepuPhysics 2.4.0. AMD Ryzen 9 5950X (16 Kerne / 32 logische Prozessoren), 34.279.645.184 Bytes RAM, AMD Radeon RX 9070 XT, Treiber 32.0.31021.5001, Energieprofil Ausbalanciert. Native DX12-Handles vorhanden. Ausgabe 960 × 540 im Fenster, intern 480 × 270, Immediate Present. 100 dynamische Boxen, eine statische Bodenbox, zwei Shapes, fester Reset alle 300 Simulations-Ticks und 10 s Aufwärmen je Lauf. Feste Kamera: Zoom 1, Yaw 38,29016°, Pitch 24,81565°. Alle Sweep-Läufe erreichten Zoom 0,125–8, Pitch 10–75° sowie die volle horizontale Drehung (beobachtet −179,70984° bis 179,89017° bei der 0,4°-Schrittweite).

| Start MEZ / Modus | Dauer (s) | Frame-Stichproben | FPS (Frameintervalle) | p50 (ms) | p95 (ms) | p99 (ms) | Schlechtester Frame (ms) | Überlastete Updates |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 22:35:59 / fest | 60,000382 | 187.055 | 3.117,56 | 0,2828 | 0,5228 | 0,6637 | 1,8154 | 0 |
| 22:37:15 / Sweep 1 | 60,000108 | 185.235 | 3.087,24 | 0,2869 | 0,5493 | 0,6749 | 2,2104 | 0 |
| 22:38:31 / Sweep 2 | 60,000141 | 186.883 | 3.114,71 | 0,2839 | 0,5217 | 0,6691 | 1,8482 | 0 |
| 22:39:47 / Sweep 3 (Ausreißer) | 60,000441 | 253.604 | 4.226,70 | 0,1611 | 0,4469 | 0,6509 | 998,7291 | 19 |
| 22:41:35 / Sweep 4 (Wiederholung) | 60,000252 | 187.217 | 3.120,27 | 0,2827 | 0,5381 | 0,6669 | 2,8260 | 0 |

| Lauf | Update-Mittel (ms) | Simulation pro Update, Mittel (ms) | Draw-Mittel (ms) | Wache Boxen, Mittel | Peak Working Set (MiB) | Max. Simulationsrückstand (ms) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Fest | 0,002394 | 0,001014 | 0,051165 | 41,43 | 274,37 | 16,6666 |
| Sweep 1 | 0,002703 | 0,001057 | 0,050589 | 41,87 | 274,52 | 16,6665 |
| Sweep 2 | 0,002763 | 0,001113 | 0,056340 | 41,51 | 274,66 | 16,6666 |
| Sweep 3 | 0,002349 | 0,000772 | 0,052538 | 40,52 | 284,03 | 875,1723 |
| Sweep 4 | 0,002631 | 0,000977 | 0,051348 | 41,35 | 274,71 | 16,6664 |

Alle Läufe haben 3.599 Simulationsschritte, 11 Resets, 100 Boxen, wache Körper 0–100, eine statische Bodenbox und zwei Shapes. Allokationen einschließlich Recorder: 42.194.272 Bytes und je eine GC-Collection pro Generation in vier Läufen, im dritten Sweep 86.441.600 Bytes und je zwei Collections. Die drei stabilen Sweep-Läufe (1, 2 und 4) liegen mit 3.087–3.120 FPS und p95 0,522–0,549 ms auf dem Niveau der v0.1-Basiswerte (3.048–3.103 FPS, p95 0,594–0,605 ms).

Im dritten Sweep lagen zehn Frameintervalle über 33,33 ms, darunter vier über 500 ms (998,729 / 736,914 / 631,625 / 519,059 ms). Beim längsten Frame lagen die zugeordneten CPU-Update-/Draw-Zeiten bei 0,0015 / 0,0484 ms. Die langen Intervalle fallen somit überwiegend in die übrige Framezeit, die auch Present und System-Scheduling umfasst. Die genaue Ursache ist mit diesen Messpunkten offen. In den Windows-System-/Anwendungsereignissen des Messintervalls wurden keine entsprechenden Grafik-/Hardware-/Strata-Warnungen oder -Fehler gefunden. Der Festzeittakt erholte sich auf 16,5602 ms Rückstand am Laufende und die vollständige Tickzahl blieb erhalten. Eine zusätzliche Wiederholung zeigte 3.120,27 FPS, schlechtesten Frame 2,826 ms und keine Überlast. Alle Messwerte einschließlich des Ausreißers bleiben erhalten. Die spätere gemischte Leistungsabnahme und separate GPU-Zeitmessung stehen weiterhin aus.

Die unabhängige Rohdatenprüfung mit Python für **999.994 Frame-Stichproben** aus allen fünf Läufen war erfolgreich. Geprüft wurden CSV-Zeilen, monotone Frame-/Tickfolge, Körper-/Shape-Zahlen, Aktivität, Reset-Zeitpunkte, Framezeiten/Perzentile und Mittelwerte. Die Kamerakonfiguration jedes Frames wurde gegen den zugehörigen Tick geprüft, der tatsächliche Rückstand und die Überlastübergänge gegen den Ablauf der Festzeituhr. Für alle Läufe wurde der erwartete Kamerabereich bestätigt. Rohdaten in `benchmarks/win11-v02/`, Prüfergebnis mit SHA-256 aller CSVs und Prüfskript in `benchmarks/acceptance-v02/benchmark-verification.json` und `verify_benchmarks.py` (lokal ignoriert). GPU-Zeit bleibt `null`.

### Abschlussprüfungen

- Lokale Wiederholung nach `dotnet clean StrataEngine.slnx -c Release`, Tool-Restore, Locked-Restore und Release-Build erfolgreich, 0 Warnungen / 0 Fehler. Native Runtime `mgruntime.dll` vorhanden (2.630.144 Bytes), `PixelScene.xnb` (10.273 Bytes), `Strata.Sandbox.exe` (162.304 Bytes). Content-Header `XNBG`, MGFX 11 Profil 2 (DX12) bestätigt. **25/25 Tests** wiederholt bestanden, 672 ms, TRX `tests/Strata.Tests/TestResults/windows-v02.trx`.
- Alle drei Hardware-Grafikdiagnosen `--verify-renderer`, `--verify-camera benchmarks/acceptance-v02/camera-final`, `--verify-controls` erneut mit Exitcode 0. Die sechs GPU-PNGs wurden bytegenau reproduziert. Reale, normale Sandbox-Fensterprüfung mit Mausrad von 1,000 bis 8,000, danach 0,125 und zurück auf 1,017. Boden, nahe Boxflächen und ferne komplette Szene sichtbar. Maximieren zeigte zentrierte, ganzzahlige 3×-Pixel-Ausgabe mit schwarzen Rändern, Wiederherstellen die normale 2×-Ausgabe. Normales Fenster regulär geschlossen, Exitcode 0. Externe synthetische Q-Tastendrücke wurden im SDL-Fenster erneut nicht beobachtet. Drehungs-, Neigungs-, Pan- und Reset-Funktion sind durch die programmgesteuerte Kontrollprobe desselben Eingabepfads und GPU-Ansichten nachgewiesen. Eine physische Tastaturprüfung wurde nicht durchgeführt.
- CPU-Regression `--physics-baseline benchmarks/acceptance-v02/physics`: 300 Aufwärmticks, 3.000 Mess-Ticks bei 60 Hz, 100 Boxen, 1 statischer Körper, 2 Shapes, 9 Resets, aktive Körper 0 / 41,48 / 100 (min. / Mittel / max.). CPU-Simulationszeit pro Tick Mittel 0,176957 ms, p50 0,0682 ms, p95 0,4970 ms, p99 0,5531 ms, Maximum 1,4077 ms. Unabhängiger CSV-Abgleich erfolgreich.
- [Windows-CI 50542711418](https://github.com/LiquidPat/StrataEngine/actions/runs/50542711418) für Commit `8166ef8` abgeschlossen mit `success`. Alle Schritte erfolgreich, darunter Toolchain, Locked-Restore, Release/HLSL, DX12-Content-Header, Tests, Benchmarkskript-Syntax, CPU-Basislauf und beide Artifact-Uploads. [Testresultate](https://github.com/LiquidPat/StrataEngine/actions/runs/50542711418/artifacts/17331527505), [CPU-Basislauf](https://github.com/LiquidPat/StrataEngine/actions/runs/50542711418/artifacts/17330789551). Die GPU-Abnahme stammt vom Windows-11-Zielrechner.

| ROADMAP-v0.2-Abnahme | Ergebnis |
| --- | --- |
| Eigener Renderablauf, DX12, Tiefentest und Point-Ausgabe | Bestanden – vom Physikzustand unabhängige Renderinstanzen, GPU-Readbacks bei drei Ausgabeauflösungen, echter HLSL-Effekt |
| Pixelstabilität | Bestanden – exakter GPU-Pixelvergleich bei Subpixel- und Ganzpixel-Pan, Kameramathematik über drei Zoomstufen |
| Weiter Zoom und zuschaltbare Drehung/Neigung | Bestanden – 0,125–8, 10–75°, umlaufende Drehung, GPU-Test mit 16 Kombinationen und sechs visuell geprüften Referenzbildern; Mausrad- und Kontrollprobe |
| Regression und Basisbenchmark | Bestanden – 25 Tests, CPU-Basislauf, fester Referenzlauf, drei stabile Sweep-Läufe und ein zusätzlicher dokumentierter Ausreißer mit Rückstand wieder unter einem Tick |
| Reproduzierbarkeit und Dokumentation | Bestanden – Locked-Restore, Clean-Release-Build, Shader-Header, gleiche GPU-Captures, Windows-CI, aktualisierte README, Roadmap, Architektur, Entscheidungen und Anforderungen |

**v0.2 abgeschlossen.** Der nächste Meilenstein ist v0.3 (Welt und Simulationszustand). Die Koordinatenpräzision und Tiefenreichweite für die Großwelt sind vor der entsprechenden Weltabnahme zu prüfen.

## v0.3 — 2026-12-19, Implementierung und Funktionsprüfung (W-01 bis W-04/S-01/R-01/R-02)

- Ausgangspunkt `0027079` auf `main`, sauberer Arbeitsbaum, `origin` LiquidPat/StrataEngine. Alle acht Projektdokumente gelesen. Der Nutzer bestätigte die Eigenständigkeit von Strata Engine gegenüber dem früheren RPG-Pixel-Projekt. Zum v0.2-Ausreißer teilte der Nutzer nachträglich mit, dass er vermutlich das Fenster während der Messung bewegt hat. Dies ist eine plausible Erklärung der langen Frameintervalle, der genaue Auslöser wurde zur Messzeit nicht erfasst. Alle v0.2-Messdaten bleiben erhalten. v0.3 erfasst ergänzend die Fensteraktivität.
- Neues `Strata.World`-Modul (D-020 bis D-022) mit 32er-Regionsraster, globalen horizontalen `double`-Koordinaten, lokalen `float`-Ursprüngen, authored Regiondateien, getrennten Sicht-/Physik-Streams und räumlichem Objektindex. Volle Bepu-Physik in 3 × 3 Nachbarschaft des Simulationsfokus. Bei Bewegungen und Fokusübergängen bleiben die IDs, Pose, Geschwindigkeit und Schlafzustände erhalten. Reduzierte wache Körper laufen über 6-Tick-Buckets (10 Hz) mit analytischer Ballistik und Bodenkontakt. Näherung für reduzierte Boxen und Endpunkte in D-022 dokumentiert. Die 10 × 10 km Planungsgröße bleibt unbestätigt.
- Welt-Sandbox über `--world`, authored Beispiel mit acht Regionen und 100 Boxen, darunter ein Standort nahe (10000,10000). Kamerafrustum und unabhängiger Simulationsfokus, neue F-/Tab-Navigation und global verankertes Pixelraster. Benchmarkmodus `-Scene world`, CPU-Weltbasislauf und CI-Erweiterung. Versionsnummer 0.3.0, bisheriger Paketstand und Grafik-Backend.
- Release-Build 0 Warnungen / 0 Fehler, Locked-Restore erfolgreich. **36 Tests bestanden, 0 fehlgeschlagen, 0 übersprungen**, davon 11 neue Fälle (Regionsgrenzen, genaue lokale Koordinaten, Lazy-Loading und fehlerhafte Region/IDs, kameraunabhängige Festzeit, reduzierte Fallbewegung, Reaktivierung/Schlaf, Regionsübertritte, wiederholte Fokuswechsel, authored statische Kollision, vollständige Bewegungsübergabe und Pixelrebase). Reduzierte gegenüber voller isolierter Fallbewegung nach 18 Ticks innerhalb 0,03 Welteinheiten Position und Geschwindigkeit; beide erreichen Bodenhöhe etwa 0,5.
- `--verify-world benchmarks/acceptance-v03/world-final`: Exitcode 0 auf Windows 11 Build 26200, RX 9070 XT, tatsächliches DirectX12 mit nativen Geräte-/Adapter-/Queue-Handles und HLSL SM6. Gepufferte Weltbedienung (Tab, Pan unabhängig vom Fokus, F, Orbit, Home, Pause/Schritt/Reset) geprüft. Zwei GPU-gerenderte Kamerasichten mit sichtbarer bzw. entfernter Region zeigten bei gleichem Fokus nach 120 Festticks identische Zustände für alle 100 Boxen. Sicht- und Physikregionen wurden unabhängig geladen, freigegeben und wieder betreten. Objektzahl und ursprüngliche Pose beim Wechsel geprüft. Distant-Rebase bei etwa 10 km ergab **0 von 129.600 abweichenden internen Pixeln**. Sieben GPU-PNGs erzeugt und visuell geprüft (lokale Verzeichnisse `benchmarks/acceptance-v03/world` und `world-final`).
- v0.2-GPU-Regressionsdiagnosen `--verify-renderer`, `--verify-camera` und `--verify-controls` erneut alle Exitcode 0, Backbuffer/Tiefentest/Palette drei Größen, Subpixel-Pan, 16 Extremkombinationen, sechs Kamera-Captures und Pause/Schritt/Reset/Zoom/Orbit/Pan/Bodenkontakt bestanden.
- `--world-baseline benchmarks/acceptance-v03/cpu-world-final`: 300 Aufwärmticks, 3000 gemessene Ticks, mittlere CPU-Tickzeit 0,084935 ms, p95 0,1387 ms, schlechtester Tick 3,3205 ms, größter Fokuswechsel 3,2425 ms. 100 Originalobjekte durchgehend, bis 49 volle Physikkörper, bis 5 Physikregionen, 52 gleichzeitig reduzierte Objekte, 9 Fokuswechsel, 315 Körperübergänge, 2 tatsächliche Regionsübertritte, 2680 reduzierte Aktualisierungen, höchstens 9 geplante reduzierte Updates pro Tick. 20 Physik-Regionsladungen und 18 Entladungen, zum Ende 100 schlafende Objekte. Zweitprüfung der Rohdaten folgt mit den grafischen Benchmarks.
- Zwei-Sekunden-Grafiksmoketest mit authored Welt erfolgreich (Exitcode 0 und CSV/JSON vorhanden). Nächster Schritt: sauberer Quellcommit, drei vollständige 60-s-Weltläufe plus ein fester 100-Boxen-Vergleichslauf, Rohdatenabgleich und CI.
- Nach Absicherung der Fokuswechsel gegen fehlerhafte Ladevorgänge wird die Ersatzphysik vollständig aufgebaut, bevor Residency und vorausberechnete Bewegungszustände übernommen werden. Wiederholung des Release-Builds, 36/36 Tests und der DX12-Weltprobe erfolgreich, bei der entfernten Ursprungsverschiebung erneut 0 abweichende Pixel. Wiederholter CPU-Basislauf `benchmarks/acceptance-v03/cpu-world-committed` reproduzierte dieselben Zustands-, Lade- und Übergangszahlen.

## v0.3 — 2026-12-19, Nutzerfeedback und Tiefenreichweite (R-01/R-02/W-01)

- Commit `07d0819076441a095c98ded98be68b054b6b7335` wurde auf `origin/main` gepusht. [Windows-CI 50546361813](https://github.com/LiquidPat/StrataEngine/actions/runs/50546361813) erfolgreich. Bei den ersten grafischen Läufen meldete der Nutzer erneut ein Verschieben des Fensters. Der Hinweis kam während des 22:12:50 UTC / 23:12:50 MEZ gestarteten festen Vergleichslaufs. Dieser und der erste Weltlauf waren vollständig, aber viele Frames wurden bei inaktivem Fenster gemessen (166.354 von 372.728 und 221.609 von 416.337). Die Rohdaten vor der Korrektur bleiben lokal in `benchmarks/win11-v03/`. Der nächste laufende Messdurchgang wurde gezielt beendet, um das Nutzerfeedback zur Bilddarstellung umzusetzen. Er war kein vollständiger Messlauf.
- Der Nutzer bemerkte, dass Straßen und Objekte besonders im unteren Bildbereich zu früh abgeschnitten wurden. Die frühere 48/128-Tiefeneinstellung war für die größere Welt unzureichend. Die Ursache wurde mit zwei real gerenderten Boxmarkierungen reproduziert, die trotz passender Bildprojektion außerhalb der alten Near-/Far-Plane lagen. Eine an die sichtbare Höhe, Neigung und den Zoom angepasste Blickdistanz und Far-Plane beheben dies (D-024). Beide Tiefengrenzen wurden über vier zusätzliche Logikfälle sowie tatsächlichen DX12-Readback geprüft. Alle sieben angrenzenden authored Regionen bleiben bei Zoom 0,125 und Pitch 10° sichtbar. Der Boxen-Referenzmodus behält seinen bisherigen Projektionspfad. Neuer Release-Build und **40/40 Tests bestanden**, Weltprobe erneut erfolgreich einschließlich der bisherigen Zustands-/Rebase-Prüfung.
- Nächster Schritt: erneute vollständige grafische Benchmarkläufe mit korrigierter Tiefenreichweite, Rohdaten und CI auf korrigiertem Quellcommit abgleichen.

## v0.3 — 2026-12-19, finale Windows-11-Benchmarks und Abnahme (W-01 bis W-04/R-01/R-02/S-01/B-04)

Die Korrektur `885953bd0297abf416f5bcdbd08485f96827e934` wurde auf `origin/main` gepusht. Die abschließenden Benchmarks nutzten exakt diesen Quellcommit und einen sauberen Arbeitsbaum. Befehl für den festen Vergleichslauf und drei Wiederholungen des Weltlaufs:

```powershell
.\scripts\run-benchmark.ps1 -Scene boxes -Bodies 100 -Warmup 10 -Seconds 60 -Output benchmarks/win11-v03-final
.\scripts\run-benchmark.ps1 -Scene world -Warmup 10 -Seconds 60 -Output benchmarks/win11-v03-final
```

Messbedingungen am 19.12.2026 (23:20–23:25 MEZ): Windows 11 Pro x64 Build 26200, SDK 10.0.405, Runtime 10.0.16, MonoGame Native / DX12 / MGCB 3.8.6.1, BepuPhysics 2.4.0. AMD Ryzen 9 5950X (16 Kerne / 32 logische Prozessoren), 34.279.645.184 Bytes RAM, AMD Radeon RX 9070 XT, Treiber 32.0.31021.5001, Energieprofil Ausbalanciert. Native DX12-Handles vorhanden. Ausgabe 960 × 540 im Fenster, intern 480 × 270, Immediate Present. 100 einfache Originalobjekte, 10 s Aufwärmen + 60 s Messung. Fester Vergleichslauf mit v0.1-/v0.2-Boxenaufbau. Weltläufe mit acht authored Regionen, Relevanzwechsel, periodischen vertikalen Geschwindigkeitsereignissen, separater Kameraroute und vollständigem Zoom-/Neigungs-/Drehbereich.

| Start MEZ / Modus | Dauer (s) | Frame-Stichproben | FPS (Frameintervalle) | p50 (ms) | p95 (ms) | p99 (ms) | Schlechtester Frame (ms) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 23:20:08 / fest | 60,000057 | 377.858 | 6.297,63 | 0,1385 | 0,2993 | 0,6685 | 9,2904 |
| 23:21:25 / Welt 1 | 60,000048 | 426.495 | 7.108,24 | 0,1191 | 0,2306 | 0,6731 | 9,6604 |
| 23:22:42 / Welt 2 | 60,000082 | 423.668 | 7.061,12 | 0,1191 | 0,2349 | 0,6738 | 88,8460 |
| 23:23:58 / Welt 3 | 60,000011 | 412.977 | 6.882,95 | 0,1244 | 0,2528 | 0,6805 | 9,7355 |

| Lauf | Update-Mittel (ms) | Simulation pro Update, Mittel (ms) | Draw-Mittel (ms) | Wache Boxen, Mittel | Peak Working Set (MiB) | Max. Sichtaufbereitung (ms) | Max. Fokuswechselzeit im Update (ms) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Fest | 0,002205 | 0,000681 | 0,065796 | 42,21 | 430,06 | – | – |
| Welt 1 | 0,002002 | 0,000386 | 0,032618 | 10,42 | 453,95 | 0,8653 | 1,4102 |
| Welt 2 | 0,002084 | 0,000376 | 0,033002 | 10,40 | 453,54 | 3,4229 | 1,5127 |
| Welt 3 | 0,002159 | 0,000435 | 0,036894 | 10,42 | 450,64 | 0,8812 | 1,9006 |

In allen vier finalen Läufen 3.599 Simulationsschritte, null überlastete Updates, null inaktive Fensterframes und maximaler Rückstand unter einem 60-Hz-Tick (16,666633 ms). Der feste Boxenlauf hatte 11 Resets, eine statische Bodenbox und zwei Shapes. Alle drei Weltläufe hatten dieselben Übergangszahlen und durchgehend 100 Originalobjekte ohne Szenenreset. 20–49 volle Bepu-Körper, bis 49 wache aktive Körper, bis 52 reduzierte und bis 100 schlafende Objekte, 0–80 sichtbare dynamische Boxen, maximal fünf physikseitige und sieben sichtseitig geladene Regionen. Je 11 Fokuswechsel, 363 Körperübergänge, 2 tatsächliche Regionsübertritte und 3.022 geplante reduzierte Updates, maximal neun pro Tick. Physikseitig 24 Ladungen und 20 Entladungen, sichtseitig 61 Ladungen und 54 Entladungen. Die durchschnittliche Sichtaufbereitung pro Update lag bei 0,000489–0,000554 ms.

Allokationen einschließlich Recorder (die Frame-Stichproben enthalten die erweiterten Weltzahlen): Fest 222.138.616 Bytes, Welt 1/3 229.044.072 Bytes, Welt 2 229.025.080 Bytes. Je eine Collection pro GC-Generation. Die gemessenen Frameintervalle umfassen auch Present und System-Scheduling. GPU-Zeit wurde nicht separat gemessen (`gpuTimeMs: null`). Die FPS sind Messwerte der einfachen, teils reduzierten Testwelt unter den angegebenen Bedingungen. Die vollständige gemischte 100-Objekte-Last bleibt ein späterer Meilenstein.

Im zweiten Weltlauf wurden drei Frameintervalle von 88,846 / 74,239 / 71,3021 ms bei aktivem Fenster gemessen (Ticks 1590, 1614, 1715). Beim längsten Frame lagen die zugeordneten CPU-Zeiten für Update/Draw/Sichtaufbereitung bei 0,0035 / 0,0400 / 0,0006 ms, Fokuswechsel 0 ms. Der Anteil außerhalb dieser Messpunkte ist nicht genauer aufgelöst. Die Festzeituhr hat den entstandenen Rückstand innerhalb der maximal acht Nachholschritte pro Update aufgeholt. Die vollständige Tickzahl blieb erhalten, kein überlastetes Update. Der folgende dritte Weltlauf hatte einen schlechtesten Frame von 9,7355 ms. Die drei langen Intervalle sind vollständig in den Rohdaten erhalten.

Die unabhängige Prüfung aller vier finalen CSV-/JSON-Paare und `environment.json` ergab **1.640.998 geprüfte Frame-Stichproben**. Monotone Frame-/Tickfolge, Zeit-/Perzentilwerte, Kamera-/Fokusrouten, Objekt-/Regions-/Lade-/Übergangszähler, Rückstand und Tickbudget wurden rekonstruiert. Zusätzlich wurden 8.989 Tick-Stichproben der drei Weltläufe mit den korrespondierenden Ticks des headless CPU-Weltlaufs abgeglichen (je einmal pro beobachtetem Tick und Lauf, 3.000, 2.989 und 3.000). Physikkörper, Aktivitätszustände, statische Körper, Shapes, Lade-/Regions-/Körperübergänge und reduzierte Arbeitszähler waren bei jedem verglichenen Tick identisch. Elf Ticks im zweiten GPU-Lauf wurden durch Mehrfachschritte in einem Update ohne zwischenliegendes Frame überbrückt. Die separate Prüfung der beiden vollständigen Messungen vor der Tiefenkorrektur umfasste 789.065 weitere Frame-Stichproben und 3.000 identische CPU-/GPU-Zustandsticks. Der absichtlich beendete dritte Vorlauf wurde als unvollständig identifiziert. Alle Daten wurden erhalten. Lokale Rohdaten in `benchmarks/win11-v03-final/` und `benchmarks/win11-v03/`. SHA-256, abgeleitete Prüfberichte und Prüfskript in `benchmarks/acceptance-v03/benchmark-verification.json`, `benchmark-verification-before-depth-fix.json` und `verify_benchmarks.py`.

### Abschlussprüfungen am korrigierten Quellstand

- `dotnet clean StrataEngine.slnx -c Release`, Tool-Restore, Locked-Restore und Release-Build erfolgreich, 0 Warnungen / 0 Fehler. Kompilierter Shader-Header `XNBG`, MGFX 11 Profil 2 (DX12). `dotnet test tests/Strata.Tests/Strata.Tests.csproj -c Release --no-build --no-restore` erneut **40 bestanden / 0 fehlgeschlagen / 0 übersprungen**, 689 ms. TRX `tests/Strata.Tests/TestResults/windows-v03.trx`.
- Alle DX12-Grafikdiagnosen `--verify-renderer`, `--verify-camera benchmarks/acceptance-v03/camera-final`, `--verify-controls` und `--verify-world benchmarks/acceptance-v03/world-depth-final` erneut Exitcode 0. Die sechs Kamera-PNGs und neun Welt-PNGs wurden bytegenau reproduziert. Sichtprüfung der authored Szenen einschließlich kompletter Übersicht und weit entferntem Testort. Die Vorher-/Nachher-PNGs `09-wide-shallow-before.png` und `08-wide-shallow.png` zeigen den tatsächlich abgeschnittenen und wieder sichtbaren unteren Bereich der authored Welt bei Zoom 0,125, Pitch 10°. Ein DX12-Pixeltest reproduzierte das Abschneiden einer vorderen und einer hinteren Markierungsbox mit den alten Tiefenebenen und bestätigte beide bei angepasster Projektion. Beide lokalen Renderursprünge am entfernten Standort erzeugten identische 129.600 Pixel. Eingabeprüfung über dieselben gepufferten Handler der Sandbox. Eine physische Tastaturprüfung wurde nicht durchgeführt.
- CPU-Regression `--physics-baseline benchmarks/acceptance-v03/cpu-physics`: 300 Aufwärmticks und 3.000 Mess-Ticks bei 60 Hz. 100 Boxen, 1 statischer Körper, 2 Shapes, 9 Resets. Mittel 0,168443 ms pro Tick, p50 0,0674 ms, p95 0,4849 ms, p99 0,5271 ms, Maximum 1,7357 ms. Unabhängiger CSV-Abgleich erfolgreich.
- CPU-Weltbasislauf `--world-baseline benchmarks/acceptance-v03/cpu-world-verification`: 300 Aufwärmticks, 3.000 gemessene Ticks (50 s), bis 49 volle Physikkörper, 5 Physikregionen, 52 reduzierte Objekte. 9 Fokuswechsel, 315 Körperübergänge, 2 Regionsübertritte, 2.680 geplante reduzierte Updates (höchstens 9 pro Tick), 20 Ladungen und 18 Entladungen, 100 Objekte zum Ende schlafend. Mittel 0,087552 ms pro Tick, p50 0,0736 ms, p95 0,1551 ms, p99 0,2393 ms, Maximum 3,4951 ms, maximaler Fokuswechsel 3,4163 ms. CPU-Rohdaten erfolgreich mit JSON und den drei grafischen Weltläufen abgeglichen.
- [Windows-CI 50547088499](https://github.com/LiquidPat/StrataEngine/actions/runs/50547088499) für `885953b` mit `success`. Alle Schritte erfolgreich, darunter frischer Locked-Restore, Release/HLSL, Headerprüfung, Tests, Benchmarkskript-Syntax, beide CPU-Basisläufe und drei Artifact-Uploads. [Tests](https://github.com/LiquidPat/StrataEngine/actions/runs/50547088499/artifacts/17332549790), [CPU-Physik](https://github.com/LiquidPat/StrataEngine/actions/runs/50547088499/artifacts/17332579700), [CPU-Welt](https://github.com/LiquidPat/StrataEngine/actions/runs/50547088499/artifacts/17332734269). Hardware-GPU-Prüfungen wurden auf Windows 11 lokal ausgeführt.

### Abnahmestand v0.3

| ROADMAP / Anforderung | Ergebnis |
| --- | --- |
| W-01: handgebaute, erweiterbare Regionendaten | Bestanden – acht authored Regionen, Laufzeitdaten aus JSON, neue Region erkannt, räumliche Abfragen und fehlerhafte Ladevorgänge getestet |
| W-02: Koordinatenpräzision (Arbeitsannahme) | Bestanden für v0.3 – positive/negative Zellgrenzen, lokale Physikkoordinaten, GPU-Rebase bei (10000,10000) pixelidentisch. Die Gesamtweltgröße A-001 bleibt offen. |
| W-03: Offscreen-Simulation unabhängig von der Kamera | Bestanden – gleiche vollständige Weltobjektzustände bei sichtbarer und weggerichteter Kamera, Zustandstickvergleich der CPU-/GPU-Berichte, reduzierte isolierte Fallbewegung und Schlaf gegen Vollphysik geprüft |
| W-04: konsistente Regionswechsel und begrenzte Arbeit | Bestanden – zwei tatsächliche Regionsübertritte, wiederholte Fokus-/Residency-Rundläufe mit stabilen IDs und Bewegungszuständen, analytische Nachholung von höchstens sechs Ticks, gemessene Körper-/Regions-/Aktivitätszahlen |
| R-01/R-02: Regression und Sichtweite | Bestanden – drei Render-Ausgabegrößen, Pixelstabilität, Kamera-Grenzen, Nutzerhinweis zur unteren Bildkante reproduziert und mit angepasster Tiefenreichweite korrigiert |
| B-04/S-01/P-02/P-04: Windows-Build, Messung und Festzeit | Bestanden – 40 Tests, vier finale Grafikläufe, zwei CPU-Regressionen, unabhängiger Rohdatenabgleich und Windows-CI |

**v0.3 abgeschlossen.** Welt-Streaming, vollständige und reduzierte Simulation sowie die Tiefenkorrektur sind für die authored Testwelt nachgewiesen. Reduzierte dynamische Boxen verwenden die dokumentierte Bodenannäherung. Laufender Objektzustand bleibt während der Sitzung im Weltmodell erhalten. Persistente Speicherformate, das Größenszenario gemäß der noch unbestätigten Annahme A-001 und die verbindliche gemischte 100-Objekte-Leistungsabnahme werden in den abhängigen späteren Phasen geprüft. Der nächste Meilenstein ist v0.4 (Fahrzeuge, V-01/V-02).

## v0.4 — Fahrzeuge (Umsetzung und Vorprüfung)

- `Strata.Vehicles`, `RigidBodySpace`, Fahrzeug-Teststrecke und `RenderMesh` implementiert. Die vier Reifen fragen den tatsächlich berührten Untergrund per Bepu-RayCast ab. Die vom Nutzer bestätigte Untergrundabhängigkeit ist in V-01, ROADMAP, Konzept und D-025 beschrieben. Lokale plastische Verformung wird aus gelösten Kontaktimpulsen berechnet, die Kollisionsform wird aktualisiert. Der unabhängige 60-Hz-Festzeittakt bleibt erhalten.
- Release-Build lokal auf Windows 11 erfolgreich (0 Warnungen / 0 Fehler), **49 Tests bestanden**, darunter neun Fahrzeugtests. Der eigene DX12-Pfad bestätigte gepufferte Fahr-/Brems-/Kameraeingaben, einen tatsächlichen Frontstoß (7.255,9 Ns, 0,320 m Delle, 1.891 veränderte GPU-Pixel bei identischer Kamera) und einen Seitenstoß (4.764,9 Ns, 0,331 m, abweichende Geometrie). Fünf PNGs überprüft. Befehle und Steuerung in README.md.
- Kontrollierter CPU-Fahrversuch: 12 m/s Anfangsgeschwindigkeit, Bremsweg bis unter 0,35 m/s auf Asphalt 7,91 m, Schotter 13,24 m, Eis 40,64 m. Radlasten und lokale Kollisionsimpulse in `benchmarks/acceptance-v04/vehicle-check/`. 20-Fahrzeug-CPU-Vorlauf mit 3.000 Mess-Ticks erfolgreich, 240.000 Reifenabfragen/-kontakte, 1.660 wirksame Impulsschäden, 960 Collider-Aktualisierungen. Kontinuierlich 20 Fahrzeugkörper; 122 Shapes am Ende. Die abschließenden Wiederholungs- und grafischen Budgetmessungen stehen aus.

### Abschlussmessungen v0.4 (2026-12-19/20)

Implementierungscommit `9fc10c2a2fd1886cb9868bce3b8404e8cf5741bf`, sauberer Arbeitsbaum in jedem `environment.json`. Windows 11 Pro x64 Build 26200, Ryzen 9 5950X (16 Kerne / 32 Threads), AMD Radeon RX 9070 XT (32.0.31021.5001), 34.279.645.184 Bytes RAM, Energieprofil Ausbalanciert. .NET SDK 10.0.405 / Runtime 10.0.16, MonoGame Native / DX12 Runtime / MGCB 3.8.6.1, Bepu 2.4.0. 960 × 540 Ausgabe, 480 × 270 intern, Immediate Present, Fenster, ohne Debugger. Je 10 s Aufwärmen + 60 s Messdauer, definierte Kamera und Festzeitsequenz; Resetkosten enthalten.

| Lauf | Frames | FPS | p50 / p95 / p99 (ms) | Max. Frame (ms) | Rollendes 1-s-Minimum (FPS) | Inaktive Fensterframes |
| --- | ---: | ---: | --- | ---: | ---: | ---: |
| Fahrzeuge 1 | 336.724 | 5.612 | 0,147 / 0,329 / 0,898 | 13,004 | 4.409 | 43.263 |
| Fahrzeuge 2 | 320.249 | 5.337 | 0,157 / 0,345 / 0,892 | 15,952 | 4.331 | 0 |
| Fahrzeuge 3 | 333.032 | 5.551 | 0,152 / 0,302 / 0,866 | 13,491 | 4.890 | 0 |
| Boxen fest | 399.022 | 6.650 | 0,128 / 0,228 / 0,615 | 13,194 | 3.814 | 249.713 |
| Fahrzeuge 4 | 350.673 | 5.844 | 0,149 / 0,295 / 0,624 | 12,837 | 4.615 | 0 |

Die erste Fahrzeugmessung wurde wegen zeitweilig inaktivem Fenster durch die vierte vollständig aktive Messung ergänzt. Die Boxenmessung dient als technische Regression und enthält ebenfalls eine inaktive Phase; daher nur eingeschränkt mit den früheren Vordergrundmessungen vergleichbar. Alle Frames bleiben in den Berichten erhalten. Kein Frame über 33,33 ms, keine überlasteten Updates, in allen fünf Läufen 3.599 Simulationsschritte und maximaler Rückstand unter einem Tick (16,666633 ms). Das rollende Sekundenminimum wurde aus abgeschlossenen Frameintervallen berechnet. GPU-Zeit wurde nicht separat gemessen. Keine gemischte 100-Objekte-Gesamtlast.

In jedem der vier Fahrzeugläufe 20 wache Fahrzeugkörper, 25 statische Körper, 122 Shapes, 7–20 sichtbare Fahrzeuge, 287.920 Reifenkontaktabfragen und Treffer, 1.992 wirksame Impulsschäden, 1.152 Shape-Aktualisierungen und 1.152 GPU-Mesh-Uploads, 11 Resets. Maximum des gelösten Normalimpulses 9.985,928 Ns; maximaler Vertexversatz 0,42000008 m (Rundungsabweichung am Grenzwert 0,42 m). Der Mittelwert der CPU-Simulationszeit pro Update liegt bei 0,001292–0,001713 ms (inklusive Updates ohne Simulationstick), Draw bei 0,065489–0,075886 ms. Peak Working Set 529–546 MB, Allokationen einschließlich Recorder 405–409 MB. Die CPU-Messung mit 300 Aufwärmticks und 3.000 Mess-Ticks erfasst einen vollständigen 20-Fahrzeug-Tick inklusive Reifenabfragen, Collider-Updates und Resets: 0,358249 ms Mittel, p50 0,2949 ms, p95 0,7946 ms, p99 0,9847 ms, max. 4,5072 ms. 240.000 Kontakte, 1.660 wirksame Impulsschäden, 960 Collider-Aktualisierungen, stabile 122 Shapes und neun Resets.

| Fahrzeug-Messung | Asphalt | Schotter | Eis |
| --- | ---: | ---: | ---: |
| Reibkoeffizient (Arbeitswert) | 1,00 | 0,55 | 0,18 |
| Bremsweg ab 12 m/s (m) | 7,91 | 13,24 | 40,64 |
| Zeit bis unter 0,35 m/s (s) | 1,30 | 2,17 | 6,60 |
| Lenktest (Yaw nach 90 Ticks, Grad) | 72,60 | 42,18 | 16,41 |

600 kg Ladung vorne bzw. hinten verschoben den Schwerpunkt entlang Z auf +0,426 m bzw. −0,491 m, die vordere/hintere statische Achslast auf 11.115 / 5.562 N bzw. 5.142 / 11.535 N. Das 1.100-kg-Fahrzeug erreichte nach einer Sekunde 6,328 m/s und das 1.700-kg-Fahrzeug mit Vorderlast 4,539 m/s. Hohe Ladung erhöhte den Schwerpunkt von 0,076 auf 0,270 m. Die Tests decken zusätzlich Reifenkoeffizienten auf gleichem Material, unterschiedliche Oberflächen links/rechts, Kraftbegrenzung und fehlende Haftung ohne Bodenkontakt ab. Die Shape-Ersatzprüfung bestätigt unveränderte Pose, Geschwindigkeit, Masse und Shape-Zahl. Drei Aufprallversuche ergeben Front 5 m/s: 2.067,932 Ns, 0,259 m Delle; Front 16 m/s: 7.255,856 Ns, 0,320 m; Seite 16 m/s: 4.764,922 Ns, 0,331 m, lokalisierte Versätze mit unverformter gegenüberliegender Seite. Alle Geometrievertices innerhalb ihrer aktualisierten Kollisionsproxy-Bounds.

### Abschlussprüfungen

- Frischer Clean/Tool-/Locked-Restore und Release-Build, 0 Warnungen / 0 Fehler, Shaderheader `XNBG`, MGFX 11 Profil 2. **49/49 Tests** bestanden, 0 übersprungen; TRX `tests/Strata.Tests/TestResults/windows-v04.trx`.
- `--verify-renderer`, `--verify-camera`, `--verify-controls`, `--verify-world`, `--verify-vehicles` alle Exitcode 0 auf tatsächlichem AMD-DX12-Gerät. Fünf Fahrzeug-PNGs bytegenau reproduziert. Front-/Seitenschäden sichtbar und unabhängig vom Kamerawinkel berechnet; das identische Prüfkamerabild mit Frontschaden unterscheidet sich um 1.891 der 129.600 Pixel. Eingabeprüfung über die gepufferten Sandbox-Handler.
- CPU-Regressionen `--physics-baseline` (100 Boxen, Mittel 0,1619996 ms je Tick, p99 0,5489 ms, Max. 1,586 ms) und `--world-baseline` (Mittel 0,085181 ms, p99 0,2316 ms, Max. 4,4492 ms, 315 Körperübergänge und zwei Regionsübertritte) erfolgreich. `--vehicle-check` und `--vehicle-baseline` erfolgreich.
- Unabhängiger Python-Rohdatenabgleich: 1.739.700 Frame-Stichproben, 12.000 übereinstimmende CPU-/GPU-Ticks aus allen vier Fahrzeugläufen (Körper-, Reifen-, Kraft-, Impuls-, Shape- und Schadenszähler), 5.672 einzelne Radmessungen und 44 gelöste Kontaktpunkte. Zeitwerte, einschließlich Perzentile und Tickrückstand, reproduziert. Berichte, SHA-256 und Prüfskript in `benchmarks/acceptance-v04/final/`, grafische Rohdaten in `benchmarks/win11-v04/`.
- [Windows-CI 50550508212](https://github.com/LiquidPat/StrataEngine/actions/runs/50550508212): success am Implementierungscommit; Build/Shaderheader, Tests, Skriptsyntax, CPU-Physik, Welt, kontrollierte Fahrzeuge und 20-Fahrzeug-Baseline sowie alle vier Artifact-Uploads erfolgreich. [Fahrzeugmessungen](https://github.com/LiquidPat/StrataEngine/actions/runs/50550508212/artifacts/17333929700), [Tests](https://github.com/LiquidPat/StrataEngine/actions/runs/50550508212/artifacts/17334388590).

| Abnahme | Ergebnis |
| --- | --- |
| V-01 | Bestanden — tatsächliche Masse, Schwerpunkt, Radlast, Reifen-/Materialhaftung, Bremsung, Lenkung und Mischuntergrund |
| V-02 | Bestanden — gelöste Kontaktimpulse, lokale sichtbare plastische Biegung, aktualisierte Kollisionsformen und unveränderte Körperparameter |
| S-01 / P-04 / B-04 | Bestanden — unabhängige Festzeit, Windows-DX12, reproduzierbare Budgetmessungen, Rohdatenabgleich und CI |

**v0.4 abgeschlossen.** Das RayCast-Reifenmodell und die plastische, begrenzte Mesh-Verformung mit segmentweisen Kollisionsboxen sind der nachgewiesene Prototyp. Die Fahrzeuge werden in der eigenen Teststrecke simuliert. Persistenz, gemeinsame gestreamte Weltintegration, weitere Materialbedingungen sowie die vollständige gemischte 100-Objekte-Leistungsabnahme bleiben spätere Arbeit.

## Zwischenschritt v0.4.1 — erste 3D-Pixel-Renderstil-Studie (2026-12-20)

Der Nutzer hat nach Abschluss von v0.4 eine optische Weiterentwicklung auf Basis gefilterter 3D-Grafik beauftragt und zwei Bildreferenzen (Waldlichtung und Fahrzeug-Diorama) bereitgestellt. Aus den Referenzen wurden Materialstrukturen, abwechslungsreiche Grüntöne, räumliche Schlagschatten und abgestufte Beleuchtung als gestalterische Schwerpunkte abgeleitet. Die erste eigene Testszene verbindet eine von Hand arrangierte Baumgruppe, Steine, Werkstatt und zwei Modelle aus v0.4. Der neue DX12-Effekt `PixelStyle` nutzt gerichtetes Licht, quantisierte Farbtöne, objekt-/weltgebundene Materialvariation und 1.024 × 1.024 Schatten-Depth-Map mit PCF. Steuerung und Befehle in README.md.

Release-Build erfolgreich, 49/49 Logiktests bestanden. DX12-GPU-Probe `--verify-style`: 17.069 Pixel werden durch tatsächliche Lichtverdeckung abgedunkelt, 38.526 Pixel ändern sich durch die Materialmuster; ein leerer Schattenpass entspricht exakt der Ansicht ohne Schatten. Identische Pixel nach Rückkehr zu derselben Kamera. Sechs Vergleichs-PNGs in `benchmarks/style-study/final/` visuell geprüft. Renderer-, Kamera-, Welt- und Fahrzeug-DX12-Regressionen erfolgreich. Der Renderstil ist als erster visueller Prototyp angelegt; spätere künstlerische Ausgestaltung und Großwelt-Schattenreichweite sind weitere Iterationen.

Grafikbudget `--style-budget`, sauberer Implementierungscommit `be4061faea0f2ff3901936f1867ea07c206a553c`, dieselbe Windows-11-Hardware und Toolchain wie v0.4, 960 × 540 Ausgabe, 480 × 270 intern, Immediate Present, je 3 s Warmup und 15 s Messung, gleiche feststehende 3D-Szene und Kamera. Beide Messphasen durchgehend aktives Fenster. Klassischer Stil: 96.059 Frames, 6.403,89 FPS, p50 0,1358 ms, p95 0,2148 ms, p99 0,6055 ms, Max. 5,2467 ms, Draw-Mittel 0,031028 ms. Beleuchteter Stil mit Schlagschatten: 79.960 Frames, 5.330,66 FPS, p50 0,1726 ms, p95 0,2299 ms, p99 0,6292 ms, Max. 8,0855 ms, Draw-Mittel 0,050500 ms. Separate GPU-Zeit nicht erfasst. Die 176.019 Rohframe-Intervalle und Perzentile wurden unabhängig bestätigt (`benchmarks/style-study/budget-final/verify.py`, `verification.json`). Der gemessene Mehraufwand betrifft diese begrenzte Studie; das Budget für große dynamische Weltregionen ist weiter offen.

[Windows-CI 50552493491](https://github.com/LiquidPat/StrataEngine/actions/runs/50552493491) erfolgreich für `be4061f`: Locked-Restore, Release/HLSL (einschließlich `PixelStyle.xnb` und DX12-Header), alle 49 Tests, CPU-Regressionen, kontrollierte Fahrzeuge und Artefakte. Die erste lokale Renderstil-Studie ist technisch geprüft und veröffentlicht. Die gestalterische Weiterentwicklung kann anhand der vom Nutzer bereitgestellten Referenzen fortgesetzt werden.
