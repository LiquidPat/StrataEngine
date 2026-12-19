# Roadmap

Stand: 2026-12-20. Der Dokumentationsstart sowie v0.1 bis v0.4 einschließlich Windows-11-/GPU-Abnahme sind abgeschlossen. Diese Phasen beruhen auf den zugänglichen Anforderungen. Der frühere Detailplan aus `Engine_Konzept_v0.1.md` war nicht verfügbar.

## v0.1 — Technische Grundlage und verifizierte Testszene

**Ziel:** Eine kleine, reproduzierbar baubare Windows-Grundlage, die den vorgesehenen Stack tatsächlich verwendet und spätere Arbeit messbar macht.

**Status:** Abgenommen. Der Release-Build, reale DX12-/HLSL-Prüfungen, Sandbox-Kontrolltest, visuelle Fenster-/Zoomprüfung und drei grafische Basisläufe sind in [PROGRESS.md](PROGRESS.md) dokumentiert.

### Umfang

1. Repository und Dokumentation prüfen. Installierte Werkzeuge erfassen. Ein unterstütztes .NET SDK und zusammenpassende stabile MonoGame-/Content-/BepuPhysics-2-Versionen anhand offizieller Quellen auswählen und exakt pinnen. Paketkandidaten aus DECISIONS.md erneut prüfen.
2. Nur die benötigten Projekte anlegen: kleiner Core, Rendering-/Physik-Grenze, Windows-Sandbox und passende Tests. SDK-Konfiguration, gezielte Ignore-Regeln und zentrale Paketversionen ergänzen, soweit benötigt. Noch keine leeren Module für sämtliche späteren Funktionen.
3. WindowsDX12 und HLSL nachweisen: Restore, Build, echter Windows-11-Start, tatsächlich verwendetes Backend, eigener Shader, Tiefentest und Render-Target. Kein Fallback auf ein anderes Grafik-Backend.
4. Eine kleine 3D-Szene aus einfacher Geometrie mit Pixel-Art-Ausgabe und begrenztem Grundzoom aufbauen. Orthografische Projektion ist Arbeitsannahme A-004. Die endgültige Kamera mit Rotation/Neigung folgt in v0.2.
5. BepuPhysics 2 mit fester Zeitschrittsteuerung integrieren. Einfache Körper fallen und kollidieren mit einer statischen Testfläche; Pause/Einzelschritt oder gleichwertige Diagnose ermöglicht Prüfung. Physik läuft unabhängig von der Renderfrequenz.
6. Einen reproduzierbaren Basislauf mit bis zu 100 einfachen Körpern und Frame-/Subsystem-/Objektmessung bereitstellen. Dies ist ausdrücklich noch kein vollständiger 100-Objekte-Leistungsnachweis.
7. Sinnvolle Tests für Zeitsteuerung, Lebenszyklen und Physik-Integration ergänzen. Einen Windows-Build-/Test-Workflow einrichten, soweit die vorhandene Infrastruktur dies erlaubt; ein Windows-CI-Runner ersetzt keinen Windows-11-GPU-Funktionstest.
8. Genaue Build-/Test-/Start-/Benchmark-Befehle in README.md und tatsächliche Ergebnisse in PROGRESS.md dokumentieren.

### Nicht Teil von v0.1

Großwelt/Streaming, vollständige Offscreen-Simulation, Fahrzeuge, Biegung, Baumbruch, Feuer, Wetter/Jahreszeiten, fertiger Editor, Mod-Laufzeit, Linux, macOS, Multiplayer und Terrain-/Gebäudezerstörung. Die letzten drei bleiben auch außerhalb dieses Meilensteins ausgeschlossen. Keine zusätzliche Engine oder neue Grafik-API zur Umgehung eines Blockers.

### Abnahme

- Ein frischer Checkout lässt sich mit dokumentierten, fixierten Werkzeugen unter Windows wiederherstellen und bauen.
- Windows 11 startet die Szene; DirectX 12 ist als tatsächliches Backend belegt. HLSL, 3D-Tiefentest, Pixel-Ausgabe und Fenstergrößenwechsel wurden geprüft.
- Einfache Physikkörper kollidieren stabil; Tests und Beobachtung belegen die Trennung von Simulations- und Renderzeit.
- Der Basislauf lässt sich reproduzieren und liefert echte Messdaten mit Umgebungsangaben. Keine Behauptung, dass die spätere gemischte Last bereits 60/30 FPS erreicht.
- README, DECISIONS und PROGRESS spiegeln das Ergebnis. Fehlende Windows-/GPU-Prüfungen halten den Meilenstein offen, auch wenn Core und Build bereits fertig sind.

