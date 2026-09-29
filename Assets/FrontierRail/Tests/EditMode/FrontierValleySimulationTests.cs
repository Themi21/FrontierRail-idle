using System;
using FrontierRail.Domain;
using NUnit.Framework;

namespace FrontierRail.Tests.EditMode
{
    public sealed class FrontierValleySimulationTests
    {
        [Test]
        public void NewValley_StartsWithOnlyTimberRouteUnlocked()
        {
            var simulation = new FrontierValleySimulation(FrontierValleyConfig.CreateDefault());

            Assert.That(simulation.State.GetRoute(RouteId.Timber).IsUnlocked, Is.True);
            Assert.That(simulation.State.GetRoute(RouteId.Ore).IsUnlocked, Is.False);
            Assert.That(simulation.State.GetRoute(RouteId.Grain).IsUnlocked, Is.False);
        }

        [Test]
        public void TimberEarnings_CanUnlockOreRouteAndSpendUnlockCost()
        {
            var simulation = new FrontierValleySimulation(FrontierValleyConfig.CreateDefault());

            simulation.Advance(80d);

            Assert.That(simulation.State.Coins.Value, Is.EqualTo(400d).Within(0.000001d));
            Assert.That(simulation.TryUnlock(RouteId.Ore), Is.True);
            Assert.That(simulation.State.GetRoute(RouteId.Ore).IsUnlocked, Is.True);
            Assert.That(simulation.State.Coins.Value, Is.EqualTo(50d).Within(0.000001d));
        }

        [Test]
        public void RouteUnlock_RequiresConfiguredPreviousRoute()
        {
            var timber = CreateRoute(RouteId.Timber, true, null, 0d, 1d, 10d);
            var ore = CreateRoute(RouteId.Ore, false, RouteId.Timber, 0d, 1d, 10d);
            var grain = CreateRoute(RouteId.Grain, false, RouteId.Ore, 0d, 1d, 10d);
            var simulation = new FrontierValleySimulation(
                new FrontierValleyConfig(new[] { timber, ore, grain }));

            Assert.That(simulation.TryUnlock(RouteId.Grain), Is.False);
            Assert.That(simulation.TryUnlock(RouteId.Ore), Is.True);
            Assert.That(simulation.TryUnlock(RouteId.Grain), Is.True);
        }

        [Test]
        public void MilestoneLevel_FiveAppliesConfiguredProductionMultiplier()
        {
            var route = FrontierValleyConfig.CreateDefault().GetRoute(RouteId.Timber);
            var levelFour = route.GetProductionPerSecond(4);
            var levelFiveWithoutMilestone =
                route.BaseProductionPerSecond *
                Math.Pow(route.ProducerProductionMultiplierPerLevel, 4);
            var levelFive = route.GetProductionPerSecond(5);

            Assert.That(levelFour, Is.GreaterThan(0d));
            Assert.That(
                levelFive,
                Is.EqualTo(levelFiveWithoutMilestone * route.MilestoneProductionMultiplier)
                    .Within(0.000001d));
        }

        [Test]
        public void Advance_IsFrameRateIndependentForFrontierValley()
        {
            var config = FrontierValleyConfig.CreateDefault();
            var singleStep = new FrontierValleySimulation(config);
            var manySteps = new FrontierValleySimulation(config);

            singleStep.Advance(120d);

            for (var i = 0; i < 1200; i++)
            {
                manySteps.Advance(0.1d);
            }

            var singleTimber = singleStep.State.GetRoute(RouteId.Timber);
            var manyTimber = manySteps.State.GetRoute(RouteId.Timber);

            Assert.That(
                manySteps.State.Coins.Value,
                Is.EqualTo(singleStep.State.Coins.Value).Within(0.000001d));
            Assert.That(
                manyTimber.StoredCargo.Value,
                Is.EqualTo(singleTimber.StoredCargo.Value).Within(0.000001d));
            Assert.That(
                manyTimber.TotalCargoDelivered.Value,
                Is.EqualTo(singleTimber.TotalCargoDelivered.Value).Within(0.000001d));
            Assert.That(
                manyTimber.DeliveriesCompleted,
                Is.EqualTo(singleTimber.DeliveriesCompleted));
        }

