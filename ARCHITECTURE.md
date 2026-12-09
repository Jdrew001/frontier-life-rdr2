# Frontier Life architecture

## Build and dependency boundaries

An arrow means a project may reference the project it points to.

```text
Frontier.Game (net48, x64) ──┬──> Gameplay modules (netstandard2.0) ──> Frontier.Core
                            └───────────────────────────────────────> Frontier.Core
Frontier.Core.Tests (net10.0) ───────────────────────────────────────> Frontier.Core
```

- **Core** owns platform-neutral contracts and shared infrastructure. It has zero project references.
- **Gameplay modules** own their own rules and state. Each module references Core. Cross-module coordination flows through shared contracts or typed events wired at the composition boundary.
- **Game** references Core and the gameplay modules. Future loader integration, native calls, game-thread dispatch, and concrete platform services belong here. Game handles and bridge types stay in this assembly.
- **Tests** run on modern .NET. Keep domain tests independent of the adapter and the game installation.
- **AI server** is reserved for an optional companion process outside the C# solution. A future client may communicate through a versioned request and response contract. The service has no assembly or process dependency from the game scaffold.

All projects share C# language version, nullable checking, and warning policy from `Directory.Build.props`. The default library target is `netstandard2.0`. The adapter and test projects declare their own targets. NuGet versions live in `Directory.Packages.props`, and `global.json` selects the SDK family and test runner. See the [runtime decision](docs/decisions/0001-scripthook-runtime.md) before changing targets or adding an adapter dependency.

## Gameplay module ownership

The table lists the planned responsibilities of each gameplay module.

| Module | Owns |
| --- | --- |
| `Frontier.Character` | Frontier Life's character state and player progression |
| `Frontier.Survival` | Needs, exposure, and recovery rules |
| `Frontier.Environment` | Normalized time, weather, climate, and location signals |
| `Frontier.Camping` | Temporary sites, camp setup, and teardown |
| `Frontier.Hunting` | Tracking, harvest outcomes, and hunting progression |
| `Frontier.Resources` | Resource definitions, quantities, and resource inventory |
| `Frontier.Construction` | Structure plans, materials, and build progression |
| `Frontier.Homestead` | Persistent property and homestead state |
| `Frontier.Agriculture` | Plots, crop growth, and harvest state |
| `Frontier.Occupations` | Work activities and occupation progression |
| `Frontier.Economy` | Transactions, prices, and balances |
| `Frontier.Conversations` | Dialogue flow and optional companion-service integration |

## Shared contracts

| Contract | Responsibility |
| --- | --- |
| `IGameplayModule` | Stable module identity and a start/stop lifecycle for a Story Mode session. Supply dependencies through constructors. |
| `IFeatureFlags` | Read flags by case-sensitive ID. Missing flags evaluate to disabled. `FeatureFlagSnapshot` makes a fixed copy of session values. |
| `IGameplayEvent`, `IGameplayEventBus` | Synchronous typed publication on the caller's thread and subscription disposal. Use data-only payloads for events shared by modules. |
| `IFrontierLogger` | Level-based diagnostics with an optional exception. The host supplies the logging implementation. |
| `IModuleStateStore` | Typed save and load scoped by the host to a module and save context. A missing key returns null. A storage or decoding error should surface as a failure. |

## Character state defaults

The first character snapshot uses schema version `1` and starts with `0` progression points. `CharacterStateRepository` uses the `character` key within the store scoped to the active save. If the key is missing, `LoadOrCreate()` returns a fresh snapshot with those defaults. An explicit `Save()` persists the snapshot in that save's scope.

## Future host integration

The adapter will own module registration and session transitions. It will supply a feature flag snapshot and platform services when starting the enabled modules. Modules release their subscriptions and session resources when stopped. Publish events that can trigger game calls on the game thread. Keep optional service calls and long-running work off that thread and marshal results through the adapter.

Persistence will store versioned, mod-owned data outside the game save format. The first backend should define how it identifies save contexts, commits updates safely, and recovers after interrupted or incompatible writes. Modules should persist plain state models free of runtime handles. The scaffold leaves storage, logging, event dispatch, and loader wiring for the host milestone.
