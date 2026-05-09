# Architecture

The project is split into three assemblies. The split is intentional: the logic layer (`SpireSkeleton.Core`) is rendering-agnostic and can be embedded inside a Unity, Godot, or other host.

```
SpireSkeleton.sln
├── src/
│   ├── SpireSkeleton.Core         # Pure game logic. No UI. No Console writes.
│   └── SpireSkeleton.Terminal     # ASCII renderer + screen flow. Uses Core.
└── tests/
    └── SpireSkeleton.Tests        # xUnit. Targets only Core.
```

## Boundaries
- `SpireSkeleton.Core` knows nothing about `System.Console`, ANSI, or any rendering. It exposes:
  - data classes (Player, Enemy, Card, Relic, Map, etc.)
  - simulation classes (CombatEncounter, RewardGenerator, MapGenerator)
  - an `EventBus` for relic / status hooks
  - factory entry points (`RunFactory.NewIroncladRun`)
- `SpireSkeleton.Terminal` consumes Core types and produces strings/keys. To port to Unity:
  - replace each `IScreen` implementation with a Unity scene.
  - reuse `RunContext`, `CombatEncounter`, `MapGenerator`, `CardLibrary`, `RelicLibrary` directly.
  - port widget-level rendering (`CardWidget`, `EnemyWidget`, `MapWidget`, etc.) to your engine's UI primitives.

## Key Folders in Core
- `Cards/` — card framework, effects, definitions, library
- `Combat/` — turn loop and ICombatant interface
- `Entities/` — player, enemy, definitions
- `Events/` — event bus and event records
- `Game/` — run context, factories, difficulty, run state
- `Map/` — map nodes, generator, room types
- `Random/` — `SeededRandom` wrapper for deterministic runs
- `Relics/` — relic base + definitions + library
- `Rewards/` — reward bundles + generation
- `StatusEffects/` — types, info catalog

## Key Folders in Terminal
- `Rendering/` — ANSI codes, box-drawing, renderer, ASCII art catalog
- `Widgets/` — reusable visual blocks (cards, health bars, enemies, maps, etc.)
- `Screens/` — full-screen states (menu, map, combat, reward, rest, shop, treasure, event, game over, card library, help)
- `Input/` — input wrapper

## Visual Layer Conventions
- All ASCII characters drawn with Unicode box characters from `BoxDrawing`.
- All colors come from `AnsiColors` constants.
- Each screen exposes `Render()` and `HandleInput(ConsoleKeyInfo)`.
- The `ScreenManager` handles transitions; each screen sets `NextScreen` and `ShouldExit`.

## Determinism
A run is reproducible if you pass a seed to `RunFactory.NewIroncladRun(seed)`. All randomness flows through `SeededRandom` so map generation, enemy HP rolls, intent picks, and rewards are deterministic per seed.

## Extension Points for Models
- Add cards: drop a static class into `Cards/Definitions/<Name>Card.cs`, register in `CardLibrary`.
- Add enemies: drop a static class into `Entities/Definitions/<Name>Enemy.cs`, register in `EnemyLibrary`.
- Add relics: subclass `Relic`, drop into `Relics/Definitions/`, register in `RelicLibrary`.
- Add status effects: extend `StatusEffectType` enum, register metadata in `StatusEffectInfo.Catalog`, hook ticks in `CombatEncounter` if needed.
- Add rooms: extend `RoomType`, add a screen in `Terminal/Screens`, route in `MapScreen.EnterRoom`.

## Test Strategy
Unit tests in `SpireSkeleton.Tests` target Core only. They cover:
- Damage / block / status math
- Card play resolution
- Deck operations (draw, shuffle, discard, reshuffle)
- Map generation invariants
- Relic event triggers
- Reward bundle behavior
- Enemy AI baseline behaviors
