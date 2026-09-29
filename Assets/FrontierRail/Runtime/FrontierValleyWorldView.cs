using System;
using System.Collections.Generic;
using FrontierRail.Domain;
using FrontierRail.Runtime.Art;
using UnityEngine;

namespace FrontierRail.Runtime
{
    internal sealed class FrontierValleyWorldView
    {
        private sealed class RouteVisual
        {
            public GameObject Root;
            public Transform Train;
            public Transform Producer;
            public GameObject MilestoneOne;
            public GameObject MilestoneTwo;
            public Vector3[] Waypoints;
            public float[] CumulativeDistances;
            public float TotalDistance;
        }

        private readonly Dictionary<RouteId, RouteVisual> _routes =
            new Dictionary<RouteId, RouteVisual>();

        private GameObject _oreTownGrowth;
        private GameObject _grainTownGrowth;

        public void Build()
        {
            CreateTerrainAndRiver();
            CreateMainTown();
            CreateLandscapeDetails();

            CreateRoute(
                RouteId.Timber,
                new[]
                {
                    new Vector3(-5.45f, 0.48f, -2.55f),
                    new Vector3(-4.05f, 0.48f, -2.02f),
                    new Vector3(-2.35f, 0.48f, -1.68f),
                    new Vector3(-0.55f, 0.48f, -1.86f),
                    new Vector3(0.70f, 0.48f, -2.10f),
                    new Vector3(1.55f, 0.48f, -1.98f)
                },
                FrontierValleyArtPalette.TimberTrain);

            CreateRoute(
                RouteId.Ore,
                new[]
                {
                    new Vector3(-5.35f, 0.50f, 2.40f),
                    new Vector3(-4.20f, 0.50f, 1.72f),
                    new Vector3(-2.60f, 0.50f, 1.25f),
                    new Vector3(-1.10f, 0.50f, 0.62f),
                    new Vector3(0.55f, 0.50f, 0.20f),
                    new Vector3(1.80f, 0.50f, 0.08f)
                },
                FrontierValleyArtPalette.OreTrain);

            CreateRoute(
                RouteId.Grain,
                new[]
                {
                    new Vector3(-4.65f, 0.50f, -0.10f),
                    new Vector3(-3.30f, 0.50f, 0.10f),
                    new Vector3(-1.95f, 0.50f, 0.55f),
                    new Vector3(-0.65f, 0.50f, 1.12f),
                    new Vector3(0.55f, 0.50f, 1.52f),
                    new Vector3(1.62f, 0.50f, 1.72f)
                },
                FrontierValleyArtPalette.GrainTrain);

            ConfigureCamera();
        }

        public void Sync(FrontierValleySimulation simulation)
        {
            foreach (var routeConfig in simulation.Config.Routes)
            {
                var state = simulation.State.GetRoute(routeConfig.Id);
                var visual = _routes[routeConfig.Id];

                visual.Root.SetActive(state.IsUnlocked);

                if (!state.IsUnlocked)
                {
                    continue;
                }

                var cycleProgress = (float)simulation.GetDeliveryProgress01(routeConfig.Id);
                var outbound = cycleProgress <= 0.5f;
                var routeProgress = outbound
                    ? cycleProgress * 2f
                    : (1f - cycleProgress) * 2f;

                var position = EvaluatePath(visual, routeProgress);
                var lookProgress = outbound
                    ? Mathf.Min(1f, routeProgress + 0.012f)
                    : Mathf.Max(0f, routeProgress - 0.012f);
                var lookAhead = EvaluatePath(visual, lookProgress);
                var direction = lookAhead - position;

                visual.Train.position = position;

                if (direction.sqrMagnitude > 0.0001f)
                {
                    visual.Train.rotation = Quaternion.LookRotation(
                        direction.normalized,
                        Vector3.up);
                }

                var producerScale =
                    1f + Mathf.Min(state.ProducerLevel - 1, 12) * 0.022f;
                visual.Producer.localScale =
                    new Vector3(producerScale, producerScale, producerScale);

                var trainLengthScale =
                    1f + Mathf.Min(state.TrainLevel - 1, 8) * 0.075f;
                visual.Train.localScale =
                    new Vector3(1f, 1f, trainLengthScale);

                visual.MilestoneOne.SetActive(state.ProducerLevel >= 5);
                visual.MilestoneTwo.SetActive(state.ProducerLevel >= 10);
            }

            if (_oreTownGrowth != null)
            {
                _oreTownGrowth.SetActive(
                    simulation.State.GetRoute(RouteId.Ore).IsUnlocked);
            }

            if (_grainTownGrowth != null)
            {
                _grainTownGrowth.SetActive(
                    simulation.State.GetRoute(RouteId.Grain).IsUnlocked);
            }
        }

