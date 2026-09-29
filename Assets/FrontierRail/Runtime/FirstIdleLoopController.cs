using FrontierRail.Domain;
using UnityEngine;

namespace FrontierRail.Runtime
{
    internal sealed class FirstIdleLoopController : MonoBehaviour
    {
        private static readonly Vector3 MinePosition = new Vector3(-4f, 0.9f, 0f);
        private static readonly Vector3 TownPosition = new Vector3(4f, 0.9f, 0f);

        private FirstIdleLoopSimulation _simulation;
        private Transform _train;
        private GUIStyle _titleStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _buttonStyle;

        private void Awake()
        {
            _simulation = new FirstIdleLoopSimulation(FirstIdleLoopConfig.CreateDefault());

            BuildPrototypeWorld();
            ConfigureCamera();
        }

        private void Update()
        {
            _simulation.Advance(Time.unscaledDeltaTime);

            if (_train != null)
            {
                var progress = (float)_simulation.DeliveryProgress01;
                _train.position = Vector3.Lerp(MinePosition, TownPosition, progress);
            }
        }

        private void OnGUI()
        {
            EnsureStyles();

            var width = Mathf.Min(440f, Screen.width - 32f);
            var area = new Rect(16f, 16f, width, 260f);

            GUI.Box(area, GUIContent.none);

            GUILayout.BeginArea(new Rect(area.x + 16f, area.y + 12f, area.width - 32f, area.height - 24f));
            GUILayout.Label("FRONTIER RAIL IDLE — FRI-1", _titleStyle);
            GUILayout.Space(6f);

            GUILayout.Label($"Coins: {_simulation.State.Coins:0}", _labelStyle);
            GUILayout.Label($"Mine level: {_simulation.State.ProducerLevel}", _labelStyle);
            GUILayout.Label($"Production: {_simulation.ProductionPerSecond:0.0} ore/sec", _labelStyle);
            GUILayout.Label($"Waiting cargo: {_simulation.State.StoredCargo:0.0}", _labelStyle);
            GUILayout.Label(
                $"Next delivery: {_simulation.State.SecondsUntilDelivery:0.0}s  •  Last: {_simulation.State.LastDeliveryCargo:0.0} ore",
                _labelStyle);
            GUILayout.Label(
                $"Train capacity: {_simulation.TrainCapacity:0} ore / delivery",
                _labelStyle);

            GUILayout.Space(10f);

            var cost = _simulation.ProducerUpgradeCost;
            var canAfford = _simulation.State.Coins + 0.0001d >= cost;

            GUI.enabled = canAfford;
            if (GUILayout.Button($"Upgrade mine — {cost:0} coins", _buttonStyle, GUILayout.Height(48f)))
            {
                _simulation.TryUpgradeProducer();
            }

            GUI.enabled = true;

            if (_simulation.State.StoredCargo > _simulation.TrainCapacity)
            {
                GUILayout.Space(6f);
                GUILayout.Label("Bottleneck: cargo is waiting because the train is full.", _labelStyle);
            }

            GUILayout.EndArea();
        }

        private void BuildPrototypeWorld()
        {
            CreateBlock("Ground", new Vector3(0f, 0f, 0f), new Vector3(12f, 0.2f, 6f), new Color(0.32f, 0.52f, 0.28f));
            CreateBlock("Track", new Vector3(0f, 0.25f, 0f), new Vector3(9f, 0.15f, 0.7f), new Color(0.24f, 0.20f, 0.16f));

            CreateBlock("Mine", MinePosition + new Vector3(0f, 0.7f, 0f), new Vector3(1.7f, 1.4f, 1.7f), new Color(0.45f, 0.32f, 0.22f));
            CreateBlock("Mine Roof", MinePosition + new Vector3(0f, 1.55f, 0f), new Vector3(2.0f, 0.35f, 2.0f), new Color(0.22f, 0.16f, 0.12f));

            CreateBlock("Town", TownPosition + new Vector3(0f, 0.65f, 0f), new Vector3(1.8f, 1.3f, 1.8f), new Color(0.74f, 0.52f, 0.28f));
            CreateBlock("Town Roof", TownPosition + new Vector3(0f, 1.5f, 0f), new Vector3(2.1f, 0.35f, 2.1f), new Color(0.55f, 0.18f, 0.12f));

            var trainBody = CreateBlock(
                "Train",
                MinePosition,
                new Vector3(1.25f, 0.65f, 0.75f),
                new Color(0.12f, 0.30f, 0.55f));

            CreateBlock(
                "Train Cab",
                MinePosition + new Vector3(-0.25f, 0.55f, 0f),
                new Vector3(0.55f, 0.55f, 0.72f),
                new Color(0.09f, 0.20f, 0.38f),
                trainBody.transform);

            _train = trainBody.transform;
        }

        private static GameObject CreateBlock(
            string objectName,
            Vector3 position,
            Vector3 scale,
            Color color,
            Transform parent = null)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = objectName;
            block.transform.SetParent(parent, worldPositionStays: true);
            block.transform.position = position;
            block.transform.localScale = scale;

            var renderer = block.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }

            return block;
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

            camera.transform.position = new Vector3(0f, 8f, -10f);
            camera.transform.LookAt(new Vector3(0f, 0.5f, 0f));
            camera.fieldOfView = 45f;
            camera.clearFlags = CameraClearFlags.Skybox;

            if (Object.FindAnyObjectByType<Light>() == null)
            {
                var lightObject = new GameObject("Directional Light");
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.1f;
                lightObject.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            }
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = true
            };

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold
            };
        }
    }
}
