# ACalc – Modern Cross-Platform Calculator

Modern, kényelmes és letisztult többmódos számológép alkalmazás **Avalonia UI 11.2** és **.NET 10** alapokon.

![ACalc Demo](docs/acalc-demo.gif)

## ✨ Főbb funkciók és módok

A felső menüsorban kényelmesen választható a feladathoz illő számológép típus:

### 🔢 1. Alap (Basic)
- Letisztult számítások a négy alapművelettel (`+`, `-`, `×`, `÷`).
- Teljes tizedestört támogatás (`.`) és pontos kifejezéskiértékelés.
- Kétsoros kijelző: felül a futó kifejezés és előzmény, alul a formázott eredmény.

### 🔬 2. Speciális / Tudományos (Scientific)
- Trigonometria: `sin`, `cos`, `tan`
- Matematikai állandók és függvények: `π`, `ln`, `√x`, `x²`, `xʸ`, `1/x`, `±` (előjelváltó)

### 💰 3. Pénzügyi (Financial)
- Gyors magyar adó- és pénzügyi gombok:
  - `+27% ÁFA` (Bruttósítás 27%-kal)
  - `-27% Nettó` (Bruttóból nettó visszaszámolás)
  - `+5% ÁFA` (Kedvezményes kulcs)
  - `%` (Százalékszámítás)
  - `+10% Borravaló`
  - `1/x` (Diszkont / hányados)

### 💻 4. Programozói (Programmer)
- **Valós idejű HEX és BIN** kijelzés a fő érték felett.
- Bitműveletek és logikai parancsok: `NOT (~)`, `<< 1` (Bitshift balra), `>> 1` (Bitshift jobbra), `MOD` (Maradékképzés).

---

## 🛠️ Technológiai stack
- **Keretrendszer:** .NET 10 (C# 13+)
- **UI Toolkit:** Avalonia UI 11.2 (Fluent Dark Theme, Inter betűkészlet, ReactiveUI)
- **Biztonság:** Tranzitív sebezhetőségek felülvizsgálva és frissítve (`Tmds.DBus.Protocol 0.21.3`)
- **Támogatott platformok:** Windows, Linux, macOS

---

## 🚀 Indítás helyi fejlesztői környezetben

```bash
git clone git@github.com:Alphaws/ACalc.git
cd ACalc
dotnet run
```

---

## 📱 Mobil és Cross-Platform Fejlesztés

Az alkalmazás architektúrája és az Avalonia UI képességei lehetővé teszik a mobil (Android / iOS) futtatást is.  
Részletes, lépésről lépésre követhető fejlesztői tutorialunk:
📖 [**Avalonia UI Mobil & Cross-Platform Útmutató**](docs/MOBILE_AND_CROSS_PLATFORM_TUTORIAL.md)

