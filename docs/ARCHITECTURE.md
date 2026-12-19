# Technische Architektur

Stand: 2026-12-20. Grundgerüst v0.1, Renderer und Kamera v0.2, Welt und Simulationszustand v0.3 sowie Fahrzeuge v0.4 abgenommen. Nachfolgende Architektur der späteren Systeme als Entwurf. Die Modulnamen beschreiben Verantwortlichkeiten. Es sollen nur die im aktuellen Meilenstein benötigten Projekte entstehen. ECS-Bibliothek, Job-System, Editor-Toolkit und Mod-Sprache sind nicht ausgewählt.

## Implementierte Modulgrenzen in v0.4

- `Strata.Core` enthält die Festzeitsteuerung, unveränderliche Pose-Snapshots und Framezeitstatistik. Es benötigt keine Engine-Bibliothek.
- `Strata.Physics` referenziert Core und besitzt Bepu-Simulation, Shapes, Körper und Speicherpool; öffentliche Zustandsdaten verwenden `System.Numerics`.
- `Strata.World` referenziert Physics. `WorldCatalog` indexiert authored Regionsdateien und stabile Objektdefinitionen, `RegionStream` hält eine räumlich bestimmte Residency. `WorldSimulation` besitzt den Weltzustand, den räumlichen Objektindex und die unabhängig von der Kamera definierte volle/reduzierte Simulation. `BoxMotion` überträgt vollständige Pose, Linear-/Angularbewegung und Schlafzustand zwischen lokalen Physikursprüngen.
- `Strata.Vehicles` referenziert Physics und verwaltet Fahrzeugdefinitionen, vier Reifen-/Federungszustände, Festzeitschritte und plastisch verformbare Karosserien. `RigidBodySpace` liefert Bepu-Verbundkörper mit massengewichteter Trägheit, Materialabfragen und gelösten Kontaktimpulsen. Der Host verbindet Rad- und Karosseriegeometrie über `RenderMesh` mit dem Pixelrenderer und lädt geänderte Vertexdaten bei neuer Schadensrevision hoch.
- `Strata.Rendering` referenziert MonoGame Native. `PixelRenderer` zeichnet `RenderBox`-Instanzen (Weltmatrix und Tint) mit einer übergebenen View-Projection-Matrix in das 3D-Render-Target, danach erfolgt die Pixel-Ausgabe. `PixelCamera` verwaltet Projektion, Ziel, Zoom, Drehung, Neigung und Pixelraster. Die native DX12-Prüfung bleibt Teil des Renderers.
- Der experimentelle Zwischenschritt v0.4.1 erweitert `PixelRenderer` über `PixelStylePass` und `StyledMesh` um einen Light-Space-Tiefenpass und gerichtetes Licht mit weltgebundenen Materialmustern. Die vorhandenen Mesh-Verträge, das interne Render-Target, die Kamera und die Point-Ausgabe werden genutzt. Die erste Studie arbeitet in einem begrenzten lokalen Ausschnitt mit fester Lichtprojektion.
- `Strata.Sandbox` ist der WindowsDX12-Host. Er besitzt Testszene, Eingabe, HLSL-Content-Build, Runtime-Paket, Festzeit-Aufruf und Benchmark. `WorldView` lädt sichtbare Regionengeometrie und übersetzt Welt-Snapshots in lokale Renderinstanzen. Die bisherige Boxenszene bleibt als Vergleichsszenario. `Strata.Tests` prüft Core, Physik, Kameramathematik und Welt ohne GPU.

Der aktuelle Host verwendet die reale verstrichene Zeit der monotonen `Stopwatch`. Der Core führt maximal acht feste Schritte pro Update aus und erhält den verbleibenden Rückstand. Die Physikzustände werden nach dem Update als Snapshots übernommen und in Geometrieinstanzen für das Zeichnen umgewandelt. Im Basislauf werden Reset-Kosten mitgemessen. Die Kamerafahrt des Sweep-Benchmarks liest den abgeschlossenen Simulationstick und ändert ausschließlich die Kamera. Die überprüften Ergebnisse stehen in [PROGRESS.md](PROGRESS.md).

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

Die initiale Recherche belegt WindowsDX12 upstream. **Die Strata-Laufzeitintegration ist für v0.2 funktional verifiziert.** Auf einer AMD Radeon RX 9070 XT unter Windows 11 belegten native Handles das tatsächliche DirectX-12-Backend. Der eigene HLSL-Effekt und die Ausgabe wurden per GPU-Readback geprüft. Paketversionen und Quellen stehen in [DECISIONS.md](DECISIONS.md).

