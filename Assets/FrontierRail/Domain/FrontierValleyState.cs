using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontierRail.Domain
{
    public enum BottleneckKind
    {
        None = 0,
        TrainCapacity = 1
    }

    public sealed class FrontierValleyRouteState
    {
        internal FrontierValleyRouteState(RouteId routeId, bool unlocked, double deliveryIntervalSeconds)
        {
            RouteId = routeId;
            IsUnlocked = unlocked;
            ProducerLevel = 1;
            TrainLevel = 1;
            SecondsUntilDelivery = deliveryIntervalSeconds;
            StoredCargo = GameNumber.Zero;
            LastDeliveryCargo = GameNumber.Zero;
            TotalCargoDelivered = GameNumber.Zero;
        }

        public RouteId RouteId { get; }
        public bool IsUnlocked { get; internal set; }
        public int ProducerLevel { get; internal set; }
        public int TrainLevel { get; internal set; }
        public GameNumber StoredCargo { get; internal set; }
        public double SecondsUntilDelivery { get; internal set; }
        public GameNumber LastDeliveryCargo { get; internal set; }
        public GameNumber TotalCargoDelivered { get; internal set; }
        public int DeliveriesCompleted { get; internal set; }
    }

    public sealed class FrontierValleyState
    {
        private readonly FrontierValleyRouteState[] _routes;

        internal FrontierValleyState(IEnumerable<FrontierValleyRouteState> routes)
        {
            _routes = routes.ToArray();
            Coins = GameNumber.Zero;
        }

        public GameNumber Coins { get; internal set; }
        public IReadOnlyList<FrontierValleyRouteState> Routes => _routes;

        public FrontierValleyRouteState GetRoute(RouteId routeId)
        {
            var route = _routes.FirstOrDefault(candidate => candidate.RouteId == routeId);

            if (route == null)
            {
                throw new ArgumentOutOfRangeException(nameof(routeId), routeId, "Unknown route.");
            }

            return route;
        }
    }
}
