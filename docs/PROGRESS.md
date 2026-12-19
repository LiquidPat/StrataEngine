# Fortschritt

Stand: 2026-12-19. **v0.1 in Umsetzung.** Core/Physik, Renderer und Sandbox vorbereitet; Windows-11-Grafik- und Benchmarkabnahme offen. Die ursprüngliche Dokumentationsbestandsaufnahme bleibt unten als Historie erhalten.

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

Diese Punkte sind **offen**, nicht bestanden. Sie verhindern die Dokumentation nicht; v0.1 darf ohne seine Windows-Nachweise nicht als abgeschlossen gelten.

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
- [CI-Lauf 50535361627](https://github.com/LiquidPat/StrataEngine/actions/runs/50535361627) startete auf Windows Server 2025, Build 26100. Er brach im Job-Setup ab: GitHub Actions konnte den offiziellen SHA `26b0ec14cb23fa6904739307f278c14f94c95bf1` von `actions/setup-dotnet` trotz bestätigter Git-Referenz nicht auflösen. Restore, Build, Tests und CPU-Basislauf wurden in diesem Versuch nicht ausgeführt.
- Die erste Retry-Änderung `009f557` korrigierte die fehlerhafte Referenz noch nicht. Vollständigen SHA `26b0ec14cb23fa6904739307f278c14f94c95bf1` anhand des offiziellen Release-Tags v5.4.0 erneut abgerufen und eingesetzt; alle drei Actions auf vollständige Release-SHAs geprüft. Erneuter CI-Lauf folgt.