        private static Vector3 EvaluatePath(RouteVisual visual, float progress)
        {
            if (visual.TotalDistance <= 0.0001f)
            {
                return visual.Waypoints[0];
            }

            var targetDistance =
                Mathf.Clamp01(progress) * visual.TotalDistance;

            for (var i = 1; i < visual.Waypoints.Length; i++)
            {
                if (targetDistance > visual.CumulativeDistances[i])
                {
                    continue;
                }

                var segmentStartDistance =
                    visual.CumulativeDistances[i - 1];
                var segmentLength =
                    visual.CumulativeDistances[i] - segmentStartDistance;
                var segmentProgress = segmentLength <= 0.0001f
                    ? 0f
                    : (targetDistance - segmentStartDistance) / segmentLength;

                return Vector3.Lerp(
                    visual.Waypoints[i - 1],
                    visual.Waypoints[i],
                    segmentProgress);
            }

            return visual.Waypoints[visual.Waypoints.Length - 1];
        }

        private void CreateRoute(
            RouteId routeId,
            Vector3[] waypoints,
            Color trainColor)
        {
            var root = new GameObject(routeId + " Railway");
            CreateTrack(root.transform, waypoints);

            var producer = CreateProducerSite(
                routeId,
                waypoints[0],
                root.transform);

            CreateDestinationSite(
                routeId,
                waypoints[waypoints.Length - 1],
                root.transform);

            var train = CreateTrain(
                routeId,
                waypoints[0],
                trainColor,
                root.transform);

            var milestoneOne = CreateMilestoneOne(
                routeId,
                waypoints[0],
                root.transform);
            milestoneOne.SetActive(false);

            var milestoneTwo = CreateMilestoneTwo(
                routeId,
                waypoints[0],
                root.transform);
            milestoneTwo.SetActive(false);

            var cumulative = new float[waypoints.Length];
            var total = 0f;

            for (var i = 1; i < waypoints.Length; i++)
            {
                total += Vector3.Distance(
                    waypoints[i - 1],
                    waypoints[i]);
                cumulative[i] = total;
            }

            _routes.Add(routeId, new RouteVisual
            {
                Root = root,
                Train = train.transform,
                Producer = producer.transform,
                MilestoneOne = milestoneOne,
                MilestoneTwo = milestoneTwo,
                Waypoints = waypoints,
                CumulativeDistances = cumulative,
                TotalDistance = total
            });
        }

        private static void CreateTrack(
            Transform parent,
            Vector3[] waypoints)
        {
            for (var i = 1; i < waypoints.Length; i++)
            {
                ProceduralArtFactory.TrackSegment(
                    waypoints[i - 1],
                    waypoints[i],
                    parent);
            }

            if (waypoints.Length >= 2)
            {
                ProceduralArtFactory.TelegraphLine(
                    waypoints[0] + new Vector3(0.55f, 0f, 0.25f),
                    waypoints[waypoints.Length - 1] +
                        new Vector3(0.55f, 0f, 0.25f),
                    7,
                    parent);
            }
        }