### Vorgehen bei fehlender Zielumgebung oder Backend-Problemen

Auf einem Arbeitsrechner ohne Windows/GPU können Dokumentation, Projektstruktur und geeignete isolierte Logik vorbereitet werden. Fehlende Tests bleiben ausdrücklich offen. Bei fehlendem SDK ist zunächst dessen Verfügbarkeit zu klären; kein Produktport auf den Arbeitsrechner. Bei belegter DX12-Inkompatibilität den genauen Fehler und eine konkrete Entscheidungsvorlage dokumentieren, keine Ersatztechnologie eigenmächtig einführen. Unabhängige Arbeiten fortsetzen.

## v0.2 — Renderer und Kamera (R-01/R-02)

**Ziel:** Wiederverwendbarer eigener Renderablauf mit 3D-Tiefe, stabiler Pixel-Ausgabe und einem steuerbaren orthografischen Kameramodell.

**Status:** Abgenommen. Die tatsächlichen GPU-Readbacks, die visuellen Prüfungen, die Kamera- und Physikregression sowie die fünf grafischen Basisläufe einschließlich eines untersuchten Ausreißers sind in [PROGRESS.md](PROGRESS.md) dokumentiert. Nächster Meilenstein ist v0.3.

**Umfang und Abnahme:**

- Eigene Szenenübergabe und HLSL-Pfad ohne Physikabhängigkeit im Renderer; Render-Target 480 × 270, DX12-Tiefentest sowie Point-Ausgabe mit ganzzahliger Vergrößerung und Verkleinerungsfall auf der Ziel-GPU prüfen.
- Weiter, konfigurierbarer Zoom (Standard 0,125–8) sowie separat zuschaltbare horizontale Drehung und Neigung (Standard 10–75°), Pan und Rückkehr zur festen Kamera. Grenzen, endliche Projektion sowie Eingaben überprüfen.
- Bei unverändertem Zoom und Blickwinkel Subpixelverschiebung stabil und Verschiebung um einen internen Pixel exakt prüfen. Nah-, Fern-, Dreh- und Neigungsansichten per GPU-Readback und visueller Prüfung belegen.
- Regressionstests für die bestehende Zeitsteuerung und Physik ausführen. Den 100-Boxen-Basisbenchmark mit festem Blick und wiederholbarer Kamerafahrt aktualisieren und auf Windows 11 messen. Die Ergebnisse und Arbeitsparameter dokumentieren.

## v0.3 — Welt und Simulationszustand (W-01 bis W-04)

**Ziel:** Datengetriebene handgebaute Regionen einer zusammenhängenden 3D-Welt. Die Kamera kann unabhängig vom autoritativen Weltzustand navigieren.

**Status:** Abgenommen. Acht authored Regionen, kontrollierte Residency- und Simulationsübergänge, Präzisionsprüfung am entfernten Prüfort, die Korrektur abgeschnittener Weltgeometrie, 40 automatisierte Tests, vier abschließende grafische Basisläufe und zwei CPU-Regressionsläufe sind in [PROGRESS.md](PROGRESS.md) belegt. A-001 bleibt als unbestätigte Gesamtweltgröße erhalten. Der nächste Meilenstein ist v0.4 (Fahrzeuge).

### Umfang und Abnahme

- Ein eigenes Weltmodul muss Regionskoordinaten, authored Geometrie, räumliche Abfragen und stabile Objekt-IDs verwalten. Eine zusätzliche Region wird aus einer Datendatei ohne Änderung der Engine-Logik geladen. Fehlgeschlagene Ladevorgänge lassen die bestehende Residency intakt.
- Sichtbare Regionen werden anhand der Kamera nachgeladen und freigegeben. Volle Physik verwendet ein begrenztes Gebiet um einen unabhängig festgelegten Simulationsfokus. Bewegte Objekte wechseln über Regionsgrenzen und beim Wechsel der Simulationsrelevanz konsistent zwischen voller, reduzierter und schlafender Simulation.
- Ein kontrolliertes Ereignis mit sichtbarer und abgewandter Kamera ausführen und Zustände vergleichen. Reduzierte isolierte Fallbewegung gegen volle Physik prüfen. Wiederholte Hin- und Rückwechsel, IDs, Körper-/Shape-Zahlen, Positions-/Geschwindigkeitszustand und begrenzte Nachholarbeit testen.
- Regionale lokale Koordinaten und Pixelstabilität am entfernt gelegenen Referenzpunkt um 10.000 Welteinheiten prüfen. Gültige Boden-/Objektgeometrie am nahen und fernen Bildrand auch bei flacher Kameraneigung und weitem Zoom erhalten. A-001 bleibt als nicht bestätigte Planungsgröße erhalten.
- Einen Windows-11-DX12-Prototyp mit handgebauten Testregionen zeigen und die bisherigen Renderer-/Kamera-/Physikprüfungen wiederholen. Einen CPU-Basislauf und reproduzierbare grafische 100-Boxen-Weltläufe mit Streaming, Fokuswechseln und Aktivitäts-/Regionszählern messen. Ergebnisse und Arbeitsparameter dokumentieren.

