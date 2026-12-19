# Anforderungen und Abnahme

Stand: 2026-12-20. v0.1 bis v0.4 wurden unter Windows 11 abgenommen. Aktueller Prüfstand in [PROGRESS.md](PROGRESS.md). Die IDs dienen später zur Zuordnung von Tests, Benchmarks und Fortschritt. „Fest“ bezeichnet eine Nutzeranforderung; technische Erfüllung wird durch die jeweiligen Prüfungen belegt. Annahmen stehen in [DECISIONS.md](DECISIONS.md).

## Produkt und Plattform

| ID | Status | Anforderung | Nachweis bei Umsetzung |
| --- | --- | --- | --- |
| P-01 | Fest | Wiederverwendbare 3D-Simulationsengine mit Pixel-Art-Stil | Eigenständige Engine-Module; Sandbox nutzt deren öffentliche Grenzen ohne feste Spielregeln im Kern |
| P-02 | Fest | Windows 11 zuerst; kein macOS; Linux optional später | Zielkonfiguration und Abnahmelauf unter Windows 11; keine macOS-Produktziele oder vorgezogene Linux-Portierung |
| P-03 | Fest | C#/.NET, MonoGame, HLSL, BepuPhysics 2 | Fixierte Paket-/SDK-Versionen, reproduzierbarer Restore/Build und jeweilige Integrationstests |
| P-04 | Fest, v0.3 verifiziert | DirectX 12 | Tatsächliches Laufzeit-Backend, HLSL-/Content-Pfad und Render-Readback unter Windows 11 erfolgreich nachgewiesen |
| P-05 | Fest | Eigener Renderer, eigene Zerstörung, eigener Editor | Strata-Systeme übernehmen diese Aufgaben; externe Bibliotheken sind Grundlage, keine unangekündigte Ersatzengine |
| P-06 | Fest | Modding, kein Multiplayer | Dokumentierte Daten-/Erweiterungsgrenzen; keine Netzwerkarchitektur als aktueller Umfang |

## Darstellung, Welt und Simulation

| ID | Status | Anforderung | Nachweis bei Umsetzung |
| --- | --- | --- | --- |
| R-01 | Fest, für v0.3 verifiziert | Echte 3D-Welt, stilisierte Pixel-Art-Ausgabe | Tiefentest und 3D-Überdeckung in Testszene, eigener HLSL-Effekt, kontrollierte Ausgabeauflösung und GPU-Pixelstabilität bei Kamerapan und regionalem Ursprungswechsel |
| R-02 | Fest, für v0.3 verifiziert (D-017/D-024) | Weiter Zoom, optionale Rotation/Neigung | Konfigurierbare Grenzen, An/Aus-Modi, nahe und weite Ansichten mit endlicher Projektion. Sichtbare Boden-/Objektgeometrie bei flachem Blick am nahen und fernen Bildrand erhalten. |
| W-01 | Fest, für v0.3 abgenommen | Große handgebaute, erweiterbare Welt | Weitere JSON-Autorenregion ohne Änderung der Engine-Logik laden, räumliche Abfrage und Streaming prüfen |
| W-02 | Annahme A-001 | 10 × 10 km als Planungsszenario | v0.3-Präzisionstest bei globalen Koordinaten um 10.000 und lokalen Render-/Physikursprüngen. Vollständiges Größen-/Streaming-Szenario erst nach Bestätigung. |
| W-03 | Fest, für v0.3 abgenommen | Simulation außerhalb der Kamera | Gleiches kontrolliertes Ereignis mit sichtbarer und abgewandter Kamera ausführen und Weltzustände vergleichen. Reduzierte isolierte Boxbewegung gegen Bepu prüfen. |
| W-04 | Entwurfsfolge aus W-01/W-03, für v0.3 abgenommen | Konsistenter Regionswechsel und begrenzte Simulationskosten | Aktive/reduzierte/schlafende Objekte wechseln mit stabiler ID und Pose. Wiederholte kontrollierte Fokuswechsel, Körperübergänge, Regionsabfragen und begrenzte analytische Nachholung prüfen. |
| E-01 | Fest | Dynamisches Wetter | Zustandswechsel während der Laufzeit und konsistente Übergabe an Darstellung/Simulation |
| E-02 | Fest | Jahreszeiten und Tag-Nacht-Wechsel | Beschleunigter Zeitlauf durch Zyklusgrenzen; Zustand auch ohne Kamerasicht konsistent |
| S-01 | Technischer Entwurf | Fester Simulationstakt, vom Rendern getrennt | Gleiche geskriptete Eingabe bei unterschiedlichen Renderfrequenzen; begrenzte Abweichung und sichtbare Überlastdiagnose |

