# Frontier Rail Idle — Roadmap

This roadmap implements the locked PRD in small, testable slices.

## FRI-0 — Foundation

**Status:** complete.

Goal: a clean repository and a Unity project that can be safely iterated.

Deliverables:

- locked PRD
- architecture baseline
- roadmap
- contribution/merge rules
- Unity-safe git configuration
- Unity 6.6 URP project imported from the real cloned repository
- project opens without red console errors

**Gate:** repository is reproducible and ready for gameplay work.

---

## FRI-1 — First Idle Loop

**Status:** complete.

Goal: prove the core loop before building content, while establishing the smallest reliable simulation foundation.

One tiny scene with:

- one producer (e.g. mine)
- one destination
- one train
- one cargo type
- automatic transport
- coin payout
- one meaningful upgrade
- a minimal economy model/spreadsheet that predicts production, payout, upgrade cost and time-to-upgrade
- pure C# economy/domain logic for production, delivery and upgrades
- elapsed-time-based economy calculations that do not depend on Unity frame rate
- automated tests for the first production/delivery/upgrade rules
- a small headless balance simulator that can advance the economy faster than real time

The player must visibly experience:

> Produce → Transport → Earn → Upgrade → Faster/More

Technical rule:

> Unity frames drive visuals; elapsed game time drives the economy.

No shop, ads, backend or offline earnings yet.

**Gate:** upgrading feels satisfying enough to make us want one more upgrade, and the same economy outcome is produced independently of rendering frame rate.

---

## FRI-2 — Frontier Valley Vertical Slice

**Status:** gameplay/system slice complete; visual/UX quality pass continues in FRI-2.1.

Add:

- several production/destination locations
- 2–3 trains
- route unlocks
- building levels
- milestone upgrades
- first bottleneck guidance
- basic production UI
- first coherent art-direction pass
- data-driven balance values for production, train throughput, upgrade curves and milestone thresholds
- simulator scenarios for at least casual and optimisation-heavy progression paths
- numeric-safety boundary around economy values so the underlying number representation can be changed later without rewriting gameplay

Do not introduce a custom big-number implementation until actual progression ranges justify it.

**Gate:** Frontier Valley feels like a small actual idle game, not a tech demo, and its early progression curve can be reproduced and inspected outside the Unity scene.

---

## FRI-2.1 — Frontier Valley Visual & UX Pass

**Status:** implemented in stacked PR work; final validation continues together with FRI-2.2.

Goal: make Frontier Valley look and read like an actual small railway tycoon before exposing it to external testers.

Add without expanding the economy scope:

- reshape the three straight prototype tracks into a coherent miniature valley network
- give Timber, Ore and Grain districts distinct visual identities
- improve the train silhouette and route movement
- add environment composition such as hills, river, bridge, fields, forest and rock formations
- replace the three large always-on route cards with a focused selected-route panel and compact route navigation
- show a contextual next goal so a new player can understand what to do without developer guidance
- add delivery/upgrade/unlock feedback
- preserve all FRI-2 deterministic economy and simulator behavior

No paid art packs, new region, persistence, ads or store systems in this slice.

**Gate:** a player can identify the three districts, understand the next action, see trains following believable routes, resolve bottlenecks, and describe the screen as a game rather than a test harness.

---

## FRI-2.2 — Frontier Valley Art Foundation

**Status:** implementation in progress.

Goal: close the largest gap between the functional prototype and the visual promise of the concept art without buying assets yet.

Deliverables:

- make Frontier Junction a clear main-town focal point rather than a set of anonymous destination blocks
- give the town a station, town hall, shops/houses, water tower, roads, lamps and visible growth when later routes unlock
- replace generic producer/destination blocks with recognizable Timber Camp, Iron Mine, Wheat Farm, Sawmill, Foundry and Freight Station silhouettes
- improve steam locomotives with boiler/cab/stack/wheels and multiple freight cars
- establish a reusable in-house procedural art palette/factory instead of scattering primitive creation and colours through the world view
- add richer valley dressing: forest, mountain ridge, river, stone bridge, crop fields, fences, telegraph poles and trackside props
- add small ambient motion such as windmill/headframe/sawmill motion and foundry smoke
- preserve all deterministic FRI-2 gameplay/economy behavior

