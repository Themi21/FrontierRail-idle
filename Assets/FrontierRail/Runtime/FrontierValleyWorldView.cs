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
            BuildDiorama();
            BuildLandscape();
            BuildFrontierJunction();

            BuildRoute(
                RouteId.Timber,
                new[]
                {
                    new Vector3(-5.45f, 0.42f, -2.75f),
                    new Vector3(-4.05f, 0.42f, -2.25f),
                    new Vector3(-2.55f, 0.42f, -1.95f),
                    new Vector3(-1.10f, 0.42f, -1.82f),
                    new Vector3(0.15f, 0.42f, -1.72f),
                    new Vector3(1.25f, 0.42f, -1.55f)
                },
                FrontierValleyArtPalette.TimberTrain);

            BuildRoute(
                RouteId.Ore,
                new[]
                {
                    new Vector3(-5.55f, 0.44f, 2.72f),
                    new Vector3(-4.35f, 0.44f, 2.28f),
                    new Vector3(-3.00f, 0.44f, 1.78f),
                    new Vector3(-1.65f, 0.44f, 1.48f),
                    new Vector3(-0.25f, 0.44f, 1.42f),
                    new Vector3(1.10f, 0.44f, 1.48f)
                },
                FrontierValleyArtPalette.OreTrain);

            BuildRoute(
                RouteId.Grain,
                new[]
                {
                    new Vector3(-5.10f, 0.43f, -0.10f),
                    new Vector3(-3.80f, 0.43f, 0.12f),
                    new Vector3(-2.45f, 0.43f, 0.42f),
                    new Vector3(-1.10f, 0.43f, 0.52f),
                    new Vector3(0.25f, 0.43f, 0.42f),
                    new Vector3(1.65f, 0.43f, 0.30f)
                },
                FrontierValleyArtPalette.GrainTrain);

            ConfigureCameraAndLighting();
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

                var cycleProgress =
                    (float)simulation.GetDeliveryProgress01(routeConfig.Id);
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
                    1f + Mathf.Min(state.ProducerLevel - 1, 12) * 0.018f;
                visual.Producer.localScale =
                    Vector3.one * producerScale;

                var trainLengthScale =
                    1f + Mathf.Min(state.TrainLevel - 1, 8) * 0.055f;
                visual.Train.localScale =
                    new Vector3(1f, 1f, trainLengthScale);

                visual.MilestoneOne.SetActive(
                    state.ProducerLevel >= 5);
                visual.MilestoneTwo.SetActive(
                    state.ProducerLevel >= 10);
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

        private static Vector3 EvaluatePath(
            RouteVisual visual,
            float progress)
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

                var startDistance =
                    visual.CumulativeDistances[i - 1];
                var segmentLength =
                    visual.CumulativeDistances[i] - startDistance;
                var segmentProgress = segmentLength <= 0.0001f
                    ? 0f
                    : (targetDistance - startDistance) / segmentLength;

                return Vector3.Lerp(
                    visual.Waypoints[i - 1],
                    visual.Waypoints[i],
                    segmentProgress);
            }

            return visual.Waypoints[visual.Waypoints.Length - 1];
        }

        private void BuildRoute(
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

            _routes.Add(
                routeId,
                new RouteVisual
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
                    waypoints[0] +
                        new Vector3(0.58f, 0f, 0.24f),
                    waypoints[waypoints.Length - 1] +
                        new Vector3(0.58f, 0f, 0.24f),
                    7,
                    parent);
            }
        }

        private void BuildDiorama()
        {
            StylizedMeshFactory.DioramaBase(
                "Frontier Valley Diorama",
                new Vector3(-0.55f, -0.26f, 0f),
                14.8f,
                9.4f,
                0.95f,
                new Color(0.37f, 0.50f, 0.27f),
                new Color(0.29f, 0.21f, 0.13f));

            StylizedMeshFactory.LowPolyPlateau(
                "Faceted Valley Surface",
                new Vector3(-0.55f, -0.11f, 0f),
                14.4f,
                9.0f,
                16,
                10,
                0.08f,
                FrontierValleyArtPalette.Grass);
        }

        private void BuildLandscape()
        {
            BuildMountainRidge();
            BuildRiver();
            BuildTimberForest();
            BuildFarmCountry();
            BuildTracksideScenery();
        }

        private static void BuildMountainRidge()
        {
            var ridge = ProceduralArtFactory.Root(
                "Mountain Ridge",
                Vector3.zero);

            CreateMountain(
                new Vector3(-5.95f, 0.00f, 3.55f),
                1.65f,
                1.55f,
                ridge.transform);

            CreateMountain(
                new Vector3(-4.60f, 0.00f, 3.88f),
                1.50f,
                1.33f,
                ridge.transform);

            CreateMountain(
                new Vector3(-3.15f, 0.00f, 4.05f),
                1.35f,
                1.12f,
                ridge.transform);

            CreateMountain(
                new Vector3(5.30f, -0.05f, 3.55f),
                1.65f,
                1.22f,
                ridge.transform);
        }

        private static void CreateMountain(
            Vector3 position,
            float radius,
            float height,
            Transform parent)
        {
            StylizedMeshFactory.Cone(
                "Rock Mountain",
                position,
                radius,
                height,
                7,
                FrontierValleyArtPalette.Stone,
                parent);

            StylizedMeshFactory.Cone(
                "Grass Shoulder",
                position + new Vector3(0.12f, 0f, -0.08f),
                radius * 1.12f,
                height * 0.56f,
                7,
                FrontierValleyArtPalette.GrassDark,
                parent);
        }

        private static void BuildRiver()
        {
            var river = ProceduralArtFactory.Root(
                "River",
                Vector3.zero);

            CreateRiverSegment(
                new Vector3(-6.75f, 0.03f, 1.05f),
                new Vector3(-4.20f, 0.03f, 0.84f),
                0.66f,
                river.transform);

            CreateRiverSegment(
                new Vector3(-4.20f, 0.03f, 0.84f),
                new Vector3(-1.70f, 0.03f, 0.90f),
                0.72f,
                river.transform);

            CreateRiverSegment(
                new Vector3(-1.70f, 0.03f, 0.90f),
                new Vector3(0.45f, 0.03f, 0.84f),
                0.70f,
                river.transform);

            CreateRiverSegment(
                new Vector3(0.45f, 0.03f, 0.84f),
                new Vector3(2.65f, 0.03f, 0.05f),
                0.76f,
                river.transform);

            CreateRiverSegment(
                new Vector3(2.65f, 0.03f, 0.05f),
                new Vector3(5.60f, 0.03f, -0.45f),
                0.84f,
                river.transform);

            CreateStoneBridge(
                new Vector3(-1.55f, 0.27f, 0.90f),
                Quaternion.Euler(0f, 90f, 0f));

            CreateStoneBridge(
                new Vector3(2.05f, 0.26f, 0.28f),
                Quaternion.Euler(0f, 70f, 0f));
        }

        private static void CreateRiverSegment(
            Vector3 start,
            Vector3 end,
            float width,
            Transform parent)
        {
            var direction = end - start;
            var midpoint = (start + end) * 0.5f;
            var rotation =
                Quaternion.LookRotation(direction.normalized, Vector3.up);

            ProceduralArtFactory.Block(
                "Water",
                midpoint,
                new Vector3(
                    width,
                    0.05f,
                    direction.magnitude + 0.18f),
                FrontierValleyArtPalette.Water,
                parent,
                rotation);

            ProceduralArtFactory.Block(
                "Bank Left",
                midpoint + rotation * new Vector3(
                    -width * 0.62f,
                    -0.01f,
                    0f),
                new Vector3(
                    0.20f,
                    0.08f,
                    direction.magnitude + 0.18f),
                FrontierValleyArtPalette.Dirt,
                parent,
                rotation);

            ProceduralArtFactory.Block(
                "Bank Right",
                midpoint + rotation * new Vector3(
                    width * 0.62f,
                    -0.01f,
                    0f),
                new Vector3(
                    0.20f,
                    0.08f,
                    direction.magnitude + 0.18f),
                FrontierValleyArtPalette.Dirt,
                parent,
                rotation);
        }

        private static void BuildTimberForest()
        {
            var forest = ProceduralArtFactory.Root(
                "Timber Forest",
                Vector3.zero);

            for (var row = 0; row < 4; row++)
            {
                for (var col = 0; col < 6; col++)
                {
                    var position = new Vector3(
                        -6.20f + col * 0.58f + (row % 2) * 0.18f,
                        0.02f,
                        -3.80f + row * 0.50f);

                    ProceduralArtFactory.Tree(
                        position,
                        0.66f + ((row + col) % 4) * 0.05f,
                        forest.transform,
                        pine: true);
                }
            }
        }

        private static void BuildFarmCountry()
        {
            var fields = ProceduralArtFactory.Root(
                "Farm Fields",
                Vector3.zero);

            CreateField(
                new Vector3(-5.35f, 0.06f, -0.65f),
                1.60f,
                1.20f,
                fields.transform);

            CreateField(
                new Vector3(-3.65f, 0.06f, -0.45f),
                1.30f,
                1.00f,
                fields.transform);

            ProceduralArtFactory.FenceLine(
                new Vector3(-6.20f, 0.02f, -1.45f),
                new Vector3(-3.00f, 0.02f, -1.45f),
                9,
                fields.transform);

            ProceduralArtFactory.FenceLine(
                new Vector3(-6.20f, 0.02f, 0.40f),
                new Vector3(-3.00f, 0.02f, 0.40f),
                9,
                fields.transform);
        }

        private static void CreateField(
            Vector3 center,
            float width,
            float depth,
            Transform parent)
        {
            var rows = 7;

            for (var row = 0; row < rows; row++)
            {
                var z = center.z - depth * 0.5f +
                    depth * row / (rows - 1f);

                ProceduralArtFactory.Block(
                    "Crop Row",
                    new Vector3(center.x, center.y, z),
                    new Vector3(width, 0.055f, 0.09f),
                    row % 2 == 0
                        ? FrontierValleyArtPalette.Wheat
                        : new Color(0.64f, 0.48f, 0.16f),
                    parent);
            }
        }

        private static void BuildTracksideScenery()
        {
            ProceduralArtFactory.RockCluster(
                new Vector3(-5.55f, 0.18f, 2.92f),
                null,
                1.10f);

            ProceduralArtFactory.RockCluster(
                new Vector3(-4.45f, 0.12f, 3.12f),
                null,
                0.82f);

            for (var i = 0; i < 6; i++)
            {
                ProceduralArtFactory.Tree(
                    new Vector3(
                        -1.55f + i * 0.72f,
                        0.03f,
                        3.50f + (i % 2) * 0.18f),
                    0.60f + (i % 3) * 0.05f,
                    null,
                    pine: i % 2 == 0);
            }

            ProceduralArtFactory.RoadSegment(
                new Vector3(1.05f, 0.08f, -1.12f),
                new Vector3(2.65f, 0.08f, -0.25f),
                0.48f);

            ProceduralArtFactory.RoadSegment(
                new Vector3(2.65f, 0.08f, -0.25f),
                new Vector3(3.50f, 0.08f, 1.20f),
                0.48f);
        }

        private void BuildFrontierJunction()
        {
            var town = ProceduralArtFactory.Root(
                "Frontier Junction",
                new Vector3(2.80f, 0f, 0.85f));

            BuildGrandStation(town.transform);
            BuildTownCore(town.transform);
            BuildTownRoadsAndLamps(town.transform);
            BuildWaterTower(
                new Vector3(0.88f, 0.08f, 1.92f),
                town.transform);

            _oreTownGrowth = ProceduralArtFactory.Root(
                "Ore Unlock Town Growth",
                Vector3.zero,
                town.transform);

            ProceduralArtFactory.FlatRoofBuilding(
                "Freight Warehouse",
                new Vector3(3.25f, 0.11f, -0.35f),
                new Vector3(1.30f, 0.66f, 0.82f),
                FrontierValleyArtPalette.Brick,
                FrontierValleyArtPalette.RoofSlate,
                _oreTownGrowth.transform);

            ProceduralArtFactory.GableBuilding(
                "Workers Row",
                new Vector3(4.25f, 0.10f, 0.55f),
                new Vector3(0.92f, 0.62f, 0.70f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofBrown,
                _oreTownGrowth.transform);

            _grainTownGrowth = ProceduralArtFactory.Root(
                "Grain Unlock Town Growth",
                Vector3.zero,
                town.transform);

            ProceduralArtFactory.GableBuilding(
                "Frontier Hotel",
                new Vector3(4.35f, 0.10f, 2.25f),
                new Vector3(1.08f, 0.92f, 0.78f),
                new Color(0.77f, 0.56f, 0.32f),
                FrontierValleyArtPalette.RoofRed,
                _grainTownGrowth.transform);

            ProceduralArtFactory.FlatRoofBuilding(
                "Market Hall",
                new Vector3(4.55f, 0.10f, 1.32f),
                new Vector3(1.08f, 0.58f, 0.72f),
                FrontierValleyArtPalette.Ochre,
                FrontierValleyArtPalette.RoofBrown,
                _grainTownGrowth.transform);

            _oreTownGrowth.SetActive(false);
            _grainTownGrowth.SetActive(false);
        }

        private static void BuildGrandStation(Transform parent)
        {
            ProceduralArtFactory.GableBuilding(
                "Grand Station",
                new Vector3(2.15f, 0.12f, 0.56f),
                new Vector3(1.65f, 0.92f, 0.92f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofRed,
                parent);

            ProceduralArtFactory.Block(
                "Main Platform",
                new Vector3(1.65f, 0.12f, 0.05f),
                new Vector3(3.10f, 0.15f, 0.56f),
                FrontierValleyArtPalette.Stone,
                parent);

            ProceduralArtFactory.Block(
                "Platform Canopy",
                new Vector3(2.00f, 0.80f, -0.02f),
                new Vector3(1.75f, 0.08f, 0.78f),
                FrontierValleyArtPalette.RoofSlate,
                parent);

            BuildClockTower(
                new Vector3(2.98f, 0.10f, 0.72f),
                parent);
        }

        private static void BuildTownCore(Transform parent)
        {
            ProceduralArtFactory.GableBuilding(
                "Town Hall",
                new Vector3(3.18f, 0.10f, 1.68f),
                new Vector3(1.22f, 0.92f, 0.88f),
                FrontierValleyArtPalette.Ochre,
                FrontierValleyArtPalette.RoofBrown,
                parent);

            ProceduralArtFactory.GableBuilding(
                "General Store",
                new Vector3(2.05f, 0.10f, 1.72f),
                new Vector3(1.00f, 0.68f, 0.72f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofRed,
                parent);

            ProceduralArtFactory.GableBuilding(
                "House A",
                new Vector3(3.92f, 0.10f, 1.18f),
                new Vector3(0.78f, 0.56f, 0.66f),
                new Color(0.72f, 0.49f, 0.28f),
                FrontierValleyArtPalette.RoofBrown,
                parent);

            ProceduralArtFactory.GableBuilding(
                "House B",
                new Vector3(3.82f, 0.10f, 2.42f),
                new Vector3(0.74f, 0.54f, 0.62f),
                new Color(0.68f, 0.43f, 0.27f),
                FrontierValleyArtPalette.RoofRed,
                parent);
        }

        private static void BuildTownRoadsAndLamps(Transform parent)
        {
            ProceduralArtFactory.RoadSegment(
                new Vector3(1.45f, 0.09f, 1.28f),
                new Vector3(4.70f, 0.09f, 1.28f),
                0.48f,
                parent);

            ProceduralArtFactory.RoadSegment(
                new Vector3(3.12f, 0.09f, 0.28f),
                new Vector3(3.12f, 0.09f, 2.72f),
                0.44f,
                parent);

            var lampPositions = new[]
            {
                new Vector3(1.55f, 0.08f, 1.05f),
                new Vector3(2.72f, 0.08f, 1.05f),
                new Vector3(3.80f, 0.08f, 1.05f)
            };

            foreach (var position in lampPositions)
            {
                ProceduralArtFactory.Block(
                    "Lamp Post",
                    position + new Vector3(0f, 0.40f, 0f),
                    new Vector3(0.05f, 0.80f, 0.05f),
                    FrontierValleyArtPalette.Iron,
                    parent);

                var lamp = ProceduralArtFactory.Sphere(
                    "Warm Lamp",
                    position + new Vector3(0f, 0.83f, 0f),
                    new Vector3(0.11f, 0.11f, 0.11f),
                    FrontierValleyArtPalette.Lamp,
                    parent);

                var light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 2.0f;
                light.intensity = 0.34f;
                light.color = FrontierValleyArtPalette.Lamp;
            }
        }

        private static void BuildWaterTower(
            Vector3 position,
            Transform parent)
        {
            ProceduralArtFactory.Cylinder(
                "Water Tank",
                position + new Vector3(0f, 1.12f, 0f),
                new Vector3(0.38f, 0.32f, 0.38f),
                FrontierValleyArtPalette.Timber,
                parent);

            for (var i = 0; i < 4; i++)
            {
                var x = i < 2 ? -0.25f : 0.25f;
                var z = i % 2 == 0 ? -0.25f : 0.25f;

                ProceduralArtFactory.Block(
                    "Tower Leg",
                    position + new Vector3(x, 0.53f, z),
                    new Vector3(0.07f, 1.06f, 0.07f),
                    FrontierValleyArtPalette.TimberDark,
                    parent);
            }
        }

        private static void BuildClockTower(
            Vector3 position,
            Transform parent)
        {
            ProceduralArtFactory.Block(
                "Clock Tower",
                position + new Vector3(0f, 0.58f, 0f),
                new Vector3(0.56f, 1.16f, 0.56f),
                FrontierValleyArtPalette.Cream,
                parent);

            StylizedMeshFactory.GableRoof(
                "Clock Tower Roof",
                position + new Vector3(0f, 1.18f, 0f),
                0.74f,
                0.74f,
                0.32f,
                FrontierValleyArtPalette.RoofRed,
                parent);

            ProceduralArtFactory.Cylinder(
                "Clock Face",
                position + new Vector3(0f, 0.83f, -0.30f),
                new Vector3(0.18f, 0.025f, 0.18f),
                new Color(0.94f, 0.88f, 0.68f),
                parent,
                Quaternion.Euler(90f, 0f, 0f));
        }

        private static GameObject CreateProducerSite(
            RouteId routeId,
            Vector3 position,
            Transform parent)
        {
            switch (routeId)
            {
                case RouteId.Timber:
                    return BuildTimberCamp(position, parent);
                case RouteId.Ore:
                    return BuildMine(position, parent);
                case RouteId.Grain:
                    return BuildFarm(position, parent);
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
                    BuildSawmill(position, parent);
                    break;
                case RouteId.Ore:
                    BuildFoundry(position, parent);
                    break;
                case RouteId.Grain:
                    BuildFreightStation(position, parent);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(routeId),
                        routeId,
                        null);
            }
        }

        private static GameObject BuildTimberCamp(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Timber Camp",
                position,
                parent);

            ProceduralArtFactory.GableBuilding(
                "Foreman Cabin",
                position + new Vector3(0.28f, 0.02f, 0.46f),
                new Vector3(1.04f, 0.62f, 0.76f),
                FrontierValleyArtPalette.Timber,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            for (var row = 0; row < 3; row++)
            {
                for (var log = 0; log < 4; log++)
                {
                    ProceduralArtFactory.Cylinder(
                        "Cut Log",
                        position + new Vector3(
                            -0.95f + row * 0.27f,
                            0.15f + log * 0.10f,
                            -0.32f),
                        new Vector3(0.09f, 0.46f, 0.09f),
                        FrontierValleyArtPalette.TimberDark,
                        root.transform,
                        Quaternion.Euler(0f, 0f, 90f));
                }
            }

            ProceduralArtFactory.FenceLine(
                position + new Vector3(-1.30f, 0f, 1.02f),
                position + new Vector3(1.40f, 0f, 1.02f),
                7,
                root.transform);

            return root;
        }

        private static GameObject BuildMine(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Iron Mine",
                position,
                parent);

            StylizedMeshFactory.Cone(
                "Mine Rock",
                position + new Vector3(-0.22f, 0f, 0.48f),
                1.35f,
                1.28f,
                7,
                FrontierValleyArtPalette.StoneDark,
                root.transform);

            ProceduralArtFactory.Block(
                "Mine Portal",
                position + new Vector3(0f, 0.38f, -0.62f),
                new Vector3(0.76f, 0.70f, 0.18f),
                new Color(0.08f, 0.07f, 0.07f),
                root.transform);

            ProceduralArtFactory.Block(
                "Portal Beam",
                position + new Vector3(0f, 0.82f, -0.70f),
                new Vector3(1.00f, 0.13f, 0.18f),
                FrontierValleyArtPalette.Timber,
                root.transform);

            BuildMineHeadframe(
                position + new Vector3(0.85f, 0f, 0.65f),
                root.transform);

            return root;
        }

        private static GameObject BuildFarm(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Wheat Farm",
                position,
                parent);

            ProceduralArtFactory.GableBuilding(
                "Barn",
                position + new Vector3(0.28f, 0.02f, 0.08f),
                new Vector3(1.24f, 0.82f, 0.92f),
                FrontierValleyArtPalette.Brick,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            ProceduralArtFactory.Cylinder(
                "Grain Silo",
                position + new Vector3(-0.92f, 0.54f, 0.20f),
                new Vector3(0.34f, 0.54f, 0.34f),
                FrontierValleyArtPalette.Cream,
                root.transform);

            BuildWindmill(
                position + new Vector3(1.20f, 0f, 0.62f),
                root.transform);

            return root;
        }

        private static void BuildSawmill(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Sawmill",
                position,
                parent);

            ProceduralArtFactory.GableBuilding(
                "Mill Hall",
                position + new Vector3(0f, 0.02f, 0f),
                new Vector3(1.40f, 0.76f, 0.94f),
                FrontierValleyArtPalette.Ochre,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            ProceduralArtFactory.Block(
                "Lumber Stack",
                position + new Vector3(-1.02f, 0.25f, 0.22f),
                new Vector3(0.80f, 0.46f, 0.70f),
                FrontierValleyArtPalette.Timber,
                root.transform);

            var wheel = ProceduralArtFactory.Cylinder(
                "Saw Wheel",
                position + new Vector3(0.86f, 0.46f, -0.34f),
                new Vector3(0.36f, 0.07f, 0.36f),
                FrontierValleyArtPalette.Iron,
                root.transform,
                Quaternion.Euler(0f, 0f, 90f));

            wheel.AddComponent<FrontierValleySpinner>()
                .DegreesPerSecond = 42f;
        }

        private static void BuildFoundry(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Foundry",
                position,
                parent);

            ProceduralArtFactory.FlatRoofBuilding(
                "Foundry Hall",
                position + new Vector3(0f, 0.02f, 0f),
                new Vector3(1.50f, 0.76f, 1.00f),
                FrontierValleyArtPalette.Brick,
                FrontierValleyArtPalette.RoofSlate,
                root.transform);

            BuildChimney(
                position + new Vector3(-0.48f, 0f, 0.22f),
                1.34f,
                root.transform);

            BuildChimney(
                position + new Vector3(0.48f, 0f, -0.18f),
                1.04f,
                root.transform);

            BuildSmoke(
                position + new Vector3(-0.48f, 1.90f, 0.22f),
                root.transform);
        }

        private static void BuildFreightStation(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Frontier Freight Station",
                position,
                parent);

            ProceduralArtFactory.Block(
                "Freight Platform",
                position + new Vector3(0f, 0.08f, 0f),
                new Vector3(2.00f, 0.16f, 0.60f),
                FrontierValleyArtPalette.Stone,
                root.transform);

            ProceduralArtFactory.GableBuilding(
                "Freight Office",
                position + new Vector3(0.58f, 0.10f, 0.54f),
                new Vector3(0.86f, 0.58f, 0.68f),
                FrontierValleyArtPalette.Cream,
                FrontierValleyArtPalette.RoofRed,
                root.transform);

            ProceduralArtFactory.Block(
                "Crate Stack",
                position + new Vector3(-0.72f, 0.26f, 0.34f),
                new Vector3(0.70f, 0.46f, 0.60f),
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
                position + new Vector3(0f, 0f, -1.48f),
                cargoColor,
                root.transform);

            ProceduralArtFactory.FreightCar(
                "Freight Car B",
                position + new Vector3(0f, 0f, -2.45f),
                cargoColor * 0.90f,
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

            if (routeId == RouteId.Timber)
            {
                ProceduralArtFactory.FlatRoofBuilding(
                    "Expanded Lumber Yard",
                    position + new Vector3(-1.30f, 0.02f, 0.82f),
                    new Vector3(0.90f, 0.52f, 0.76f),
                    FrontierValleyArtPalette.Timber,
                    FrontierValleyArtPalette.RoofBrown,
                    root.transform);
            }
            else if (routeId == RouteId.Ore)
            {
                BuildMineHeadframe(
                    position + new Vector3(-1.05f, 0f, 0.88f),
                    root.transform);
            }
            else
            {
                BuildWaterTower(
                    position + new Vector3(-1.12f, 0f, 0.82f),
                    root.transform);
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
                position + new Vector3(1.25f, 0.02f, 0.82f),
                new Vector3(0.86f, 0.60f, 0.70f),
                wallColor,
                FrontierValleyArtPalette.RoofBrown,
                root.transform);

            return root;
        }

        private static void BuildMineHeadframe(
            Vector3 position,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                "Mine Headframe",
                position,
                parent);

            ProceduralArtFactory.Block(
                "Leg Left",
                position + new Vector3(-0.32f, 0.60f, 0f),
                new Vector3(0.09f, 1.20f, 0.09f),
                FrontierValleyArtPalette.TimberDark,
                root.transform,
                Quaternion.Euler(0f, 0f, -8f));

            ProceduralArtFactory.Block(
                "Leg Right",
                position + new Vector3(0.32f, 0.60f, 0f),
                new Vector3(0.09f, 1.20f, 0.09f),
                FrontierValleyArtPalette.TimberDark,
                root.transform,
                Quaternion.Euler(0f, 0f, 8f));

            ProceduralArtFactory.Block(
                "Headframe Beam",
                position + new Vector3(0f, 1.20f, 0f),
                new Vector3(0.82f, 0.11f, 0.11f),
                FrontierValleyArtPalette.Timber,
                root.transform);

            var wheel = ProceduralArtFactory.Cylinder(
                "Headframe Wheel",
                position + new Vector3(0f, 1.40f, 0f),
                new Vector3(0.20f, 0.045f, 0.20f),
                FrontierValleyArtPalette.Iron,
                root.transform,
                Quaternion.Euler(90f, 0f, 0f));

            wheel.AddComponent<FrontierValleySpinner>()
                .DegreesPerSecond = 17f;
        }

        private static void BuildWindmill(
            Vector3 position,
            Transform parent)
        {
            ProceduralArtFactory.Block(
                "Windmill Tower",
                position + new Vector3(0f, 0.60f, 0f),
                new Vector3(0.20f, 1.20f, 0.20f),
                FrontierValleyArtPalette.TimberDark,
                parent);

            var rotor = ProceduralArtFactory.Root(
                "Windmill Rotor",
                position + new Vector3(0f, 1.26f, -0.14f),
                parent);

            ProceduralArtFactory.Block(
                "Blade A",
                rotor.transform.position,
                new Vector3(1.18f, 0.08f, 0.05f),
                FrontierValleyArtPalette.Cream,
                rotor.transform);

            ProceduralArtFactory.Block(
                "Blade B",
                rotor.transform.position,
                new Vector3(0.08f, 1.18f, 0.05f),
                FrontierValleyArtPalette.Cream,
                rotor.transform);

            rotor.AddComponent<FrontierValleySpinner>()
                .DegreesPerSecond = 20f;
        }

        private static void BuildChimney(
            Vector3 position,
            float height,
            Transform parent)
        {
            ProceduralArtFactory.Cylinder(
                "Brick Chimney",
                position + new Vector3(0f, height * 0.5f, 0f),
                new Vector3(0.15f, height * 0.5f, 0.15f),
                FrontierValleyArtPalette.BrickDark,
                parent);
        }

        private static void BuildSmoke(
            Vector3 origin,
            Transform parent)
        {
            for (var i = 0; i < 3; i++)
            {
                var puff = ProceduralArtFactory.Sphere(
                    "Smoke Puff",
                    origin + new Vector3(
                        i * 0.09f,
                        i * 0.32f,
                        i * 0.04f),
                    Vector3.one * (0.20f + i * 0.07f),
                    FrontierValleyArtPalette.Smoke,
                    parent);

                var bob = puff.AddComponent<FrontierValleyBob>();
                bob.Amplitude = 0.045f + i * 0.012f;
                bob.Speed = 0.72f + i * 0.08f;
            }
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
                new Vector3(1.10f, 0.18f, 1.42f),
                FrontierValleyArtPalette.Stone,
                bridge.transform,
                rotation);

            ProceduralArtFactory.Block(
                "Bridge Wall Left",
                position + rotation *
                    new Vector3(-0.48f, 0.22f, 0f),
                new Vector3(0.12f, 0.32f, 1.42f),
                FrontierValleyArtPalette.StoneDark,
                bridge.transform,
                rotation);

            ProceduralArtFactory.Block(
                "Bridge Wall Right",
                position + rotation *
                    new Vector3(0.48f, 0.22f, 0f),
                new Vector3(0.12f, 0.32f, 1.42f),
                FrontierValleyArtPalette.StoneDark,
                bridge.transform,
                rotation);
        }

        private static void ConfigureCameraAndLighting()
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
                new Vector3(-0.55f, 11.9f, -13.2f);
            camera.transform.LookAt(
                new Vector3(-0.55f, 0.18f, 0f));
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.70f, 0.79f, 0.82f);

            RenderSettings.ambientLight =
                new Color(0.50f, 0.46f, 0.38f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor =
                new Color(0.70f, 0.79f, 0.82f);
            RenderSettings.fogStartDistance = 16f;
            RenderSettings.fogEndDistance = 28f;

            var light =
                UnityEngine.Object.FindAnyObjectByType<Light>();

            if (light == null)
            {
                var lightObject = new GameObject("Directional Light");
                light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
            }

            light.intensity = 1.18f;
            light.color = new Color(1f, 0.88f, 0.70f);
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.72f;
            light.transform.rotation =
                Quaternion.Euler(52f, -38f, 0f);
        }
    }
}
