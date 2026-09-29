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
