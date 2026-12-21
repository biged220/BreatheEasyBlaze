# BreatheEasyBlaze

A simple Blazor WebAssembly app for guided breathing exercises with free audio cues:

- Box breathing (4-4-4-4)
- 4-7-8 relaxation breathing
- Calm 4-6 breathing

Built as a standalone PWA so it can run offline in the browser or be installed
to a home screen/desktop, no subscription required for audio cues.

## Project layout

- `src/BreatheEasyBlaze` - Blazor WebAssembly app
- `tests/BreatheEasyBlaze.Tests` - xUnit tests for the breathing timing/state machine logic

## Running locally

```
dotnet run --project src/BreatheEasyBlaze
```

## Running tests

```
dotnet test
```