        private void CreateTerrainAndRiver()
        {
            ProceduralArtFactory.Block(
                "Valley Plateau",
                new Vector3(-0.55f, -0.33f, 0f),
                new Vector3(13.9f, 0.55f, 8.8f),
                FrontierValleyArtPalette.Grass);

            ProceduralArtFactory.Sphere(
                "Northern Ridge A",
                new Vector3(-5.7f, 0.10f, 3.55f),
                new Vector3(3.0f, 1.15f, 1.6f),
                FrontierValleyArtPalette.GrassDark);

            ProceduralArtFactory.Sphere(
                "Northern Ridge B",
                new Vector3(-2.7f, 0.08f, 3.95f),
                new Vector3(3.4f, 0.95f, 1.4f),
                FrontierValleyArtPalette.GrassDark);

            ProceduralArtFactory.Sphere(
                "Eastern Hill",
                new Vector3(4.3f, 0.02f, 3.2f),
                new Vector3(2.8f, 0.85f, 1.8f),
                FrontierValleyArtPalette.GrassLight);

            ProceduralArtFactory.Sphere(
                "Southwest Hill",
                new Vector3(-5.6f, -0.02f, -3.4f),
                new Vector3(2.4f, 0.72f, 1.5f),
                FrontierValleyArtPalette.GrassDark);

            CreateRiverSegment(
                new Vector3(-6.5f, -0.02f, 1.00f),
                new Vector3(-3.8f, -0.02f, 0.60f),
                0.72f);

            CreateRiverSegment(
                new Vector3(-3.8f, -0.02f, 0.60f),
                new Vector3(-1.4f, -0.02f, 0.08f),
                0.78f);

            CreateRiverSegment(
                new Vector3(-1.4f, -0.02f, 0.08f),
                new Vector3(1.1f, -0.02f, 0.38f),
                0.72f);

            CreateRiverSegment(
                new Vector3(1.1f, -0.02f, 0.38f),
                new Vector3(4.9f, -0.02f, -0.28f),
                0.82f);

            CreateStoneBridge(
                new Vector3(-1.25f, 0.20f, 0.15f),
                Quaternion.Euler(0f, 80f, 0f));

            ProceduralArtFactory.RoadSegment(
                new Vector3(-1.4f, 0.02f, 2.70f),
                new Vector3(0.15f, 0.02f, 2.10f),
                0.55f);

            ProceduralArtFactory.RoadSegment(
                new Vector3(0.15f, 0.02f, 2.10f),
                new Vector3(2.15f, 0.02f, 1.82f),
                0.55f);

            ProceduralArtFactory.RoadSegment(
                new Vector3(2.15f, 0.02f, 1.82f),
                new Vector3(3.45f, 0.02f, 0.55f),
                0.48f);
        }