Industrial Harbor and Alpine Railway remain later regions. They are not required to prove the quality bar for Frontier Valley, but this art foundation should make it possible to build them using the same reusable presentation building blocks.

No paid art pack is required for this slice. If the in-house procedural result still cannot reach the desired quality bar after this gate, selected asset purchases can be evaluated deliberately rather than guessed upfront.

**Gate:** Frontier Valley has a recognizable main town and distinct districts, the trains read as trains rather than blocks, the world feels intentionally composed, and the presentation is strong enough that the next art decision can be based on an actual screenshot rather than on the greybox.

---

## FRI-2.3 — Visual Production Pass

**Status:** implementation in progress.

Goal: move Frontier Valley from a well-dressed procedural prototype to a deliberate low-poly miniature game presentation that is meaningfully closer to the concept-art promise.

Deliverables:

- recompose the region around a clear right-side Frontier Junction focal point with distinct producer districts on the left
- reduce visual clutter and make route silhouettes readable at a glance
- introduce custom low-poly meshes for terrain, pitched roofs and faceted tree crowns instead of relying only on Unity primitives
- establish a faceted diorama surface and layered mountain ridge
- improve river banks, bridges, fields, roads and trackside hierarchy
- keep steam locomotives and freight cars visually dominant over props
- reduce HUD obstruction so more of the miniature world remains visible during normal play
- keep contextual objective, route selection, upgrades and bottleneck feedback readable on a ~16:9 desktop validation viewport
- preserve all FRI-2 deterministic gameplay and balance behavior

This slice still uses in-house procedural art and costs 0 DKK. It is the final zero-cost visual production attempt before deciding whether selected third-party train/environment assets would materially improve quality enough to justify spend.

**Gate:** a full-game screenshot should have a clear focal point, readable districts, recognisable trains, less prototype-shaped geometry, and substantially less UI obstruction. If the result still falls materially short of the locked visual promise, do not keep stacking procedural detail indefinitely; evaluate a small targeted asset purchase instead.

---

## FRI-2.4 — Game UI & Train Presentation

**Status:** implemented in stacked PR work; readability correction continues in FRI-2.4b.

Goal: make the two things the player interacts with most — the management HUD and the trains — feel like product features rather than debug/prototype presentation.

Deliverables:

- replace runtime IMGUI with a real Unity Canvas/uGUI HUD
- keep most of the miniature world visible during normal play
- compact top bar for region, line count, delivery income and coins
- compact objective card rather than a large opaque overlay
- centered bottom route selector and selected-route management sheet
- clear producer vs train upgrade actions with disabled/affordable states
- clear route unlock action and contextual objective guidance
- preserve bottleneck and milestone feedback
- make train upgrades visible in the world by increasing freight-car count rather than stretching the whole train
- add a small locomotive smoke treatment and keep train silhouettes dominant over props
- preserve all deterministic FRI-2 gameplay and economy behavior

This slice does not add another region or more economic systems. It raises the quality of the permanent interaction surface before further environment polish.

**Gate:** the HUD feels like an actual idle/tycoon interface, buttons work through the configured Input System, the world is materially less obstructed, and train upgrades have an obvious visual consequence.

---

## FRI-2.4b — UI Readability & Visual Hierarchy

**Status:** readability improvements implemented; footprint correction continues in FRI-2.4c.

Goal: correct the first uGUI pass after in-engine review showed that the structure improved while legibility and upgrade prominence regressed.

Deliverables:

- tune Canvas scaling for the actual validation viewport instead of a 1920×1080 reference
- materially increase important text sizes and contrast
- make the selected-route management sheet easier to scan in 1–2 seconds
- make producer and train upgrades dominant, readable calls to action
- show the actual value gain before purchase, not only the price
- distinguish train and producer upgrades visually
- keep disabled buttons readable while still obviously unavailable
- keep the objective card compact but legible
- preserve route unlocks, delivery progress, milestones and bottleneck guidance
- do not expand gameplay scope or add more map decoration in this correction

