using System;

namespace FrontierRail.Domain
{
    public sealed class BalanceSimulationReport
    {
        internal BalanceSimulationReport(
            double simulatedSeconds,
            double coins,
            double storedCargo,
            int producerLevel,
            int upgradesPurchased,
            double? firstUpgradeAtSeconds,
            int deliveriesCompleted,
            double totalCargoDelivered)
        {
            SimulatedSeconds = simulatedSeconds;
            Coins = coins;
            StoredCargo = storedCargo;
            ProducerLevel = producerLevel;
            UpgradesPurchased = upgradesPurchased;
            FirstUpgradeAtSeconds = firstUpgradeAtSeconds;
            DeliveriesCompleted = deliveriesCompleted;
            TotalCargoDelivered = totalCargoDelivered;
        }

        public double SimulatedSeconds { get; }

        public double Coins { get; }

        public double StoredCargo { get; }

        public int ProducerLevel { get; }

        public int UpgradesPurchased { get; }

        public double? FirstUpgradeAtSeconds { get; }

        public int DeliveriesCompleted { get; }

        public double TotalCargoDelivered { get; }
    }

    public static class BalanceSimulator
    {
        public static BalanceSimulationReport Run(
            FirstIdleLoopConfig config,
            double durationSeconds,
            double stepSeconds,
            bool autoUpgradeProducer)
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

            var simulation = new FirstIdleLoopSimulation(config);
            var elapsed = 0d;
            var upgradesPurchased = 0;
            double? firstUpgradeAtSeconds = null;

            while (elapsed < durationSeconds)
            {
                var delta = Math.Min(stepSeconds, durationSeconds - elapsed);
                simulation.Advance(delta);
                elapsed += delta;

                if (!autoUpgradeProducer)
                {
                    continue;
                }

                while (simulation.TryUpgradeProducer())
                {
                    upgradesPurchased++;
                    firstUpgradeAtSeconds ??= elapsed;
                }
            }

            return new BalanceSimulationReport(
                simulatedSeconds: elapsed,
                coins: simulation.State.Coins,
                storedCargo: simulation.State.StoredCargo,
                producerLevel: simulation.State.ProducerLevel,
                upgradesPurchased: upgradesPurchased,
                firstUpgradeAtSeconds: firstUpgradeAtSeconds,
                deliveriesCompleted: simulation.State.DeliveriesCompleted,
                totalCargoDelivered: simulation.State.TotalCargoDelivered);
        }
    }
}
