using System;

namespace FrontierRail.Domain
{
    public sealed class FirstIdleLoopSimulation
    {
        private const double Epsilon = 0.000000001d;

        private readonly FirstIdleLoopConfig _config;

        public FirstIdleLoopSimulation(FirstIdleLoopConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            State = new FirstIdleLoopState(config.DeliveryIntervalSeconds);
        }

        public FirstIdleLoopState State { get; }

        public double ProductionPerSecond =>
            _config.BaseProductionPerSecond *
            Math.Pow(_config.ProducerProductionMultiplierPerLevel, State.ProducerLevel - 1);

        public double ProducerUpgradeCost =>
            _config.ProducerUpgradeBaseCost *
            Math.Pow(_config.ProducerUpgradeCostGrowth, State.ProducerLevel - 1);

        public double DeliveryProgress01
        {
            get
            {
                var remainingRatio = State.SecondsUntilDelivery / _config.DeliveryIntervalSeconds;
                var clampedRemainingRatio = Math.Max(0d, Math.Min(1d, remainingRatio));
                return 1d - clampedRemainingRatio;
            }
        }

        public double DeliveryIntervalSeconds => _config.DeliveryIntervalSeconds;

        public double TrainCapacity => _config.TrainCapacity;

        public void Advance(double elapsedSeconds)
        {
            if (double.IsNaN(elapsedSeconds) || double.IsInfinity(elapsedSeconds) || elapsedSeconds < 0d)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(elapsedSeconds),
                    elapsedSeconds,
                    "Elapsed time must be finite and cannot be negative.");
            }

            var remaining = elapsedSeconds;

            while (remaining > Epsilon)
            {
                if (State.SecondsUntilDelivery <= Epsilon)
                {
                    CompleteDelivery();
                    State.SecondsUntilDelivery = _config.DeliveryIntervalSeconds;
                    continue;
                }

                var step = Math.Min(remaining, State.SecondsUntilDelivery);

                State.StoredCargo += ProductionPerSecond * step;
                State.SecondsUntilDelivery -= step;
                remaining -= step;

                if (State.SecondsUntilDelivery <= Epsilon)
                {
                    State.SecondsUntilDelivery = 0d;
                    CompleteDelivery();
                    State.SecondsUntilDelivery = _config.DeliveryIntervalSeconds;
                }
            }
        }

        public bool TryUpgradeProducer()
        {
            var cost = ProducerUpgradeCost;

            if (State.Coins + Epsilon < cost)
            {
                return false;
            }

            State.Coins -= cost;

            if (Math.Abs(State.Coins) <= Epsilon)
            {
                State.Coins = 0d;
            }

            State.ProducerLevel++;
            return true;
        }

        private void CompleteDelivery()
        {
            var delivered = Math.Min(State.StoredCargo, _config.TrainCapacity);

            State.StoredCargo -= delivered;

            if (Math.Abs(State.StoredCargo) <= Epsilon)
            {
                State.StoredCargo = 0d;
            }

            State.LastDeliveryCargo = delivered;
            State.TotalCargoDelivered += delivered;
            State.Coins += delivered * _config.CoinsPerCargo;
            State.DeliveriesCompleted++;
        }
    }
}
