# Frontier Rail Idle — Product Requirements Document

**Version:** 1.1  
**Status:** LOCKED BASELINE  
**Locked:** 28 September 2026  
**Working title:** Frontier Rail Idle  
**Platforms:** iOS + Android  
**Engine:** Unity 6.6 (`6000.6.3f1`) + C# + URP  
**Business model:** Free-to-play, rewarded ads + optional IAP  
**Development model:** Evenings/weekends, solo-first, cash cost kept as close to 0 DKK as practical

---

## 1. Product vision

Frontier Rail Idle is a standalone railway idle/tycoon game built around a simple but satisfying loop:

> **Produce → Transport → Earn → Upgrade → Automate → Unlock**

The player builds a growing railway business across distinct regions. Trains automatically move goods between production sites and destinations. The player improves production, trains, stations and routes, unlocks stronger train tiers, removes bottlenecks, earns offline income and gradually opens new regions.

The game must be easy to understand and relaxing to play, while still offering enough optimisation, collection and long-term progression to reward more engaged players.

Frontier Rail Idle is **not** a stepping stone or demo for a larger railway strategy game. It must stand on its own as a complete product.

---

## 2. Product promise

The player should feel:

> **“My little railway keeps growing, even when I am away — and every return gives me something useful to improve.”**

The game should provide frequent visible progress without demanding high strategic skill.

A casual player must be able to make sensible progress by following clear recommendations and upgrading obvious bottlenecks. A more engaged player can optimise train assignments, upgrade timing and production balance for better efficiency.

---

## 3. Target player

Primary audience:

- mobile players who enjoy idle, tycoon and incremental games
- players who like trains, logistics, upgrading and collection
- players who want short sessions but long-term progress
- players who prefer low-stress gameplay over competitive real-time strategy

The game should work for sessions of roughly 1–10 minutes, while also supporting longer optimisation sessions.

---

## 4. Core design principles

### 4.1 Easy to play, deeper to optimise
The player must never be trapped because of a bad decision. Poor optimisation may reduce income, but the game must provide clear recovery paths.

### 4.2 Progress must be visible
Upgrades should not only increase numbers. At meaningful milestones, buildings, stations, trains or the environment should visibly improve.

### 4.3 The railway is always alive
Trains should move continuously, cargo should visibly load/unload, and regions should feel active rather than like static menus.

### 4.4 Idle, not passive
Offline progress is important, but the player must still have useful decisions to make when returning.

### 4.5 Fair monetisation
Free players must be able to progress through the full game. Spending may accelerate, add convenience or improve collection, but must not create a hard paywall.

### 4.6 Zero-cost-first development
Do not buy assets, tools or services merely because they are convenient. Spend only when a purchase clearly saves significant development time or directly improves launch quality after the gameplay has been proven.

### 4.7 Validate the economy before polishing it
Idle progression must be designed and tested as a mathematical system, not tuned only by repeatedly playing builds.

Before substantial content production, progression curves should be modelled in a spreadsheet or equivalent data model covering production rates, transport throughput, upgrade costs, milestone multipliers, train capacity/speed, time-to-upgrade, time-to-region milestones and offline earnings.

The model is a design aid. Versioned game configuration in GitHub remains the implementation source of truth.

### 4.8 Validate cheaply with real players
Once the first region is coherent enough to represent the intended loop, create a Unity Web build for low-cost external validation.

Initial web validation should cost approximately 0 DKK, use a low-cost/free host, test whether strangers understand and enjoy the loop, and gather feedback before paid user acquisition or major polish spend.

Broader browser distribution may be evaluated after initial validation.

Web validation does **not** replace Android/iOS testing. Frontier Rail Idle remains mobile-first, and touch UX, device performance, retention, rewarded ads and IAP must ultimately be validated on real mobile builds.

### 4.7 Validate the economy before polishing it
Idle progression must be designed and tested as a mathematical system, not tuned only by repeatedly playing builds.

