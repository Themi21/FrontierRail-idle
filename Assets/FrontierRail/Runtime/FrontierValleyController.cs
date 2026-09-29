using System;
using System.Linq;
using FrontierRail.Domain;
using UnityEngine;

namespace FrontierRail.Runtime
{
    internal sealed class FrontierValleyController : MonoBehaviour
    {
        private FrontierValleySimulation _simulation;
        private FrontierValleyWorldView _worldView;
        private RouteId _selectedRoute = RouteId.Timber;

        private double _lastCoins;
        private string _incomePulseText;
        private float _incomePulseUntil;
        private string _toastText;
        private float _toastUntil;

        private GUIStyle _topBarStyle;
        private GUIStyle _panelStyle;
        private GUIStyle _selectedTabStyle;
        private GUIStyle _tabStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _moneyStyle;
        private GUIStyle _sectionTitleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _mutedStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _buttonStrongStyle;
        private GUIStyle _warningStyle;
        private GUIStyle _toastStyle;
        private GUIStyle _progressBackgroundStyle;
        private GUIStyle _progressFillStyle;

        private void Awake()
        {
            _simulation = new FrontierValleySimulation(FrontierValleyConfig.CreateDefault());
            _worldView = new FrontierValleyWorldView();
            _worldView.Build();
            _worldView.Sync(_simulation);
            _lastCoins = _simulation.State.Coins.Value;
        }

        private void Update()
        {
            _simulation.Advance(Time.unscaledDeltaTime);
            _worldView.Sync(_simulation);

            var currentCoins = _simulation.State.Coins.Value;
            var gained = currentCoins - _lastCoins;

            if (gained > 0.001d)
            {
                _incomePulseText = "+" + FormatNumber(gained) + " coins";
                _incomePulseUntil = Time.unscaledTime + 1.15f;
            }

            _lastCoins = currentCoins;
        }

        private void OnGUI()
        {
            EnsureStyles();

            DrawTopBar();
            DrawObjectivePanel();
            DrawSelectedRoutePanel();
            DrawRouteTabs();
            DrawToast();
        }

        private void DrawTopBar()
        {
            var margin = 14f;
            var rect = new Rect(margin, margin, Screen.width - margin * 2f, 62f);

            GUI.Box(rect, GUIContent.none, _topBarStyle);

            GUI.Label(
                new Rect(rect.x + 18f, rect.y + 7f, rect.width * 0.50f, 44f),
                "FRONTIER VALLEY",
                _titleStyle);

            var unlockedCount = _simulation.State.Routes.Count(route => route.IsUnlocked);
            GUI.Label(
                new Rect(rect.center.x - 100f, rect.y + 11f, 200f, 36f),
                unlockedCount + "/3 lines open",
                _mutedStyle);

            if (Time.unscaledTime < _incomePulseUntil && !string.IsNullOrEmpty(_incomePulseText))
            {
                GUI.Label(
                    new Rect(rect.xMax - 395f, rect.y + 12f, 150f, 32f),
                    _incomePulseText,
                    _warningStyle);
            }

            GUI.Label(
                new Rect(rect.xMax - 245f, rect.y + 7f, 220f, 44f),
                "Coins  " + FormatNumber(_simulation.State.Coins.Value),
                _moneyStyle);
        }

        private void DrawObjectivePanel()
        {
            var width = Mathf.Clamp(Screen.width * 0.27f, 250f, 330f);
            var rect = new Rect(14f, 90f, width, 120f);

            GUI.Box(rect, GUIContent.none, _panelStyle);
            GUI.Label(
                new Rect(rect.x + 15f, rect.y + 11f, rect.width - 30f, 26f),
                "NEXT GOAL",
                _sectionTitleStyle);

            var objective = GetObjectiveText();

            GUI.Label(
                new Rect(rect.x + 15f, rect.y + 42f, rect.width - 30f, 62f),
                objective,
                _bodyStyle);
        }

