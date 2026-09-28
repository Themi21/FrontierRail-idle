# Frontier Rail Idle — Roadmap

This roadmap implements the locked PRD in small, testable slices.

## FRI-0 — Foundation

**Status:** repository foundation merged; Unity project import still outstanding.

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

Goal: prove the core loop before building content.

One tiny scene with:

- one producer (e.g. mine)
- one destination
- one train
- one cargo type
- automatic transport
- coin payout
- one meaningful upgrade
- a minimal economy model/spreadsheet that predicts production, payout, upgrade cost and time-to-upgrade

The player must visibly experience:

> Produce → Transport → Earn → Upgrade → Faster/More

No shop, ads, backend or offline earnings yet.

**Gate:** upgrading feels satisfying enough to make us want one more upgrade.

---

## FRI-2 — Frontier Valley Vertical Slice

Add:

- several production/destination locations
- 2–3 trains
- route unlocks
- building levels
- milestone upgrades
- first bottleneck guidance
- basic production UI
- first coherent art-direction pass

**Gate:** Frontier Valley feels like a small actual idle game, not a tech demo.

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
- offline earnings
- return summary
- offline cap/balance configuration

**Gate:** closing the game and returning later is reliable and rewarding.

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

## Scope rule

If a feature does not improve the core loop, retention, monetisation validation or release stability, it waits.
