using System.Collections.Generic;
using UnityEngine;

namespace FrontierRail.Runtime.Art
{
    internal static class ProceduralArtFactory
    {
        private static readonly Dictionary<int, Material> MaterialsByColor =
            new Dictionary<int, Material>();

        public static GameObject Root(string name, Vector3 position, Transform parent = null)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, true);
            root.transform.position = position;
            return root;
        }

        public static GameObject Block(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null,
            Quaternion? rotation = null)
        {
            return Primitive(
                PrimitiveType.Cube,
                name,
                position,
                scale,
                color,
                parent,
                rotation ?? Quaternion.identity);
        }

        public static GameObject Sphere(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null)
        {
            return Primitive(
                PrimitiveType.Sphere,
                name,
                position,
                scale,
                color,
                parent,
                Quaternion.identity);
        }

        public static GameObject Cylinder(
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null,
            Quaternion? rotation = null)
        {
            return Primitive(
                PrimitiveType.Cylinder,
                name,
                position,
                scale,
                color,
                parent,
                rotation ?? Quaternion.identity);
        }

        public static GameObject GableBuilding(
            string name,
            Vector3 position,
            Vector3 bodyScale,
            Color wallColor,
            Color roofColor,
            Transform parent = null,
            bool addWindows = true)
        {
            var root = Root(name, position, parent);

            Block(
                "Body",
                position + new Vector3(0f, bodyScale.y * 0.5f, 0f),
                bodyScale,
                wallColor,
                root.transform);

            var roofY = position.y + bodyScale.y + 0.18f;
            var halfRoofWidth = bodyScale.x * 0.58f;
            var roofLength = bodyScale.z * 1.12f;

            Block(
                "Roof Left",
                new Vector3(position.x - bodyScale.x * 0.25f, roofY, position.z),
                new Vector3(halfRoofWidth, 0.16f, roofLength),
                roofColor,
                root.transform,
                Quaternion.Euler(0f, 0f, 26f));

            Block(
                "Roof Right",
                new Vector3(position.x + bodyScale.x * 0.25f, roofY, position.z),
                new Vector3(halfRoofWidth, 0.16f, roofLength),
                roofColor,
                root.transform,
                Quaternion.Euler(0f, 0f, -26f));

            Block(
                "Door",
                position + new Vector3(0f, 0.36f, -bodyScale.z * 0.51f),
                new Vector3(bodyScale.x * 0.22f, bodyScale.y * 0.52f, 0.06f),
                FrontierValleyArtPalette.TimberDark,
                root.transform);

            if (addWindows)
            {
                Block(
                    "Window Left",
                    position + new Vector3(-bodyScale.x * 0.28f, bodyScale.y * 0.60f, -bodyScale.z * 0.52f),
                    new Vector3(bodyScale.x * 0.20f, bodyScale.y * 0.24f, 0.05f),
                    FrontierValleyArtPalette.Window,
                    root.transform);

                Block(
                    "Window Right",
                    position + new Vector3(bodyScale.x * 0.28f, bodyScale.y * 0.60f, -bodyScale.z * 0.52f),
                    new Vector3(bodyScale.x * 0.20f, bodyScale.y * 0.24f, 0.05f),
                    FrontierValleyArtPalette.Window,
                    root.transform);
            }

            return root;
        }

        public static GameObject FlatRoofBuilding(
            string name,
            Vector3 position,
            Vector3 bodyScale,
            Color wallColor,
            Color roofColor,
            Transform parent = null)
        {
            var root = Root(name, position, parent);

            Block(
                "Body",
                position + new Vector3(0f, bodyScale.y * 0.5f, 0f),
                bodyScale,
                wallColor,
                root.transform);

            Block(
                "Roof",
                position + new Vector3(0f, bodyScale.y + 0.08f, 0f),
                new Vector3(bodyScale.x * 1.07f, 0.16f, bodyScale.z * 1.07f),
                roofColor,
                root.transform);

            return root;
        }

        public static GameObject SteamLocomotive(
            string name,
            Vector3 position,
            Color engineColor,
            Transform parent)
        {
            var root = Root(name, position, parent);

            Cylinder(
                "Boiler",
                position + new Vector3(0f, 0.18f, 0.18f),
                new Vector3(0.27f, 0.58f, 0.27f),
                engineColor,
                root.transform,
                Quaternion.Euler(90f, 0f, 0f));

            Block(
                "Frame",
                position + new Vector3(0f, -0.10f, 0.12f),
                new Vector3(0.66f, 0.16f, 1.30f),
                FrontierValleyArtPalette.Iron,
                root.transform);

            Block(
                "Cab",
                position + new Vector3(0f, 0.42f, -0.43f),
                new Vector3(0.62f, 0.72f, 0.50f),
                engineColor * 0.85f,
                root.transform);

            Block(
                "Cab Window",
                position + new Vector3(0f, 0.52f, -0.695f),
                new Vector3(0.30f, 0.25f, 0.04f),
                FrontierValleyArtPalette.Window,
                root.transform);

            Cylinder(
                "Stack",
                position + new Vector3(0f, 0.64f, 0.45f),
                new Vector3(0.13f, 0.32f, 0.13f),
                FrontierValleyArtPalette.Iron,
                root.transform);

            Cylinder(
                "Dome",
                position + new Vector3(0f, 0.48f, 0.05f),
                new Vector3(0.12f, 0.17f, 0.12f),
                FrontierValleyArtPalette.Iron,
                root.transform);

            Block(
                "Cowcatcher",
                position + new Vector3(0f, -0.04f, 0.82f),
                new Vector3(0.82f, 0.18f, 0.28f),
                FrontierValleyArtPalette.TimberDark,
                root.transform,
                Quaternion.Euler(-12f, 0f, 0f));

            AddWheelPair(root.transform, position + new Vector3(0f, -0.30f, 0.37f), 0.23f);
            AddWheelPair(root.transform, position + new Vector3(0f, -0.30f, -0.20f), 0.25f);
            AddWheelPair(root.transform, position + new Vector3(0f, -0.30f, -0.50f), 0.18f);

            return root;
        }

        public static GameObject FreightCar(
            string name,
            Vector3 position,
            Color color,
            Transform parent)
        {
            var root = Root(name, position, parent);

            Block(
                "Car Bed",
                position,
                new Vector3(0.66f, 0.16f, 0.92f),
                FrontierValleyArtPalette.Iron,
                root.transform);

            Block(
                "Cargo Body",
                position + new Vector3(0f, 0.28f, 0f),
                new Vector3(0.62f, 0.52f, 0.82f),
                color,
                root.transform);

            AddWheelPair(root.transform, position + new Vector3(0f, -0.22f, 0.26f), 0.16f);
            AddWheelPair(root.transform, position + new Vector3(0f, -0.22f, -0.26f), 0.16f);

            return root;
        }

        public static void Tree(
            Vector3 position,
            float scale,
            Transform parent = null,
            bool pine = false)
        {
            Cylinder(
                "Tree Trunk",
                position + new Vector3(0f, 0.33f * scale, 0f),
                new Vector3(0.10f * scale, 0.34f * scale, 0.10f * scale),
                FrontierValleyArtPalette.TimberDark,
                parent);

            if (pine)
            {
                Sphere(
                    "Pine Crown Lower",
                    position + new Vector3(0f, 0.78f * scale, 0f),
                    new Vector3(0.54f, 0.70f, 0.54f) * scale,
                    FrontierValleyArtPalette.Forest,
                    parent);

                Sphere(
                    "Pine Crown Upper",
                    position + new Vector3(0f, 1.12f * scale, 0f),
                    new Vector3(0.38f, 0.52f, 0.38f) * scale,
                    FrontierValleyArtPalette.ForestLight,
                    parent);
            }
            else
            {
                Sphere(
                    "Tree Crown",
                    position + new Vector3(0f, 0.83f * scale, 0f),
                    new Vector3(0.60f, 0.72f, 0.60f) * scale,
                    FrontierValleyArtPalette.Forest,
                    parent);

                Sphere(
                    "Tree Crown Highlight",
                    position + new Vector3(-0.12f, 1.05f * scale, -0.06f),
                    new Vector3(0.34f, 0.38f, 0.34f) * scale,
                    FrontierValleyArtPalette.ForestLight,
                    parent);
            }
        }

        public static void RockCluster(Vector3 position, Transform parent = null, float scale = 1f)
        {
            Sphere(
                "Rock",
                position,
                new Vector3(0.62f, 0.36f, 0.50f) * scale,
                FrontierValleyArtPalette.Stone,
                parent);

            Sphere(
                "Rock",
                position + new Vector3(0.42f, 0.03f, 0.16f) * scale,
                new Vector3(0.40f, 0.27f, 0.34f) * scale,
                FrontierValleyArtPalette.StoneDark,
                parent);

            Sphere(
                "Rock",
                position + new Vector3(-0.30f, 0.02f, 0.22f) * scale,
                new Vector3(0.30f, 0.22f, 0.28f) * scale,
                FrontierValleyArtPalette.Stone,
                parent);
        }

        public static void FenceLine(
            Vector3 start,
            Vector3 end,
            int posts,
            Transform parent = null)
        {
            posts = Mathf.Max(2, posts);

            for (var i = 0; i < posts; i++)
            {
                var t = i / (float)(posts - 1);
                var point = Vector3.Lerp(start, end, t);

                Block(
                    "Fence Post",
                    point + new Vector3(0f, 0.28f, 0f),
                    new Vector3(0.09f, 0.56f, 0.09f),
                    FrontierValleyArtPalette.TimberDark,
                    parent);
            }

            CreateLineBeam("Fence Rail A", start, end, 0.23f, 0.065f, FrontierValleyArtPalette.Timber, parent);
            CreateLineBeam("Fence Rail B", start, end, 0.42f, 0.055f, FrontierValleyArtPalette.Timber, parent);
        }

        public static void RoadSegment(
            Vector3 start,
            Vector3 end,
            float width,
            Transform parent = null)
        {
            var direction = end - start;
            var midpoint = (start + end) * 0.5f;
            var rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

            Block(
                "Road",
                midpoint + new Vector3(0f, 0.01f, 0f),
                new Vector3(width, 0.045f, direction.magnitude + 0.15f),
                FrontierValleyArtPalette.Road,
                parent,
                rotation);
        }

        public static void TrackSegment(
            Vector3 start,
            Vector3 end,
            Transform parent)
        {
            var direction = end - start;
            var length = direction.magnitude;
            var midpoint = (start + end) * 0.5f;
            var rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

            var segment = Root("Track Segment", midpoint, parent);
            segment.transform.rotation = rotation;

            LocalBlock(
                "Ballast",
                segment.transform,
                new Vector3(0f, -0.27f, 0f),
                new Vector3(0.82f, 0.12f, length + 0.12f),
                FrontierValleyArtPalette.Ballast);

            LocalBlock(
                "Rail Left",
                segment.transform,
                new Vector3(-0.20f, -0.15f, 0f),
                new Vector3(0.055f, 0.055f, length + 0.06f),
                FrontierValleyArtPalette.Rail);

            LocalBlock(
                "Rail Right",
                segment.transform,
                new Vector3(0.20f, -0.15f, 0f),
                new Vector3(0.055f, 0.055f, length + 0.06f),
                FrontierValleyArtPalette.Rail);

            var sleeperCount = Mathf.Max(2, Mathf.FloorToInt(length / 0.45f));

            for (var sleeper = 0; sleeper <= sleeperCount; sleeper++)
            {
                var t = sleeperCount == 0 ? 0f : sleeper / (float)sleeperCount;
                var z = Mathf.Lerp(-length * 0.5f, length * 0.5f, t);

                LocalBlock(
                    "Sleeper",
                    segment.transform,
                    new Vector3(0f, -0.20f, z),
                    new Vector3(0.72f, 0.055f, 0.10f),
                    FrontierValleyArtPalette.Sleeper);
            }
        }

        public static void TelegraphLine(
            Vector3 start,
            Vector3 end,
            int poles,
            Transform parent = null)
        {
            poles = Mathf.Max(2, poles);

            for (var i = 0; i < poles; i++)
            {
                var t = i / (float)(poles - 1);
                var point = Vector3.Lerp(start, end, t);

                Block(
                    "Telegraph Pole",
                    point + new Vector3(0f, 0.55f, 0f),
                    new Vector3(0.08f, 1.10f, 0.08f),
                    FrontierValleyArtPalette.TimberDark,
                    parent);

                Block(
                    "Telegraph Crossbar",
                    point + new Vector3(0f, 1.04f, 0f),
                    new Vector3(0.52f, 0.07f, 0.07f),
                    FrontierValleyArtPalette.Timber,
                    parent);
            }
        }

        private static void AddWheelPair(
            Transform parent,
            Vector3 position,
            float radius)
        {
            var wheelScale = new Vector3(radius, 0.06f, radius);

            Cylinder(
                "Wheel Left",
                position + new Vector3(-0.35f, 0f, 0f),
                wheelScale,
                new Color(0.08f, 0.08f, 0.08f),
                parent,
                Quaternion.Euler(0f, 0f, 90f));

            Cylinder(
                "Wheel Right",
                position + new Vector3(0.35f, 0f, 0f),
                wheelScale,
                new Color(0.08f, 0.08f, 0.08f),
                parent,
                Quaternion.Euler(0f, 0f, 90f));
        }

        private static void CreateLineBeam(
            string name,
            Vector3 start,
            Vector3 end,
            float yOffset,
            float thickness,
            Color color,
            Transform parent)
        {
            var raisedStart = start + new Vector3(0f, yOffset, 0f);
            var raisedEnd = end + new Vector3(0f, yOffset, 0f);
            var direction = raisedEnd - raisedStart;
            var midpoint = (raisedStart + raisedEnd) * 0.5f;
            var rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

            Block(
                name,
                midpoint,
                new Vector3(thickness, thickness, direction.magnitude),
                color,
                parent,
                rotation);
        }

        private static GameObject LocalBlock(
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
            FinishPrimitive(primitive, color);
            return primitive;
        }

        private static GameObject Primitive(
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
            FinishPrimitive(primitive, color);
            return primitive;
        }

        private static void FinishPrimitive(GameObject primitive, Color color)
        {
            var renderer = primitive.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = GetSharedMaterial(color);
            }

            var collider = primitive.GetComponent<Collider>();
            if (collider != null)
            {
                Object.Destroy(collider);
            }
        }

        private static Material GetSharedMaterial(Color color)
        {
            var color32 = (Color32)color;
            var key =
                (color32.r << 24) |
                (color32.g << 16) |
                (color32.b << 8) |
                color32.a;

            if (MaterialsByColor.TryGetValue(key, out var material))
            {
                return material;
            }

            var shader =
                Shader.Find("Universal Render Pipeline/Lit") ??
                Shader.Find("Standard");

            material = new Material(shader)
            {
                name = "FR Procedural " + ColorUtility.ToHtmlStringRGBA(color),
                color = color,
                enableInstancing = true
            };

            MaterialsByColor.Add(key, material);
            return material;
        }
    }
}