Before substantial content production, progression curves should be modelled in a spreadsheet or equivalent data model covering at least:

- production rates
- transport throughput
- upgrade costs
- milestone multipliers
- train capacity/speed
- time-to-upgrade
- time-to-region milestones
- offline earnings

The model is a design aid. Versioned game configuration in GitHub remains the implementation source of truth.

### 4.8 Validate cheaply with real players
Once the first region is coherent enough to represent the intended loop, create a Unity Web build for low-cost external validation.

Initial web validation should:

- cost approximately 0 DKK
- use a platform such as itch.io or an equivalent low-cost host
- test whether strangers understand and enjoy the loop
- gather qualitative feedback before paid user acquisition
- avoid buying polish merely to make the validation build look finished

If useful after initial validation, broader browser distribution such as CrazyGames may be evaluated separately.

Web validation does **not** replace Android/iOS testing. Frontier Rail Idle remains a mobile-first product, and touch UX, device performance, retention, rewarded ads and IAP must ultimately be validated on real mobile builds.

---

## 5. Core gameplay loop

1. Production buildings generate goods.
2. Trains collect goods automatically.
3. Goods are delivered to towns, factories, ports or other destinations.
4. Deliveries generate coins and progression.
5. The player upgrades production, stations and trains.
6. Automation and throughput improve.
7. Milestones unlock new facilities, trains and routes.
8. A region reaches its major progression target.
9. The next region unlocks.
10. Previous regions continue contributing passive income.

The player should always have one or more clear next actions.

---

## 6. Railway model for v1

Frontier Rail Idle is **not** a freeform railway construction simulator in v1.

Each region contains a designed railway network with routes and locations that the player gradually unlocks and upgrades.

The player interacts through:

- unlocking routes
- upgrading stations and production buildings
- assigning trains
- improving train capacity/speed/traits
- balancing production versus transport capacity
- solving simple bottlenecks

No complex signaling, manual train driving or detailed track geometry is required for launch.

This is a deliberate scope decision to keep the game buildable in 2–4 months.

---

## 7. Region structure

Launch target: **3 polished regions**, rather than dozens of shallow levels.

### Region 1 — Frontier Valley
Visual identity: warm frontier landscape, timber, small town, mine, farm, early steam railway.

Purpose:
- teach the core loop
- introduce production and transport
- introduce train upgrades
- introduce automation

### Region 2 — Industrial Harbor
Visual identity: larger industrial town, steel, factories, docks, heavier freight.

Purpose:
- more production chains
- stronger bottlenecks
- larger capacity requirements
- higher train tiers

### Region 3 — Alpine Railway
Visual identity: mountains, snow, tunnels/bridges as scenery, mountain settlements.

Purpose:
- highest launch complexity
- stronger train specialisation
- longer transport chains
- late-launch progression

Future regions can be released as post-launch content.

---

## 8. Building progression

Each production or destination building has its own level progression.

Initial target range:

- Level 1–100 per major building
- meaningful milestone rewards around Levels 10, 25, 50 and 100

Milestones may provide:

- production multipliers
- storage increases
- faster loading/unloading
- new visual stage
- automation unlock
- route unlock

Costs and output scale exponentially so old income values become visibly small compared with later progression.

---

## 9. Train system

Trains are one of the main collection/progression systems.

Launch target: **8–12 trains** across the three regions.

Each train has:

- train class
- level
- tier/rarity
- capacity
- speed
- loading/unloading characteristics
- optional trait/specialisation

### Example train classes

- General Freight
- Heavy Freight
- Fast Freight
- Passenger / Mixed Service (only if justified by launch design)

### Tier model

Working launch structure:

- Tier I
- Tier II
- Tier III
- Tier IV

A higher tier may have better base stats and/or a useful trait. Higher tier does **not** mean hundreds of times more power.

Example traits:

- +capacity for ore/steel
- faster loading
- faster long-route travel
- reduced station dwell time
- production-chain bonus