        private void DrawSelectedRoutePanel()
        {
            var panelWidth = Mathf.Clamp(Screen.width * 0.31f, 300f, 390f);
            var tabHeight = 74f;
            var bottomMargin = 14f;
            var panelHeight = Mathf.Clamp(Screen.height * 0.47f, 245f, 330f);
            var rect = new Rect(
                Screen.width - panelWidth - 14f,
                Screen.height - tabHeight - bottomMargin - panelHeight - 12f,
                panelWidth,
                panelHeight);

            GUI.Box(rect, GUIContent.none, _panelStyle);

            var route = _simulation.Config.GetRoute(_selectedRoute);
            var state = _simulation.State.GetRoute(_selectedRoute);

            var x = rect.x + 18f;
            var y = rect.y + 14f;
            var width = rect.width - 36f;

            GUI.Label(
                new Rect(x, y, width, 30f),
                route.DisplayName,
                _sectionTitleStyle);
            y += 34f;

            GUI.Label(
                new Rect(x, y, width, 24f),
                route.ProducerName + "  →  " + route.DestinationName,
                _mutedStyle);
            y += 30f;

            if (!state.IsUnlocked)
            {
                DrawLockedRoute(route, state, x, y, width, rect);
                return;
            }

            var production = _simulation.GetProductionPerSecond(route.Id);
            var trainCapacity = _simulation.GetTrainCapacity(route.Id);
            var deliveryProgress = (float)_simulation.GetDeliveryProgress01(route.Id);

            GUI.Label(
                new Rect(x, y, width, 23f),
                "Producer Lv " + state.ProducerLevel +
                "   •   " + production.ToString("0.0") + " " + route.CargoName + "/sec",
                _bodyStyle);
            y += 26f;

            GUI.Label(
                new Rect(x, y, width, 23f),
                "Train Lv " + state.TrainLevel +
                "   •   capacity " + FormatNumber(trainCapacity),
                _bodyStyle);
            y += 26f;

            GUI.Label(
                new Rect(x, y, width, 23f),
                "Waiting cargo   " + FormatNumber(state.StoredCargo.Value),
                _bodyStyle);
            y += 28f;

            DrawProgressBar(
                new Rect(x, y, width, 10f),
                deliveryProgress);
            y += 17f;

            GUI.Label(
                new Rect(x, y, width, 21f),
                "Next delivery in " + state.SecondsUntilDelivery.ToString("0.0") + " sec",
                _mutedStyle);
            y += 24f;

            var nextMilestone = route.GetNextMilestoneLevel(state.ProducerLevel);
            GUI.Label(
                new Rect(x, y, width, 24f),
                nextMilestone.HasValue
                    ? "Milestone: Producer Lv " + nextMilestone.Value +
                      " gives ×" + route.MilestoneProductionMultiplier.ToString("0.#") + " output"
                    : "All current production milestones reached",
                _mutedStyle);
            y += 28f;

            if (_simulation.GetBottleneck(route.Id) == BottleneckKind.TrainCapacity)
            {
                GUI.Label(
                    new Rect(x, y, width, 25f),
                    "⚠ Transport bottleneck — upgrade the train",
                    _warningStyle);
            }

            DrawUpgradeButtons(route, state, rect);
        }

        private void DrawLockedRoute(
            FrontierValleyRouteConfig route,
            FrontierValleyRouteState state,
            float x,
            float y,
            float width,
            Rect panelRect)
        {
            var prerequisiteMet = !route.RequiredRoute.HasValue ||
                _simulation.State.GetRoute(route.RequiredRoute.Value).IsUnlocked;

            GUI.Label(
                new Rect(x, y, width, 56f),
                prerequisiteMet
                    ? "Expand the railway into this district when you can fund the line."
                    : "This district opens after the previous railway line is operational.",
                _bodyStyle);

            GUI.Label(
                new Rect(x, y + 68f, width, 26f),
                "Unlock cost   " + FormatNumber(route.UnlockCost.Value) + " coins",
                _sectionTitleStyle);

            var previousEnabled = GUI.enabled;
            GUI.enabled = _simulation.CanUnlock(route.Id);

            if (GUI.Button(
                new Rect(
                    panelRect.x + 18f,
                    panelRect.yMax - 58f,
                    panelRect.width - 36f,
                    42f),
                "UNLOCK " + route.DisplayName.ToUpperInvariant(),
                _buttonStrongStyle))
            {
                if (_simulation.TryUnlock(route.Id))
                {
                    ShowToast(route.DisplayName + " unlocked");
                }
            }

            GUI.enabled = previousEnabled;
        }

