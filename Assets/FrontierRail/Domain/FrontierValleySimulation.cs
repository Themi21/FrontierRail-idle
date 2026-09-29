using System;
using System.Linq;

namespace FrontierRail.Domain
{
    public sealed class FrontierValleySimulation
    {
        private const double Epsilon = 0.000000001d;
        private readonly FrontierValleyConfig _config;

        public FrontierValleySimulation(FrontierValleyConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));

            State = new FrontierValleyState(
                config.Routes.Select(route =>
                    new FrontierValleyRouteState(route.Id, route.StartsUnlocked, route.DeliveryIntervalSeconds)));
        }

        public FrontierValleyState State { get; }
        public FrontierValleyConfig Config => _config;

        public void Advance(double elapsedSeconds)
        {
            if (double.IsNaN(elapsedSeconds) || double.IsInfinity(elapsedSeconds) || elapsedSeconds < 0d)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(elapsedSeconds),
                    elapsedSeconds,
                    "Elapsed time must be finite and non-negative.");
            }

            foreach (var routeConfig in _config.Routes)
            {
                var routeState = State.GetRoute(routeConfig.Id);

                if (!routeState.IsUnlocked)
                {
                    continue;
                }

                AdvanceRoute(routeConfig, routeState, elapsedSeconds);
            }
        }

        public double GetProductionPerSecond(RouteId routeId)
        {
            var state = State.GetRoute(routeId);
            return _config.GetRoute(routeId).GetProductionPerSecond(state.ProducerLevel);
        }

        public GameNumber GetProducerUpgradeCost(RouteId routeId)
        {
            var state = State.GetRoute(routeId);
            return _config.GetRoute(routeId).GetProducerUpgradeCost(state.ProducerLevel);
        }

        public double GetTrainCapacity(RouteId routeId)
        {
            var state = State.GetRoute(routeId);
            return _config.GetRoute(routeId).GetTrainCapacity(state.TrainLevel);
        }

        public GameNumber GetTrainUpgradeCost(RouteId routeId)
        {
            var state = State.GetRoute(routeId);
            return _config.GetRoute(routeId).GetTrainUpgradeCost(state.TrainLevel);
        }

        public double GetDeliveryProgress01(RouteId routeId)
        {
            var config = _config.GetRoute(routeId);
            var state = State.GetRoute(routeId);
            var remainingRatio = state.SecondsUntilDelivery / config.DeliveryIntervalSeconds;
            return 1d - Math.Max(0d, Math.Min(1d, remainingRatio));
        }

        public bool CanUnlock(RouteId routeId)
        {
            var config = _config.GetRoute(routeId);
            var state = State.GetRoute(routeId);

            if (state.IsUnlocked)
            {
                return false;
            }

            if (config.RequiredRoute.HasValue && !State.GetRoute(config.RequiredRoute.Value).IsUnlocked)
            {
                return false;
            }

            return State.Coins.CanAfford(config.UnlockCost);
        }

        public bool TryUnlock(RouteId routeId)
        {
            if (!CanUnlock(routeId))
            {
                return false;
            }

            var config = _config.GetRoute(routeId);
            var state = State.GetRoute(routeId);

            State.Coins = State.Coins.Spend(config.UnlockCost);
            state.IsUnlocked = true;
            state.SecondsUntilDelivery = config.DeliveryIntervalSeconds;
            return true;
        }

        public bool TryUpgradeProducer(RouteId routeId)
        {
            var state = State.GetRoute(routeId);

            if (!state.IsUnlocked)
            {
                return false;
            }

            var cost = GetProducerUpgradeCost(routeId);

            if (!State.Coins.CanAfford(cost))
            {
                return false;
            }

            State.Coins = State.Coins.Spend(cost);
            state.ProducerLevel++;
            return true;
        }

        public bool TryUpgradeTrain(RouteId routeId)
        {
            var state = State.GetRoute(routeId);

            if (!state.IsUnlocked)
            {
                return false;
            }

            var cost = GetTrainUpgradeCost(routeId);

            if (!State.Coins.CanAfford(cost))
            {
                return false;
            }

            State.Coins = State.Coins.Spend(cost);
            state.TrainLevel++;
            return true;
        }

        public BottleneckKind GetBottleneck(RouteId routeId)
        {
            var config = _config.GetRoute(routeId);
            var state = State.GetRoute(routeId);

            if (!state.IsUnlocked)
            {
                return BottleneckKind.None;
            }

            return state.StoredCargo.Value > GetTrainCapacity(routeId) * 1.25d
                ? BottleneckKind.TrainCapacity
                : BottleneckKind.None;
        }

        private void AdvanceRoute(
            FrontierValleyRouteConfig config,
            FrontierValleyRouteState state,
            double elapsedSeconds)
        {
            var remaining = elapsedSeconds;

            while (remaining > Epsilon)
            {
                if (state.SecondsUntilDelivery <= Epsilon)
                {
                    CompleteDelivery(config, state);
                    state.SecondsUntilDelivery = config.DeliveryIntervalSeconds;
                    continue;
                }

                var step = Math.Min(remaining, state.SecondsUntilDelivery);
                var production = config.GetProductionPerSecond(state.ProducerLevel) * step;

                state.StoredCargo = state.StoredCargo.Add(production);
                state.SecondsUntilDelivery -= step;
                remaining -= step;

                if (state.SecondsUntilDelivery <= Epsilon)
                {
                    state.SecondsUntilDelivery = 0d;
                    CompleteDelivery(config, state);
                    state.SecondsUntilDelivery = config.DeliveryIntervalSeconds;
                }
            }
        }

        private void CompleteDelivery(
            FrontierValleyRouteConfig config,
            FrontierValleyRouteState state)
        {
            var delivered = Math.Min(
                state.StoredCargo.Value,
                config.GetTrainCapacity(state.TrainLevel));

            state.StoredCargo = GameNumber.FromNonNegative(
                Math.Max(0d, state.StoredCargo.Value - delivered));
            state.LastDeliveryCargo = GameNumber.FromNonNegative(delivered);
            state.TotalCargoDelivered = state.TotalCargoDelivered.Add(delivered);
            State.Coins = State.Coins.Add(delivered * config.CoinsPerCargo);
            state.DeliveriesCompleted++;
        }
    }
}
