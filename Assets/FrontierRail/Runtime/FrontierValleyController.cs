using FrontierRail.Domain;
using UnityEngine;

namespace FrontierRail.Runtime
{
    internal sealed class FrontierValleyController : MonoBehaviour
    {
        private FrontierValleySimulation _simulation;
        private FrontierValleyWorldView _worldView;

        private GUIStyle _titleStyle;
        private GUIStyle _moneyStyle;
        private GUIStyle _cardTitleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _warningStyle;

        private void Awake()
        {
            _simulation = new FrontierValleySimulation(FrontierValleyConfig.CreateDefault());
            _worldView = new FrontierValleyWorldView();
            _worldView.Build();
            _worldView.Sync(_simulation);
        }

        private void Update()
        {
            _simulation.Advance(Time.unscaledDeltaTime);
            _worldView.Sync(_simulation);
        }

        private void OnGUI()
        {
            EnsureStyles();
            DrawTopBar();
            DrawRouteCards();
        }

        private void DrawTopBar()
        {
            var margin = 12f;
            var bar = new Rect(margin, margin, Screen.width - margin * 2f, 58f);
            GUI.Box(bar, GUIContent.none);

            GUI.Label(
                new Rect(bar.x + 16f, bar.y + 8f, bar.width * 0.55f, 40f),
                "FRONTIER VALLEY",
                _titleStyle);

            GUI.Label(
                new Rect(bar.x + bar.width - 260f, bar.y + 8f, 240f, 40f),
                $"Coins  {_simulation.State.Coins.Value:0}",
                _moneyStyle);
        }

        private void DrawRouteCards()
        {
            var margin = 12f;
            var gap = 10f;
            var cardHeight = Mathf.Min(216f, Screen.height * 0.42f);
            var y = Screen.height - cardHeight - margin;
            var width = (Screen.width - margin * 2f - gap * 2f) / 3f;

            for (var index = 0; index < _simulation.Config.Routes.Count; index++)
            {
                var route = _simulation.Config.Routes[index];
                var rect = new Rect(margin + index * (width + gap), y, width, cardHeight);
                DrawRouteCard(route, rect);
            }
        }

        private void DrawRouteCard(FrontierValleyRouteConfig route, Rect rect)
        {
            GUI.Box(rect, GUIContent.none);

            var state = _simulation.State.GetRoute(route.Id);
            var x = rect.x + 12f;
            var y = rect.y + 9f;
            var contentWidth = rect.width - 24f;

            GUI.Label(new Rect(x, y, contentWidth, 26f), route.DisplayName, _cardTitleStyle);
            y += 27f;

            if (!state.IsUnlocked)
            {
                var prerequisiteMet = !route.RequiredRoute.HasValue ||
                    _simulation.State.GetRoute(route.RequiredRoute.Value).IsUnlocked;

                GUI.Label(
                    new Rect(x, y, contentWidth, 38f),
                    prerequisiteMet
                        ? $"{route.ProducerName} → {route.DestinationName}"
                        : "Unlock the previous route first",
                    _bodyStyle);

                var previousUnlockGuiEnabled = GUI.enabled;
                GUI.enabled = _simulation.CanUnlock(route.Id);

                if (GUI.Button(
                    new Rect(x, rect.yMax - 50f, contentWidth, 38f),
                    $"Unlock — {route.UnlockCost.Value:0} coins",
                    _buttonStyle))
                {
                    _simulation.TryUnlock(route.Id);
                }

                GUI.enabled = previousUnlockGuiEnabled;
                return;
            }

            var production = _simulation.GetProductionPerSecond(route.Id);
            var trainCapacity = _simulation.GetTrainCapacity(route.Id);
            var nextMilestone = route.GetNextMilestoneLevel(state.ProducerLevel);

            GUI.Label(
                new Rect(x, y, contentWidth, 23f),
                $"Producer Lv {state.ProducerLevel}  •  {production:0.0} {route.CargoName}/sec",
                _bodyStyle);
            y += 22f;

            GUI.Label(
                new Rect(x, y, contentWidth, 21f),
                $"Train Lv {state.TrainLevel}  •  Capacity {trainCapacity:0}",
                _smallStyle);
            y += 20f;

            GUI.Label(
                new Rect(x, y, contentWidth, 21f),
                $"Waiting {state.StoredCargo.Value:0}",
                _smallStyle);
            y += 20f;

            GUI.Label(
                new Rect(x, y, contentWidth, 21f),
                nextMilestone.HasValue
                    ? $"Next milestone: Lv {nextMilestone.Value} (×{route.MilestoneProductionMultiplier:0.#})"
                    : "Milestones complete",
                _smallStyle);
            y += 21f;

            if (_simulation.GetBottleneck(route.Id) == BottleneckKind.TrainCapacity)
            {
                GUI.Label(
                    new Rect(x, y, contentWidth, 24f),
                    "Bottleneck: upgrade the train",
                    _warningStyle);
            }

            var producerCost = _simulation.GetProducerUpgradeCost(route.Id);
            var trainCost = _simulation.GetTrainUpgradeCost(route.Id);
            var buttonGap = 6f;
            var buttonWidth = (contentWidth - buttonGap) / 2f;
            var buttonY = rect.yMax - 50f;

            var previousGuiEnabled = GUI.enabled;

            GUI.enabled = _simulation.State.Coins.CanAfford(producerCost);
            if (GUI.Button(
                new Rect(x, buttonY, buttonWidth, 38f),
                $"Producer +1 — {producerCost.Value:0}",
                _buttonStyle))
            {
                _simulation.TryUpgradeProducer(route.Id);
            }

            GUI.enabled = _simulation.State.Coins.CanAfford(trainCost);
            if (GUI.Button(
                new Rect(x + buttonWidth + buttonGap, buttonY, buttonWidth, 38f),
                $"Train +1 — {trainCost.Value:0}",
                _buttonStyle))
            {
                _simulation.TryUpgradeTrain(route.Id);
            }

            GUI.enabled = previousGuiEnabled;
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };

            _moneyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleRight
            };

            _cardTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold
            };

            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true
            };

            _smallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = true
            };

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold
            };

            _warningStyle = new GUIStyle(_smallStyle)
            {
                fontStyle = FontStyle.Bold
            };
            _warningStyle.normal.textColor = new Color(1f, 0.68f, 0.24f);
        }
    }
}