### Train levels

Individual trains can be upgraded using coins and/or upgrade parts.

Train progression should create a continuous sense of improvement without making older trains instantly worthless.

---

## 10. Bottlenecks and player assistance

Players must not get stuck because the system becomes inefficient.

The game should detect common bottlenecks such as:

- production exceeding transport capacity
- station storage full
- train too small or slow
- destination throughput too low

The game may show clear guidance such as:

> “Your mine is producing faster than your trains can move ore.”

Suggested actions can include:

- upgrade this train
- assign a higher-tier train
- increase station capacity
- upgrade production/destination balance

The player should be able to follow these suggestions and make good progress without understanding advanced optimisation.

---

## 11. Offline progression

Offline earnings are a core requirement.

When the player returns, the game calculates what the railway earned while away.

The player should receive:

- clear summary of time away
- goods transported
- coins earned
- major milestones reached, if applicable

Offline progression must be bounded and balanced so returning remains rewarding without making active play irrelevant.

Exact offline cap is a balance decision to be tuned during testing.

---

## 12. Region completion and long-term progression

Regions are not traditional short levels.

Each region contains deep progression and can remain useful after the next region unlocks.

A region unlock condition may combine:

- company value
- specific building milestones
- completed objectives
- total delivered cargo

Exact thresholds are data/balance decisions and are not locked in v1.0.

---

## 13. Prestige / reset system

Prestige is part of the intended long-term design but does **not** need to block the first playable build.

Working concept:

- reset part of a region's local progression
- earn a permanent meta currency/bonus
- replay early progression dramatically faster
- unlock long-term upgrades

Prestige must feel like acceleration and mastery, not punishment.

The exact prestige implementation is deferred until the base economy is proven.

---

## 14. Daily and milestone rewards

Launch should support simple retention systems:

- daily login reward
- daily/short objectives
- region milestones
- achievements or company milestones

Rewards may include:

- coins
- upgrade parts
- premium currency
- train blueprints/parts
- temporary boosts

Weekly competitive guild systems are **not part of launch v1**.

---

## 15. Monetisation

### 15.1 Rewarded ads
Rewarded ads are the primary ad format.

Target: approximately **4–6 meaningful rewarded-ad opportunities per active player per day**, without forcing the player to watch them.

Possible rewarded placements:

- multiply offline earnings
- temporary production boost
- bonus upgrade parts
- bonus daily reward
- short train efficiency boost
- optional bonus reward after milestone

No forced interstitial ad after every action or level.

### 15.2 In-app purchases
Launch shop should remain small.

Possible launch products:

- starter pack
- premium currency packs
- upgrade/resource bundle
- train bundle / clearly defined train offer
- cosmetic bundle if worthwhile

Purchases must clearly state what the player receives.

Randomised loot boxes are not required for launch and are not part of the locked core.

### 15.3 Ad-free purchase
Because launch monetisation is planned around **optional rewarded ads rather than forced ads**, a traditional “Remove Ads” purchase is **not required for v1**.

If non-rewarded ads are introduced later, an ad-removal purchase can be reconsidered.

---

## 16. Premium currency

The game may use one premium currency.

Working name: **Rail Gems**.

Rules:

- can be purchased
- can also be earned slowly through play
- used for convenience, selected upgrades, bundles or collection
- must not be required to access the core game

Avoid currency clutter. Launch target is:

- Coins — primary soft currency
- Rail Gems — premium currency
- real production goods — gameplay resources, not currencies

---

## 17. Art direction

Target style:

> **Stylised miniature railway world**

Characteristics:

- colourful
- warm and readable
- slightly toy-like/isometric
- clean shapes
- charming environments
- strong visual differences between regions
- recognisable trains at mobile scale
- satisfying movement and cargo feedback

Photorealism is explicitly not a goal.

The player should enjoy simply watching the railway operate.

---

