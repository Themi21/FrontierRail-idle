using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontierRail.Domain
{
    public enum RouteId
    {
        Timber = 0,
        Ore = 1,
        Grain = 2
    }

    public sealed class FrontierValleyRouteConfig
    {
        private readonly int[] _milestoneLevels;

        public FrontierValleyRouteConfig(
            RouteId id,
            string displayName,
            string producerName,
            string destinationName,
            string cargoName,
            bool startsUnlocked,
            RouteId? requiredRoute,
            double unlockCost,
            double baseProductionPerSecond,
            double deliveryIntervalSeconds,
            double trainCapacity,
            double coinsPerCargo,
            double producerUpgradeBaseCost,
            double producerUpgradeCostGrowth,
            double producerProductionMultiplierPerLevel,
            double trainUpgradeBaseCost,
            double trainUpgradeCostGrowth,
            double trainCapacityMultiplierPerLevel,
            int[] milestoneLevels,
            double milestoneProductionMultiplier)
        {
            Id = id;
            DisplayName = RequireText(displayName, nameof(displayName));
            ProducerName = RequireText(producerName, nameof(producerName));
            DestinationName = RequireText(destinationName, nameof(destinationName));
            CargoName = RequireText(cargoName, nameof(cargoName));
            StartsUnlocked = startsUnlocked;
            RequiredRoute = requiredRoute;
            UnlockCost = GameNumber.FromNonNegative(unlockCost);
            BaseProductionPerSecond = RequirePositive(baseProductionPerSecond, nameof(baseProductionPerSecond));
            DeliveryIntervalSeconds = RequirePositive(deliveryIntervalSeconds, nameof(deliveryIntervalSeconds));
            TrainCapacity = RequirePositive(trainCapacity, nameof(trainCapacity));
            CoinsPerCargo = RequirePositive(coinsPerCargo, nameof(coinsPerCargo));
            ProducerUpgradeBaseCost = GameNumber.FromNonNegative(
                RequirePositive(producerUpgradeBaseCost, nameof(producerUpgradeBaseCost)));
            ProducerUpgradeCostGrowth = RequireAtLeastOne(
                producerUpgradeCostGrowth,
                nameof(producerUpgradeCostGrowth));
            ProducerProductionMultiplierPerLevel = RequireAtLeastOne(
                producerProductionMultiplierPerLevel,
                nameof(producerProductionMultiplierPerLevel));
            TrainUpgradeBaseCost = GameNumber.FromNonNegative(
                RequirePositive(trainUpgradeBaseCost, nameof(trainUpgradeBaseCost)));
            TrainUpgradeCostGrowth = RequireAtLeastOne(
                trainUpgradeCostGrowth,
                nameof(trainUpgradeCostGrowth));
            TrainCapacityMultiplierPerLevel = RequireGreaterThanOne(
                trainCapacityMultiplierPerLevel,
                nameof(trainCapacityMultiplierPerLevel));
            MilestoneProductionMultiplier = RequireAtLeastOne(
                milestoneProductionMultiplier,
                nameof(milestoneProductionMultiplier));

            if (milestoneLevels == null)
            {
                throw new ArgumentNullException(nameof(milestoneLevels));
            }

            _milestoneLevels = milestoneLevels
                .Distinct()
                .OrderBy(level => level)
                .ToArray();

            if (_milestoneLevels.Any(level => level <= 1))
            {
                throw new ArgumentOutOfRangeException(nameof(milestoneLevels), "Milestones must be above level one.");
            }
        }

        public RouteId Id { get; }
        public string DisplayName { get; }
        public string ProducerName { get; }
        public string DestinationName { get; }
        public string CargoName { get; }
        public bool StartsUnlocked { get; }
        public RouteId? RequiredRoute { get; }
        public GameNumber UnlockCost { get; }
        public double BaseProductionPerSecond { get; }
        public double DeliveryIntervalSeconds { get; }
        public double TrainCapacity { get; }
        public double CoinsPerCargo { get; }
        public GameNumber ProducerUpgradeBaseCost { get; }
        public double ProducerUpgradeCostGrowth { get; }
        public double ProducerProductionMultiplierPerLevel { get; }
        public GameNumber TrainUpgradeBaseCost { get; }
        public double TrainUpgradeCostGrowth { get; }
        public double TrainCapacityMultiplierPerLevel { get; }
        public double MilestoneProductionMultiplier { get; }
        public IReadOnlyList<int> MilestoneLevels => _milestoneLevels;

        public double GetProductionPerSecond(int producerLevel)
        {
            if (producerLevel < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(producerLevel));
            }

            var normalGrowth = Math.Pow(ProducerProductionMultiplierPerLevel, producerLevel - 1);
            var milestoneCount = _milestoneLevels.Count(level => producerLevel >= level);
            var milestoneGrowth = Math.Pow(MilestoneProductionMultiplier, milestoneCount);

            return BaseProductionPerSecond * normalGrowth * milestoneGrowth;
        }

        public GameNumber GetProducerUpgradeCost(int producerLevel)
        {
            if (producerLevel < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(producerLevel));
            }

            var value = ProducerUpgradeBaseCost.Value *
                Math.Pow(ProducerUpgradeCostGrowth, producerLevel - 1);
            return GameNumber.FromNonNegative(value);
        }

        public double GetTrainCapacity(int trainLevel)
        {
            if (trainLevel < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(trainLevel));
            }

            return TrainCapacity * Math.Pow(TrainCapacityMultiplierPerLevel, trainLevel - 1);
        }

        public GameNumber GetTrainUpgradeCost(int trainLevel)
        {
            if (trainLevel < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(trainLevel));
            }

            var value = TrainUpgradeBaseCost.Value *
                Math.Pow(TrainUpgradeCostGrowth, trainLevel - 1);
            return GameNumber.FromNonNegative(value);
        }

        public int? GetNextMilestoneLevel(int producerLevel)
        {
            foreach (var level in _milestoneLevels)
            {
                if (level > producerLevel)
                {
                    return level;
                }
            }

            return null;
        }

        private static string RequireText(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Value cannot be blank.", paramName);
            }

            return value;
        }

        private static double RequirePositive(double value, string paramName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0d)
            {
                throw new ArgumentOutOfRangeException(paramName, value, "Value must be finite and greater than zero.");
            }

            return value;
        }

        private static double RequireAtLeastOne(double value, string paramName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 1d)
            {
                throw new ArgumentOutOfRangeException(paramName, value, "Value must be finite and at least one.");
            }

            return value;
        }

        private static double RequireGreaterThanOne(double value, string paramName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 1d)
            {
                throw new ArgumentOutOfRangeException(paramName, value, "Value must be finite and greater than one.");
            }

            return value;
        }
    }

    public sealed class FrontierValleyConfig
    {
        private readonly FrontierValleyRouteConfig[] _routes;

        public FrontierValleyConfig(IEnumerable<FrontierValleyRouteConfig> routes)
        {
            if (routes == null)
            {
                throw new ArgumentNullException(nameof(routes));
            }

            _routes = routes.OrderBy(route => (int)route.Id).ToArray();

            if (_routes.Length == 0)
            {
                throw new ArgumentException("At least one route is required.", nameof(routes));
            }

            if (_routes.Select(route => route.Id).Distinct().Count() != _routes.Length)
            {
                throw new ArgumentException("Route ids must be unique.", nameof(routes));
            }

            foreach (var route in _routes)
            {
                if (route.RequiredRoute.HasValue &&
                    !_routes.Any(candidate => candidate.Id == route.RequiredRoute.Value))
                {
                    throw new ArgumentException(
                        "Every required route must exist in the configuration.",
                        nameof(routes));
                }
            }
        }

        public IReadOnlyList<FrontierValleyRouteConfig> Routes => _routes;

        public FrontierValleyRouteConfig GetRoute(RouteId routeId)
        {
            var route = _routes.FirstOrDefault(candidate => candidate.Id == routeId);

            if (route == null)
            {
                throw new ArgumentOutOfRangeException(nameof(routeId), routeId, "Unknown route.");
            }

            return route;
        }

        public static FrontierValleyConfig CreateDefault()
        {
            return new FrontierValleyConfig(new[]
            {
                new FrontierValleyRouteConfig(
                    RouteId.Timber,
                    "Timber Line",
                    "Timber Camp",
                    "Sawmill",
                    "logs",
                    startsUnlocked: true,
                    requiredRoute: null,
                    unlockCost: 0d,
                    baseProductionPerSecond: 2.5d,
                    deliveryIntervalSeconds: 4d,
                    trainCapacity: 140d,
                    coinsPerCargo: 2d,
                    producerUpgradeBaseCost: 40d,
                    producerUpgradeCostGrowth: 1.72d,
                    producerProductionMultiplierPerLevel: 1.35d,
                    trainUpgradeBaseCost: 500d,
                    trainUpgradeCostGrowth: 2d,
                    trainCapacityMultiplierPerLevel: 2d,
                    milestoneLevels: new[] { 5, 10 },
                    milestoneProductionMultiplier: 2d),

                new FrontierValleyRouteConfig(
                    RouteId.Ore,
                    "Mountain Ore",
                    "Iron Mine",
                    "Foundry",
                    "ore",
                    startsUnlocked: false,
                    requiredRoute: RouteId.Timber,
                    unlockCost: 350d,
                    baseProductionPerSecond: 1.4d,
                    deliveryIntervalSeconds: 6d,
                    trainCapacity: 150d,
                    coinsPerCargo: 5d,
                    producerUpgradeBaseCost: 120d,
                    producerUpgradeCostGrowth: 1.78d,
                    producerProductionMultiplierPerLevel: 1.4d,
                    trainUpgradeBaseCost: 900d,
                    trainUpgradeCostGrowth: 2d,
                    trainCapacityMultiplierPerLevel: 2d,
                    milestoneLevels: new[] { 5, 10 },
                    milestoneProductionMultiplier: 2d),

                new FrontierValleyRouteConfig(
                    RouteId.Grain,
                    "Prairie Freight",
                    "Wheat Farm",
                    "Frontier Town",
                    "grain",
                    startsUnlocked: false,
                    requiredRoute: RouteId.Ore,
                    unlockCost: 1400d,
                    baseProductionPerSecond: 4d,
                    deliveryIntervalSeconds: 5d,
                    trainCapacity: 220d,
                    coinsPerCargo: 3d,
                    producerUpgradeBaseCost: 300d,
                    producerUpgradeCostGrowth: 1.82d,
                    producerProductionMultiplierPerLevel: 1.34d,
                    trainUpgradeBaseCost: 1800d,
                    trainUpgradeCostGrowth: 2d,
                    trainCapacityMultiplierPerLevel: 2d,
                    milestoneLevels: new[] { 5, 10 },
                    milestoneProductionMultiplier: 2d)
            });
        }
    }
}
