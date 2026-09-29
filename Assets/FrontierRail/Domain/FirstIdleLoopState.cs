namespace FrontierRail.Domain
{
    public sealed class FirstIdleLoopState
    {
        internal FirstIdleLoopState(double secondsUntilDelivery)
        {
            SecondsUntilDelivery = secondsUntilDelivery;
            ProducerLevel = 1;
        }

        public double StoredCargo { get; internal set; }

        public double Coins { get; internal set; }

        public int ProducerLevel { get; internal set; }

        public double SecondsUntilDelivery { get; internal set; }

        public double TotalCargoDelivered { get; internal set; }

        public double LastDeliveryCargo { get; internal set; }

        public int DeliveriesCompleted { get; internal set; }
    }
}
