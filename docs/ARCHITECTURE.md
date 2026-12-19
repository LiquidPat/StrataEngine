# Technische Architektur

Stand: 2026-12-19. Grundgerüst v0.1 umgesetzt und abgenommen; nachfolgende Architektur als Entwurf. Die Modulnamen beschreiben Verantwortlichkeiten; es sollen nur die im aktuellen Meilenstein benötigten Projekte entstehen. ECS-Bibliothek, Job-System, Editor-Toolkit und Mod-Sprache sind nicht ausgewählt.

## Implementierte Modulgrenzen in v0.1

- `Strata.Core` enthält die Festzeitsteuerung, unveränderliche Pose-Snapshots und Framezeitstatistik. Es benötigt keine Engine-Bibliothek.
- `Strata.Physics` referenziert Core und besitzt Bepu-Simulation, Shapes, Körper und Speicherpool; öffentliche Zustandsdaten verwenden `System.Numerics`.
- `Strata.Rendering` referenziert Core und MonoGame Native. Es zeichnet Snapshots in ein festes 3D-Render-Target und skaliert die Pixel-Ausgabe. Der Renderer prüft native DX12-Handles.
- `Strata.Sandbox` ist der WindowsDX12-Host. Er besitzt Testszene, Eingabe, HLSL-Content-Build, Runtime-Paket, Festzeit-Aufruf und Benchmark. `Strata.Tests` prüft Core und Physik isoliert. Spätere Module entstehen in ihren Meilensteinen.

Der aktuelle Host verwendet die reale verstrichene Zeit der monotonen `Stopwatch`; der Core führt maximal acht feste Schritte pro Update aus und erhält den verbleibenden Rückstand. Die Physikzustände werden nach dem Update als Snapshots in den Renderer übergeben. Im Basislauf werden Reset-Kosten mitgemessen. Windows-Release-Build und CPU-Basislauf wurden in CI und auf Windows 11 erfolgreich geprüft; dort bestanden auch der reale DX12-/HLSL-Readback, die Sandbox-Kontrollprobe und drei grafische Basisläufe (siehe [PROGRESS.md](PROGRESS.md)).

## Schichten und Abhängigkeiten

| Geplanter Bereich | Verantwortung | Darf nicht übernehmen |
| --- | --- | --- |
| `Strata.Core` | IDs, Zeit, grundlegende Daten und Lebenszyklen | Grafikgerät, Editor-UI, konkrete Spielregeln |
| `Strata.Simulation` | Feste Ticks, Systemreihenfolge, aktive/reduzierte Simulation | Entscheidung allein anhand der Kamera |
| `Strata.World` | Handgebaute Regionen, räumliche Abfragen, Streaming, Weltzustand | Automatische Weltgenerierung als Ersatz für Autorenwerkzeuge |
| `Strata.Physics` | Bepu-Adapter, Körper, Kontakte, Abfragen, sichere Zustandsübertragung | Renderer und generische Engine-Daten mit Bepu-Interna durchziehen |
| `Strata.Vehicles` | Masse, Schwerpunkt, Reifenkräfte und Fahrzeugzustände | Fertige Spielsteuerung oder Missionen |
| `Strata.Destruction` | Materialreaktionen, prozedurale Schäden, Bruch und Trümmerbudgets | Terrain-/Gebäudezerstörung |
| `Strata.Environment` | Tageszeit, Wetter, Jahreszeiten; gemeinsame Umgebungsdaten | Eigene vom Simulationszustand abweichende Uhr |
| `Strata.Rendering` | Eigener 3D-Renderer, Kamera, HLSL, Pixel-Art-Ausgabe, Ressourcen | Autoritativen Weltzustand während des Zeichnens verändern |
| `Strata.Content` | Asset-IDs, Import und versionierte Daten | Nicht festgelegte Werkzeuge vorsorglich integrieren |
| `Strata.Editor` | Eigene Bearbeitungswerkzeuge, Vorschau, später Undo/Redo | Zweite Physik-/Simulationsimplementierung |
| `Strata.Sandbox` | Windows-Host, Integration, Demo und Benchmark-Aufrufe | Spielabhängige Regeln in den Engine-Kern verschieben |

