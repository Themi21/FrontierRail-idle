using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FrontierRail.Runtime.Art
{
    internal static class StylizedMeshFactory
    {
        private static readonly Dictionary<int, Material> MaterialsByColor =
            new Dictionary<int, Material>();

        public static GameObject GableRoof(
            string name,
            Vector3 position,
            float width,
            float length,
            float roofHeight,
            Color color,
            Transform parent = null)
        {
            var halfWidth = width * 0.5f;
            var halfLength = length * 0.5f;

            var frontLeft = new Vector3(-halfWidth, 0f, -halfLength);
            var frontRight = new Vector3(halfWidth, 0f, -halfLength);
            var frontRidge = new Vector3(0f, roofHeight, -halfLength);
            var backLeft = new Vector3(-halfWidth, 0f, halfLength);
            var backRight = new Vector3(halfWidth, 0f, halfLength);
            var backRidge = new Vector3(0f, roofHeight, halfLength);

            var vertices = new List<Vector3>();
            var triangles = new List<int>();

            AddQuad(vertices, triangles, frontLeft, backLeft, backRidge, frontRidge);
            AddQuad(vertices, triangles, frontRidge, backRidge, backRight, frontRight);
            AddTriangle(vertices, triangles, frontLeft, frontRidge, frontRight);
            AddTriangle(vertices, triangles, backRight, backRidge, backLeft);

            return CreateMeshObject(name, position, vertices, triangles, color, parent);
        }

        public static GameObject Cone(
            string name,
            Vector3 position,
            float radius,
            float height,
            int segments,
            Color color,
            Transform parent = null)
        {
            segments = Mathf.Max(3, segments);

            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var apex = new Vector3(0f, height, 0f);

            for (var i = 0; i < segments; i++)
            {
                var next = (i + 1) % segments;
                var a = RingPoint(radius, i, segments);
                var b = RingPoint(radius, next, segments);

                AddTriangle(vertices, triangles, a, apex, b);
                AddTriangle(vertices, triangles, Vector3.zero, b, a);
            }

            return CreateMeshObject(name, position, vertices, triangles, color, parent);
        }

        public static GameObject LowPolyPlateau(
            string name,
            Vector3 position,
            float width,
            float depth,
            int cellsX,
            int cellsZ,
            float variation,
            Color color,
            Transform parent = null)
        {
            cellsX = Mathf.Max(2, cellsX);
            cellsZ = Mathf.Max(2, cellsZ);

            var vertices = new List<Vector3>();
            var triangles = new List<int>();

            for (var z = 0; z < cellsZ; z++)
            {
                for (var x = 0; x < cellsX; x++)
                {
                    var x0 = Mathf.Lerp(-width * 0.5f, width * 0.5f, x / (float)cellsX);
                    var x1 = Mathf.Lerp(-width * 0.5f, width * 0.5f, (x + 1) / (float)cellsX);
                    var z0 = Mathf.Lerp(-depth * 0.5f, depth * 0.5f, z / (float)cellsZ);
                    var z1 = Mathf.Lerp(-depth * 0.5f, depth * 0.5f, (z + 1) / (float)cellsZ);

                    var p00 = new Vector3(x0, HeightAt(x0, z0, variation), z0);
                    var p10 = new Vector3(x1, HeightAt(x1, z0, variation), z0);
                    var p01 = new Vector3(x0, HeightAt(x0, z1, variation), z1);
                    var p11 = new Vector3(x1, HeightAt(x1, z1, variation), z1);

                    if ((x + z) % 2 == 0)
                    {
                        AddTriangle(vertices, triangles, p00, p01, p11);
                        AddTriangle(vertices, triangles, p00, p11, p10);
                    }
                    else
                    {
                        AddTriangle(vertices, triangles, p00, p01, p10);
                        AddTriangle(vertices, triangles, p10, p01, p11);
                    }
                }
            }

            return CreateMeshObject(name, position, vertices, triangles, color, parent);
        }

        public static GameObject DioramaBase(
            string name,
            Vector3 position,
            float width,
            float depth,
            float height,
            Color topColor,
            Color sideColor,
            Transform parent = null)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, true);
            root.transform.position = position;

            var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = "Ground Rim";
            top.transform.SetParent(root.transform, false);
            top.transform.localPosition = new Vector3(0f, 0f, 0f);
            top.transform.localScale = new Vector3(width, 0.18f, depth);
            Apply(top, topColor);

            var baseBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseBlock.name = "Diorama Soil";
            baseBlock.transform.SetParent(root.transform, false);
            baseBlock.transform.localPosition = new Vector3(0f, -height * 0.5f - 0.09f, 0f);
            baseBlock.transform.localScale = new Vector3(width * 0.985f, height, depth * 0.985f);
            Apply(baseBlock, sideColor);

            return root;
        }

        private static float HeightAt(float x, float z, float variation)
        {
            var wave =
                Mathf.Sin(x * 0.72f + z * 0.23f) * 0.48f +
                Mathf.Cos(z * 0.83f - x * 0.19f) * 0.34f +
                Mathf.Sin((x + z) * 0.41f) * 0.18f;

            var edgeFade = Mathf.Clamp01(1f - Mathf.Max(Mathf.Abs(x) / 7.5f, Mathf.Abs(z) / 4.8f));
            return wave * variation * edgeFade;
        }

        private static Vector3 RingPoint(float radius, int index, int segments)
        {
            var angle = index / (float)segments * Mathf.PI * 2f;
            return new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius);
        }

        private static GameObject CreateMeshObject(
            string name,
            Vector3 position,
            List<Vector3> vertices,
            List<int> triangles,
            Color color,
            Transform parent)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, true);
            gameObject.transform.position = position;

            var mesh = new Mesh
            {
                name = name + " Mesh",
                indexFormat = vertices.Count > 65535
                    ? IndexFormat.UInt32
                    : IndexFormat.UInt16
            };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0, true);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var filter = gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;

            var renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = MaterialFor(color);

            return gameObject;
        }

        private static void AddTriangle(
            ICollection<Vector3> vertices,
            ICollection<int> triangles,
            Vector3 a,
            Vector3 b,
            Vector3 c)
        {
            var baseIndex = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            triangles.Add(baseIndex);
            triangles.Add(baseIndex + 1);
            triangles.Add(baseIndex + 2);
        }

        private static void AddQuad(
            ICollection<Vector3> vertices,
            ICollection<int> triangles,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector3 d)
        {
            var baseIndex = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);
            triangles.Add(baseIndex);
            triangles.Add(baseIndex + 1);
            triangles.Add(baseIndex + 2);
            triangles.Add(baseIndex);
            triangles.Add(baseIndex + 2);
            triangles.Add(baseIndex + 3);
        }

        private static Material MaterialFor(Color color)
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
                name = "FR Mesh " + ColorUtility.ToHtmlStringRGBA(color),
                color = color,
                enableInstancing = true
            };

            MaterialsByColor.Add(key, material);
            return material;
        }

        private static void Apply(GameObject primitive, Color color)
        {
            var renderer = primitive.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = MaterialFor(color);
            }

            var collider = primitive.GetComponent<Collider>();
            if (collider != null)
            {
                Object.Destroy(collider);
            }
        }
    }
}