## 18. UI direction

UI will be designed in-house rather than purchased by default.

Principles:

- large readable numbers
- clear upgrade buttons
- obvious next action
- consistent train cards
- visible region progress
- strong milestone feedback
- minimal screen clutter
- one-hand-friendly where practical

The UI must support both very casual players and players who want more detailed optimisation information.

---

## 19. Audio direction

Music and simple sound effects should be created in-house where practical using free tools and legally usable resources.

Required launch audio categories:

- train movement/steam/rail ambience
- station/cargo sounds
- button feedback
- upgrade/milestone sounds
- reward sounds
- short regional music loops

Custom paid audio is not required before gameplay has been proven.

---

## 20. Technical direction

### Engine
Unity 6.6 (`6000.6.3f1`) + C# + URP.

### Architecture
The economy and progression logic should be testable as plain C# where practical.

Unity is responsible for presentation, input, animation, audio, scenes and visual effects.

### Save model
Launch preference:

- local save
- deterministic offline-progress calculation
- versioned save format

Cloud save/account backend is deferred unless product testing demonstrates a real need before launch.

### Backend
No custom backend is required for the first playable version.

Do not build guilds, multiplayer, server-authoritative simulation or complex online infrastructure before product validation.

### Analytics
Analytics must exist before external soft launch so retention, progression and monetisation can be measured.

Provider is not locked in this PRD.

### Validation builds
Unity should support two validation tracks:

- **Web build:** cheap early gameplay/economy validation with real players
- **Mobile builds:** authoritative validation of the intended product experience

A successful browser test is evidence that the loop is promising, not evidence that the mobile product is finished.

### Validation builds
Unity should support two validation tracks:

- **Web build:** cheap early gameplay/economy validation with real players
- **Mobile builds:** authoritative validation of the intended product experience

A successful browser test is evidence that the loop is promising, not evidence that the mobile product is finished.

---

## 21. Launch scope

Target first commercial/soft-launch version:

- 3 regions
- 8–12 trains
- roughly 5–8 meaningful production/destination locations per region
- building levels and milestone upgrades
- train levels and Tier I–IV progression
- offline earnings
- local save
- daily rewards/objectives
- onboarding/tutorial
- rewarded ads
- small IAP shop
- analytics
- sound/music
- polished UI
- Android + iOS build capability

---

## 22. Explicit non-goals for launch

Do **not** build these before the launch scope is stable and fun:

- guilds
- guild wars
- multiplayer
- PvP
- real-time shared world
- advanced backend platform
- freeform track construction
- realistic signaling simulation
- manual train driving
- hundreds of trains
- dozens of regions
- 1860→future historical simulation
- advanced city simulation
- complex character/engineer system
- loot-box-driven economy

These are not forbidden forever. They are outside v1.

---

## 23. Development budget rule

User development time is treated as free for project budgeting.

### Prototype gate
Target spend: **0–500 DKK**.

Use placeholders and legally usable free assets where necessary. Verify asset licences before committing/distributing them. Do not buy visual polish before the core loop works.

### Playable alpha gate
Cumulative target: **≤2,000 DKK**.

Only spend if a purchase clearly saves substantial time or materially improves the product.

### Pre-launch polish gate
Cumulative target: **approximately 2,000–5,000 DKK**.

Likely paid items may include:

- selected 3D railway/environment assets
- store developer fees
- a small number of production-quality assets that are inefficient to create manually

### Hard principle

> **Keep cash spend as close to 0 DKK as possible until the game is demonstrably fun.**

---

## 24. Development schedule target

Designed for evenings/weekends.

### Month 1
- technical foundation
- first region prototype
- production → train → delivery → income
- basic upgrades
- initial economy/balance spreadsheet
- save/load

### Month 2
- complete first region gameplay
- offline earnings
- train progression
- bottleneck guidance
- first real UI pass
- zero-cost Unity Web validation build
- first external gameplay/balance feedback
- continue real-device Android testing

