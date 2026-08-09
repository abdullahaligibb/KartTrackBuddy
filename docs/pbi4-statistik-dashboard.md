# PBI 4 - Statistik-Dashboard

## Ziel

Als Benutzer möchte ich meine Rundenzeiten als Diagramm sehen, damit ich meine Verbesserung über die Zeit visuell nachvollziehen kann.

## NuGet-Entscheidung

Empfehlung: `Microcharts.Maui` Version `1.0.1`

| Kriterium | Microcharts.Maui | LiveChartsCore.SkiaSharpView.Maui |
| --- | --- | --- |
| Zweck | Einfaches, leichtgewichtiges Charting | Mächtige und flexible Charting-Bibliothek |
| .NET-MAUI-Kompatibilität | .NET 8 und .NET 9 MAUI kompatibel | .NET 9 MAUI kompatibel |
| Paketgröße | ca. 273 KB | ca. 1.2 MB |
| Lizenz | MIT | MIT |
| Komplexität | Niedrig | Mittel bis hoch |

Begründung:

Für dieses PBI wird nur ein einfaches Liniendiagramm benötigt. `Microcharts.Maui` erfüllt diese Anforderung mit wenig Konfiguration, geringer Paketgröße und passender .NET-9-MAUI-Kompatibilität. `LiveChartsCore.SkiaSharpView.Maui` ist stärker, aber für den aktuellen Funktionsumfang unnötig komplex.

Quellen:

- NuGet: https://www.nuget.org/packages/Microcharts.Maui/
- NuGet: https://www.nuget.org/packages/LiveChartsCore.SkiaSharpView.Maui/

## Layout-Skizze

```text
+--------------------------------------+
| Statistik                            |
|                                      |
| Strecke                              |
| [ Picker: Strecke auswählen       v] |
|                                      |
| Verlauf der Rundenzeiten             |
| +----------------------------------+ |
| |                                  | |
| |        Liniendiagramm             | |
| |        X = Datum                  | |
| |        Y = Zeit in Sekunden       | |
| |                                  | |
| +----------------------------------+ |
|                                      |
| Keine Daten vorhanden               |
| nur sichtbar, wenn keine Daten da    |
+--------------------------------------+
```

## Navigation

In `AppShell.xaml` wird ein neuer Menüpunkt `Statistik` ergänzt. Die Seite ist über das Flyout/Tab-Menü erreichbar und öffnet `StatisticsPage`.

## Akzeptanzkriterien

- Neue Seite `Statistik` ist im Menü verfügbar.
- Ein Picker filtert die Daten nach Strecke.
- Ein Liniendiagramm zeigt die Rundenzeiten chronologisch.
- X-Achse: Datum.
- Y-Achse: Zeit in Sekunden.
- Wenn keine Daten für die gewählte Strecke vorhanden sind, wird `Keine Daten vorhanden` angezeigt.
- `Microcharts.Maui` wird als NuGet-Paket verwendet.