## Spätere Meilensteine

Die Reihenfolge ist ein Planungsvorschlag. Jeder Schritt aktualisiert Benchmark und Regressionstests; Performancearbeit beginnt nicht erst am Ende.

| Version | Schwerpunkt | Abnahmerichtung |
| --- | --- | --- |
| v0.4 | Fahrzeuge — abgenommen | Masse/Schwerpunkt, vom tatsächlichen Untergrund abhängiger Reifengrip und prozedurale Biegung; Kontakt-/Impulstests und Budgetmessungen (V-01/V-02), siehe PROGRESS.md |
| v0.4.1 | 3D-Pixel-Renderstil — erste Studie umgesetzt | Experimenteller Renderpfad mit Materialstruktur, gerichteter Beleuchtung, Schlagschatten und eigener Vergleichsszene. Bildreferenzen: Wald und Fahrzeug-Diorama, vom Nutzer bereitgestellt. DX12-Vergleich mit dem v0.4-Pfad, Schatten-/Materialtests, Budgetmessung und Sichtprüfung erfolgreich. Weitere Stiliterationen und Großweltintegration folgen. |
| v0.5 | Zerstörbare Objekte und Hitze | Bäume, Gegenstände, Feuer und Trümmerbudgets; keine Terrain-/Gebäudezerstörung (D-01 bis D-04); A-003 vor dauerhafter Schadenserhaltung entscheiden |
| v0.6 | Umwelt | Dynamisches Wetter, Jahreszeiten, Tag/Nacht; mit Offscreen-Zustand und Material-/Fahrzeugregeln verbinden (E-01/E-02) |
| v0.7 | Eigener Editor | Weltgestaltung, Objekt-/Materialparameter, Speichern/Laden, Vorschau in derselben Runtime (T-01) |
| v0.8 | Modding | Definierte Daten-/Asset-Erweiterung, Beispielmod, Versionsregeln; Code-Modding nur nach Entscheidung (T-02/T-03) |
| v0.9 | Integrierter Referenzbenchmark | 100 gemischte aktive Originalobjekte, Stressfälle, Offscreen/Zoom/Regionen und Speicherverhalten auf bestätigter Referenzhardware (B-01 bis B-04) |
| v1.0 | Stabilisierung und nutzbare Engine-Basis | Dokumentierte APIs/Arbeitsabläufe, Regressionen behoben, bestätigte Leistungsabnahme, reproduzierbare Windows-Auslieferung |

## Entscheidungen vor späteren Abnahmen

- Vor Großwelttests: Größenannahme 10 × 10 km, Regionsgröße und Koordinatenpräzision prüfen.
- Vor persistenter Zerstörung: bestätigen, ob Originalschäden über Regions- und Speicherwechsel erhalten bleiben sollen, und Speicherformat festlegen.
- Vor dem vollständigen Benchmark: Mischung 20/10/70, Hardware, Auflösungen, Stressprofil, Trümmerbudgets und Mindest-FPS-Auswertung bestätigen.
- Vor Editor-/Mod-Abhängigkeiten: konkrete Anforderungen und Werkzeugwahl dokumentieren.
- Linux benötigt einen eigenen späteren Auftrag und eine neue Backend-Prüfung. macOS ist ausgeschlossen.

## Arbeitsrhythmus

Pro Schritt: Bestand prüfen, begrenzte Änderung umsetzen, passende Prüfung ausführen, Ergebnisse und Einschränkungen festhalten, nächsten Schritt benennen. Neue Ideen kommen als offene Punkte in DECISIONS.md oder die spätere Roadmap; sie vergrößern nicht automatisch den aktuellen Auftrag.