Der v0.2-Szenenpass verwendet opaque Blend, 24-Bit-Tiefenpuffer, eine feste Boxgeometrie und den eigenen HLSL-Farbshader. Danach zeichnet der Ausgabepass das interne Target mit Point-Sampling in die zentrierte, ganzzahlige Ausgabe (unterhalb der internen Größe proportional verkleinert). Der Kamerablick wird aus orthonormalen Achsen berechnet; die Translation in den beiden Bildachsen wird auf `13 / Zoom / 270` Welteinheiten gerundet. Bei identischer Orientierung und Zoom bleibt die Darstellung bis zum Überschreiten einer Pixelgrenze stabil. Das Ziel bleibt in voller Gleitkommagenauigkeit erhalten, damit kleine Bewegungen akkumulieren. Die Projektion verwendet für die Testszene die definierten Arbeitsparameter D-017. Für größere Weltkoordinaten ist die Präzision in v0.3 erneut zu prüfen.

Zum Abschluss von v0.1 wurden unter Windows 11 folgende Punkte geprüft:

- Fixierte .NET-, MonoGame-, Content-Tool- und Paketversionen lassen sich wiederherstellen und bauen.
- Das laufende Backend wird über eine verifizierte Framework-Diagnose oder ein GPU-Diagnosewerkzeug nachgewiesen und protokolliert; erwarteter Wert ist DirectX 12. Keine erfundene API verwenden.
- Ein eigener HLSL-Effekt wird für das richtige Content-Ziel übersetzt, geladen und sichtbar angewendet.
- Render-Target, Tiefentest, Skalierung und Fenstergrößenwechsel funktionieren. Abweichungen werden reproduzierbar dokumentiert.
- Ein Fehler ergibt eine verständliche Meldung; es gibt keinen stillen Fallback auf DX11/OpenGL/Vulkan.

Bei einem späteren echten Kompatibilitätsproblem: Versionen, Fehler und reproduzierbaren Versuch festhalten, Backend-Entscheidung an den Nutzer geben, unabhängige Core-Arbeiten fortsetzen. Die konkreten Grafikprüfergebnisse stehen in [PROGRESS.md](PROGRESS.md).

## Welt, Koordinaten und Offscreen-Zustand

In v0.3 verwaltet der Weltkatalog eine 32er-XZ-Regionsstruktur mit einzelnen JSON-Dateien sowie ein Manifest dynamischer Objekte. Der Katalog liest Geometrie beim Erreichen einer Region. Dabei werden nur die für den Kamerafrustum beziehungsweise die Physiknachbarschaft benötigten Regionendaten resident gehalten. Der Weltzustand lebt unabhängig davon im `WorldSimulation`-Objektindex. Ein Regioneneintrag kann entladen und wieder aus der Autorenquelle aufgebaut werden, während dynamische Objekte dieselbe ID und denselben fortlaufenden Zustand behalten.

Die Vollsimulation läuft mit einem lokalen Bepu-Ursprung um den Simulationsfokus (maximal neun Autorenregionen). Der Renderer arbeitet relativ zur Region des Kameraziels und projiziert mit global verankertem Pixelraster. Die horizontalen Weltkoordinaten sind `double`, damit beim Übergang zwischen lokalen `float`-Koordinaten keine unnötigen Präzisionsverluste entstehen. Die Blickdistanz und Far-Plane der Weltkamera werden dem im Bild sichtbaren Höhenbereich −2 bis 48 Welteinheiten angepasst (D-024). Dadurch bleiben Boden und statische Geometrie im Bild bei weitem Zoom und flacher Neigung im Tiefenbereich. Ein Körper, der innerhalb des aktiven Gebiets eine Zellgrenze überquert, bleibt physisch bestehen. Beim Verlassen des aktiven Gebiets wird seine Bewegung ins Weltmodell übernommen. Bei erneutem Eintritt oder Fokuswechsel wird der Körper mit aktuellem Weltzustand lokal erstellt.

Reduzierte wache Boxen werden bei festen 60-Hz-Weltticks in sechs ID-Buckets aufgeteilt und pro Objekt mit 10 Hz analytisch fortgeschrieben. Zum Übergang in die Vollsimulation müssen höchstens sechs Ticks berücksichtigt werden. Schlafende entfernte Körper werden nicht laufend verarbeitet. Die reduzierte Bodenannäherung ersetzt detaillierte Kontakte mit Boxen und Hindernissen in diesem Gebiet. Das Vollmodell verwendet die ursprünglichen authored statischen Collider. Aktive Simulationsrelevanz wird in der Sandbox ausdrücklich mit F beziehungsweise Tab gesetzt und ist unabhängig von Kamerapan, Rotation und Zoom. Weitere Arbeitsparameter und Grenzen in D-020 bis D-023.

