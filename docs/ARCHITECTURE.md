# Frontier Rail Idle — Architecture

**Status:** initial baseline  
**Scope:** keep architecture strong enough to scale, but do not overengineer the first playable.

## Principles

1. Gameplay/economy truth should be plain C# where practical.
2. Unity scene objects are presentation/runtime adapters, not the source of economic truth.
3. Data that changes during balancing should be configuration, not scattered constants.
4. Saves must be versioned from the first real save format.
5. Offline earnings must be deterministic and testable.
6. No custom backend before the product proves a need.
7. Avoid speculative frameworks and abstractions that do not support a current slice.

## Proposed code boundaries

### Domain
Pure C# concepts and rules:

- Currency / Money
- ProductionSite
- Cargo
- Train
- TrainStats
- Route
- Delivery
- Upgrade
- RegionProgress
- OfflineProgress

No dependency on UnityEngine.

### Application
Use cases coordinating domain operations:

- TickEconomy
- CollectProduction
- DispatchTransport
- ApplyUpgrade
- UnlockRoute
- CalculateOfflineProgress
- SaveGame / LoadGame orchestration

### Unity / Presentation
Unity-specific responsibilities:

- scenes
- GameObjects
- train movement visuals
- camera
- UI
- animation
- VFX
- audio
- haptics
- platform integrations

## Simulation model

The first playable does not require a high-frequency physical railway simulation.

The economic model may operate on deterministic rates/timers while the Unity layer animates trains to represent that state.

A train animation must not be able to corrupt economy state simply because a frame was dropped or an object collided.

## Save strategy

Initial commercial direction:

- local save
- versioned schema
- atomic/recoverable writes where practical
- timestamped offline calculation
- caps and validation against invalid negative/overflow values

Cloud save is deferred.

## Configuration

Use data-driven configuration for values such as:

- building base output
- upgrade cost curves
- train capacity
- train speed
- route duration
- milestone thresholds

Unity ScriptableObjects may be used as authoring adapters, but runtime/domain rules should not require Unity APIs to function.

## Testing priorities

Automated tests should focus first on rules that are easy to break and expensive to notice manually:

- production over time
- delivery payout
- upgrade cost/application
- offline earnings
- numeric bounds
- save migrations
- unlock requirements

Visual movement and UI are primarily tested in Unity.

## Explicit non-goals for foundation

Do not build:

- ECS/DOTS merely for future scale
- multiplayer networking
- custom backend
- generic event bus for everything
- complicated dependency-injection framework
- advanced railway pathfinding
- realistic physics

Add complexity only when measured product requirements justify it.