Modding und Persistenz erhalten später eigene Schnittstellen, sobald konkrete Anforderungen diese nötig machen. Kleine Module können zunächst im selben Projekt leben. Abhängigkeiten zeigen vom Host zu Engine-Systemen und von dort zu schmalen Core-Verträgen; der Core kennt weder Host noch Editor. Abstraktionen nur für tatsächlich benötigte Grenzen einführen.

## Simulations- und Renderablauf

1. Der Host erfasst Eingaben und erzeugt Befehle für die Simulation.
2. Ein Zeitspeicher führt feste Simulationsschritte aus. 60 Hz ist Arbeitsannahme A-005. Nachholschritte werden begrenzt; Überlast und verbleibende Simulationszeit werden sichtbar gemessen, nicht still verworfen.
3. Pro Tick werden Welt-/Umgebungszustand und externe Kräfte aktualisiert. Der Bepu-Adapter simuliert Körper und liefert Kontakte/Impulse an nachgelagerte Systeme.
4. Schadens- und Feuerregeln erzeugen Zustandsänderungen. Erzeugen/Entfernen von Körpern und Shapes erfolgt an definierten sicheren Grenzen, nicht unkontrolliert während eines Physikschritts.
5. Ein konsistenter Darstellungszustand wird bereitgestellt. Der Renderer darf zwischen Zuständen interpolieren; er verändert nicht den maßgeblichen Simulationszustand.
6. Diagnose erfasst Zeiten, Zähler und Budgetüberschreitungen. Die erste Version darf diesen Ablauf auf einem Thread ausführen. Parallelisierung folgt erst aus Messungen.

Wiederholbare Szenarien brauchen feste Seeds und aufgezeichnete Eingaben. Plattformübergreifend bitgenaue Physik oder Netzwerk-Determinismus werden nicht versprochen.

## Rendering und DX12-Nachweis

MonoGame stellt die Plattform-/Grafikgrundlage; Strata implementiert Szenenaufbau, Renderablauf und Stil. Der geplante Pfad ist ein WindowsDX12-Host mit HLSL-Effekt, 3D-Geometrie, Tiefentest und niedriger interner Renderauflösung, die kontrolliert skaliert wird. Licht, Schatten, LOD und fortgeschrittene Effekte werden stufenweise ergänzt. Keine pauschale Zusage für DX12-Spezialfunktionen, die MonoGame möglicherweise nicht exponiert.

Die initiale Recherche belegt WindowsDX12 upstream. **Die Strata-Laufzeitintegration ist für v0.1 verifiziert.** Auf einer AMD Radeon RX 9070 XT unter Windows 11 belegten native Handles das tatsächliche DirectX-12-Backend; der eigene HLSL-Effekt und die Ausgabe wurden per GPU-Readback geprüft. Paketversionen und Quellen stehen in [DECISIONS.md](DECISIONS.md).

Zum Abschluss von v0.1 wurden unter Windows 11 folgende Punkte geprüft:

- Fixierte .NET-, MonoGame-, Content-Tool- und Paketversionen lassen sich wiederherstellen und bauen.
- Das laufende Backend wird über eine verifizierte Framework-Diagnose oder ein GPU-Diagnosewerkzeug nachgewiesen und protokolliert; erwarteter Wert ist DirectX 12. Keine erfundene API verwenden.
- Ein eigener HLSL-Effekt wird für das richtige Content-Ziel übersetzt, geladen und sichtbar angewendet.
- Render-Target, Tiefentest, Skalierung und Fenstergrößenwechsel funktionieren. Abweichungen werden reproduzierbar dokumentiert.
- Ein Fehler ergibt eine verständliche Meldung; es gibt keinen stillen Fallback auf DX11/OpenGL/Vulkan.