        private void CreateMainTown()
        {
            var town = ProceduralArtFactory.Root(
                "Frontier Junction",
                new Vector3(2.10f, 0f, 1.78f));

            ProceduralArtFactory.GableBuilding(
                "Grand Station",
                new Vector3(1.88f, 0.10f, 1.95f),
                new Vector3(1.55f, 0.88f, 0.92f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofRed,
                town.transform);

            ProceduralArtFactory.Block(
                "Station Platform",
                new Vector3(1.50f, 0.10f, 1.50f),
                new Vector3(2.75f, 0.16f, 0.58f),
                FrontierValleyArtPalette.Stone,
                town.transform);

            CreateClockTower(
                new Vector3(2.68f, 0.10f, 2.02f),
                town.transform);

            ProceduralArtFactory.GableBuilding(
                "Town Hall",
                new Vector3(3.20f, 0.06f, 2.60f),
                new Vector3(1.15f, 0.82f, 0.88f),
                FrontierValleyArtPalette.Ochre,
                FrontierValleyArtPalette.RoofBrown,
                town.transform);

            ProceduralArtFactory.GableBuilding(
                "General Store",
                new Vector3(3.05f, 0.05f, 1.28f),
                new Vector3(1.05f, 0.68f, 0.78f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofRed,
                town.transform);

            ProceduralArtFactory.GableBuilding(
                "House A",
                new Vector3(3.90f, 0.04f, 2.20f),
                new Vector3(0.78f, 0.58f, 0.68f),
                new Color(0.72f, 0.53f, 0.31f),
                FrontierValleyArtPalette.RoofBrown,
                town.transform);

            ProceduralArtFactory.GableBuilding(
                "House B",
                new Vector3(3.75f, 0.04f, 3.00f),
                new Vector3(0.75f, 0.54f, 0.64f),
                new Color(0.69f, 0.44f, 0.28f),
                FrontierValleyArtPalette.RoofRed,
                town.transform);

            CreateWaterTower(
                new Vector3(0.85f, 0.05f, 2.75f),
                town.transform);

            CreateTownLamps(town.transform);
            CreateTownRoads(town.transform);

            _oreTownGrowth = ProceduralArtFactory.Root(
                "Ore Unlock Town Growth",
                Vector3.zero,
                town.transform);

            ProceduralArtFactory.FlatRoofBuilding(
                "Freight Warehouse",
                new Vector3(2.95f, 0.05f, 0.42f),
                new Vector3(1.30f, 0.62f, 0.78f),
                FrontierValleyArtPalette.Brick,
                FrontierValleyArtPalette.RoofSlate,
                _oreTownGrowth.transform);

            ProceduralArtFactory.GableBuilding(
                "Workers House",
                new Vector3(4.10f, 0.04f, 1.10f),
                new Vector3(0.72f, 0.54f, 0.62f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofBrown,
                _oreTownGrowth.transform);

            _grainTownGrowth = ProceduralArtFactory.Root(
                "Grain Unlock Town Growth",
                Vector3.zero,
                town.transform);

            ProceduralArtFactory.GableBuilding(
                "Frontier Hotel",
                new Vector3(4.55f, 0.04f, 2.55f),
                new Vector3(1.00f, 0.85f, 0.72f),
                new Color(0.74f, 0.54f, 0.32f),
                FrontierValleyArtPalette.RoofRed,
                _grainTownGrowth.transform);

            ProceduralArtFactory.FlatRoofBuilding(
                "Market Hall",
                new Vector3(4.45f, 0.04f, 1.60f),
                new Vector3(1.05f, 0.56f, 0.68f),
                FrontierValleyArtPalette.Ochre,
                FrontierValleyArtPalette.RoofBrown,
                _grainTownGrowth.transform);

            _oreTownGrowth.SetActive(false);
            _grainTownGrowth.SetActive(false);
        }

        private void CreateLandscapeDetails()
        {
            var forest = ProceduralArtFactory.Root(
                "Timber Forest",
                Vector3.zero);

            for (var row = 0; row < 4; row++)
            {
                for (var col = 0; col < 5; col++)
                {
                    var position = new Vector3(
                        -6.25f + col * 0.62f + (row % 2) * 0.18f,
                        0.05f,
                        -3.55f + row * 0.58f);

                    ProceduralArtFactory.Tree(
                        position,
                        0.72f + ((row + col) % 3) * 0.08f,
                        forest.transform,
                        pine: true);
                }
            }

            for (var i = 0; i < 9; i++)
            {
                ProceduralArtFactory.Tree(
                    new Vector3(
                        -1.50f + i * 0.62f,
                        0.04f,
                        3.55f + (i % 2) * 0.18f),
                    0.66f + (i % 3) * 0.06f,
                    null,
                    pine: i % 2 == 0);
            }

            ProceduralArtFactory.RockCluster(
                new Vector3(-5.75f, 0.18f, 2.75f),
                null,
                1.20f);

            ProceduralArtFactory.RockCluster(
                new Vector3(-4.65f, 0.12f, 3.25f),
                null,
                0.90f);

            ProceduralArtFactory.RockCluster(
                new Vector3(-3.65f, 0.09f, 2.95f),
                null,
                0.62f);

            CreateFarmFields();
            CreateTracksideDetails();
        }

        private static GameObject CreateProducerSite(
            RouteId routeId,
            Vector3 position,
            Transform parent)
        {
            switch (routeId)
            {
                case RouteId.Timber:
                    return CreateTimberCamp(position, parent);
                case RouteId.Ore:
                    return CreateMine(position, parent);
                case RouteId.Grain:
                    return CreateFarm(position, parent);
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(routeId),
                        routeId,
                        null);
            }
        }

        private static void CreateDestinationSite(
            RouteId routeId,
            Vector3 position,
            Transform parent)
        {
            switch (routeId)
            {
                case RouteId.Timber:
                    CreateSawmill(position, parent);
                    break;
                case RouteId.Ore:
                    CreateFoundry(position, parent);
                    break;
                case RouteId.Grain:
                    CreateFreightStation(position, parent);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(routeId),
                        routeId,
                        null);
            }
        }

        private static GameObject CreateTimberCamp(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Timber Camp",
                position,
                parent);

            ProceduralArtFactory.GableBuilding(
                "Foreman Cabin",
                position + new Vector3(0.30f, 0.02f, 0.38f),
                new Vector3(1.05f, 0.62f, 0.78f),
                FrontierValleyArtPalette.Timber,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            for (var stack = 0; stack < 3; stack++)
            {
                for (var log = 0; log < 4; log++)
                {
                    ProceduralArtFactory.Cylinder(
                        "Cut Log",
                        position + new Vector3(
                            -0.95f + stack * 0.28f,
                            0.14f + log * 0.11f,
                            -0.35f),
                        new Vector3(0.09f, 0.46f, 0.09f),
                        FrontierValleyArtPalette.TimberDark,
                        root.transform,
                        Quaternion.Euler(0f, 0f, 90f));
                }
            }

            ProceduralArtFactory.FenceLine(
                position + new Vector3(-1.35f, 0f, 0.95f),
                position + new Vector3(1.35f, 0f, 0.95f),
                6,
                root.transform);

            return root;
        }

        private static GameObject CreateMine(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Iron Mine",
                position,
                parent);

            ProceduralArtFactory.Sphere(
                "Mine Mountain",
                position + new Vector3(-0.18f, 0.48f, 0.42f),
                new Vector3(1.55f, 1.18f, 1.35f),
                FrontierValleyArtPalette.StoneDark,
                root.transform);

            ProceduralArtFactory.Block(
                "Mine Portal",
                position + new Vector3(0f, 0.42f, -0.64f),
                new Vector3(0.78f, 0.72f, 0.18f),
                new Color(0.09f, 0.08f, 0.08f),
                root.transform);

            ProceduralArtFactory.Block(
                "Portal Beam",
                position + new Vector3(0f, 0.86f, -0.71f),
                new Vector3(1.02f, 0.13f, 0.18f),
                FrontierValleyArtPalette.Timber,
                root.transform);

            ProceduralArtFactory.Block(
                "Ore Hopper",
                position + new Vector3(1.02f, 0.47f, -0.08f),
                new Vector3(0.75f, 0.65f, 0.72f),
                FrontierValleyArtPalette.Iron,
                root.transform);

            CreateMineHeadframe(
                position + new Vector3(0.72f, 0f, 0.65f),
                root.transform);

            return root;
        }