        private void DrawUpgradeButtons(
            FrontierValleyRouteConfig route,
            FrontierValleyRouteState state,
            Rect panelRect)
        {
            var producerCost = _simulation.GetProducerUpgradeCost(route.Id);
            var trainCost = _simulation.GetTrainUpgradeCost(route.Id);

            var gap = 8f;
            var x = panelRect.x + 18f;
            var width = panelRect.width - 36f;
            var buttonWidth = (width - gap) * 0.5f;
            var y = panelRect.yMax - 60f;

            var previousEnabled = GUI.enabled;

            GUI.enabled = _simulation.State.Coins.CanAfford(producerCost);
            if (GUI.Button(
                new Rect(x, y, buttonWidth, 44f),
                "Producer +1\n" + FormatNumber(producerCost.Value),
                _buttonStyle))
            {
                if (_simulation.TryUpgradeProducer(route.Id))
                {
                    ShowToast(
                        route.ProducerName + " upgraded to Lv " +
                        _simulation.State.GetRoute(route.Id).ProducerLevel);
                }
            }

            GUI.enabled = _simulation.State.Coins.CanAfford(trainCost);
            if (GUI.Button(
                new Rect(x + buttonWidth + gap, y, buttonWidth, 44f),
                "Train +1\n" + FormatNumber(trainCost.Value),
                _buttonStyle))
            {
                if (_simulation.TryUpgradeTrain(route.Id))
                {
                    ShowToast(
                        route.DisplayName + " train capacity upgraded");
                }
            }

            GUI.enabled = previousEnabled;
        }

        private void DrawRouteTabs()
        {
            var margin = 14f;
            var gap = 8f;
            var height = 74f;
            var y = Screen.height - height - margin;
            var width = (Screen.width - margin * 2f - gap * 2f) / 3f;

            for (var index = 0; index < _simulation.Config.Routes.Count; index++)
            {
                var route = _simulation.Config.Routes[index];
                var state = _simulation.State.GetRoute(route.Id);
                var rect = new Rect(
                    margin + index * (width + gap),
                    y,
                    width,
                    height);

                var label = state.IsUnlocked
                    ? route.DisplayName + "\nLv " + state.ProducerLevel +
                      "  •  Train " + state.TrainLevel
                    : route.DisplayName + "\nLOCKED";

                var style = route.Id == _selectedRoute
                    ? _selectedTabStyle
                    : _tabStyle;

                if (GUI.Button(rect, label, style))
                {
                    _selectedRoute = route.Id;
                }
            }
        }

        private string GetObjectiveText()
        {
            foreach (var route in _simulation.Config.Routes)
            {
                var state = _simulation.State.GetRoute(route.Id);

                if (state.IsUnlocked &&
                    _simulation.GetBottleneck(route.Id) == BottleneckKind.TrainCapacity)
                {
                    var cost = _simulation.GetTrainUpgradeCost(route.Id);
                    return "Clear the " + route.DisplayName +
                           " bottleneck. Upgrade its train for " +
                           FormatNumber(cost.Value) + " coins.";
                }
            }

            foreach (var route in _simulation.Config.Routes)
            {
                var state = _simulation.State.GetRoute(route.Id);

                if (state.IsUnlocked)
                {
                    continue;
                }

                var prerequisiteMet = !route.RequiredRoute.HasValue ||
                    _simulation.State.GetRoute(route.RequiredRoute.Value).IsUnlocked;

                if (prerequisiteMet)
                {
                    var missing = Math.Max(
                        0d,
                        route.UnlockCost.Value - _simulation.State.Coins.Value);

                    return missing <= 0d
                        ? route.DisplayName + " is ready to unlock."
                        : "Save " + FormatNumber(missing) +
                          " more coins to unlock " + route.DisplayName + ".";
                }
            }

            var selected = _simulation.Config.GetRoute(_selectedRoute);
            var selectedState = _simulation.State.GetRoute(_selectedRoute);
            var milestone = selected.GetNextMilestoneLevel(selectedState.ProducerLevel);

            if (milestone.HasValue)
            {
                return "Grow " + selected.ProducerName +
                       " to Lv " + milestone.Value +
                       " for a ×" + selected.MilestoneProductionMultiplier.ToString("0.#") +
                       " production milestone.";
            }

            return "All Frontier Valley lines are open. Improve throughput and prepare for the next region.";
        }

