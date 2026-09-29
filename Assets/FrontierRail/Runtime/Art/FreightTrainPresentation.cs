using System;
using FrontierRail.Domain;
using UnityEngine;

namespace FrontierRail.Runtime.Art
{
    internal sealed class FreightTrainPresentation
    {
        private readonly GameObject[] _cars;

        private FreightTrainPresentation(Transform root, GameObject[] cars)
        {
            Root = root;
            _cars = cars;
        }

        public Transform Root { get; }

        public static FreightTrainPresentation Create(
            RouteId routeId,
            Vector3 position,
            Color engineColor,
            Transform parent)
        {
            var root = ProceduralArtFactory.Root(
                routeId + " Freight Train",
                position,
                parent);

            ProceduralArtFactory.SteamLocomotive(
                "Steam Engine",
                position,
                engineColor,
                root.transform);

            var cargoColor = routeId == RouteId.Timber
                ? FrontierValleyArtPalette.Timber
                : routeId == RouteId.Ore
                    ? FrontierValleyArtPalette.Iron
                    : FrontierValleyArtPalette.Wheat;

            var cars = new GameObject[4];

            for (var index = 0; index < cars.Length; index++)
            {
                var car = ProceduralArtFactory.FreightCar(
                    "Freight Car " + (index + 1),
                    position + new Vector3(0f, 0f, -1.48f - index * 0.95f),
                    cargoColor * (1f - index * 0.035f),
                    root.transform);

                cars[index] = car;
            }

            AddEngineSmoke(position, root.transform);
            return new FreightTrainPresentation(root.transform, cars);
        }

        public void ApplyLevel(int trainLevel)
        {
            var activeCars = Mathf.Clamp(trainLevel, 1, _cars.Length);

            for (var index = 0; index < _cars.Length; index++)
            {
                _cars[index].SetActive(index < activeCars);
            }
        }

        private static void AddEngineSmoke(Vector3 position, Transform parent)
        {
            for (var index = 0; index < 3; index++)
            {
                var puff = ProceduralArtFactory.Sphere(
                    "Engine Smoke",
                    position + new Vector3(
                        0f,
                        0.95f + index * 0.22f,
                        0.42f - index * 0.08f),
                    Vector3.one * (0.10f + index * 0.045f),
                    new Color(0.48f, 0.48f, 0.46f),
                    parent);

                var bob = puff.AddComponent<FrontierValleyBob>();
                bob.Amplitude = 0.025f + index * 0.01f;
                bob.Speed = 1.15f - index * 0.10f;
            }
        }
    }
}
