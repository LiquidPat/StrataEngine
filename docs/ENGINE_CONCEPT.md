# Engine-Konzept

Stand: 2026-12-19. Status: initiale Spezifikation, keine Implementierungsbeschreibung.

## Herkunft und Verbindlichkeit

Grundlage sind der aktuelle Repository-Auftrag und der zugängliche Ausschnitt des Gesprächs „Prozedurale Zerstörung“ (Gesprächs-ID `89ead681-ecf4-832e-8430-9f3d063c71b8`). Der Ausschnitt bestätigt insbesondere den Namen Strata Engine, den Technologie-Stack und die abschließende Korrektur: **Windows zuerst, keine macOS-Unterstützung, Linux höchstens später**. Frühere Aussagen im Gespräch zugunsten von DesktopGL oder macOS sind damit überholt.

Die frühere Datei `Engine_Konzept_v0.1.md` war weder im leeren Repository noch in den zugänglichen Gesprächsanhängen oder der lokalen Dateisuche unter Documents/Downloads verfügbar. Ihr Inhalt wurde nicht rekonstruiert oder als gelesen ausgegeben. Dieses Dokument bündelt die zugänglichen Anforderungen. Falls das Original später verfügbar wird, sind Unterschiede ausdrücklich abzugleichen, ohne neuere Nutzerentscheidungen zurückzunehmen.

Feste Vorgaben, technische Befunde und Arbeitsannahmen sind getrennt. Das Register in [DECISIONS.md](DECISIONS.md) ist maßgeblich für diese Unterscheidung; die messbaren Ziele stehen in [REQUIREMENTS.md](REQUIREMENTS.md). Die Reihenfolge späterer Meilensteine ist ein initialer Planungsvorschlag und kein behaupteter Wortlaut des fehlenden Originalplans.

## Zweck

Strata Engine soll unterschiedliche simulationsorientierte 3D-Anwendungen und Spiele ermöglichen. Die Engine liefert Darstellung, physische Interaktion, Weltzustand, Werkzeugfunktionen und Erweiterungspunkte. Eine Sandbox dient als Demonstration und Benchmark. Spielregeln, Missionen, Wirtschaft, konkrete Fahrzeugmarken oder ein bestimmtes Genre werden nicht fest in den Engine-Kern eingebaut.

Die optische Gestaltung ist Pixel-Art, die zugrunde liegende Welt und Physik sind dreidimensional. Der eigene Renderer soll kontrollierte niedrige interne Auflösung, geeignete Skalierung und eigene HLSL-Effekte ermöglichen. Pixelgröße, Projektion, Lichtmodell und endgültige Auflösung sind noch nicht festgelegt. Eine zuerst orthografische Kamera ist nur Arbeitsannahme A-004.

## Welt und fortlaufende Simulation

Die große Welt wird von Hand aufgebaut und soll durch weitere Bereiche erweiterbar sein. Sie darf technisch in ladbare Bereiche zerlegt werden; das ist keine Anforderung an prozedurale Weltgenerierung. **10 × 10 km ist eine unbestätigte Größenannahme (A-001)**, weder eine harte Grenze noch eine bereits gemessene Kapazität.

Weltzustand und Sichtbarkeit sind unabhängig. Relevante Vorgänge laufen auch außerhalb der Kamera weiter. Volle Physik kann auf aktive Regionen begrenzt sein, sofern ein dokumentiertes Verfahren für vereinfachte Simulation, Schlafzustände und Wiederaktivierung konsistente Ergebnisse erhält. Das bloße Verlassen des Bildschirms darf keine Interaktion beenden oder einen Brand löschen. Vollständige Echtzeitphysik für jedes Objekt der gesamten Welt wird nicht verlangt.

Dynamisches Wetter, Jahreszeiten und Tag-Nacht-Wechsel gehören zur Gesamtvision. Sie sollen gemeinsame Simulationsdaten liefern, die Darstellung und später physische Eigenschaften beeinflussen können. Genaue Wetterarten, Jahreszeitenlängen und Wirkungsmodelle werden in ihrem Meilenstein bestimmt; keine meteorologische Vollsimulation ist impliziert.

## Kamera