Stabile Objekt-IDs verbinden Autorendaten, Simulationszustände und spätere Speicherstände. Räumliche Zellen/Regionen dienen Laden, Suchen und Aktivierung. Zellgröße, Koordinatengenauigkeit und ein möglicher lokaler Ursprung sind vor der großen Welt zu messen; die Annahme 10 × 10 km legt noch kein Verfahren fest.

Ein Objekt kann voll aktiv, vereinfacht simuliert oder schlafend sein. Der Zustand hängt von Relevanz, Interaktionen und dokumentierten Regeln ab, nicht nur von Sichtbarkeit. Regionswechsel übernehmen Zeit, Bewegung und laufende Ereignisse konsistent. Entladene Regionen brauchen mindestens genug Zustand und Zeitinformation für eine definierte Fortsetzung; eine spätere Aktualisierung darf keine unbegrenzte Rechenlast erzeugen.

Ein Benchmark muss zeigen, was außerhalb der Kamera weiterläuft und welche Näherung verwendet wird. Physisches Einschlafen und Entladen sind verschiedene Vorgänge. Ein brennendes Objekt benötigt auch unsichtbar weitere Zustandsfortschritte oder eine belegte Näherung.

## Fahrzeuge, Schäden und Trümmer

Bepu-Körper repräsentieren Bewegung und Kollision; Fahrzeug- und Schadensdaten liegen in eigenen Strata-Strukturen. Kontaktinformationen treiben berechnete Verformung an. Rendergeometrie und Kollisionsformen können unterschiedliche Detailstufen verwenden; Abweichungen müssen begrenzt und sichtbar getestet werden. Änderungen an Masse, Schwerpunkt oder Kollisionsform dürfen keine instabilen Sprünge verursachen.

Der v0.4-Fahrzeugprototyp bestimmt pro Rad mit einem Bepu-RayCast die statische Oberfläche und Federungslänge. Feder- und Dämpferkräfte ergeben die Normallast. Reifen- und Materialkoeffizient ergeben den Reibwert; Antrieb/Bremse und seitlicher Schlupf teilen sich die Reibgrenze `µ × Normallast`. Die Kräfte greifen an den tatsächlichen Kontaktpositionen an. Das Eigengewicht und die innere Ladung bestimmen Masse, Schwerpunkt und Trägheit des Bepu-Verbundkörpers. Gelöste normale Kontaktimpulse treiben die lokale plastische Verformung eines unterteilten Karosserie-Meshs an. Umhüllende Boxen je Karosseriesegment werden anschließend aktualisiert, wobei Masse, Schwerpunkt, Pose und Geschwindigkeiten erhalten bleiben. Das Prototypmodell verwendet RayCast-Reifen statt einzelner physischer Radkörper und eine begrenzte plastische Verformung. Die Fahrzeug-Teststrecke läuft mit 60 Hz in einer eigenen lokalen Physikszene; die gemeinsame Weltintegration und persistente Schäden sind spätere Schritte. Die konkreten Arbeitsparameter stehen in D-025 bis D-027.

Originalobjekt, abgetrenntes funktionales Teil und kurzlebiger Effekttrümmer haben unterschiedliche Lebenszyklen. Kleine Fragmente erhalten Anzahl-, Zeit- und Aktivitätsbudgets. Dauerhafter Originalschaden ist zunächst Annahme A-003; falls bestätigt, werden Schadensdaten unabhängig von Fragmenten gespeichert. Keine Gelände- oder Gebäudestrukturen werden zur Zerstörung angemeldet.

## Editor, Inhalte und Modding

Der Editor verwendet dieselben Welt-/Materialdaten und dieselbe Runtime wie die Sandbox. Bearbeitungsbefehle sollen später nachvollziehbar und rückgängig machbar sein. Autorenformate, Speicherformate und deren Versionierung werden vor einer öffentlichen Modding-API abgestimmt.

Modding startet später mit klaren Asset-/Datengrenzen. Ausführung von Mod-Code, Sprache, Ladeverfahren und Vertrauensmodell bleiben offen. Keine vorsorgliche Skript-Laufzeit und kein automatisches Ausführen fremder Erweiterungen in v0.1.

## Messbarkeit

Messpunkte für Frame, Simulation, Physik, Rendering, Allokationen und Objektzahlen werden früh vorgesehen. GPU-Zeiten nur aus einer geeigneten Messung melden; CPU-Zeit um einen Draw-Aufruf ist keine GPU-Zeit. Schlafende Körper, sichtbare Objekte, aktive Originalobjekte, Shapes und Trümmer separat erfassen. Das vollständige Verfahren steht in [REQUIREMENTS.md](REQUIREMENTS.md).
