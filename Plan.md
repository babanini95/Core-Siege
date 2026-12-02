# Core Siege

A small, passive-defense base builder.

## Changes from v1

- **Three structure categories:** Core, Weapon, Supporter.
- **Supporters use adjacency.** A supporter buffs the 4 neighbouring tiles (up, down, left, right), so *where* the player builds matters as much as *what*.
- **Build only in the preparation phase.** Once Start Wave is pressed, the layout is frozen and the player cannot do anything until the Report.
- **Each wave grants Scrap** to prepare for the next one.
- **Saboteur** is now a stretch enemy that hunts Supporters first (same cascade idea as before, without power).

## Concept

Player use Scrap to build weapons and supporters during Build phase. Then watches enemies attack on their own buildings during Defend phase.

Rules:

- Each enemy type has one simple targeting rule, so players can predict what it will attack
- A wave preview before each wave shows enemy types, counts and spawn side
- Hovering a supporter highlights the tiles it buffs
- Speed controls (1x, 2x, 4x) keep the Defend phase from dragging
- A result screen after each wave shows what was lost and why
- Deterministic simulation

## Scope

**Must-have**

- Scrap as the only resource: starting Scrap plus Scrap granted after every wave
- Core, 2 Weapons (Gun Turret, Cannon), 2 Supporters (Scrap Rig, Amplifier) plus Wall
- Runner and Breaker enemies
- Adjacency system for supporter effects
- 3 waves: Core destroyed = lose, surviving wave 3 = win
- Build, Defend (auto-simulated), Report loop
- ScriptableObject data, state machine, events for the UI

**Stretch, in this order**

1. Plating and Catalyst supporters
2. Waves 4 and 5
3. Post-wave report naming what was lost and which buff vanished
4. Frost Turret (slow on hit)
5. Saboteur that targets Supporters first

**Out of scope:** audio polish, animations, multiple maps, save/load, extra menus, sell/refund.

## Resources

**Scrap** is the only resource.

- Start with about 100 Scrap.
- Every wave grants a base income (about 40 Scrap) plus bonuses from Scrap Rigs. The grant happens in the Report state, so the player sees the breakdown (for example: +40 base, +30 from Rigs).
- A Scrap Rig pays back over several waves but takes tiles and Scrap away from defense now. That is the economy decision, with no extra systems.
- A full-value layout shouldn't be affordable until wave 3 or 4, which forces prioritization.

## Structures

Every structure is a `StructureData` ScriptableObject with a category. Categories decide which fields matter.

### Core

Core is a given building that needed to be defended. It's not buildable, but maybe can be upgraded?

### Weapons

Weapons have HP, damage, range and an optional on-hit effect. They always fire.

| Weapon | Cost | HP | Stats | Role |
| --- | --- | --- | --- | --- |
| Gun Turret | 25 | 30 | Range 4, about 12 dps | Good vs fast enemies |
| Cannon | 40 | 25 | Range 7, minimum range 2, about 10 dps | Hits at distance but can't cover its own base |
| Frost Turret (optional) | 35 | 30 | Range 4, low dps, slows on hit | Gives Breakers more time under fire |

### Supporters

Supporters have HP and a passive effect. Effects that buff other structures use **adjacency** (4 neighbours).

| Supporter | Cost | HP | Effect |
| --- | --- | --- | --- |
| Scrap Rig | 30 | 20 | +15 Scrap per wave (not adjacency based) |
| Amplifier | 35 | 20 | +25% damage to adjacent weapons |
| Wall | 10 | 60 | No effect. Blocks and absorbs hits. |
| Plating (stretch) | 25 | 30 | +HP to adjacent structures |
| Catalyst (stretch) | 40 | 20 | Gives adjacent weapons an on-hit effect (slow or burn) |

Wall is placed in the Supporter category because it only has HP and a role. Whether it stays a separate category is an open question below.

## Adjacency

Adjacency is the main build decision. A supporter buffs its 4 neighbouring tiles.

- **Stacking is additive.** Two Amplifiers next to one turret give +50%.
- **Who can be buffed:** Weapons and Core only to start. Supporters buffing supporters is out of scope.
- **Stat modifiers, not edited stats.** Each structure has base stats plus a `StatModifiers` object (damage multiplier, HP bonus, on-hit effects). The resolver resets and recomputes modifiers, so buffs vanish cleanly when a supporter is destroyed.