Bei einem späteren echten Kompatibilitätsproblem: Versionen, Fehler und reproduzierbaren Versuch festhalten, Backend-Entscheidung an den Nutzer geben, unabhängige Core-Arbeiten fortsetzen. Die konkreten Grafikprüfergebnisse stehen in [PROGRESS.md](PROGRESS.md).

## Welt, Koordinaten und Offscreen-Zustand

Stabile Objekt-IDs verbinden Autorendaten, Simulationszustände und spätere Speicherstände. Räumliche Zellen/Regionen dienen Laden, Suchen und Aktivierung. Zellgröße, Koordinatengenauigkeit und ein möglicher lokaler Ursprung sind vor der großen Welt zu messen; die Annahme 10 × 10 km legt noch kein Verfahren fest.

Ein Objekt kann voll aktiv, vereinfacht simuliert oder schlafend sein. Der Zustand hängt von Relevanz, Interaktionen und dokumentierten Regeln ab, nicht nur von Sichtbarkeit. Regionswechsel übernehmen Zeit, Bewegung und laufende Ereignisse konsistent. Entladene Regionen brauchen mindestens genug Zustand und Zeitinformation für eine definierte Fortsetzung; eine spätere Aktualisierung darf keine unbegrenzte Rechenlast erzeugen.

Ein Benchmark muss zeigen, was außerhalb der Kamera weiterläuft und welche Näherung verwendet wird. Physisches Einschlafen und Entladen sind verschiedene Vorgänge. Ein brennendes Objekt benötigt auch unsichtbar weitere Zustandsfortschritte oder eine belegte Näherung.

## Fahrzeuge, Schäden und Trümmer

Bepu-Körper repräsentieren Bewegung und Kollision; Fahrzeug- und Schadensdaten liegen in eigenen Strata-Strukturen. Kontaktinformationen treiben berechnete Verformung an. Rendergeometrie und Kollisionsformen können unterschiedliche Detailstufen verwenden; Abweichungen müssen begrenzt und sichtbar getestet werden. Änderungen an Masse, Schwerpunkt oder Kollisionsform dürfen keine instabilen Sprünge verursachen.

Reifengrip wird über Last, Relativbewegung und Materialkontakt modelliert. Die konkrete Methode bleibt bis zum Fahrzeugprototyp offen. Es gibt noch keine Zusage für vollständige Reifen-, Softbody- oder FEM-Simulation.

Originalobjekt, abgetrenntes funktionales Teil und kurzlebiger Effekttrümmer haben unterschiedliche Lebenszyklen. Kleine Fragmente erhalten Anzahl-, Zeit- und Aktivitätsbudgets. Dauerhafter Originalschaden ist zunächst Annahme A-003; falls bestätigt, werden Schadensdaten unabhängig von Fragmenten gespeichert. Keine Gelände- oder Gebäudestrukturen werden zur Zerstörung angemeldet.

## Editor, Inhalte und Modding

Der Editor verwendet dieselben Welt-/Materialdaten und dieselbe Runtime wie die Sandbox. Bearbeitungsbefehle sollen später nachvollziehbar und rückgängig machbar sein. Autorenformate, Speicherformate und deren Versionierung werden vor einer öffentlichen Modding-API abgestimmt.

Modding startet später mit klaren Asset-/Datengrenzen. Ausführung von Mod-Code, Sprache, Ladeverfahren und Vertrauensmodell bleiben offen. Keine vorsorgliche Skript-Laufzeit und kein automatisches Ausführen fremder Erweiterungen in v0.1.

## Messbarkeit

Messpunkte für Frame, Simulation, Physik, Rendering, Allokationen und Objektzahlen werden früh vorgesehen. GPU-Zeiten nur aus einer geeigneten Messung melden; CPU-Zeit um einen Draw-Aufruf ist keine GPU-Zeit. Schlafende Körper, sichtbare Objekte, aktive Originalobjekte, Shapes und Trümmer separat erfassen. Das vollständige Verfahren steht in [REQUIREMENTS.md](REQUIREMENTS.md).
