using FrontierRail.Domain;
using UnityEngine;

namespace FrontierRail.Runtime
{
    internal sealed class FrontierValleyController : MonoBehaviour
    {
        private FrontierValleySimulation _simulation;
        private FrontierValleyWorldView _worldView;
        private FrontierValleyHud _hud;

        private void Awake()
        {
            _simulation =
                new FrontierValleySimulation(
                    FrontierValleyConfig.CreateDefault());

            _worldView = new FrontierValleyWorldView();
            _worldView.Build();
            _worldView.Sync(_simulation);

            var hudRoot =
                new GameObject("[Frontier Rail] HUD");
            hudRoot.transform.SetParent(transform, false);

            _hud = hudRoot.AddComponent<FrontierValleyHud>();
            _hud.Initialize(_simulation);
        }

        private void Update()
        {
            _simulation.Advance(Time.unscaledDeltaTime);
            _worldView.Sync(_simulation);
            _hud.Refresh();
        }
    }
}