Die konkreten Kamera-Arbeitsparameter für v0.2 stehen in D-017. Weitere Umweltparameter und Toleranzen werden vor der jeweiligen Abnahme festgehalten.

## Physik und Schäden

| ID | Status | Anforderung | Nachweis bei Umsetzung |
| --- | --- | --- | --- |
| V-01 | Fest, für v0.4 abgenommen | Fahrzeuge reagieren auf Gewicht, Schwerpunkt und Reifengrip. Die Haftung jedes Reifens hängt auch vom tatsächlich kontaktierten Untergrund ab. | Kontrollierte Brems-/Kurventests mit veränderter Masse, Last, Reifenkoeffizient und Untergrundmaterial (Asphalt, Schotter, Eis); Radlasten, Reifenkräfte, Kontaktmaterial und Ergebnisse protokollieren |
| V-02 | Fest, für v0.4 abgenommen | Prozedurale Fahrzeugbiegung | Gelöste Kollisionsimpulse an unterschiedlichen Kontaktpunkten erzeugen berechnete Formänderungen an Geometrie und Kollisionsformen. Formänderung, Zustandserhalt und DX12-Darstellung prüfen. |
| D-01 | Fest | Bäume und geeignete Objekte zerstörbar | Reproduzierbare Bruch-/Umfall-/Schadensszenen; Geometrie, Kollision und Zustand bleiben konsistent |
| D-02 | Fest | Keine Terrain- oder Gebäudezerstörung | Dieselben Belastungstests verändern weder Terrainform noch Gebäudestruktur |
| D-03 | Fest | Hitze und Feuer | Kontrollierte Erwärmung, Entzündung und Ausbreitung mit Materialparametern; Fortsetzung außerhalb des Bildes |
| D-04 | Fest | Vorübergehende Trümmer | Anzahl-/Lebensdauergrenzen und Entfernen in wiederholten Schadenszyklen prüfen; Speicher-/Körperzahlen stabilisieren sich |
| D-05 | Annahme A-003 | Originalobjektschäden bleiben über Regions- und Speicherwechsel erhalten | Nach Bestätigung: Schaden verursachen, Fragmente entfernen, entladen/laden sowie speichern/laden; Originalzustand bleibt erhalten |

Ein Fahrzeug kann mehrere Körper/Shapes besitzen; es zählt im 100-Objekte-Szenario dennoch als ein Originalobjekt. Abgetrennte Teile und Effekttrümmer separat zählen. Ein unverformtes Objekt mit verändertem Texturstatus allein erfüllt V-02 nicht.

## Editor und Modding

| ID | Status | Anforderung | Nachweis bei Umsetzung |
| --- | --- | --- | --- |
| T-01 | Fest | Eigener Editor für die handgebaute Welt | Szene/Region öffnen, Objekte platzieren und Parameter ändern, speichern, erneut laden und in derselben Runtime prüfen |
| T-02 | Fest, Umfang später | Modding | Beispielmod verändert Daten/Assets ohne Engine-Quellcodeänderung; erlaubte Erweiterungen und Grenzen dokumentiert |
| T-03 | Offen | Editor-Toolkit, Mod-Sprache, ausführbarer Mod-Code | Entscheidung vor Einführung der jeweiligen Abhängigkeit/API; nicht Bestandteil von v0.1 |

## Leistungsanforderungen

| ID | Status | Ziel |
| --- | --- | --- |
| B-01 | Fest | Reproduzierbarer Benchmark mit 100 gemischt aktiven Originalobjekten |
| B-02 | Annahme A-002 | Mischung 20 Fahrzeuge / 10 Bäume / 70 sonstige Objekte |
| B-03 | Fest; Referenzbedingungen offen | Ziel 60 FPS, Mindestziel 30 FPS |
| B-04 | Technischer Entwurf | Rohdaten und zusammenfassender Bericht statt nur FPS-Anzeige |

