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
            public Vector3 Start;
            public Vector3 End;
        }

        private readonly Dictionary<RouteId, RouteVisual> _routes =
            new Dictionary<RouteId, RouteVisual>();

        public void Build()
        {
            CreateEnvironment();

            CreateRoute(
                RouteId.Timber,
                z: -2.3f,
                producerColor: new Color(0.42f, 0.28f, 0.15f),
                destinationColor: new Color(0.66f, 0.45f, 0.23f),
                trainColor: new Color(0.16f, 0.39f, 0.22f));

            CreateRoute(
                RouteId.Ore,
                z: 0f,
                producerColor: new Color(0.31f, 0.31f, 0.35f),
                destinationColor: new Color(0.48f, 0.30f, 0.20f),
                trainColor: new Color(0.18f, 0.31f, 0.52f));

            CreateRoute(
                RouteId.Grain,
                z: 2.3f,
                producerColor: new Color(0.78f, 0.61f, 0.24f),
                destinationColor: new Color(0.70f, 0.40f, 0.20f),
                trainColor: new Color(0.58f, 0.16f, 0.12f));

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

                var progress = (float)simulation.GetDeliveryProgress01(routeConfig.Id);
                visual.Train.position = Vector3.Lerp(visual.Start, visual.End, progress);

                var producerScale = 1f + Mathf.Min(state.ProducerLevel - 1, 12) * 0.035f;
                visual.Producer.localScale =
                    new Vector3(producerScale, producerScale, producerScale);

                var trainLengthScale = 1f + Mathf.Min(state.TrainLevel - 1, 8) * 0.12f;
                visual.Train.localScale = new Vector3(trainLengthScale, 1f, 1f);

                visual.MilestoneOne.SetActive(state.ProducerLevel >= 5);
                visual.MilestoneTwo.SetActive(state.ProducerLevel >= 10);
            }
        }

        private void CreateEnvironment()
        {
            CreateBlock(
                "Valley Ground",
                new Vector3(0f, -0.25f, 0f),
                new Vector3(14f, 0.4f, 8f),
                new Color(0.39f, 0.57f, 0.29f));

            CreateBlock(
                "River",
                new Vector3(0f, -0.01f, 3.15f),
                new Vector3(14f, 0.08f, 0.8f),
                new Color(0.26f, 0.55f, 0.72f));

            for (var i = 0; i < 7; i++)
            {
                CreateTree(new Vector3(-6f + i * 2f, 0.35f, -3.15f));
            }

            CreateRock(new Vector3(-5.7f, 0.25f, 1.0f), 0.7f);
            CreateRock(new Vector3(5.8f, 0.22f, -0.7f), 0.55f);
            CreateRock(new Vector3(4.6f, 0.18f, 3.0f), 0.45f);
        }

        private void CreateRoute(
            RouteId routeId,
            float z,
            Color producerColor,
            Color destinationColor,
            Color trainColor)
        {
            var root = new GameObject(routeId + " Route");
            var start = new Vector3(-4.8f, 0.5f, z);
            var end = new Vector3(4.8f, 0.5f, z);

            CreateBlock(
                "Track Bed",
                new Vector3(0f, 0.12f, z),
                new Vector3(10.8f, 0.16f, 0.62f),
                new Color(0.25f, 0.22f, 0.19f),
                root.transform);

            CreateBlock(
                "Rail A",
                new Vector3(0f, 0.25f, z - 0.18f),
                new Vector3(10.4f, 0.06f, 0.07f),
                new Color(0.25f, 0.27f, 0.29f),
                root.transform);

            CreateBlock(
                "Rail B",
                new Vector3(0f, 0.25f, z + 0.18f),
                new Vector3(10.4f, 0.06f, 0.07f),
                new Color(0.25f, 0.27f, 0.29f),
                root.transform);

            var producer = CreateBuilding(
                "Producer",
                start + new Vector3(0f, 0.65f, 0f),
                producerColor,
                root.transform);

            CreateBuilding(
                "Destination",
                end + new Vector3(0f, 0.65f, 0f),
                destinationColor,
                root.transform);

            var train = CreateTrain(start, trainColor, root.transform);

            var milestoneOne = CreateCylinder(
                "Milestone Chimney",
                start + new Vector3(0.52f, 1.65f, 0.35f),
                new Vector3(0.24f, 0.75f, 0.24f),
                new Color(0.30f, 0.24f, 0.20f),
                root.transform);
            milestoneOne.SetActive(false);

            var milestoneTwo = CreateBlock(
                "Milestone Annex",
                start + new Vector3(-0.75f, 0.45f, 0.25f),
                new Vector3(0.8f, 0.8f, 0.9f),
                producerColor * 0.9f,
                root.transform);
            milestoneTwo.SetActive(false);

            _routes.Add(routeId, new RouteVisual
            {
                Root = root,
                Train = train.transform,
                Producer = producer.transform,
                MilestoneOne = milestoneOne,
                MilestoneTwo = milestoneTwo,
                Start = start,
                End = end
            });
        }

        private static GameObject CreateBuilding(
            string name,
            Vector3 position,
            Color color,
            Transform parent)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, true);
            root.transform.position = position;

            CreateBlock(
                "Body",
                position,
                new Vector3(1.45f, 1.15f, 1.25f),
                color,
                root.transform);

            var roof = CreateBlock(
                "Roof",
                position + new Vector3(0f, 0.72f, 0f),
                new Vector3(1.65f, 0.28f, 1.45f),
                color * 0.72f,
                root.transform);
            roof.transform.rotation = Quaternion.Euler(0f, 0f, 6f);

            return root;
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
                new Vector3(1.15f, 0.55f, 0.62f),
                color,
                root.transform);

            CreateBlock(
                "Cab",
                position + new Vector3(-0.28f, 0.45f, 0f),
                new Vector3(0.52f, 0.48f, 0.58f),
                color * 0.82f,
                root.transform);

            CreateCylinder(
                "Stack",
                position + new Vector3(0.30f, 0.52f, 0f),
                new Vector3(0.16f, 0.36f, 0.16f),
                new Color(0.18f, 0.18f, 0.18f),
                root.transform);

            return root;
        }

        private static void CreateTree(Vector3 position)
        {
            CreateCylinder(
                "Tree Trunk",
                position,
                new Vector3(0.16f, 0.65f, 0.16f),
                new Color(0.35f, 0.22f, 0.12f));

            CreateSphere(
                "Tree Crown",
                position + new Vector3(0f, 0.65f, 0f),
                new Vector3(0.75f, 0.9f, 0.75f),
                new Color(0.20f, 0.42f, 0.20f));
        }

        private static void CreateRock(Vector3 position, float size)
        {
            var rock = CreateSphere(
                "Rock",
                position,
                new Vector3(size, size * 0.65f, size),
                new Color(0.42f, 0.43f, 0.42f));
            rock.transform.rotation = Quaternion.Euler(0f, 28f, 8f);
        }

        private static GameObject CreateBlock(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null)
        {
            return CreatePrimitive(PrimitiveType.Cube, name, position, scale, color, parent);
        }

        private static GameObject CreateSphere(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null)
        {
            return CreatePrimitive(PrimitiveType.Sphere, name, position, scale, color, parent);
        }

        private static GameObject CreateCylinder(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null)
        {
            return CreatePrimitive(PrimitiveType.Cylinder, name, position, scale, color, parent);
        }

        private static GameObject CreatePrimitive(
            PrimitiveType type,
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent)
        {
            var primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, true);
            primitive.transform.position = position;
            primitive.transform.localScale = scale;

            var renderer = primitive.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }

            return primitive;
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

            camera.transform.position = new Vector3(0f, 10.5f, -12.5f);
            camera.transform.LookAt(new Vector3(0f, 0.4f, 0.2f));
            camera.fieldOfView = 44f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.73f, 0.78f, 0.78f);

            var light = Object.FindAnyObjectByType<Light>();
            if (light == null)
            {
                var lightObject = new GameObject("Directional Light");
                light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
            }

            light.intensity = 1.15f;
            light.color = new Color(1f, 0.93f, 0.80f);
            light.transform.rotation = Quaternion.Euler(48f, -34f, 0f);
        }
    }
}
