using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontierRail.Domain
{
    public enum FrontierValleyStrategy
    {
        Casual = 0,
        OptimizationHeavy = 1
    }

    public sealed class FrontierValleyBalanceReport
    {
        internal FrontierValleyBalanceReport(
            double simulatedSeconds,
            GameNumber coins,
            int routesUnlocked,
            int totalUpgradesPurchased,
            IReadOnlyDictionary<RouteId, int> routeLevels,
            IReadOnlyDictionary<RouteId, int> trainLevels)
        {
            SimulatedSeconds = simulatedSeconds;
            Coins = coins;
            RoutesUnlocked = routesUnlocked;
            TotalUpgradesPurchased = totalUpgradesPurchased;
            RouteLevels = routeLevels;
            TrainLevels = trainLevels;
        }

        public double SimulatedSeconds { get; }
        public GameNumber Coins { get; }
        public int RoutesUnlocked { get; }
        public int TotalUpgradesPurchased { get; }
        public IReadOnlyDictionary<RouteId, int> RouteLevels { get; }
        public IReadOnlyDictionary<RouteId, int> TrainLevels { get; }
    }

    public static class FrontierValleyBalanceSimulator
    {
        private enum UpgradeActionKind
        {
            Producer = 0,
            Train = 1
        }

        private sealed class UpgradeCandidate
        {
            public FrontierValleyRouteConfig Route;
            public UpgradeActionKind Kind;
            public double Score;
        }

        public static FrontierValleyBalanceReport Run(
            FrontierValleyConfig config,
            double durationSeconds,
            double stepSeconds,
            FrontierValleyStrategy strategy)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (double.IsNaN(durationSeconds) || double.IsInfinity(durationSeconds) || durationSeconds < 0d)
            {
                throw new ArgumentOutOfRangeException(nameof(durationSeconds));
            }

            if (double.IsNaN(stepSeconds) || double.IsInfinity(stepSeconds) || stepSeconds <= 0d)
            {
                throw new ArgumentOutOfRangeException(nameof(stepSeconds));
            }

            var simulation = new FrontierValleySimulation(config);
            var elapsed = 0d;
            var totalUpgrades = 0;

            while (elapsed < durationSeconds)
            {
                var delta = Math.Min(stepSeconds, durationSeconds - elapsed);
                simulation.Advance(delta);
                elapsed += delta;

                totalUpgrades += strategy == FrontierValleyStrategy.Casual
                    ? ApplyCasualDecision(simulation)
                    : ApplyOptimizationDecision(simulation);
            }

            return new FrontierValleyBalanceReport(
                elapsed,
                simulation.State.Coins,
                simulation.State.Routes.Count(route => route.IsUnlocked),
                totalUpgrades,
                simulation.State.Routes.ToDictionary(route => route.RouteId, route => route.ProducerLevel),
                simulation.State.Routes.ToDictionary(route => route.RouteId, route => route.TrainLevel));
        }

        private static int ApplyCasualDecision(FrontierValleySimulation simulation)
        {
            foreach (var routeConfig in simulation.Config.Routes)
            {
                if (simulation.TryUnlock(routeConfig.Id))
                {
                    return 0;
                }
            }

            foreach (var route in simulation.Config.Routes)
            {
                if (simulation.GetBottleneck(route.Id) != BottleneckKind.TrainCapacity)
                {
                    continue;
                }

                var cost = simulation.GetTrainUpgradeCost(route.Id);
                if (simulation.State.Coins.CanAfford(cost))
                {
                    return simulation.TryUpgradeTrain(route.Id) ? 1 : 0;
                }
            }

            var nextUnlock = simulation.Config.Routes
                .Where(route => !simulation.State.GetRoute(route.Id).IsUnlocked)
                .Where(route => !route.RequiredRoute.HasValue ||
                    simulation.State.GetRoute(route.RequiredRoute.Value).IsUnlocked)
                .OrderBy(route => route.UnlockCost.Value)
                .FirstOrDefault();

            var unlockedRoutes = simulation.Config.Routes
                .Where(route => simulation.State.GetRoute(route.Id).IsUnlocked)
                .OrderBy(route => simulation.State.GetRoute(route.Id).ProducerLevel)
                .ThenBy(route => route.Id);

            foreach (var route in unlockedRoutes)
            {
                var cost = simulation.GetProducerUpgradeCost(route.Id);

                if (!simulation.State.Coins.CanAfford(cost))
                {
                    continue;
                }

                if (nextUnlock != null)
                {
                    var balanceAfterUpgrade = simulation.State.Coins.Value - cost.Value;
                    var reserve = nextUnlock.UnlockCost.Value * 0.5d;

                    if (balanceAfterUpgrade < reserve)
                    {
                        continue;
                    }
                }

                return simulation.TryUpgradeProducer(route.Id) ? 1 : 0;
            }

            return 0;
        }

        private static int ApplyOptimizationDecision(FrontierValleySimulation simulation)
        {
            var bestUpgrade = FindBestUpgrade(simulation);
            var bestUnlock = FindBestUnlock(simulation);

            if (bestUnlock != null && (bestUpgrade == null || bestUnlock.Score >= bestUpgrade.Score))
            {
                simulation.TryUnlock(bestUnlock.Route.Id);
                return 0;
            }

            if (bestUpgrade == null)
            {
                return 0;
            }

            return bestUpgrade.Kind == UpgradeActionKind.Producer
                ? (simulation.TryUpgradeProducer(bestUpgrade.Route.Id) ? 1 : 0)
                : (simulation.TryUpgradeTrain(bestUpgrade.Route.Id) ? 1 : 0);
        }

        private static UpgradeCandidate FindBestUpgrade(FrontierValleySimulation simulation)
        {
            UpgradeCandidate best = null;

            foreach (var route in simulation.Config.Routes)
            {
                var state = simulation.State.GetRoute(route.Id);

                if (!state.IsUnlocked)
                {
                    continue;
                }

                var currentRate = GetEffectiveIncomePerSecond(route, state.ProducerLevel, state.TrainLevel);

                var producerCost = simulation.GetProducerUpgradeCost(route.Id);
                if (simulation.State.Coins.CanAfford(producerCost))
                {
                    var nextRate = GetEffectiveIncomePerSecond(route, state.ProducerLevel + 1, state.TrainLevel);
                    var score = (nextRate - currentRate) / Math.Max(1d, producerCost.Value);
                    best = PickBetter(best, new UpgradeCandidate
                    {
                        Route = route,
                        Kind = UpgradeActionKind.Producer,
                        Score = score
                    });
                }

                var trainCost = simulation.GetTrainUpgradeCost(route.Id);
                if (simulation.State.Coins.CanAfford(trainCost))
                {
                    var nextRate = GetEffectiveIncomePerSecond(route, state.ProducerLevel, state.TrainLevel + 1);
                    var score = (nextRate - currentRate) / Math.Max(1d, trainCost.Value);
                    best = PickBetter(best, new UpgradeCandidate
                    {
                        Route = route,
                        Kind = UpgradeActionKind.Train,
                        Score = score
                    });
                }
            }

            return best != null && best.Score > 0d ? best : null;
        }

        private static UpgradeCandidate FindBestUnlock(FrontierValleySimulation simulation)
        {
            UpgradeCandidate best = null;

            foreach (var route in simulation.Config.Routes)
            {
                var state = simulation.State.GetRoute(route.Id);

                if (state.IsUnlocked || !simulation.CanUnlock(route.Id))
                {
                    continue;
                }

                var initialRate = GetEffectiveIncomePerSecond(route, producerLevel: 1, trainLevel: 1);
                var score = initialRate / Math.Max(1d, route.UnlockCost.Value);

                best = PickBetter(best, new UpgradeCandidate
                {
                    Route = route,
                    Kind = UpgradeActionKind.Producer,
                    Score = score
                });
            }

            return best;
        }

        private static UpgradeCandidate PickBetter(UpgradeCandidate current, UpgradeCandidate candidate)
        {
            return current == null || candidate.Score > current.Score ? candidate : current;
        }

        private static double GetEffectiveIncomePerSecond(
            FrontierValleyRouteConfig route,
            int producerLevel,
            int trainLevel)
        {
            var productionPerSecond = route.GetProductionPerSecond(producerLevel);
            var transportPerSecond = route.GetTrainCapacity(trainLevel) / route.DeliveryIntervalSeconds;
            return Math.Min(productionPerSecond, transportPerSecond) * route.CoinsPerCargo;
        }
    }
}
