# UnitConverter

A console-based unit conversion tool built in C#/.NET, converting between units of **weight, length, volume, temperature, and pressure**.

## Why this project exists

I'm a backend engineer transitioning from **Laravel/PHP (6+ years)** into **.NET/C#**. Rather than working through isolated syntax exercises, I built this as a small but "real" application to deliberately practice:

- Object-Oriented Analysis and Design (use cases → textual analysis → class identification → responsibility assignment), following the methodology in *Head First Object-Oriented Analysis & Design*
- Idiomatic C# patterns and conventions that don't map 1:1 from PHP (e.g., `out` parameters, PascalCase method naming, `static` classes vs instances, properties vs. getter/setter methods)
- SOLID principles in a project small enough to reason about fully, but large enough that shortcuts (nested if/else, God classes) would visibly hurt

This is a learning project, and I've tried to document not just what the code does, but *why* it's structured the way it is — several sections below are decisions I revised after finding a better alternative.

## Features

- Convert between units within five categories: weight, length, volume, temperature, pressure
- Input validation with retry loops (numeric validity, sign constraints, valid unit/operation selection)
- Session history of all conversions performed, viewable on demand
- Extensible design — adding a new unit category means adding one class, not modifying existing code

## Getting started

**Requirements:** .NET SDK (8.0 or later recommended)

```bash
git clone https://github.com/<your-username>/unit_converter_console_app.git
cd unit_converter_console_app
dotnet run
```

Once running:

- Enter `o` to perform a conversion — you'll be prompted to choose a category, then a from/to unit, then a value
- Enter `h` to view the session's conversion history

## Project structure

```
UnitConverter/
├── Factories/
│   └── OperationFactory.cs       # Creates the correct Operation subclass from a key, lazily
├── Operations/
│   ├── Operation.cs               # Abstract base — shared conversion logic (base-unit ratio math)
│   ├── WeightOperation.cs
│   ├── LengthOperation.cs
│   ├── VolumeOperation.cs
│   ├── PressureOperation.cs
│   └── TemperatureOperation.cs    # Overrides Convert() — offset-based, not ratio-based
├── Services/
│   └── OperationOrchestrator.cs   # Coordinates one full conversion workflow (input → validate → convert → log)
├── Validators/
│   ├── NumericValidator.cs        # Is the input parseable as a number?
│   ├── SignValidator.cs           # Is a negative value acceptable for this operation?
│   ├── ValueInputValidator.cs     # Chains the above two
│   └── ChoiceValidator.cs         # Is the input one of a set of valid options?
├── History.cs                     # Static session log of completed conversions
└── Program.cs                     # Entry point — thin, delegates to OperationOrchestrator
```

## Design decisions worth calling out

**Base-unit conversion instead of pairwise factors.** Each `Operation` subclass stores every unit's ratio relative to a single base unit (e.g., grams for weight), rather than a direct factor between every possible pair. This keeps unit data at O(n) entries instead of O(n²), and adding a new unit means adding one dictionary entry rather than n new ones.

**`Convert()` is `virtual`, not `abstract`.** Most operations share identical ratio-based math — only `TemperatureOperation` needs different logic (Celsius/Fahrenheit/Kelvin conversion involves an offset, not a pure ratio). Marking the base method `abstract` would have forced every subclass to reimplement identical code for no reason.

**Factory + lazy instantiation over `Dictionary<string, Operation>` or if/else chains.** An eagerly-populated dictionary of operation instances would construct all five categories on every run, regardless of which one the user needs. A static factory method instantiates only the operation actually requested, and keeps `Program.cs` decoupled from knowing any concrete `Operation` subclass exists.

**Validators are composed, not monolithic.** `NumericValidator` (is it a number?), `SignValidator` (is a negative value allowed here?), and `ChoiceValidator` (is it one of these valid options?) are each single-purpose and static. `ValueInputValidator` chains the first two — this is effectively a small Chain of Responsibility, arrived at by trying to keep each validator's job to exactly one question.

## Known limitations / next steps

- **No automated tests yet.** I haven't studied .NET unit testing (xUnit/NUnit) yet — it's next on my learning roadmap, and this project is the natural place to apply it once I do.
- Unit conversion factors are rounded to a practical number of decimal places rather than full metrological precision — acceptable for general use, not for scientific-grade conversion.
- No persistence — session history resets on exit.

## Background

More on my .NET transition and the reasoning behind some of these decisions is something I'm happy to walk through — this project was built as part of a structured study plan covering C# language fundamentals, the .NET application stack, and interview-style problem solving.
