# Avalonia UI Cross-Platform Fejlesztési Útmutató (Desktop & Mobil)

> **Cél:** Átfogó fejlesztői útmutató modern C# / .NET és **Avalonia UI 11+** alapú alkalmazások készítéséhez, asztali (Windows, Linux, macOS) és mobil (Android, iOS) platformokra.

---

## 1. Mi az az Avalonia UI és miért ideális mobilra is?

Az **Avalonia UI** egy modern, nyílt forráskódú cross-platform XAML keretrendszer .NET-hez.
A Flutter architektúrájához hasonlóan nem az operációs rendszer natív UI vezérlőit csomagolja be, hanem a **Skia** 2D grafikus motort használja:
- **100% pixel-pontos megjelenés:** Minden platformon pontosan úgy néz ki és viselkedik, ahogy megtervezted.
- **Közös XAML & C#:** A nézetek (View), logikák (ViewModel) és adatmodellek (Model) 95-99%-a teljesen közös.
- **Támogatott platformok:** Windows, Linux, macOS, Android, iOS és WebAssembly (Böngésző).

---

## 2. A Cross-Platform Projekt Architektúra

Asztali gépen az alkalmazás egy **`Window`** (ablak) keretében fut, míg mobilon (és böngészőben) a teljes képernyőt kitöltő **`UserControl`** nézetként jelenik meg.

A helyes és hivatalos architektúra a következő többrétegű struktúrát követi:

```mermaid
graph TD
    Shared["ACalc (Közös .NET Class Library)<br>• Models /<br>• ViewModels /<br>• Views/MainView.axaml (UserControl)"]
    Desktop["ACalc.Desktop<br>• MainWindow.axaml (Window)<br>• Program.cs"]
    Android["ACalc.Android<br>• MainActivity.cs<br>• AndroidManifest.xml"]
    iOS["ACalc.iOS<br>• AppDelegate.cs<br>• Info.plist"]
    Browser["ACalc.Browser<br>• AppBundle (WASM)"]

    Desktop --> Shared
    Android --> Shared
    iOS --> Shared
    Browser --> Shared
```

### Projekt felépítés a fájlrendszerben:
```text
ACalcSolution/
├── src/
│   ├── ACalc/                     <-- Közös logika és nézetek
│   │   ├── Assets/
│   │   ├── Models/
│   │   ├── ViewModels/
│   │   ├── Views/
│   │   │   └── MainView.axaml     <-- UserControl (Ez jelenik meg mindenhol!)
│   │   └── App.axaml
│   │
│   ├── ACalc.Desktop/             <-- Asztali indító
│   │   ├── Views/
│   │   │   └── MainWindow.axaml   <-- Window (csak beágyazza a MainView-t)
│   │   └── Program.cs
│   │
│   ├── ACalc.Android/             <-- Android futtató
│   │   ├── Activities/
│   │   │   └── MainActivity.cs    <-- AvaloniaMainActivity
│   │   └── AndroidManifest.xml
│   │
│   └── ACalc.iOS/                 <-- iOS futtató
│       └── AppDelegate.cs
```

---

## 3. Lépésről lépésre: Új projekt generálása

### 3.1. Sablonok telepítése
Nyiss egy terminált, és telepítsd a hivatalos Avalonia sabloncsomagot:
```bash
dotnet new install Avalonia.Templates
```

### 3.2. Multi-platform (xplat) sablon létrehozása
Hozz létre egy új projektet a cross-platform sablonnal:
```bash
dotnet new avalonia.xplat -n ACalc
```
Ez automatikusan legenerálja a közös könyvtárat, az asztali és a mobilos (Android/iOS) futtatókat.

---

## 4. A Kulcs: MainView és MainWindow szétválasztása

### 4.1. A közös nézet: `MainView.axaml` (UserControl)
A vezérlők és elrendezések ide kerülnek, **UserControl** típusú gyökér elemmel:

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="using:ACalc.ViewModels"
             x:Class="ACalc.Views.MainView"
             x:DataType="vm:MainViewModel">

    <Grid RowDefinitions="Auto, Auto, *">
        <!-- Számológép fejléc, kijelző és billentyűzet -->
    </Grid>
</UserControl>
```

### 4.2. Az asztali ablak: `MainWindow.axaml` (Window)
Az asztali projekt ablaka semmi mást nem csinál, csak beágyazza a közös `MainView`-t:

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:views="using:ACalc.Views"
        x:Class="ACalc.Desktop.Views.MainWindow"
        Title="ACalc" Width="400" Height="650">

    <views:MainView />
</Window>
```

### 4.3. Az App inicializálása (`App.axaml.cs`)
Az Avalonia automatikusan felismeri, hogy asztali vagy mobil környezetben fut:

```csharp
public override void OnFrameworkInitializationCompleted()
{
    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
        // Asztali környezet (Windows/Linux/macOS)
        desktop.MainWindow = new MainWindow
        {
            DataContext = new MainViewModel()
        };
    }
    else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
    {
        // Mobil környezet (Android/iOS) vagy Web (Browser)
        singleView.MainView = new MainView
        {
            DataContext = new MainViewModel()
        };
    }

    base.OnFrameworkInitializationCompleted();
}
```

---

## 5. Mobilos Specifikációk és Jó Gyakorlatok

### 5.1. Érintésbarát UI méretezés
- **Minimális érintési célpont méret:** Mobilon az érinthető gombok magassága és szélessége **legalább 44–48 dip** legyen.
- **Rugalmas elrendezés:** Kerüld a fix ablakméreteket (`Width="390"`). Használj arányos elrendezéseket (`Grid ColumnDefinitions="*,*,*,*"`).

### 5.2. Safe Area kezelése (Notch és gesztussáv)
Mobiltelefonokon a felső kamerakivágás és az alsó gesztussáv elfedheti a szélső gombokat.
Az Avaloniában a platformfüggő margó vagy Safe Area könnyen kezelhető:

```xml
<UserControl ...
             Padding="{OnPlatform '0', Android='0,24,0,16', iOS='0,44,0,24'}">
```

### 5.3. Haptikus visszajelzés (Rezgés gombnyomáskor)
Mobil számológépeknél érdemes Dependency Injection segítségével rezgést adni a gombokhoz:
```csharp
public interface IHapticService
{
    void VibrateClick();
}
```

---

## 6. Futtatás és Csomagolás

### 6.1. Asztali futtatás
```bash
dotnet run --project src/ACalc.Desktop
```

### 6.2. Android futtatás (Emulátor vagy csatlakoztatott telefon)
```bash
dotnet workload install android
dotnet build src/ACalc.Android -t:Run
```

### 6.3. Android Release APK generálása
```bash
dotnet publish src/ACalc.Android -c Release -r android-arm64 -p:ApplicationDisplayVersion="1.0"
```
A kész `.apk` fájl közvetlenül másolható és telepíthető Android eszközökre.