        private void DrawProgressBar(Rect rect, float progress)
        {
            GUI.Box(rect, GUIContent.none, _progressBackgroundStyle);

            var fill = new Rect(
                rect.x + 1f,
                rect.y + 1f,
                Mathf.Max(0f, (rect.width - 2f) * Mathf.Clamp01(progress)),
                rect.height - 2f);

            if (fill.width > 0f)
            {
                GUI.Box(fill, GUIContent.none, _progressFillStyle);
            }
        }

        private void DrawToast()
        {
            if (Time.unscaledTime >= _toastUntil || string.IsNullOrEmpty(_toastText))
            {
                return;
            }

            var width = Mathf.Min(420f, Screen.width - 40f);
            var rect = new Rect(
                (Screen.width - width) * 0.5f,
                86f,
                width,
                44f);

            GUI.Box(rect, _toastText, _toastStyle);
        }

        private void ShowToast(string message)
        {
            _toastText = message;
            _toastUntil = Time.unscaledTime + 1.8f;
        }

        private static string FormatNumber(double value)
        {
            if (value >= 1000000000d)
            {
                return (value / 1000000000d).ToString("0.##") + "B";
            }

            if (value >= 1000000d)
            {
                return (value / 1000000d).ToString("0.##") + "M";
            }

            if (value >= 1000d)
            {
                return (value / 1000d).ToString("0.##") + "K";
            }

            return value.ToString("0");
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            var dark = MakeTexture(new Color(0.08f, 0.10f, 0.10f, 0.88f));
            var panel = MakeTexture(new Color(0.10f, 0.12f, 0.12f, 0.90f));
            var tab = MakeTexture(new Color(0.14f, 0.16f, 0.16f, 0.92f));
            var selected = MakeTexture(new Color(0.28f, 0.34f, 0.27f, 0.96f));
            var button = MakeTexture(new Color(0.24f, 0.30f, 0.25f, 1f));
            var buttonHover = MakeTexture(new Color(0.31f, 0.39f, 0.32f, 1f));
            var strong = MakeTexture(new Color(0.58f, 0.42f, 0.20f, 1f));
            var strongHover = MakeTexture(new Color(0.70f, 0.51f, 0.24f, 1f));
            var progressBack = MakeTexture(new Color(0.03f, 0.04f, 0.04f, 0.75f));
            var progressFill = MakeTexture(new Color(0.76f, 0.58f, 0.25f, 1f));

            _topBarStyle = new GUIStyle(GUI.skin.box);
            _topBarStyle.normal.background = dark;

            _panelStyle = new GUIStyle(GUI.skin.box);
            _panelStyle.normal.background = panel;

            _tabStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            _tabStyle.normal.background = tab;
            _tabStyle.hover.background = selected;

            _selectedTabStyle = new GUIStyle(_tabStyle);
            _selectedTabStyle.normal.background = selected;

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 25,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            _titleStyle.normal.textColor = new Color(0.94f, 0.91f, 0.82f);

            _moneyStyle = new GUIStyle(_titleStyle)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleRight
            };

            _sectionTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold
            };
            _sectionTitleStyle.normal.textColor = new Color(0.93f, 0.88f, 0.74f);

            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true
            };
            _bodyStyle.normal.textColor = new Color(0.91f, 0.91f, 0.88f);

            _mutedStyle = new GUIStyle(_bodyStyle)
            {
                fontSize = 12
            };
            _mutedStyle.normal.textColor = new Color(0.70f, 0.74f, 0.72f);

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
            _buttonStyle.normal.background = button;
            _buttonStyle.hover.background = buttonHover;

            _buttonStrongStyle = new GUIStyle(_buttonStyle)
            {
                fontSize = 13
            };
            _buttonStrongStyle.normal.background = strong;
            _buttonStrongStyle.hover.background = strongHover;

            _warningStyle = new GUIStyle(_bodyStyle)
            {
                fontStyle = FontStyle.Bold
            };
            _warningStyle.normal.textColor = new Color(1f, 0.68f, 0.24f);

            _toastStyle = new GUIStyle(_panelStyle)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            _toastStyle.normal.textColor = new Color(1f, 0.91f, 0.68f);

            _progressBackgroundStyle = new GUIStyle(GUI.skin.box);
            _progressBackgroundStyle.normal.background = progressBack;

            _progressFillStyle = new GUIStyle(GUI.skin.box);
            _progressFillStyle.normal.background = progressFill;
        }

        private static Texture2D MakeTexture(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
    }
}
