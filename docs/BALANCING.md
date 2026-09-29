# Economy and Balance Validation

The balance model is an analysis tool. Versioned game configuration in GitHub remains the implementation source of truth.

## FRI-1 baseline

The first playable loop uses these source values from `FirstIdleLoopConfig.CreateDefault()`:

| Parameter | Value |
| --- | ---: |
| Base mine production | 2 ore/sec |
| Delivery interval | 5 sec |
| Train capacity | 500 ore/delivery |
| Payout | 2 coins/ore |
| First mine upgrade | 40 coins |
| Upgrade cost growth | x1.8/level |
| Production growth | x1.5/level |

Core formulas:

- production at level L = `2 * 1.5^(L-1)` ore/sec
- upgrade cost at level L = `40 * 1.8^(L-1)` coins
- delivery payout = `min(waiting cargo, train capacity) * 2` coins

With continuous production and an automatic “buy when affordable” strategy, the current baseline predicts:

| Event | Approx. time | Result |
| --- | ---: | --- |
| First delivery | 5 sec | 20 coins |
| First upgrade to level 2 | 10 sec | 3 ore/sec |
| Upgrade to level 3 | 25 sec | 4.5 ore/sec |
| Upgrade to level 4 | 40 sec | 6.75 ore/sec |
| Upgrade to level 5 | 60 sec | 10.125 ore/sec |

The FRI-1 train capacity deliberately stays above early producer throughput so mine upgrades remain economically meaningful during the prototype. Transport bottlenecks become intentional gameplay later rather than accidentally nullifying the first upgrade loop.

## What to track as the game grows

Track production rate, train capacity, trip duration, payout, upgrade cost, time to next upgrade, milestone rewards and offline earnings.

Keep the model small and expand it only when gameplay requires it. The headless simulator should be used to reproduce progression paths faster than real time; spreadsheet-style tables remain useful for human review.


## FRI-2 Frontier Valley baseline

FRI-2 expands the single loop into three sequential routes. All gameplay math consumes `FrontierValleyConfig`; presentation code does not own balance constants.

| Route | Starts unlocked | Unlock | Production | Trip | Capacity | Payout | First upgrade |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Timber Line | yes | 0 | 2.5 logs/sec | 4 sec | 140 | 2 coins/log | 40 |
| Mountain Ore | no | 350 | 1.4 ore/sec | 6 sec | 150 | 5 coins/ore | 120 |
| Prairie Freight | no | 1,400 | 4 grain/sec | 5 sec | 220 | 3 coins/grain | 300 |

Producer upgrades use route-specific cost and production growth. All three routes have automatic production milestones at levels 5 and 10; each milestone multiplies that route's production by ×2.\n\nTrain capacity is also upgradeable so a detected transport bottleneck always has an immediate player action. Capacity doubles per train level. Starting train-upgrade costs are 500 coins for Timber, 900 for Ore and 1,800 for Grain; each subsequent train upgrade costs ×2.

Unlock order is deliberately explicit:

> Timber Line → Mountain Ore → Prairie Freight

The headless simulator now supports two deterministic progression paths:

- **Casual:** unlocks routes when affordable, upgrades a train when its route is capacity-bottlenecked, and otherwise keeps a reserve toward the next route before buying more producer upgrades.\n- **Optimization-heavy:** compares effective income gain per coin across producer upgrades, train-capacity upgrades and route unlocks.

These strategies are not player AI and are not intended to be perfectly optimal. They are repeatable balance probes used to catch obvious progression stalls and compare tuning changes.

### Numeric safety

FRI-2 introduces `GameNumber` as the economy-value boundary. It currently stores a validated non-negative `double`. Gameplay code should depend on that boundary rather than assuming a final large-number implementation. We only replace the backing representation when measured progression requires it.
