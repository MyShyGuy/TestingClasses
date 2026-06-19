# C# Syntax Grundlagen

Dieses Projekt ist eine einfache Console-App zum Wiederholen der wichtigsten C#-Grundlagen.
Jedes Thema ist in einer eigenen Datei unterteilt, damit die Inhalte uebersichtlich bleiben und gezielt geuebt werden koennen.

## Projektziel

Die Anwendung soll eine kompakte Lernsammlung fuer typische C#-Syntax und Basis-Konzepte sein.
Beim Start werden alle Module nacheinander ausgefuehrt und in der Konsole ausgegeben.

## Themenuebersicht

### 1. Basics
- Datentypen wie int, double, bool, char und string
- Variablen und Konstanten
- Operatoren fuer Rechnen und Vergleichen
- Verwendung von var und String-Interpolation

Datei: 01_BasicsModule.cs

### 2. Kontrollstrukturen
- if, else if und else
- switch fuer Fallunterscheidungen
- for-, while- und foreach-Schleifen

Datei: 02_ControlFlowModule.cs

### 3. Methoden
- Methoden definieren und aufrufen
- Parameter und Rueckgabewerte
- Ausdrucksbasierte Methoden
- out-Parameter mit einem einfachen Beispiel

Datei: 03_MethodsModule.cs

### 4. Objektorientierung (OOP)
- Klassen und Objekte
- Konstruktoren
- Eigenschaften
- Vererbung
- virtual und override
- Polymorphie

Datei: 04_OopModule.cs und Classes.cs

### 5. Collections
- List<T> fuer dynamische Listen
- Dictionary<TKey, TValue> fuer Schluessel-Wert-Paare
- Iteration ueber Collections mit foreach

Datei: 05_CollectionsModule.cs

### 6. Fehlerbehandlung
- try, catch und finally
- Exceptions mit throw ausloesen
- einfache Eingabepruefung mit ArgumentOutOfRangeException

Datei: 06_ExceptionModule.cs

### 7. LINQ
- Where zum Filtern
- Select zum Umformen
- OrderBy und OrderByDescending zum Sortieren
- Distinct zum Entfernen von Duplikaten
- Count, Any und All fuer Abfragen
- First und FirstOrDefault fuer einzelne Ergebnisse
- GroupBy zum Gruppieren
- Take und Skip fuer Teilmengen
- ToList und ToArray zum Materialisieren

Datei: 07_LinqModule.cs

### 8. Asynchronitaet
- async und await
- Task als Rueckgabetyp
- Task.Delay als einfaches Demo-Beispiel

Datei: 08_AsyncModule.cs

## Projektstruktur

```text
TestingClasses/
|- Program.cs
|- Classes.cs
|- 01_BasicsModule.cs
|- 02_ControlFlowModule.cs
|- 03_MethodsModule.cs
|- 04_OopModule.cs
|- 05_CollectionsModule.cs
|- 06_ExceptionModule.cs
|- 07_LinqModule.cs
|- 08_AsyncModule.cs
|- TestingClasses.csproj
```

## Starten

```bash
dotnet build
dotnet run
```

## Lernhinweis

Am besten liest du jedes Modul einzeln und startest danach das Gesamtprojekt, um die Ausgabe direkt mit dem Code zu vergleichen.