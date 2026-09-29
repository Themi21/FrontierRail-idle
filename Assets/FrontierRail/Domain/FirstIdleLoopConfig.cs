using System;

namespace FrontierRail.Domain
{
    public sealed class FirstIdleLoopConfig
    {
        public FirstIdleLoopConfig(
            double baseProductionPerSecond,
            double deliveryIntervalSeconds,
            double trainCapacity,
            double coinsPerCargo,
            double producerUpgradeBaseCost,
            double producerUpgradeCostGrowth,
            double producerProductionMultiplierPerLevel)
        {
            BaseProductionPerSecond = RequirePositive(baseProductionPerSecond, nameof(baseProductionPerSecond));
            DeliveryIntervalSeconds = RequirePositive(deliveryIntervalSeconds, nameof(deliveryIntervalSeconds));
            TrainCapacity = RequirePositive(trainCapacity, nameof(trainCapacity));
            CoinsPerCargo = RequirePositive(coinsPerCargo, nameof(coinsPerCargo));
            ProducerUpgradeBaseCost = RequirePositive(producerUpgradeBaseCost, nameof(producerUpgradeBaseCost));
            ProducerUpgradeCostGrowth = RequireAtLeastOne(producerUpgradeCostGrowth, nameof(producerUpgradeCostGrowth));
            ProducerProductionMultiplierPerLevel = RequireAtLeastOne(
                producerProductionMultiplierPerLevel,
                nameof(producerProductionMultiplierPerLevel));
        }

        public double BaseProductionPerSecond { get; }

        public double DeliveryIntervalSeconds { get; }

        public double TrainCapacity { get; }

        public double CoinsPerCargo { get; }

        public double ProducerUpgradeBaseCost { get; }

        public double ProducerUpgradeCostGrowth { get; }

        public double ProducerProductionMultiplierPerLevel { get; }

        public static FirstIdleLoopConfig CreateDefault()
        {
            return new FirstIdleLoopConfig(
                baseProductionPerSecond: 2d,
                deliveryIntervalSeconds: 5d,
                trainCapacity: 500d,
                coinsPerCargo: 2d,
                producerUpgradeBaseCost: 40d,
                producerUpgradeCostGrowth: 1.8d,
                producerProductionMultiplierPerLevel: 1.5d);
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
    }
}