        private static GameObject CreateFarm(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Wheat Farm",
                position,
                parent);

            ProceduralArtFactory.GableBuilding(
                "Barn",
                position + new Vector3(0.28f, 0.03f, 0.12f),
                new Vector3(1.25f, 0.82f, 0.92f),
                FrontierValleyArtPalette.Brick,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            ProceduralArtFactory.Cylinder(
                "Grain Silo",
                position + new Vector3(-0.92f, 0.55f, 0.20f),
                new Vector3(0.34f, 0.55f, 0.34f),
                FrontierValleyArtPalette.Cream,
                root.transform);

            ProceduralArtFactory.Cylinder(
                "Silo Cap",
                position + new Vector3(-0.92f, 1.18f, 0.20f),
                new Vector3(0.39f, 0.08f, 0.39f),
                FrontierValleyArtPalette.RoofSlate,
                root.transform);

            CreateWindmill(
                position + new Vector3(1.15f, 0f, 0.65f),
                root.transform);

            return root;
        }

        private static void CreateSawmill(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Sawmill",
                position,
                parent);

            ProceduralArtFactory.GableBuilding(
                "Mill Hall",
                position + new Vector3(0f, 0.03f, 0f),
                new Vector3(1.45f, 0.78f, 0.98f),
                FrontierValleyArtPalette.Ochre,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            ProceduralArtFactory.Block(
                "Lumber Stack",
                position + new Vector3(-1.02f, 0.27f, 0.24f),
                new Vector3(0.82f, 0.48f, 0.72f),
                FrontierValleyArtPalette.Timber,
                root.transform);

            var wheel = ProceduralArtFactory.Cylinder(
                "Saw Wheel",
                position + new Vector3(0.86f, 0.47f, -0.34f),
                new Vector3(0.38f, 0.08f, 0.38f),
                FrontierValleyArtPalette.Iron,
                root.transform,
                Quaternion.Euler(0f, 0f, 90f));
            wheel.AddComponent<FrontierValleySpinner>().DegreesPerSecond = 45f;
        }

        private static void CreateFoundry(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Foundry",
                position,
                parent);

            ProceduralArtFactory.FlatRoofBuilding(
                "Foundry Hall",
                position + new Vector3(0f, 0.03f, 0f),
                new Vector3(1.55f, 0.78f, 1.02f),
                FrontierValleyArtPalette.Brick,
                FrontierValleyArtPalette.RoofSlate,
                root.transform);

            CreateChimney(
                position + new Vector3(-0.46f, 0f, 0.22f),
                1.35f,
                root.transform);

            CreateChimney(
                position + new Vector3(0.50f, 0f, -0.18f),
                1.05f,
                root.transform);

            CreateSmokePuffs(
                position + new Vector3(-0.46f, 1.92f, 0.22f),
                root.transform);
        }

        private static void CreateFreightStation(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Frontier Freight Station",
                position,
                parent);

            ProceduralArtFactory.Block(
                "Freight Platform",
                position + new Vector3(0f, 0.09f, 0f),
                new Vector3(2.15f, 0.18f, 0.62f),
                FrontierValleyArtPalette.Stone,
                root.transform);

            ProceduralArtFactory.GableBuilding(
                "Freight Office",
                position + new Vector3(0.65f, 0.12f, 0.52f),
                new Vector3(0.90f, 0.62f, 0.72f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofRed,
                root.transform);

            ProceduralArtFactory.Block(
                "Crate Stack",
                position + new Vector3(-0.72f, 0.28f, 0.32f),
                new Vector3(0.72f, 0.48f, 0.62f),
                FrontierValleyArtPalette.Timber,
                root.transform);
        }