**Gate:** at normal Game-view size, the player can immediately identify the selected route, producer output, train capacity, next useful action, upgrade effect and cost without leaning in or relying on developer knowledge.

---

## FRI-2.4c — Compact Management Dock

**Status:** implementation in progress.

Goal: preserve the readability gains from FRI-2.4b while returning the miniature railway world to visual priority.

Deliverables:

- reduce the selected-route management surface from a large lower-screen block to a compact bottom dock
- reduce the objective card footprint while keeping the next action legible
- keep route selection in a single compact bottom row
- place producer and train upgrades side-by-side instead of vertically stacking them
- keep current → next upgrade values and prices visible
- compress producer/train stats without hiding the core information
- preserve route unlock, delivery progress, milestone and bottleneck behavior
- do not add new gameplay or environment content in this correction

**Gate:** on a 1280×720 validation viewport, the permanent bottom management UI plus route tabs should occupy roughly the lower quarter to third of the screen rather than dominating the scene, while all primary actions remain comfortably readable.

---

## FRI-2V — Zero-Cost Web Validation

Goal: test the real gameplay loop with external players before spending money on polish.

Deliverables:

- make a Unity Web build of the Frontier Valley slice
- host it using a free or near-free web host
- let players try it without live developer guidance
- collect feedback on comprehension, fun, upgrades and pacing
- compare feedback with the balance model and tune the economy
- keep testing Android builds on real devices in parallel

Broader browser distribution can be evaluated later if the first test is promising.

**Gate:** external players understand the loop and voluntarily keep upgrading and playing.

---

## FRI-3 — Persistence & Offline

Add:

- versioned local save
- robust load/recovery
- saved authoritative simulation timestamp
- offline earnings calculated mathematically from elapsed time rather than replaying runtime ticks
- protection against negative elapsed time and clearly invalid clock jumps
- offline earning cap/balance configuration
- return summary
- tests covering offline calculation, caps, rounding and boundary cases

**Gate:** closing the game and returning later is reliable and rewarding, and long offline periods can be resolved quickly without simulating hours of frame/tick updates.

---

## FRI-4 — Train Progression

Add:

- train levels
- Tier I–IV model
- train traits/specialisations
- upgrade parts if still justified
- train collection UI

**Gate:** stronger/different trains create meaningful choices without invalidating older trains immediately.

---

## FRI-5 — Regions & Long-Term Progression

Add:

- Industrial Harbor
- Alpine Railway
- region unlock requirements
- cross-region progression
- company-level/milestone progression as justified by testing

**Gate:** progression supports repeated play beyond the first region.

---

## FRI-6 — Retention Build

Add only what testing supports:

- onboarding
- daily reward
- daily/short objectives
- achievements/milestones
- analytics
- balance instrumentation

**Gate:** external testers return voluntarily and progression data is measurable.

---

## FRI-7 — Monetisation

Only after retention build is credible:

- rewarded ads
- starter pack
- premium currency if still justified
- small explicit-value shop
- IAP validation/recovery

No forced-ad wall.

**Gate:** monetisation works without blocking free progression.

---

## FRI-8 — Soft Launch

- performance pass
- crash/bug hardening
- store assets/listings
- privacy/legal basics
- economy exploit review
- save integrity review
- analytics dashboards
- closed test / limited soft launch

Target: approximately 12–16 weeks, but quality gates override calendar dates.

## Cross-cutting technical rules

- Unity `Update()` / frame rate must not be the authority for production, currency or upgrade progression.
- Economy progression uses elapsed simulation time and testable pure C# rules.
- Offline progress is solved mathematically, never by replaying hours of runtime ticks.
- Large-number support is introduced behind a narrow abstraction only when measured economy ranges require it; avoid premature custom number systems.
- The headless simulator and spreadsheet are validation tools, not separate games.
- Balance values should be data-driven and reviewable in GitHub.

## Scope rule

If a feature does not improve the core loop, retention, monetisation validation or release stability, it waits.
