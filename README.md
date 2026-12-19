# Strata Engine

Strata Engine wird eine eigenständige, wiederverwendbare **3D-Simulationsengine mit stilisierter Pixel-Art-Darstellung**. Sie verbindet eine von Hand gestaltete, erweiterbare große Welt mit Physik, prozeduralen Fahrzeugverformungen und zerstörbaren Bäumen und Objekten. Rendering, Simulation, Editor und anwendungsspezifische Logik bleiben getrennt.

**Stand: 19. Dezember 2026 — initiale Projektdokumentation.** Das Repository war bei der Bestandsaufnahme leer. Es enthält noch keinen Engine-Quellcode, kein ausführbares Projekt, keine Tests und keinen Benchmark. Die folgenden Funktionen sind Ziele, keine bereits verfügbaren Eigenschaften.

## Plattform und Technologie

| Bereich | Vorgabe |
| --- | --- |
| Zielplattform | Windows 11 zuerst |
| macOS | Ausgeschlossen; auch kein macOS-Editor |
| Linux | Optional später, außerhalb des aktuellen Umfangs |
| Sprache / Laufzeit | C# / .NET; genaue SDK-Version in v0.1 prüfen und pinnen |
| Grafikframework | MonoGame |
| Grafik-Backend | DirectX 12 vorgesehen; Strata-Integration noch unverifiziert |
| Shader | HLSL |
| Physik | BepuPhysics 2 |
| Eigene Systeme | Renderer, prozedurale Zerstörung, Engine-Editor |
| Erweiterbarkeit | Modding vorgesehen, kein Multiplayer |

MonoGame führt ein eigenes WindowsDX12-Ziel und entsprechende Pakete. Das ältere WindowsDX-Ziel darf nicht mit DX12 gleichgesetzt werden. Konkrete Quellen, Paketkandidaten und der noch ausstehende Windows-Nachweis stehen in [DECISIONS.md](docs/DECISIONS.md). Es wird kein anderes Backend stillschweigend eingesetzt.

## Zielbild

- Handgebaute große Welt mit Streaming und Simulation außerhalb des Bildausschnitts.
- Dynamisches Wetter, Jahreszeiten und Tag-Nacht-Wechsel.
- Weitreichender Zoom sowie optional zuschaltbare Kameradrehung und Neigung.
- Fahrzeuge mit Gewicht, Reifengrip und prozeduraler Biegung; zerstörbare Bäume und geeignete Objekte.
- Hitze, Feuer und begrenzte, kurzlebige Trümmer; keine Terrain- oder Gebäudezerstörung.
- Reproduzierbarer Benchmark mit 100 gemischt aktiven Objekten; Ziel 60 FPS, Mindestziel 30 FPS unter festzulegenden Referenzbedingungen.

## Dokumentation

| Datei | Zweck |
| --- | --- |
| [AGENTS.md](AGENTS.md) | Arbeitsregeln und Verifikationspflichten für Codex |
| [ENGINE_CONCEPT.md](docs/ENGINE_CONCEPT.md) | Vision, Quellenlage und Grenzen |
| [ARCHITECTURE.md](docs/ARCHITECTURE.md) | Geplante Modulgrenzen und Datenflüsse |
| [REQUIREMENTS.md](docs/REQUIREMENTS.md) | Anforderungen und überprüfbare Abnahme |
| [ROADMAP.md](docs/ROADMAP.md) | Abgegrenzte Meilensteine, beginnend mit v0.1 |
| [DECISIONS.md](docs/DECISIONS.md) | Entscheidungen, Annahmen, Backend-Nachweise und offene Fragen |
| [PROGRESS.md](docs/PROGRESS.md) | Tatsächlicher Fortschritt, Prüfungen und nächste Schritte |

## Entwicklungsstart

Lies zuerst AGENTS.md und die Projektdokumentation. Beginne mit v0.1 gemäß ROADMAP.md: Toolchain und tatsächliches DX12-Backend nachweisen, ein kleines Engine-Gerüst mit 3D-Testszene, HLSL, Bepu-Integration und Messgrundlage aufbauen.

Es gibt derzeit noch keine gültigen Build- oder Startbefehle für Strata Engine. Mit dem ersten ausführbaren Projekt müssen die exakten Voraussetzungen und Befehle hier ergänzt und unter Windows geprüft werden. Der aktuelle Mac-Arbeitsrechner ersetzt diese Prüfung nicht und begründet keine macOS-Unterstützung.

Die Annahmen **10 × 10 km**, **20 Fahrzeuge / 10 Bäume / 70 sonstige Objekte** und **persistente Schäden am Originalobjekt** sind noch zu bestätigen; Details in DECISIONS.md. Eine Projektlizenz wurde noch nicht festgelegt.
