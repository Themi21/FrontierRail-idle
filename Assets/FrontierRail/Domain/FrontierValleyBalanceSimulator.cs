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
            IReadOnlyDictionary<RouteId, int> routeLevels)
        {
            SimulatedSeconds = simulatedSeconds;
            Coins = coins;
            RoutesUnlocked = routesUnlocked;
            TotalUpgradesPurchased = totalUpgradesPurchased;
            RouteLevels = routeLevels;
        }

        public double SimulatedSeconds { get; }
        public GameNumber Coins { get; }
        public int RoutesUnlocked { get; }
        public int TotalUpgradesPurchased { get; }
        public IReadOnlyDictionary<RouteId, int> RouteLevels { get; }
    }

    public static class FrontierValleyBalanceSimulator
    {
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
                simulation.State.Routes.ToDictionary(route => route.RouteId, route => route.ProducerLevel));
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

            var nextUnlock = simulation.Config.Routes
                .Where(route => !simulation.State.GetRoute(route.Id).IsUnlocked)
                .Where(route => !route.RequiredRoute.HasValue || simulation.State.GetRoute(route.RequiredRoute.Value).IsUnlocked)
                .OrderBy(route => route.UnlockCost.Value)
                .FirstOrDefault();

            var unlockedRoutes = simulation.Config.Routes
                .Where(route => simulation.State.GetRoute(route.Id).IsUnlocked)
                .OrderBy(route => simulation.State.GetRoute(route.Id).ProducerLevel)
                .ThenBy(route => route.Id);

            foreach (var route in unlockedRoutes)
            {
                var cost = simulation.GetUpgradeCost(route.Id);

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
            FrontierValleyRouteConfig bestUpgrade = null;
            var bestScore = double.MinValue;

            foreach (var route in simulation.Config.Routes)
            {
                var state = simulation.State.GetRoute(route.Id);

                if (!state.IsUnlocked)
                {
                    continue;
                }

                var cost = simulation.GetUpgradeCost(route.Id);

                if (!simulation.State.Coins.CanAfford(cost))
                {
                    continue;
                }

                var currentRate = route.GetProductionPerSecond(state.ProducerLevel) * route.CoinsPerCargo;
                var nextRate = route.GetProductionPerSecond(state.ProducerLevel + 1) * route.CoinsPerCargo;
                var score = (nextRate - currentRate) / Math.Max(1d, cost.Value);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestUpgrade = route;
                }
            }

            FrontierValleyRouteConfig bestUnlock = null;
            var bestUnlockScore = double.MinValue;

            foreach (var route in simulation.Config.Routes)
            {
                var state = simulation.State.GetRoute(route.Id);

                if (state.IsUnlocked || !simulation.CanUnlock(route.Id))
                {
                    continue;
                }

                var score = (route.BaseProductionPerSecond * route.CoinsPerCargo) /
                    Math.Max(1d, route.UnlockCost.Value);

                if (score > bestUnlockScore)
                {
                    bestUnlockScore = score;
                    bestUnlock = route;
                }
            }

            if (bestUnlock != null && bestUnlockScore >= bestScore)
            {
                simulation.TryUnlock(bestUnlock.Id);
                return 0;
            }

            return bestUpgrade != null && simulation.TryUpgradeProducer(bestUpgrade.Id) ? 1 : 0;
        }
    }
}
