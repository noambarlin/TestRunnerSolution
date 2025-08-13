# C# Custom Test Runner 

This repository contains a minimal custom test runner written in C# that discovers, executes, and reports test results from an assembly using reflection  **no NUnit/xUnit/MSTest**.

## Projects
- `TestRunner/` - Console app that loads a test assembly by path, discovers tests, runs them with setup/teardown, and prints a summary. Optionally writes results to JSON.
- `SampleTests/` - A simple test library demonstrating custom attributes `[MyTest]`, `[MySetup]`, `[MyTeardown]`, `[MyIgnore]`.

## How discovery works
- Methods decorated with `SampleTests.MyTestAttribute` are considered tests.
- Optional lifecycle methods per class:
  - `[MySetup]` runs **before each** test.
  - `[MyTeardown]` runs **after each** test.
- Tests can be skipped using `[MyIgnore("reason")]`.

All lifecycle and test methods must be **public**, **parameterless**, and **return void**.

## Build & Run

Requirements: .NET 7 SDK
First, you must navigate to the `TestRunnerSolution` directory 

1) Build SampleTests (produces a DLL):
```bash
dotnet build SampleTests/SampleTests.csproj -c Debug
```

2) Build the TestRunner console app:
```bash
dotnet build TestRunner/TestRunner.csproj -c Debug
```

3) Run the runner against the built SampleTests DLL (adjust framework folder if needed):
```bash
dotnet run --project TestRunner -- ./SampleTests/bin/Debug/net7.0/SampleTests.dll results.json
```

### Console output example
```
[PASS] SampleTests.MathTests.Add_ShouldIncreaseValue (0 ms)
[FAIL] SampleTests.MathTests.Divide_ByZero_ShouldFail (10 ms)
   Error: Attempted to divide by zero.
[IGNORED] SampleTests.MathTests.Ignored_Test (0 ms)
   IGNORED: Demonstrating ignored tests

Total: 3, Passed: 1, Failed: 1, Ignored: 1, Duration: 14 ms
Results written to results.json
```

### JSON output
When you pass a second argument (e.g., `results.json`), the runner writes an indented JSON with all test results and a summary.

## Design notes
- **Reflection-based discovery** via custom attributes so you control what counts as a test.
- **Isolation per test**: a new instance of the test class is created for each test, avoiding state bleed.
- **Exception handling**: real error is taken from `TargetInvocationException.InnerException`.
- **Exit code**: the process exits with 1 if any test fails (ignored tests do not fail the run).