        [Test]
        public void BottleneckGuidance_ReportsTrainCapacityWhenCargoBacksUp()
        {
            var route = CreateRoute(
                RouteId.Timber,
                startsUnlocked: true,
                requiredRoute: null,
                unlockCost: 0d,
                productionPerSecond: 10d,
                trainCapacity: 10d);

            var simulation = new FrontierValleySimulation(
                new FrontierValleyConfig(new[] { route }));

            simulation.Advance(5d);

            Assert.That(
                simulation.State.GetRoute(RouteId.Timber).StoredCargo.Value,
                Is.EqualTo(40d).Within(0.000001d));
            Assert.That(
                simulation.GetBottleneck(RouteId.Timber),
                Is.EqualTo(BottleneckKind.TrainCapacity));
        }

        [Test]
        public void TrainUpgrade_IncreasesCapacityAndSpendsCoins()
        {
            var route = CreateRoute(
                RouteId.Timber,
                startsUnlocked: true,
                requiredRoute: null,
                unlockCost: 0d,
                productionPerSecond: 10d,
                trainCapacity: 10d);

            var simulation = new FrontierValleySimulation(
                new FrontierValleyConfig(new[] { route }));

            simulation.Advance(5d);

            Assert.That(simulation.State.Coins.Value, Is.EqualTo(100d).Within(0.000001d));
            Assert.That(simulation.TryUpgradeTrain(RouteId.Timber), Is.True);
            Assert.That(simulation.State.GetRoute(RouteId.Timber).TrainLevel, Is.EqualTo(2));
            Assert.That(simulation.GetTrainCapacity(RouteId.Timber), Is.EqualTo(20d).Within(0.000001d));
            Assert.That(simulation.State.Coins.Value, Is.EqualTo(50d).Within(0.000001d));
        }

        [Test]
        public void GameNumber_RejectsInvalidValuesAndOverspending()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => GameNumber.FromNonNegative(-1d));

            var balance = GameNumber.FromNonNegative(10d);

            Assert.Throws<InvalidOperationException>(
                () => balance.Spend(GameNumber.FromNonNegative(11d)));
        }

        [TestCase(FrontierValleyStrategy.Casual)]
        [TestCase(FrontierValleyStrategy.OptimizationHeavy)]
        public void BalanceStrategies_ProgressAcrossRoutesAndResolveCapacityPressure(
            FrontierValleyStrategy strategy)
        {
            var report = FrontierValleyBalanceSimulator.Run(
                FrontierValleyConfig.CreateDefault(),
                durationSeconds: 900d,
                stepSeconds: 1d,
                strategy: strategy);

            Assert.That(report.RoutesUnlocked, Is.EqualTo(3));
            Assert.That(report.TotalUpgradesPurchased, Is.GreaterThan(0));
            Assert.That(report.RouteLevels[RouteId.Timber], Is.GreaterThan(1));
            Assert.That(report.TrainLevels[RouteId.Timber], Is.GreaterThan(1));
        }

        private static FrontierValleyRouteConfig CreateRoute(
            RouteId id,
            bool startsUnlocked,
            RouteId? requiredRoute,
            double unlockCost,
            double productionPerSecond,
            double trainCapacity)
        {
            return new FrontierValleyRouteConfig(
                id,
                id + " Route",
                id + " Producer",
                id + " Destination",
                "cargo",
                startsUnlocked,
                requiredRoute,
                unlockCost,
                productionPerSecond,
                deliveryIntervalSeconds: 5d,
                trainCapacity,
                coinsPerCargo: 10d,
                producerUpgradeBaseCost: 10d,
                producerUpgradeCostGrowth: 1.5d,
                producerProductionMultiplierPerLevel: 1.2d,
                trainUpgradeBaseCost: 50d,
                trainUpgradeCostGrowth: 2d,
                trainCapacityMultiplierPerLevel: 2d,
                milestoneLevels: new[] { 5, 10 },
                milestoneProductionMultiplier: 2d);
        }
    }
}