60 FPS entsprechen etwa 16,67 ms pro Frame, 30 FPS etwa 33,33 ms. Durchschnitts-FPS allein belegen kein Mindestziel. Hardware, Auflösung und die konkrete Mindestwertauswertung müssen vor einer verbindlichen Leistungsabnahme festgelegt werden; siehe A-006. Bis dahin lautet der Status **gemessen unter genannten Bedingungen**, nicht **Leistungsziel erfüllt**.

### Vorgeschlagenes Messprotokoll (A-006, noch zu bestätigen)

1. Windows 11 auf einem dokumentierten Referenz-PC; CPU, GPU, RAM, Treiber, Betriebssystemversion, Energieprofil, Commit, SDK-/Paketversionen und tatsächliches Grafik-Backend erfassen. Referenz-PC und Leistungsklasse sind noch offen.
2. Release-Build ohne Debugger. VSync/Framelimit, Ausgabeauflösung, interne Renderauflösung, Fenster-/Vollbildmodus und Detailparameter ausdrücklich angeben. Startvorschlag: 1920 × 1080 Ausgabe und 480 × 270 intern, keine Abnahmefestlegung.
3. Feste Szene, festgelegter Seed, geskriptete Eingaben und Kamerafahrt. Nach 10 Sekunden Aufwärmen drei Läufe von je 60 Sekunden; Ladephasen separat messen und ausweisen, niemals still herausfiltern.
4. Szenarien: ruhiger Ausgangszustand, 100 aktive Originalobjekte mit Interaktionen, Kollision/Verformung/Bruch, Hitze/Feuer samt Trümmeranstieg und anschließender Bereinigung, Kameraschwenk weg von laufenden Ereignissen, weiter Zoom sowie später Regionswechsel. Ein Grundlauf und Stressvarianten dürfen getrennt berichtet werden, müssen aber vollständig benannt sein.
5. Für die aktive Lastphase nachweisen, dass tatsächlich 100 Originalobjekte simulativ aktiv sind. 100 nur platzierte, sichtbare oder schlafende Objekte erfüllen B-01 nicht. Reale Körper-/Shape-Zahlen, Trümmer, aktive und schlafende Originale sowie sichtbare Objekte zusätzlich protokollieren.
6. Je Lauf: Framezeiten als Rohdaten, Durchschnitts-FPS, p50/p95/p99 und schlechteste Framezeit, niedrigste FPS über ein rollendes 1-Sekunden-Fenster, CPU-Zeiten pro Subsystem, GPU-Zeit falls messbar, Speicher, Allokationen/GC, Simulationsrückstand und Objektzahlen.
7. Vorschlag für die spätere Abnahme: durchschnittlich mindestens 60 FPS; während der definierten Lastphase kein Frame über 33,33 ms und kein rollendes Sekundenfenster unter 30 FPS. Ausreißer gesondert untersuchen. Dies ist eine strenge vorgeschlagene Operationalisierung des Mindestziels, **noch keine bestätigte Auswertungsregel**. Mittelwerte oder Perzentile dürfen schlechte Einzelwerte nicht verdecken.
8. Vergleiche nur bei identischen Bedingungen. Protokolliere fehlende GPU-Messungen und Messfehler. Ein CI-Build oder ein Test ohne Grafik ist kein GPU-Leistungsnachweis.

Der frühe v0.1-Benchmark darf 100 einfache Körper verwenden, um Erfassung und Wiederholung zu prüfen. Er erfüllt weder die gemischte Endlast noch Fahrzeug-, Feuer- oder Zerstörungsanforderungen. Referenzhardware, Trümmerbudget, Weltgröße und Testverteilung müssen vor dem vollständigen Leistungsnachweis abgestimmt werden.

## Allgemeine Fertig-Kriterien

Für jeden Meilenstein müssen implementierter Umfang, passende Tests, tatsächlich ausgeführte Befehle und bekannte Einschränkungen in PROGRESS.md stehen. Build-Erfolg, visueller Funktionstest und Performance-Erfolg sind getrennte Nachweise. Nicht ausführbare Tests bleiben offen. Änderungen am Stack oder an Ausschlüssen benötigen eine ausdrückliche Nutzerentscheidung.
