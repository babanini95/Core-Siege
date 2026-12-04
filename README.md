# Core Siege

## Game Overview

Core Siege is planned as a passive-defense base-building game. During a preparation phase, the player spends Scrap to place weapons and support structures on a grid, choosing positions carefully because some structures improve nearby ones. When the player starts a wave, the layout is locked and the defense is intended to play out automatically.

The planned objective is to protect the Core through three waves: losing the Core means defeat, while surviving the final wave means victory. **This gameplay loop is not yet implemented in the current project.**

## How to Run

There is no standalone build in the repository yet. The project currently contains gameplay-system code and a default Unity scene, but not a playable game.

To open the project:

1. Install Unity Hub and Unity **6000.0.75f1**.
2. In Unity Hub, choose **Open** and select the project folder.
3. Open `Assets/Scenes/SampleScene.unity` in the Editor.

The sample scene currently contains only the default camera and 2D light; it does not launch a playable game.

- **Engine & version used:** Unity 6 (6000.0.75f1)
- **Build location:** No build available. `/Build/` is not present.

## Technical Decisions

- **Separate simulation logic from Unity scene objects.** Grid, structure, economy, run data, and simulation-clock classes are plain C# types. This keeps core rules easier to reason about and test independently of rendering and input.
- **Model the board as a grid.** `GridModel` tracks structures by cell, checks placement boundaries and occupied cells, and exposes the four orthogonal neighbours used by support effects.
- **Recompute support modifiers from the layout.** `AdjacencyResolver` resets structure modifiers and reapplies effects based on neighbouring cells. This avoids leaving stale buffs behind when the board changes. The current implementation supports damage and HP modifiers through its modifier model.
- **Use a fixed-step simulation clock.** `SimulationClock` advances in 1/30-second steps and supports 1x, 2x, and 4x speeds. A per-frame step cap prevents a long frame from causing an unbounded catch-up loop.
- **Keep state transitions explicit.** `GameStateMachine` uses an `IGameState` interface and queues transitions requested during state callbacks. It also caps chained transitions to catch transition loops.
- **Keep the economy simple.** Scrap is the only resource. The economy supports spending, income calculation, and change events; income can include contributions from support effects.
- **Prefer a small scope over planned extras.** Features such as pathfinding, additional waves, save/load, and presentation polish are not part of the current implementation.

## What I Would Do With More Time

With another 2–3 days, I would prioritize:

1. **Complete the playable loop:** implement the Build, Defend, Report, Victory, and Defeat states, then connect them to a `GameManager`.
2. **Add wave and combat systems:** implement enemy spawning, movement, targeting, attacks, weapon firing, and the planned three-wave progression.
3. **Build the player-facing scene and UI:** add placement controls, Scrap display, wave preview, speed controls, and post-wave results.
4. **Create and connect game content:** add the structure and enemy definitions needed for the planned Core, weapons, supporters, Runner, Breaker, and waves.
5. **Verify run reset behavior:** `GameContext.ResetRun()` currently resets run data, Scrap, and the clock, but does not clear the grid.

## Incomplete Work and How I Would Approach It

The repository contains foundational simulation components, but the planned game loop is not yet complete. I would build the missing parts in this order:

1. **Game flow and run lifecycle:** Implement the Build, Defend, Report, Victory, and Defeat states, then connect them through a `GameManager` and `GameContext`. I’d make state transitions the sole way to move between phases, and ensure restarting resets both the run data and board.
2. **Content and waves:** Add data assets for structures, enemies, and waves. I’d start with the Core, Gun Turret, Wall, Runner, and first wave, then expand to the remaining planned content once the end-to-end loop works.
3. **Combat simulation:** Implement deterministic enemy spawning, movement, targeting, structure damage, and weapon attacks. I’d use the fixed-step `SimulationClock` so combat behaves consistently at each speed setting. I’d begin with the simple movement and targeting rules in `Plan.md` before considering pathfinding.
4. **Build interaction and UI:** Add grid display, placement controls, affordability feedback, Scrap display, wave preview, speed controls, and report screens. I’d connect the UI to simulation events rather than having it directly change game rules.
5. **Verification and balancing:** Add tests around combat and wave transitions, then play through all three waves and adjust costs, enemy counts, and damage based on observed difficulty.

## Known Issues and Incomplete Features

- **No playable game loop:** The repository does not yet include a `GameManager` or concrete gameplay states to connect the existing simulation components.
- **No combat or wave implementation:** Enemy definitions, spawning, movement, targeting, attacks, weapon firing, and wave progression are not implemented.
- **No player interaction or game UI:** There are no build controls, grid presentation, wave preview, Scrap display, speed controls, or result screens.
- **No playable scene or build:** `Assets/Scenes/SampleScene.unity` contains the default camera and 2D light, and there is no standalone build in the repository.
- **Content is not yet asset-driven:** `StructureDefinition` is a plain C# class; the ScriptableObject content workflow described in `Plan.md` is not present.
- **Restart does not reset the board:** `GameContext.ResetRun()` resets run data, Scrap, and the simulation clock, but does not clear or rebuild the grid. I would add a clear/reinitialize operation that preserves or recreates the Core, then test restarting after both victory and defeat.
- **The simulation is not yet connected end-to-end:** The grid, economy, adjacency resolver, and clock exist as separate components, but no implemented game flow currently coordinates them. I would wire them through `GameContext` and state transitions, then add integration tests for placing structures, resolving support effects, completing a wave, granting income, and starting the next wave.