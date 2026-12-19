# Arbeitsanweisungen für Codex

Diese Datei gilt für das gesamte Repository. Kommuniziere auf Deutsch; verwende englische Namen im Quellcode, in APIs und in Tests.

## Vor jeder Arbeit

1. Lies diese Datei, [README.md](README.md) und die sechs Dokumente unter [docs/](docs/).
2. Prüfe Arbeitsverzeichnis, Branch, Remote, Git-Status, vorhandene Dateien und den letzten dokumentierten Fortschritt. Erhalte bestehende und fremde Änderungen. Keine pauschalen Resets, kein Überschreiben unbekannter Arbeit und kein Force-Push.
3. Bestimme den aktuellen Auftrag und Meilenstein anhand von [ROADMAP.md](docs/ROADMAP.md) und [PROGRESS.md](docs/PROGRESS.md). Ein geplanter Punkt ist keine implementierte Funktion.
4. Nenne kurz den nächsten überprüfbaren Arbeitsschritt. Führe normale, reversible Umsetzungsschritte selbstständig aus. Frage nur nach tatsächlich fehlenden, folgenreichen Entscheidungen; eine bereits erteilte Freigabe nicht erneut anfordern.

## Verbindlicher Rahmen

- Strata Engine ist eine wiederverwendbare 3D-Simulationsengine mit Pixel-Art-Darstellung. Die Sandbox demonstriert die Engine und definiert kein festes Spiel.
- Windows 11 zuerst. macOS ist ausdrücklich keine Laufzeit-, Editor-, Build-Auslieferungs- oder Test-Zielplattform. Ein Mac als Arbeitsrechner ändert daran nichts. Linux ist höchstens später optional und rechtfertigt keine vorgezogene Portierung. Windows 10 wird derzeit nicht zugesagt.
- C#/.NET, MonoGame, HLSL und BepuPhysics 2 bleiben gesetzt. Renderer, prozedurale Zerstörung und Engine-Editor sind eigene Systeme. Modding ist vorgesehen; Multiplayer ist ausgeschlossen.
- DirectX 12 ist das vorgesehene Grafik-Backend. Verifiziere die konkrete Paket-, SDK-, Shader- und Laufzeitkombination unter Windows. **WindowsDX ist nicht automatisch WindowsDX12.** Kein stiller Wechsel zu DX11, DesktopGL, Vulkan, einem anderen Framework oder einem eigenen MonoGame-Fork.
- Der recherchierte DX12-Paketpfad steht in [DECISIONS.md](docs/DECISIONS.md). Upstream-Verfügbarkeit ist belegt; die Integration in Strata Engine bleibt bis zum erfolgreichen Windows-Test **unverifiziert**.
- Keine Terrain- oder Gebäudezerstörung. Die große Welt wird von Hand gestaltet und ist erweiterbar; keine automatische Weltgenerierung als Ersatz.
- Schäden an Fahrzeugen, Bäumen und geeigneten Objekten, Reifengrip/Gewicht, Hitze/Feuer und kurzlebige Trümmer gehören zur Gesamtvision, aber nur zum jeweils freigegebenen Meilenstein.

## Umsetzung und Umfang

- Implementiere ausschließlich den aktuellen Meilenstein. Nutze spätere Anforderungen für sinnvolle Modulgrenzen, nicht für vorgezogene Implementierung, leere Projekte oder spekulative Frameworks.
- Trenne Simulation, Physik, Darstellung, Editor und anwendungsspezifische Regeln. Simulation darf nicht vom Sichtfeld oder der Render-Bildrate abhängen.
- Behandle vorgeschlagene Modulnamen, 10 × 10 km, die 20/10/70-Testverteilung und dauerhaft gespeicherte Originalobjektschäden als gekennzeichnete Annahmen, nicht als Nutzerfreigaben. Siehe A-001 bis A-006 in DECISIONS.md.
- Bevorzuge kleine, nachvollziehbare Änderungen. Begründe neue Abhängigkeiten und prüfe offizielle Quellen, Paketversionen und Kompatibilität. Pinne tatsächlich verwendete SDK-/Paket-/Toolversionen; keine schwebenden Versionsnummern.
- Keine fundamentale Technologie- oder Umfangsänderung ohne ausdrückliche Nutzerentscheidung. Dokumentiere den konkreten Konflikt, Belege und Auswirkungen. Unabhängige Arbeiten dürfen weitergehen.
- Übernimm aus externen Quellen nur benötigte technische Informationen. Beachte vorhandene Lizenzen; erfinde keine Projektlizenz.

## Verifikation

- Führe passende Builds und aussagekräftige Tests für geändertes Verhalten aus. Schreibe keine Tests, die nur die Implementierung wiederholen. Bei reinen Dokumentationsänderungen genügen Inhalts-, Link- und Diff-Prüfung.
- Nutze Windows für den Produktbuild, HLSL-/Content-Build, DX12-Funktionstest und GPU-Benchmark. Ein erfolgreicher isolierter Logiktest auf dem Arbeitsrechner ist kein Windows-Nachweis und keine macOS-Unterstützung.
- Fehlt Windows, das .NET SDK, eine GPU oder ein Tool, melde den Test als **nicht ausgeführt**, mit Grund und reproduzierbarem nächstem Prüfschritt. Installiere kein alternatives Grafik-Backend, um einen fehlenden Zielrechner zu umgehen.
- Prüfe tatsächliches Laufzeit-Backend, Paketversionen, HLSL-Effekt und Render-Target-Verhalten. Eine Paketinstallation oder ein schwarzes Fenster allein belegt den Renderer nicht.
- Nutze für Physik/Simulation einen festen Zeitschritt und prüfe Stabilität bei schwankender Renderfrequenz. Konkrete Werte sind zunächst Arbeitsannahmen.
- Miss Performance in Release mit festgehaltenen Bedingungen. Keine FPS-Versprechen ohne Hardware, Auflösung, Szenario und Messdaten. Der vollständige 100-Objekte-Benchmark ist in REQUIREMENTS.md definiert.
- Prüfe vor dem Commit den vollständigen Diff auf unbeabsichtigte Änderungen, Geheimnisse, generierte Dateien und korrekte Statusaussagen. Stage nur auftragsbezogene Dateien. Prüfe vor dem Push neue Remote-Arbeit und integriere sie ohne Datenverlust.

## Fortschritt und Übergabe

- Gib während längerer Arbeiten kurze Updates zu Ergebnissen, offenen Punkten und dem nächsten Schritt.
- Aktualisiere PROGRESS.md nach jedem abgeschlossenen, sinnvollen Arbeitsschritt: Änderung, tatsächliche Prüfung, Ergebnis, Einschränkung und nächster Schritt. Keine erfundenen Erfolge oder vorweggenommenen Push-Ergebnisse.
- Pflege relevante Entscheidungen und Annahmen in DECISIONS.md; passe betroffene Anforderungen konsistent an. Aktuelle ausdrückliche Nutzerentscheidungen können ältere Projektentscheidungen ersetzen und müssen nachvollziehbar eingetragen werden.
- Melde abschließend Änderungen, durchgeführte/nicht durchgeführte Tests, verbleibende Blocker sowie tatsächlichen Commit-/Push-Status. Markiere einen Meilenstein erst als fertig, wenn seine Abnahmekriterien nachweislich erfüllt sind.
