# Frontier Rail Idle — Art Direction

## Visual promise

Frontier Rail Idle should read as a warm, stylised miniature railway world rather than a realistic simulator or a generic Unity prototype.

The target qualities are:

- immediately readable railway routes and destinations
- a strong central settlement/focal point
- chunky, toy-like trains that remain recognisable at mobile scale
- compact environmental storytelling around each industry
- warm lighting, clear silhouettes and restrained detail
- visible world growth when progression milestones or route unlocks occur

The game does not target photorealism. Geometry can stay deliberately simplified if the composition, silhouettes, colour hierarchy and feedback feel intentional.

## Frontier Valley

Frontier Valley establishes the base visual language.

The region should contain:

- **Frontier Junction** as the main town and visual anchor
- **Timber district** with dense forest, timber camp, stacked logs and sawmill
- **Mining district** with rock ridge, mine portal/headframe, ore hopper and foundry
- **Agricultural district** with fields, barn, silo, windmill and freight platform
- a river, bridge, roads, telegraph poles, fences and trackside props tying the districts together
- steam freight trains with engine + freight cars, not abstract moving blocks

The main town should visibly gain supporting buildings as additional railway lines unlock. This gives progression a world-level visual consequence without creating a separate city simulation.

## Reusable presentation foundation

FRI-2.2 introduces a small procedural art foundation:

- a shared palette for region colours
- reusable building/prop/train creation helpers
- reusable ambient-motion helpers
- region-specific composition remains in the world view

This is intentionally small. It is not a generic asset framework and should not become one.

## Later regions

Industrial Harbor and Alpine Railway remain later production regions.

They should reuse the same presentation principles while having distinct silhouettes and palettes:

- **Industrial Harbor:** steel, brick, cranes, warehouses, docks, heavier locomotives, water/harbor activity
- **Alpine Railway:** snow, rock, pine forest, tunnels/bridges, mountain stations, colder light and stronger vertical composition

Do not build those regions before Frontier Valley demonstrates that the core gameplay and visual language deserve further content investment.

## Asset-spend rule

Keep cash spend near zero while the visual direction is still being validated.

After the FRI-2.2 screenshot/playtest gate, paid assets are justified only if they clearly improve one of:

- train quality
- environment coherence
- production speed
- mobile readability

A purchased asset must fit the locked stylised miniature direction rather than forcing the game to change style around the asset.


## Screenshot quality bar

Before external validation, a normal gameplay screenshot should satisfy all of these:

- Frontier Junction is the obvious visual anchor without reading UI text.
- Timber, mining and agricultural districts can be distinguished by silhouette and environment, not just by colour.
- Trains read immediately as stylised steam freight trains.
- Tracks form a believable network leading into the town rather than three parallel demo lanes.
- Buildings use deliberate pitched/industrial silhouettes rather than mostly stacked cubes.
- The HUD leaves most of the diorama visible and does not hide the main town.
- Terrain, trees and mountains have a faceted miniature style rather than default Unity primitive shapes.
- The image contains enough atmosphere and composition that it can be fairly compared with the concept art.

Failing this gate does not mean adding more random props. It means identifying the largest remaining visual gap and deciding whether code/procedural art is still the cheapest solution or whether a targeted asset purchase is now justified.


## UI and train presentation

The management UI is part of the game's visual identity, not a developer overlay.

The permanent HUD should:

- preserve a large uninterrupted view of the miniature railway world
- use a compact top bar, small contextual objective card and a bottom management sheet
- keep producer upgrades, train upgrades and route unlocks visually distinct
- make disabled actions visibly unavailable without hiding their future cost
- use consistent warm cream/gold/green tones that belong to the Frontier Valley art direction
- avoid large opaque cards covering the main town

Train progression must also be readable in the world. Early train-level upgrades should add visible freight capacity, starting with additional freight cars rather than stretching the locomotive geometry. Higher-tier train identity remains a later FRI-4 concern.