### Month 3
- third region
- daily systems
- rewarded ads
- analytics
- small shop/IAP
- balance and onboarding

### Month 4
- polish
- performance
- crash/bug fixing
- content tuning
- store preparation
- closed/soft launch

**Target:** commercial soft-launch candidate in approximately **12–16 weeks**, provided the core loop passes product gates.

This is a target, not a deadline that justifies lowering quality.

---

## 25. Product gates

### Gate A — Core loop
The player can:

- generate goods
- watch a train transport them
- earn currency
- upgrade something meaningful
- feel an obvious improvement

If this is not satisfying, stop adding features and fix the loop.

### Gate B — First region
A player can enjoy meaningful progression through one complete region.

Required:

- offline earnings
- multiple upgrades
- several trains
- bottleneck guidance
- milestone progression

### Gate C — Zero-cost external validation
Before substantial polish spend, expose the coherent core loop to players outside the development bubble through a web build and/or direct mobile test build.

Pass signals include:

- players understand what to do without developer explanation
- upgrades feel meaningful
- obvious progression dead ends are absent
- players voluntarily continue beyond the first few upgrades
- feedback indicates the loop itself is enjoyable, not merely the visuals

### Gate D — Retention build
Before adding substantial monetisation, the game must have enough depth that external testers voluntarily return.

### Gate E — Monetisation
Rewarded ads and IAP are added only after the gameplay loop and progression are stable enough to test fairly.

### Gate F — Soft launch
No soft launch until:

- analytics works
- saves are robust
- economy cannot trivially break
- onboarding is understandable
- crashes/major bugs are acceptably low
- monetisation never blocks normal progression

---

## 26. Internal success metrics

These are planning targets, not promises.

### Product
- players understand the core loop without lengthy explanation
- players return voluntarily after first session
- upgrades create visible/meaningful improvement
- no common progression dead ends

### Commercial validation milestones
- 1,000 MAU: first meaningful external proof
- 5,000 MAU: encouraging small-game traction
- 10,000 MAU: strong target/base business-case scale
- 25,000+ MAU: treat as a serious growing product

100,000 MAU is an upside/hit scenario, not the planning baseline.

---

## 27. Post-launch candidates

Only consider after launch data supports continued investment:

- additional regions
- prestige/meta progression expansion
- more train classes and collections
- historical era advancement
- deeper production chains
- seasonal events
- leaderboards
- social features
- guilds
- cosmetic train/company customisation
- cloud save/account system

The Age-of-Empires-inspired era advancement concept remains a valuable future direction, but it is intentionally **not required for v1 launch**.

---

## 28. Scope protection rules

A new feature is not added to v1 unless it answers at least one of these:

1. Does it make the core idle loop more fun?
2. Does it materially improve retention?
3. Is it required for monetisation validation?
4. Is it required for a stable commercial release?

If the answer is no, it waits.

No “nice to have” feature may delay the first external playable build.

---

## 29. Source-of-truth rule

This PRD is the locked product baseline for Frontier Rail Idle.

Changes require:

1. an explicit product decision,
2. a documented reason,
3. a version bump to this PRD.

Normal implementation details and balance values may change without changing the product vision, but core scope, monetisation philosophy, launch goals and non-goals must not drift silently.

---

## 30. Change log

### v1.1 — 28 September 2026
- added spreadsheet/economy modelling as an explicit development requirement
- added a zero-cost Unity Web validation stage before meaningful polish spend
- clarified that browser validation complements rather than replaces real mobile testing
- strengthened free-asset licence discipline

### v1.0 — 27 September 2026
- initial locked product baseline

---

## 31. One-sentence definition

> **Frontier Rail Idle is a relaxing but deep mobile railway idle/tycoon game where players automate goods transport, upgrade production and trains, collect stronger railway equipment and grow through increasingly rich regions — with fair optional monetisation and a launch scope small enough to build well.**