Der Zoom reicht von einer nahen Objektansicht bis zu einer weiten Übersicht. Rotation und Neigung sollen optional zuschaltbar und konfigurierbar sein; eine feste Kamera bleibt möglich. Zahlenwerte für Zoom- und Winkelgrenzen, Pixelstabilität und Sichtweite müssen anhand von Testszenen festgelegt werden. Der Renderer darf die Simulationsreichweite nicht über die Kamera definieren.

## Physik und prozedurale Schäden

BepuPhysics 2 übernimmt die Starrkörpergrundlage. Eigene Systeme ergänzen Materialreaktionen, Fahrzeuge, Schadenszustände und Darstellung. Die Wahl der Bibliothek belegt noch keine fertige Fahrzeug- oder Verformungsfunktion.

- **Fahrzeuge:** Masse, Schwerpunkt und Reifen-/Bodenkontakt beeinflussen Bewegung und Grip. Die Haftung eines Reifens hängt auch vom Material des tatsächlichen Untergrunds ab. Stöße sollen prozedurale Biegung erzeugen, die von Kontakt und Belastung abhängt. Ausschließlich vorgefertigte Schadensstufen erfüllen dieses Ziel nicht. Ein vollständiger Softbody- oder FEM-Solver ist nicht festgelegt.
- **Bäume:** Geeignete Belastungen können Bruch und Umfallen auslösen. Material, Geometrie, Kollision und Folgezustand müssen zusammenpassen.
- **Sonstige Objekte:** Geeignete Gegenstände können materialabhängig brechen, verformen oder abbrennen. Nicht jedes Asset muss zerstörbar sein.
- **Hitze und Feuer:** Temperatur, Entzündung und begrenzte Ausbreitung bilden später ein eigenes, budgetierbares System. Verhalten bleibt bei Kamerabewegungen konsistent.
- **Trümmer:** Abgetrennte kleine Fragmente sind vorübergehend. Lebensdauer, maximale Anzahl und physische Aktivität müssen begrenzt sein. Ihre Entfernung darf den Schaden am Ursprungsobjekt nicht unbeabsichtigt zurücksetzen.
- **Terrain und Gebäude:** Keine Verformung, Sprengung, Zerlegung oder strukturelle Zerstörung. Sie bleiben als statische Umgebung nutzbar.

Dass der Zustand eines beschädigten Originalobjekts auch nach Entladen/Laden und Speichern/Laden erhalten bleibt, ist **Annahme A-003**, noch keine bestätigte Speichergarantie. Originalobjekte und kurzlebige Fragmente müssen dennoch getrennte Lebenszyklen haben.

## Werkzeuge und Erweiterbarkeit

Ein eigener Engine-Editor soll später die handgebaute Welt, Objekte und Material-/Simulationsparameter bearbeiten und die Engine zur Vorschau verwenden. Er darf keine zweite, abweichende Simulation enthalten. Das UI-Toolkit ist offen.

Modding ist ein Ziel. Daten, Assets und später klar definierte Erweiterungspunkte sollen anpassbar sein. Sprache, Paketformat, API-Stabilität und Ausführung von Mod-Code sind noch nicht entschieden. Modding ist kein Auftrag, beliebige ausführbare Erweiterungen schon in v0.1 zu laden.

## Leistungsziel und Grenzen

Der Referenzbenchmark soll 100 gleichzeitig aktive, gemischte Originalobjekte mit repräsentativen Interaktionen abdecken. **20 Fahrzeuge / 10 Bäume / 70 sonstige Objekte ist Annahme A-002**. Trümmer, Physikkörper und sichtbare Objekte sind gesondert zu zählen, damit „100 Objekte“ nicht irreführend wird.

Ziel sind 60 FPS, Mindestziel 30 FPS. Ohne Referenzhardware, Auflösung, Detailstufe und Messverfahren sind das Ziele, keine zugesicherte Leistung. Ein früher Test mit 100 einfachen Körpern ist eine Messgrundlage, aber kein Nachweis für das fertige Szenario.

Nicht vorgesehen sind Multiplayer, macOS, mobile/Console-Zielplattformen, Terrain-/Gebäudezerstörung oder eine fertige Spielkampagne. Linux bleibt eine optionale spätere Entscheidung. Die Arbeit am Mac erzeugt keine zusätzliche Produktplattform.