        private static GameObject CreateTrain(
            RouteId routeId,
            Vector3 position,
            Color color,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                routeId + " Freight Train",
                position,
                parent);

            ProceduralArtFactory.SteamLocomotive(
                "Steam Engine",
                position,
                color,
                root.transform);

            var cargoColor = routeId == RouteId.Timber
                ? FrontierValleyArtPalette.Timber
                : routeId == RouteId.Ore
                    ? FrontierValleyArtPalette.Iron
                    : FrontierValleyArtPalette.Wheat;

            ProceduralArtFactory.FreightCar(
                "Freight Car A",
                position + new Vector3(0f, 0f, -1.55f),
                cargoColor,
                root.transform);

            ProceduralArtFactory.FreightCar(
                "Freight Car B",
                position + new Vector3(0f, 0f, -2.55f),
                cargoColor * 0.92f,
                root.transform);

            return root;
        }

        private static GameObject CreateMilestoneOne(
            RouteId routeId,
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                routeId + " Milestone I",
                position,
                parent);

            switch (routeId)
            {
                case RouteId.Timber:
                    ProceduralArtFactory.Block(
                        "Extra Lumber Yard",
                        position + new Vector3(-1.30f, 0.30f, 0.72f),
                        new Vector3(0.92f, 0.52f, 0.82f),
                        FrontierValleyArtPalette.Timber,
                        root.transform);
                    break;

                case RouteId.Ore:
                    CreateMineHeadframe(
                        position + new Vector3(-1.05f, 0f, 0.85f),
                        root.transform);
                    break;

                case RouteId.Grain:
                    CreateWaterTower(
                        position + new Vector3(-1.20f, 0f, 0.80f),
                        root.transform);
                    break;
            }

            return root;
        }

        private static GameObject CreateMilestoneTwo(
            RouteId routeId,
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                routeId + " Milestone II",
                position,
                parent);

            var wallColor = routeId == RouteId.Ore
                ? FrontierValleyArtPalette.Stone
                : FrontierValleyArtPalette.Ochre;

            ProceduralArtFactory.GableBuilding(
                "Expanded Works",
                position + new Vector3(1.30f, 0.02f, 0.82f),
                new Vector3(0.90f, 0.62f, 0.72f),
                wallColor,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            return root;
        }

        private static void CreateFarmFields()
        {
            var field = ProceduralArtFactory.Root(
                "Wheat Fields",
                Vector3.zero);

            for (var row = 0; row < 8; row++)
            {
                ProceduralArtFactory.Block(
                    "Crop Row",
                    new Vector3(
                        -5.30f,
                        0.04f,
                        -0.20f + row * 0.25f),
                    new Vector3(1.75f, 0.055f, 0.10f),
                    row % 2 == 0
                        ? FrontierValleyArtPalette.Wheat
                        : new Color(0.67f, 0.52f, 0.18f),
                    field.transform);
            }

            ProceduralArtFactory.FenceLine(
                new Vector3(-6.20f, 0f, -0.42f),
                new Vector3(-4.25f, 0f, -0.42f),
                6,
                field.transform);

            ProceduralArtFactory.FenceLine(
                new Vector3(-6.20f, 0f, 1.85f),
                new Vector3(-4.25f, 0f, 1.85f),
                6,
                field.transform);
        }

        private static void CreateTracksideDetails()
        {
            ProceduralArtFactory.RockCluster(
                new Vector3(-2.85f, 0.09f, -2.65f),
                null,
                0.52f);

            ProceduralArtFactory.RockCluster(
                new Vector3(0.05f, 0.08f, -2.80f),
                null,
                0.42f);

            ProceduralArtFactory.Tree(
                new Vector3(-2.65f, 0.04f, -2.95f),
                0.62f,
                null,
                pine: true);

            ProceduralArtFactory.Tree(
                new Vector3(-1.95f, 0.04f, -2.95f),
                0.68f,
                null,
                pine: true);

            ProceduralArtFactory.Tree(
                new Vector3(0.55f, 0.04f, 3.05f),
                0.72f);

            ProceduralArtFactory.Tree(
                new Vector3(1.15f, 0.04f, 3.20f),
                0.65f);
        }

        private static void CreateClockTower(
            Vector3 position,
            Transform parent)
        {
            ProceduralArtFactory.Block(
                "Clock Tower",
                position + new Vector3(0f, 0.58f, 0f),
                new Vector3(0.54f, 1.16f, 0.54f),
                FrontierValleyArtPalette.Cream,
                parent);

            ProceduralArtFactory.Block(
                "Tower Roof",
                position + new Vector3(0f, 1.26f, 0f),
                new Vector3(0.70f, 0.18f, 0.70f),
                FrontierValleyArtPalette.RoofRed,
                parent);

            ProceduralArtFactory.Cylinder(
                "Clock Face",
                position + new Vector3(0f, 0.88f, -0.29f),
                new Vector3(0.19f, 0.03f, 0.19f),
                new Color(0.92f, 0.88f, 0.72f),
                parent,
                Quaternion.Euler(90f, 0f, 0f));
        }

        private static void CreateWaterTower(
            Vector3 position,
            Transform parent)
        {
            ProceduralArtFactory.Cylinder(
                "Water Tank",
                position + new Vector3(0f, 1.15f, 0f),
                new Vector3(0.40f, 0.34f, 0.40f),
                FrontierValleyArtPalette.Timber,
                parent);

            for (var i = 0; i < 4; i++)
            {
                var x = i < 2 ? -0.27f : 0.27f;
                var z = i % 2 == 0 ? -0.27f : 0.27f;

                ProceduralArtFactory.Block(
                    "Tower Leg",
                    position + new Vector3(x, 0.55f, z),
                    new Vector3(0.08f, 1.10f, 0.08f),
                    FrontierValleyArtPalette.TimberDark,
                    parent);
            }
        }

        private static void CreateTownLamps(Transform parent)
        {
            var lampPositions = new[]
            {
                new Vector3(1.05f, 0f, 2.10f),
                new Vector3(2.55f, 0f, 1.55f),
                new Vector3(3.60f, 0f, 2.00f)
            };

            foreach (var position in lampPositions)
            {
                ProceduralArtFactory.Block(
                    "Lamp Post",
                    position + new Vector3(0f, 0.42f, 0f),
                    new Vector3(0.055f, 0.84f, 0.055f),
                    FrontierValleyArtPalette.Iron,
                    parent);

                var lamp = ProceduralArtFactory.Sphere(
                    "Lamp",
                    position + new Vector3(0f, 0.88f, 0f),
                    new Vector3(0.13f, 0.13f, 0.13f),
                    FrontierValleyArtPalette.Lamp,
                    parent);

                var light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 2.2f;
                light.intensity = 0.45f;
                light.color = FrontierValleyArtPalette.Lamp;
            }
        }

        private static void CreateTownRoads(Transform parent)
        {
            ProceduralArtFactory.RoadSegment(
                new Vector3(0.80f, 0.02f, 2.40f),
                new Vector3(4.45f, 0.02f, 2.40f),
                0.48f,
                parent);

            ProceduralArtFactory.RoadSegment(
                new Vector3(2.55f, 0.02f, 0.55f),
                new Vector3(2.55f, 0.02f, 3.25f),
                0.44f,
                parent);
        }

        private static void CreateMineHeadframe(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Mine Headframe",
                position,
                parent);

            ProceduralArtFactory.Block(
                "Leg Left",
                position + new Vector3(-0.34f, 0.62f, 0f),
                new Vector3(0.10f, 1.24f, 0.10f),
                FrontierValleyArtPalette.TimberDark,
                root.transform,
                Quaternion.Euler(0f, 0f, -8f));

            ProceduralArtFactory.Block(
                "Leg Right",
                position + new Vector3(0.34f, 0.62f, 0f),
                new Vector3(0.10f, 1.24f, 0.10f),
                FrontierValleyArtPalette.TimberDark,
                root.transform,
                Quaternion.Euler(0f, 0f, 8f));

            ProceduralArtFactory.Block(
                "Headframe Beam",
                position + new Vector3(0f, 1.25f, 0f),
                new Vector3(0.86f, 0.12f, 0.12f),
                FrontierValleyArtPalette.Timber,
                root.transform);

            var wheel = ProceduralArtFactory.Cylinder(
                "Headframe Wheel",
                position + new Vector3(0f, 1.45f, 0f),
                new Vector3(0.22f, 0.05f, 0.22f),
                FrontierValleyArtPalette.Iron,
                root.transform,
                Quaternion.Euler(90f, 0f, 0f));
            wheel.AddComponent<FrontierValleySpinner>().DegreesPerSecond = 18f;
        }

        private static void CreateWindmill(
            Vector3 position,
            Transform parent)
        {
            ProceduralArtFactory.Block(
                "Windmill Tower",
                position + new Vector3(0f, 0.62f, 0f),
                new Vector3(0.22f, 1.24f, 0.22f),
                FrontierValleyArtPalette.TimberDark,
                parent);

            var rotor = ProceduralArtFactory.Root(
                "Windmill Rotor",
                position + new Vector3(0f, 1.28f, -0.14f),
                parent);

            ProceduralArtFactory.Block(
                "Blade A",
                rotor.transform.position,
                new Vector3(1.25f, 0.09f, 0.06f),
                FrontierValleyArtPalette.Cream,
                rotor.transform);

            ProceduralArtFactory.Block(
                "Blade B",
                rotor.transform.position,
                new Vector3(0.09f, 1.25f, 0.06f),
                FrontierValleyArtPalette.Cream,
                rotor.transform);

            rotor.AddComponent<FrontierValleySpinner>().DegreesPerSecond = 22f;
        }

        private static void CreateChimney(
            Vector3 position,
            float height,
            Transform parent)
        {
            ProceduralArtFactory.Cylinder(
                "Brick Chimney",
                position + new Vector3(0f, height * 0.5f, 0f),
                new Vector3(0.16f, height * 0.5f, 0.16f),
                FrontierValleyArtPalette.BrickDark,
                parent);
        }

        private static void CreateSmokePuffs(
            Vector3 origin,
            Transform parent)
        {
            for (var i = 0; i < 3; i++)
            {
                var puff = ProceduralArtFactory.Sphere(
                    "Smoke Puff",
                    origin + new Vector3(
                        i * 0.10f,
                        i * 0.34f,
                        i * 0.05f),
                    Vector3.one * (0.22f + i * 0.08f),
                    FrontierValleyArtPalette.Smoke,
                    parent);

                var bob = puff.AddComponent<FrontierValleyBob>();
                bob.Amplitude = 0.05f + i * 0.015f;
                bob.Speed = 0.75f + i * 0.08f;
            }
        }

        private static void CreateRiverSegment(
            Vector3 start,
            Vector3 end,
            float width)
        {
            var direction = end - start;
            var midpoint = (start + end) * 0.5f;
            var rotation = Quaternion.LookRotation(
                direction.normalized,
                Vector3.up);

            ProceduralArtFactory.Block(
                "River",
                midpoint,
                new Vector3(
                    width,
                    0.055f,
                    direction.magnitude + 0.20f),
                FrontierValleyArtPalette.Water,
                null,
                rotation);
        }

        private static void CreateStoneBridge(
            Vector3 position,
            Quaternion rotation)
        {
            var bridge = ProceduralArtFactory.Root(
                "Stone Bridge",
                position);
            bridge.transform.rotation = rotation;

            ProceduralArtFactory.Block(
                "Bridge Deck",
                position,
                new Vector3(1.08f, 0.18f, 1.48f),
                FrontierValleyArtPalette.Stone,
                bridge.transform,
                rotation);

            ProceduralArtFactory.Block(
                "Bridge Wall Left",
                position + rotation * new Vector3(-0.48f, 0.22f, 0f),
                new Vector3(0.12f, 0.32f, 1.48f),
                FrontierValleyArtPalette.StoneDark,
                bridge.transform,
                rotation);

            ProceduralArtFactory.Block(
                "Bridge Wall Right",
                position + rotation * new Vector3(0.48f, 0.22f, 0f),
                new Vector3(0.12f, 0.32f, 1.48f),
                FrontierValleyArtPalette.StoneDark,
                bridge.transform,
                rotation);
        }

        private static void ConfigureCamera()
        {
            var camera = Camera.main;

            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.orthographic = true;
            camera.orthographicSize = 6.25f;
            camera.transform.position =
                new Vector3(-0.65f, 11.25f, -12.75f);
            camera.transform.LookAt(
                new Vector3(-0.65f, 0.20f, 0.10f));
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.74f, 0.81f, 0.83f);

            RenderSettings.ambientLight =
                new Color(0.52f, 0.49f, 0.42f);

            var light = UnityEngine.Object.FindAnyObjectByType<Light>();

            if (light == null)
            {
                var lightObject = new GameObject("Directional Light");
                light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
            }

            light.intensity = 1.24f;
            light.color = new Color(1f, 0.91f, 0.75f);
            light.shadows = LightShadows.Soft;
            light.transform.rotation =
                Quaternion.Euler(50f, -34f, 0f);
        }
    }
}
