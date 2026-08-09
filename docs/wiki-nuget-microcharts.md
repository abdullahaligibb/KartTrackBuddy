# Wiki - NuGet-Paket Microcharts.Maui

## Paket

`Microcharts.Maui`

## Version

`1.0.1`

## Lizenz

MIT

## Zweck im Projekt

Das Paket wird für das Statistik-Dashboard verwendet. Es rendert ein Liniendiagramm, das den Verlauf der gespeicherten Rundenzeiten pro Strecke visualisiert.

## Installationsbefehl

```powershell
dotnet add .\KartTrackBuddy\KartTrackBuddy.csproj package Microcharts.Maui --version 1.0.1
```

## Registrierung

In `MauiProgram.cs` wird Microcharts mit `UseMicrocharts()` registriert:

```csharp
builder
    .UseMauiApp<App>()
    .UseMicrocharts()
    .ConfigureFonts(fonts =>
    {
        // Fonts
    });
```

## Verwendung

In `StatisticsPage.xaml` wird `ChartView` aus `Microcharts.Maui` eingebunden. Das ViewModel liefert eine `LineChart` mit chronologisch sortierten `ChartEntry`-Werten.

## Entscheidung

`Microcharts.Maui` wurde gewählt, weil es für ein einfaches Liniendiagramm ausreichend, leichtgewichtig und mit .NET 8/9 MAUI kompatibel ist. Die Alternative `LiveChartsCore.SkiaSharpView.Maui` ist mächtiger, aber für dieses PBI unnötig komplex.

Quelle:

- https://www.nuget.org/packages/Microcharts.Maui/