## Enemies

| Enemy | HP | Speed | Damage | Targeting rule |
| --- | --- | --- | --- | --- |
| Runner | 20 | fast | low | Heads for the Core, attacks only what blocks its path |
| Breaker | 80 | slow | high vs structures | Nearest Wall first, then the nearest structure |
| Saboteur (stretch) | 30 | medium | medium | Supporters first, then the Core |

This creates a rock-paper-scissors situation the player can learn:

- **Runners** punish a lack of weapon coverage near the Core.
- **Breakers** punish thin walls and weapons with no wall cover.
- **Saboteurs** punish exposed supporters, which then remove buffs and cause a cascade.

The cascade is the best example of "the build decision caused this outcome", and it's exactly what the post-wave report should call out.

## Waves (3 committed, 2 stretch)

| Wave | Enemies | Notes |
| --- | --- | --- |
| 1 | 4 Runners | Teaches basic weapons |
| 2 | 6 Runners, 1 Breaker | Introduces walls |
| 3 | 4 Runners, 2 Breakers | Tests walls plus buffed weapons (add 2 Saboteurs if the stretch is done) |
| 4 | 8 Runners, 3 Breakers, 3 Saboteurs | Pressure on all three |
| 5 | 10 Runners, 4 Breakers, 4 Saboteurs | Second spawn side |

## Technical Decisions

1. **Enemy movement**
   - *Initial:* straight-line movement toward the target, attacking whatever blocks it. Quick to build and fully deterministic.
   - *If we have time:* A\* on the grid, with structures as obstacles. Looks smarter and gives more to discuss in the README, but is more work, and needs a rule for a fully walled-in path (attack the blocking structure).
2. **Targeting** as an `ITargetingRule` per enemy type.
3. **Data** in ScriptableObjects: `StructureData`, `SupportEffect`, `EnemyData`, `WaveData`.
4. **Adjacency** in an `AdjacencyResolver` that recomputes `StatModifiers` whenever the grid changes, and fires an `OnModifiersChanged` event for the UI.
5. **Income** summed in the Report state from base income plus `ScrapIncomeEffect` supporters.
6. **Simulation** using pure C#. This can be extended for multiplayer.

## State Machine Architecture

The game runs on a hand-written state machine with four phases. Each state has one job, and the transitions are the only places where phases connect.

| State | Entered when | What it does | Leaves when |
| --- | --- | --- | --- |
| Build | Game start, or the player closes the Report | Enables placement input, shows the wave preview, lets the player spend Scrap | Player presses Start Wave |
| Defend | Start Wave pressed | Freezes the layout, disables placement, spawns the wave, runs the auto simulation, enables speed controls | Core destroyed (to Defeat) or wave cleared (to Report) |
| Report | Wave cleared | Shows what was built and lost, grants income | Player continues (to Build, or to Victory after the last wave) |
| Victory / Defeat | Last wave survived / Core destroyed | End screen with Restart | Restart (back to Build, wave 1) |

### Core pieces

- `IGameState` with Enter, Tick and Exit. States are plain C# classes, not MonoBehaviours.
- `GameStateMachine` holds the current state, exposes `ChangeState` and `Tick`, and fires `OnStateChanged` so the UI can react without the machine knowing about it.
- `GameManager` is the one MonoBehaviour. It creates the machine and the states, and calls `Tick` from `Update`.
- `GameContext` is a plain object passed to each state, holding the systems it needs (grid, resources, waves, UI events). This avoids singletons while keeping states decoupled.
- `RunData` lives on the context and holds the current wave index, Scrap and the report data, so Report can read what Defend recorded.


### Folder layout

```
Scripts/
  Simulation/
	Core/        GameManager, GameContext, RunData
	States/      IGameState, GameStateMachine, BuildState, DefendState, ReportState, EndState
	Grid/        GridManager, PlacementController, AdjacencyResolver
	Structures/  StructureData (SO), Structure (runtime), StatModifiers,
				   SupportEffect (SO base), DamageBuffEffect, HpBuffEffect, ScrapIncomeEffect, OnHitEffect
	Enemies/     EnemyData (SO), Enemy, Runner/Breaker targeting
	Waves/       WaveData (SO), WaveManager
  UI/
  Data/
```
