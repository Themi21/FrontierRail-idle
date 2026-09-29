using FrontierRail.Domain;
using NUnit.Framework;

namespace FrontierRail.Tests.EditMode
{
    public sealed class FirstIdleLoopSimulationTests
    {
        [Test]
        public void Advance_AfterOneDeliveryInterval_PaysExpectedCoins()
        {
            var simulation = new FirstIdleLoopSimulation(FirstIdleLoopConfig.CreateDefault());

            simulation.Advance(5d);

            Assert.That(simulation.State.DeliveriesCompleted, Is.EqualTo(1));
            Assert.That(simulation.State.TotalCargoDelivered, Is.EqualTo(10d).Within(0.000001d));
            Assert.That(simulation.State.StoredCargo, Is.EqualTo(0d).Within(0.000001d));
            Assert.That(simulation.State.Coins, Is.EqualTo(20d).Within(0.000001d));
        }

        [Test]
        public void Advance_IsIndependentOfRenderStepSize()
        {
            var config = FirstIdleLoopConfig.CreateDefault();
            var singleStep = new FirstIdleLoopSimulation(config);
            var manySteps = new FirstIdleLoopSimulation(config);

            singleStep.Advance(60d);

            for (var i = 0; i < 600; i++)
            {
                manySteps.Advance(0.1d);
            }

            Assert.That(manySteps.State.Coins, Is.EqualTo(singleStep.State.Coins).Within(0.000001d));
            Assert.That(manySteps.State.StoredCargo, Is.EqualTo(singleStep.State.StoredCargo).Within(0.000001d));
            Assert.That(manySteps.State.TotalCargoDelivered, Is.EqualTo(singleStep.State.TotalCargoDelivered).Within(0.000001d));
            Assert.That(manySteps.State.DeliveriesCompleted, Is.EqualTo(singleStep.State.DeliveriesCompleted));
        }

        [Test]
        public void ProducerUpgrade_SpendsCoinsAndImmediatelyIncreasesProductionRate()
        {
            var simulation = new FirstIdleLoopSimulation(FirstIdleLoopConfig.CreateDefault());

            simulation.Advance(10d);

            Assert.That(simulation.State.Coins, Is.EqualTo(40d).Within(0.000001d));
            Assert.That(simulation.TryUpgradeProducer(), Is.True);
            Assert.That(simulation.State.ProducerLevel, Is.EqualTo(2));
            Assert.That(simulation.State.Coins, Is.EqualTo(0d).Within(0.000001d));
            Assert.That(simulation.ProductionPerSecond, Is.EqualTo(3d).Within(0.000001d));

            simulation.Advance(5d);

            Assert.That(simulation.State.Coins, Is.EqualTo(30d).Within(0.000001d));
        }

        [Test]
        public void DefaultConfig_KeepsEarlyProducerLevelsBelowTrainCapacity()
        {
            var config = FirstIdleLoopConfig.CreateDefault();
            var levelNineProductionPerSecond =
                config.BaseProductionPerSecond *
                System.Math.Pow(config.ProducerProductionMultiplierPerLevel, 8);

            var cargoProducedPerDelivery =
                levelNineProductionPerSecond * config.DeliveryIntervalSeconds;

            Assert.That(config.TrainCapacity, Is.GreaterThanOrEqualTo(cargoProducedPerDelivery));
        }

        [Test]
        public void Delivery_LeavesOverflowCargoWaitingWhenTrainCapacityIsReached()
        {
            var config = new FirstIdleLoopConfig(
                baseProductionPerSecond: 10d,
                deliveryIntervalSeconds: 5d,
                trainCapacity: 20d,
                coinsPerCargo: 2d,
                producerUpgradeBaseCost: 100d,
                producerUpgradeCostGrowth: 1.5d,
                producerProductionMultiplierPerLevel: 1.2d);

            var simulation = new FirstIdleLoopSimulation(config);

            simulation.Advance(5d);

            Assert.That(simulation.State.TotalCargoDelivered, Is.EqualTo(20d).Within(0.000001d));
            Assert.That(simulation.State.StoredCargo, Is.EqualTo(30d).Within(0.000001d));
            Assert.That(simulation.State.Coins, Is.EqualTo(40d).Within(0.000001d));
        }

        [Test]
        public void BalanceSimulator_AutoUpgradePathProgressesBeyondLevelOne()
        {
            var report = BalanceSimulator.Run(
                FirstIdleLoopConfig.CreateDefault(),
                durationSeconds: 60d,
                stepSeconds: 1d,
                autoUpgradeProducer: true);

            Assert.That(report.UpgradesPurchased, Is.GreaterThan(0));
            Assert.That(report.ProducerLevel, Is.GreaterThan(1));
            Assert.That(report.FirstUpgradeAtSeconds, Is.Not.Null);
            Assert.That(report.DeliveriesCompleted, Is.EqualTo(12));
        }
    }
}
