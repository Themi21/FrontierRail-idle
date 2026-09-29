using System;
using System.Collections.Generic;
using FrontierRail.Domain;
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

        public void Build()
        {
            CreateEnvironment();

            CreateRoute(
                RouteId.Timber,
                new[]
                {
                    new Vector3(-5.15f, 0.46f, -2.45f),
                    new Vector3(-3.35f, 0.46f, -1.95f),
                    new Vector3(-1.30f, 0.46f, -2.28f),
                    new Vector3(0.90f, 0.46f, -1.88f),
                    new Vector3(3.00f, 0.46f, -2.12f),
                    new Vector3(5.00f, 0.46f, -1.62f)
                },
                new Color(0.20f, 0.38f, 0.20f));

            CreateRoute(
                RouteId.Ore,
                new[]
                {
                    new Vector3(-5.00f, 0.48f, 0.28f),
                    new Vector3(-3.45f, 0.48f, 0.70f),
                    new Vector3(-1.55f, 0.48f, 0.28f),
                    new Vector3(0.15f, 0.48f, 0.62f),
                    new Vector3(2.45f, 0.48f, 0.20f),
                    new Vector3(5.00f, 0.48f, 0.68f)
                },
                new Color(0.16f, 0.30f, 0.50f));

            CreateRoute(
                RouteId.Grain,
                new[]
                {
                    new Vector3(-4.90f, 0.48f, 2.55f),
                    new Vector3(-3.05f, 0.48f, 2.05f),
                    new Vector3(-1.00f, 0.48f, 2.48f),
                    new Vector3(1.15f, 0.48f, 2.00f),
                    new Vector3(3.15f, 0.48f, 2.34f),
                    new Vector3(5.00f, 0.48f, 1.92f)
                },
                new Color(0.58f, 0.18f, 0.12f));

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
                    visual.Train.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                }

                var producerScale = 1f + Mathf.Min(state.ProducerLevel - 1, 12) * 0.028f;
                visual.Producer.localScale =
                    new Vector3(producerScale, producerScale, producerScale);

                var trainLengthScale = 1f + Mathf.Min(state.TrainLevel - 1, 8) * 0.10f;
                visual.Train.localScale = new Vector3(1f, 1f, trainLengthScale);

                visual.MilestoneOne.SetActive(state.ProducerLevel >= 5);
                visual.MilestoneTwo.SetActive(state.ProducerLevel >= 10);
            }
        }

        private void CreateEnvironment()
        {
            CreateBlock(
                "Valley Ground",
                new Vector3(0f, -0.32f, 0f),
                new Vector3(14.5f, 0.5f, 8.6f),
                new Color(0.43f, 0.61f, 0.32f));

            CreateHill(
                new Vector3(-5.7f, 0.15f, 0.6f),
                new Vector3(2.6f, 1.25f, 2.3f),
                new Color(0.31f, 0.49f, 0.28f));

            CreateHill(
                new Vector3(5.65f, 0.10f, 0.9f),
                new Vector3(2.9f, 1.15f, 2.5f),
                new Color(0.34f, 0.50f, 0.29f));

            CreateHill(
                new Vector3(-0.3f, 0.05f, 3.65f),
                new Vector3(5.6f, 0.75f, 1.7f),
                new Color(0.38f, 0.55f, 0.30f));

            CreateRiverSegment(
                new Vector3(-4.8f, -0.03f, 1.10f),
                new Vector3(-1.2f, -0.03f, 0.82f),
                0.72f);

            CreateRiverSegment(
                new Vector3(-1.2f, -0.03f, 0.82f),
                new Vector3(2.0f, -0.03f, 1.05f),
                0.70f);

            CreateRiverSegment(
                new Vector3(2.0f, -0.03f, 1.05f),
                new Vector3(5.5f, -0.03f, 0.72f),
                0.76f);

            CreateBridge(
                new Vector3(0.10f, 0.31f, 0.60f),
                Quaternion.Euler(0f, 100f, 0f));

            for (var i = 0; i < 6; i++)
            {
                CreateTree(new Vector3(-6.0f + i * 0.85f, 0.20f, -3.20f), 0.78f + i * 0.025f);
            }

            for (var i = 0; i < 5; i++)
            {
                CreateTree(new Vector3(2.4f + i * 0.75f, 0.20f, -3.0f + (i % 2) * 0.22f), 0.72f);
            }

            CreateRockCluster(new Vector3(-5.55f, 0.10f, 0.15f));
            CreateRockCluster(new Vector3(-4.65f, 0.08f, 0.95f));
            CreateRockCluster(new Vector3(4.65f, 0.08f, 3.0f));

            CreateFieldRows(new Vector3(-3.9f, 0.03f, 3.05f));
            CreateFieldRows(new Vector3(2.9f, 0.03f, 3.05f));
        }

        private void CreateRoute(RouteId routeId, Vector3[] waypoints, Color trainColor)
        {
            var root = new GameObject(routeId + " Route");
            CreateTrack(root.transform, waypoints);

            var producer = CreateProducerSite(routeId, waypoints[0], root.transform);
            CreateDestinationSite(routeId, waypoints[waypoints.Length - 1], root.transform);

            var train = CreateTrain(waypoints[0], trainColor, root.transform);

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
                total += Vector3.Distance(waypoints[i - 1], waypoints[i]);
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

        private static Vector3 EvaluatePath(RouteVisual visual, float progress)
        {
            if (visual.TotalDistance <= 0.0001f)
            {
                return visual.Waypoints[0];
            }

            var targetDistance = Mathf.Clamp01(progress) * visual.TotalDistance;

            for (var i = 1; i < visual.Waypoints.Length; i++)
            {
                if (targetDistance > visual.CumulativeDistances[i])
                {
                    continue;
                }

                var segmentStartDistance = visual.CumulativeDistances[i - 1];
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

        private static void CreateTrack(Transform parent, Vector3[] waypoints)
        {
            for (var i = 1; i < waypoints.Length; i++)
            {
                var start = waypoints[i - 1];
                var end = waypoints[i];
                var direction = end - start;
                var length = direction.magnitude;
                var midpoint = (start + end) * 0.5f;
                var rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

                var segment = new GameObject("Track Segment " + i);
                segment.transform.SetParent(parent, true);
                segment.transform.position = midpoint;
                segment.transform.rotation = rotation;

                CreateLocalBlock(
                    "Track Bed",
                    segment.transform,
                    new Vector3(0f, -0.28f, 0f),
                    new Vector3(0.72f, 0.13f, length + 0.12f),
                    new Color(0.28f, 0.23f, 0.18f));

                CreateLocalBlock(
                    "Rail Left",
                    segment.transform,
                    new Vector3(-0.20f, -0.17f, 0f),
                    new Vector3(0.055f, 0.055f, length + 0.08f),
                    new Color(0.24f, 0.25f, 0.25f));

                CreateLocalBlock(
                    "Rail Right",
                    segment.transform,
                    new Vector3(0.20f, -0.17f, 0f),
                    new Vector3(0.055f, 0.055f, length + 0.08f),
                    new Color(0.24f, 0.25f, 0.25f));

                var sleeperCount = Mathf.Max(2, Mathf.FloorToInt(length / 0.55f));

                for (var sleeper = 0; sleeper <= sleeperCount; sleeper++)
                {
                    var t = sleeperCount == 0 ? 0f : sleeper / (float)sleeperCount;
                    var z = Mathf.Lerp(-length * 0.5f, length * 0.5f, t);

                    CreateLocalBlock(
                        "Sleeper",
                        segment.transform,
                        new Vector3(0f, -0.22f, z),
                        new Vector3(0.74f, 0.055f, 0.12f),
                        new Color(0.34f, 0.24f, 0.14f));
                }
            }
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
                    throw new ArgumentOutOfRangeException(nameof(routeId), routeId, null);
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
                    CreateTown(position, parent);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(routeId), routeId, null);
            }
        }

        private static GameObject CreateTimberCamp(Vector3 position, Transform parent)
        {
            var root = CreateBuildingRoot("Timber Camp", position, parent);

            CreateCabin(
                root.transform,
                new Vector3(0f, 0.36f, 0f),
                new Color(0.49f, 0.31f, 0.16f),
                new Color(0.31f, 0.16f, 0.10f));

            for (var i = 0; i < 4; i++)
            {
                CreateCylinder(
                    "Log",
                    position + new Vector3(0.85f, 0.15f + i * 0.11f, -0.45f),
                    new Vector3(0.12f, 0.62f, 0.12f),
                    new Color(0.38f, 0.22f, 0.10f),
                    root.transform,
                    Quaternion.Euler(0f, 0f, 90f));
            }

            return root;
        }

        private static GameObject CreateMine(Vector3 position, Transform parent)
        {
            var root = CreateBuildingRoot("Iron Mine", position, parent);

            CreateBlock(
                "Rock Face",
                position + new Vector3(-0.10f, 0.52f, 0.28f),
                new Vector3(1.55f, 1.15f, 1.25f),
                new Color(0.31f, 0.32f, 0.33f),
                root.transform);

            CreateBlock(
                "Mine Portal",
                position + new Vector3(0.05f, 0.42f, -0.40f),
                new Vector3(0.76f, 0.72f, 0.20f),
                new Color(0.12f, 0.11f, 0.10f),
                root.transform);

            CreateBlock(
                "Portal Beam",
                position + new Vector3(0.05f, 0.85f, -0.50f),
                new Vector3(0.95f, 0.16f, 0.18f),
                new Color(0.39f, 0.23f, 0.12f),
                root.transform);

            return root;
        }

        private static GameObject CreateFarm(Vector3 position, Transform parent)
        {
            var root = CreateBuildingRoot("Wheat Farm", position, parent);

            CreateCabin(
                root.transform,
                new Vector3(0f, 0.38f, 0f),
                new Color(0.68f, 0.25f, 0.16f),
                new Color(0.33f, 0.14f, 0.10f));

            CreateCylinder(
                "Silo",
                position + new Vector3(0.95f, 0.48f, 0.10f),
                new Vector3(0.34f, 0.62f, 0.34f),
                new Color(0.73f, 0.66f, 0.48f),
                root.transform);

            CreateCylinder(
                "Silo Roof",
                position + new Vector3(0.95f, 1.16f, 0.10f),
                new Vector3(0.39f, 0.10f, 0.39f),
                new Color(0.45f, 0.38f, 0.26f),
                root.transform);

            return root;
        }

        private static void CreateSawmill(Vector3 position, Transform parent)
        {
            var root = CreateBuildingRoot("Sawmill", position, parent);

            CreateCabin(
                root.transform,
                new Vector3(0f, 0.40f, 0f),
                new Color(0.62f, 0.40f, 0.20f),
                new Color(0.34f, 0.19f, 0.11f));

            CreateBlock(
                "Lumber Stack",
                position + new Vector3(-0.92f, 0.22f, 0.25f),
                new Vector3(0.82f, 0.42f, 0.85f),
                new Color(0.57f, 0.39f, 0.20f),
                root.transform);
        }

        private static void CreateFoundry(Vector3 position, Transform parent)
        {
            var root = CreateBuildingRoot("Foundry", position, parent);

            CreateBlock(
                "Foundry Hall",
                position + new Vector3(0f, 0.46f, 0f),
                new Vector3(1.65f, 0.92f, 1.25f),
                new Color(0.43f, 0.28f, 0.20f),
                root.transform);

            CreateCylinder(
                "Chimney Left",
                position + new Vector3(-0.48f, 1.26f, 0.15f),
                new Vector3(0.18f, 0.82f, 0.18f),
                new Color(0.25f, 0.22f, 0.20f),
                root.transform);

            CreateCylinder(
                "Chimney Right",
                position + new Vector3(0.36f, 1.08f, -0.16f),
                new Vector3(0.15f, 0.68f, 0.15f),
                new Color(0.25f, 0.22f, 0.20f),
                root.transform);
        }

        private static void CreateTown(Vector3 position, Transform parent)
        {
            var root = CreateBuildingRoot("Frontier Town", position, parent);

            CreateCabin(
                root.transform,
                new Vector3(-0.48f, 0.34f, -0.12f),
                new Color(0.71f, 0.46f, 0.23f),
                new Color(0.42f, 0.17f, 0.10f));

            CreateCabin(
                root.transform,
                new Vector3(0.58f, 0.30f, 0.22f),
                new Color(0.78f, 0.58f, 0.30f),
                new Color(0.39f, 0.18f, 0.12f));

            CreateBlock(
                "Station Platform",
                position + new Vector3(0f, 0.05f, -0.72f),
                new Vector3(2.2f, 0.10f, 0.48f),
                new Color(0.49f, 0.37f, 0.24f),
                root.transform);
        }

        private static GameObject CreateBuildingRoot(
            string name,
            Vector3 position,
            Transform parent)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, true);
            root.transform.position = position;
            return root;
        }

        private static void CreateCabin(
            Transform parent,
            Vector3 localOffset,
            Color wallColor,
            Color roofColor)
        {
            var position = parent.position + localOffset;

            CreateBlock(
                "Building",
                position,
                new Vector3(1.45f, 0.85f, 1.18f),
                wallColor,
                parent);

            var roof = CreateBlock(
                "Roof",
                position + new Vector3(0f, 0.58f, 0f),
                new Vector3(1.62f, 0.26f, 1.38f),
                roofColor,
                parent);

            roof.transform.rotation = Quaternion.Euler(0f, 0f, 7f);
        }

        private static GameObject CreateMilestoneOne(
            RouteId routeId,
            Vector3 position,
            Transform parent)
        {
            if (routeId == RouteId.Grain)
            {
                return CreateCylinder(
                    "Milestone Water Tower",
                    position + new Vector3(-0.82f, 1.15f, 0.55f),
                    new Vector3(0.26f, 0.72f, 0.26f),
                    new Color(0.42f, 0.30f, 0.18f),
                    parent);
            }

            return CreateCylinder(
                "Milestone Chimney",
                position + new Vector3(0.62f, 1.45f, 0.42f),
                new Vector3(0.20f, 0.72f, 0.20f),
                new Color(0.28f, 0.23f, 0.20f),
                parent);
        }

        private static GameObject CreateMilestoneTwo(
            RouteId routeId,
            Vector3 position,
            Transform parent)
        {
            var color = routeId == RouteId.Ore
                ? new Color(0.34f, 0.32f, 0.31f)
                : new Color(0.54f, 0.36f, 0.19f);

            return CreateBlock(
                "Milestone Annex",
                position + new Vector3(-0.90f, 0.36f, 0.48f),
                new Vector3(0.82f, 0.72f, 0.82f),
                color,
                parent);
        }

        private static GameObject CreateTrain(
            Vector3 position,
            Color color,
            Transform parent)
        {
            var root = new GameObject("Train");
            root.transform.SetParent(parent, true);
            root.transform.position = position;

            CreateBlock(
                "Engine",
                position,
                new Vector3(0.62f, 0.50f, 1.15f),
                color,
                root.transform);

            CreateBlock(
                "Cab",
                position + new Vector3(0f, 0.42f, -0.24f),
                new Vector3(0.58f, 0.48f, 0.54f),
                color * 0.82f,
                root.transform);

            CreateCylinder(
                "Stack",
                position + new Vector3(0f, 0.52f, 0.31f),
                new Vector3(0.13f, 0.32f, 0.13f),
                new Color(0.16f, 0.16f, 0.16f),
                root.transform);

            CreateBlock(
                "Cargo Car",
                position + new Vector3(0f, -0.02f, -1.05f),
                new Vector3(0.62f, 0.38f, 0.78f),
                color * 0.72f,
                root.transform);

            CreateWheelPair(root.transform, position + new Vector3(0f, -0.28f, 0.35f));
            CreateWheelPair(root.transform, position + new Vector3(0f, -0.28f, -0.35f));
            CreateWheelPair(root.transform, position + new Vector3(0f, -0.28f, -1.05f));

            return root;
        }

        private static void CreateWheelPair(Transform parent, Vector3 position)
        {
            CreateCylinder(
                "Wheel L",
                position + new Vector3(-0.34f, 0f, 0f),
                new Vector3(0.12f, 0.08f, 0.12f),
                new Color(0.11f, 0.11f, 0.11f),
                parent,
                Quaternion.Euler(0f, 0f, 90f));

            CreateCylinder(
                "Wheel R",
                position + new Vector3(0.34f, 0f, 0f),
                new Vector3(0.12f, 0.08f, 0.12f),
                new Color(0.11f, 0.11f, 0.11f),
                parent,
                Quaternion.Euler(0f, 0f, 90f));
        }

        private static void CreateHill(Vector3 position, Vector3 scale, Color color)
        {
            CreateSphere("Hill", position, scale, color);
        }

        private static void CreateRiverSegment(Vector3 start, Vector3 end, float width)
        {
            var direction = end - start;
            var midpoint = (start + end) * 0.5f;
            var rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

            var segment = CreateBlock(
                "River",
                midpoint,
                new Vector3(width, 0.07f, direction.magnitude + 0.18f),
                new Color(0.24f, 0.52f, 0.68f));

            segment.transform.rotation = rotation;
        }

        private static void CreateBridge(Vector3 position, Quaternion rotation)
        {
            var bridge = new GameObject("Stone Bridge");
            bridge.transform.position = position;
            bridge.transform.rotation = rotation;

            CreateLocalBlock(
                "Bridge Deck",
                bridge.transform,
                Vector3.zero,
                new Vector3(1.10f, 0.18f, 1.35f),
                new Color(0.47f, 0.42f, 0.34f));

            CreateLocalBlock(
                "Bridge Wall L",
                bridge.transform,
                new Vector3(-0.50f, 0.18f, 0f),
                new Vector3(0.12f, 0.32f, 1.35f),
                new Color(0.40f, 0.37f, 0.31f));

            CreateLocalBlock(
                "Bridge Wall R",
                bridge.transform,
                new Vector3(0.50f, 0.18f, 0f),
                new Vector3(0.12f, 0.32f, 1.35f),
                new Color(0.40f, 0.37f, 0.31f));
        }

        private static void CreateFieldRows(Vector3 origin)
        {
            for (var row = 0; row < 5; row++)
            {
                CreateBlock(
                    "Crop Row",
                    origin + new Vector3(0f, 0.01f, row * 0.22f),
                    new Vector3(2.2f, 0.05f, 0.10f),
                    new Color(0.72f, 0.58f, 0.23f));
            }
        }

        private static void CreateTree(Vector3 position, float scale)
        {
            CreateCylinder(
                "Tree Trunk",
                position,
                new Vector3(0.12f * scale, 0.46f * scale, 0.12f * scale),
                new Color(0.34f, 0.21f, 0.11f));

            CreateSphere(
                "Tree Crown",
                position + new Vector3(0f, 0.52f * scale, 0f),
                new Vector3(0.58f * scale, 0.72f * scale, 0.58f * scale),
                new Color(0.18f, 0.39f, 0.18f));
        }

        private static void CreateRockCluster(Vector3 position)
        {
            CreateRock(position, 0.58f);
            CreateRock(position + new Vector3(0.48f, 0.03f, 0.18f), 0.40f);
            CreateRock(position + new Vector3(-0.34f, 0.02f, 0.24f), 0.32f);
        }

        private static void CreateRock(Vector3 position, float size)
        {
            var rock = CreateSphere(
                "Rock",
                position,
                new Vector3(size, size * 0.60f, size * 0.82f),
                new Color(0.40f, 0.41f, 0.40f));
            rock.transform.rotation = Quaternion.Euler(0f, 28f, 8f);
        }

        private static GameObject CreateLocalBlock(
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Color color)
        {
            var primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
            primitive.name = name;
            primitive.transform.SetParent(parent, false);
            primitive.transform.localPosition = localPosition;
            primitive.transform.localScale = localScale;
            ApplyColorAndStripCollider(primitive, color);
            return primitive;
        }

        private static GameObject CreateBlock(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null)
        {
            return CreatePrimitive(
                PrimitiveType.Cube,
                name,
                position,
                scale,
                color,
                parent,
                Quaternion.identity);
        }

        private static GameObject CreateSphere(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null)
        {
            return CreatePrimitive(
                PrimitiveType.Sphere,
                name,
                position,
                scale,
                color,
                parent,
                Quaternion.identity);
        }

        private static GameObject CreateCylinder(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null,
            Quaternion rotation = default(Quaternion))
        {
            if (rotation == default(Quaternion))
            {
                rotation = Quaternion.identity;
            }

            return CreatePrimitive(
                PrimitiveType.Cylinder,
                name,
                position,
                scale,
                color,
                parent,
                rotation);
        }

        private static GameObject CreatePrimitive(
            PrimitiveType type,
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent,
            Quaternion rotation)
        {
            var primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, true);
            primitive.transform.position = position;
            primitive.transform.rotation = rotation;
            primitive.transform.localScale = scale;
            ApplyColorAndStripCollider(primitive, color);
            return primitive;
        }

        private static void ApplyColorAndStripCollider(GameObject primitive, Color color)
        {
            var renderer = primitive.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }

            var collider = primitive.GetComponent<Collider>();
            if (collider != null)
            {
                UnityEngine.Object.Destroy(collider);
            }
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
            camera.orthographicSize = 5.7f;
            camera.transform.position = new Vector3(0f, 10.4f, -11.8f);
            camera.transform.LookAt(new Vector3(0f, 0.15f, 0.05f));
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.76f, 0.82f, 0.82f);

            RenderSettings.ambientLight = new Color(0.50f, 0.48f, 0.42f);

            var light = UnityEngine.Object.FindAnyObjectByType<Light>();
            if (light == null)
            {
                var lightObject = new GameObject("Directional Light");
                light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
            }

            light.intensity = 1.18f;
            light.color = new Color(1f, 0.91f, 0.76f);
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }
    }
}
