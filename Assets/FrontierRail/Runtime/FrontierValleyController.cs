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
        private GUIStyle _eyebrowStyle;
        private GUIStyle _sectionTitleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _mutedStyle;
        private GUIStyle _statValueStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _buttonStrongStyle;
        private GUIStyle _warningStyle;
        private GUIStyle _toastStyle;
        private GUIStyle _progressBackgroundStyle;
        private GUIStyle _progressFillStyle;

        private void Awake()
        {
            _simulation =
                new FrontierValleySimulation(
                    FrontierValleyConfig.CreateDefault());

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
                _incomePulseText =
                    "+" + FormatNumber(gained);
                _incomePulseUntil =
                    Time.unscaledTime + 1.05f;
            }

            _lastCoins = currentCoins;
        }

        private void OnGUI()
        {
            EnsureStyles();

            DrawTopBar();
            DrawObjectiveCard();
            DrawSelectedRoutePanel();
            DrawRouteTabs();
            DrawToast();
        }

        private void DrawTopBar()
        {
            const float margin = 12f;
            var rect = new Rect(
                margin,
                margin,
                Screen.width - margin * 2f,
                54f);

            GUI.Box(
                rect,
                GUIContent.none,
                _topBarStyle);

            GUI.Label(
                new Rect(
                    rect.x + 18f,
                    rect.y + 5f,
                    320f,
                    40f),
                "FRONTIER VALLEY",
                _titleStyle);

            var unlockedCount =
                _simulation.State.Routes.Count(
                    route => route.IsUnlocked);

            GUI.Label(
                new Rect(
                    rect.center.x - 85f,
                    rect.y + 9f,
                    170f,
                    30f),
                unlockedCount + " / 3 LINES",
                _eyebrowStyle);

            if (Time.unscaledTime < _incomePulseUntil &&
                !string.IsNullOrEmpty(_incomePulseText))
            {
                GUI.Label(
                    new Rect(
                        rect.xMax - 315f,
                        rect.y + 9f,
                        90f,
                        30f),
                    _incomePulseText,
                    _warningStyle);
            }

            GUI.Label(
                new Rect(
                    rect.xMax - 225f,
                    rect.y + 4f,
                    205f,
                    40f),
                FormatNumber(
                    _simulation.State.Coins.Value) +
                "  COINS",
                _moneyStyle);
        }

        private void DrawObjectiveCard()
        {
            var width =
                Mathf.Clamp(
                    Screen.width * 0.23f,
                    235f,
                    290f);

            var rect = new Rect(
                12f,
                78f,
                width,
                84f);

            GUI.Box(
                rect,
                GUIContent.none,
                _panelStyle);

            GUI.Label(
                new Rect(
                    rect.x + 14f,
                    rect.y + 9f,
                    rect.width - 28f,
                    18f),
                "NEXT GOAL",
                _eyebrowStyle);

            GUI.Label(
                new Rect(
                    rect.x + 14f,
                    rect.y + 29f,
                    rect.width - 28f,
                    46f),
                GetObjectiveText(),
                _bodyStyle);
        }

        private void DrawSelectedRoutePanel()
        {
            var tabHeight = 58f;
            var panelWidth =
                Mathf.Clamp(
                    Screen.width * 0.285f,
                    285f,
                    340f);

            var panelHeight =
                Mathf.Clamp(
                    Screen.height * 0.42f,
                    218f,
                    252f);

            var rect = new Rect(
                Screen.width - panelWidth - 12f,
                Screen.height -
                    tabHeight -
                    12f -
                    panelHeight -
                    10f,
                panelWidth,
                panelHeight);

            GUI.Box(
                rect,
                GUIContent.none,
                _panelStyle);

            var route =
                _simulation.Config.GetRoute(
                    _selectedRoute);

            var state =
                _simulation.State.GetRoute(
                    _selectedRoute);

            var x = rect.x + 16f;
            var y = rect.y + 12f;
            var width = rect.width - 32f;

            GUI.Label(
                new Rect(
                    x,
                    y,
                    width,
                    20f),
                route.DisplayName.ToUpperInvariant(),
                _eyebrowStyle);

            y += 20f;

            GUI.Label(
                new Rect(
                    x,
                    y,
                    width,
                    26f),
                route.ProducerName +
                "  →  " +
                route.DestinationName,
                _sectionTitleStyle);

            y += 34f;

            if (!state.IsUnlocked)
            {
                DrawLockedRoute(
                    route,
                    x,
                    y,
                    width,
                    rect);
                return;
            }

            DrawRouteStats(
                route,
                state,
                x,
                y,
                width,
                rect);
        }

        private void DrawRouteStats(
            FrontierValleyRouteConfig route,
            FrontierValleyRouteState state,
            float x,
            float y,
            float width,
            Rect panelRect)
        {
            var production =
                _simulation.GetProductionPerSecond(
                    route.Id);

            var trainCapacity =
                _simulation.GetTrainCapacity(
                    route.Id);

            var half =
                (width - 10f) * 0.5f;

            DrawStat(
                new Rect(
                    x,
                    y,
                    half,
                    42f),
                "PRODUCER LV " +
                state.ProducerLevel,
                production.ToString("0.0") +
                " " +
                route.CargoName +
                "/sec");

            DrawStat(
                new Rect(
                    x + half + 10f,
                    y,
                    half,
                    42f),
                "TRAIN LV " +
                state.TrainLevel,
                FormatNumber(trainCapacity) +
                " capacity");

            y += 50f;

            GUI.Label(
                new Rect(
                    x,
                    y,
                    width,
                    18f),
                "DELIVERY",
                _eyebrowStyle);

            y += 18f;

            DrawProgressBar(
                new Rect(
                    x,
                    y,
                    width,
                    9f),
                (float)_simulation
                    .GetDeliveryProgress01(
                        route.Id));

            y += 13f;

            GUI.Label(
                new Rect(
                    x,
                    y,
                    width,
                    20f),
                FormatNumber(
                    state.StoredCargo.Value) +
                " waiting   •   " +
                state.SecondsUntilDelivery
                    .ToString("0.0") +
                "s",
                _mutedStyle);

            y += 25f;

            var bottleneck =
                _simulation.GetBottleneck(
                    route.Id);

            if (bottleneck ==
                BottleneckKind.TrainCapacity)
            {
                GUI.Label(
                    new Rect(
                        x,
                        y,
                        width,
                        22f),
                    "TRANSPORT BOTTLENECK — UPGRADE TRAIN",
                    _warningStyle);
            }
            else
            {
                var nextMilestone =
                    route.GetNextMilestoneLevel(
                        state.ProducerLevel);

                GUI.Label(
                    new Rect(
                        x,
                        y,
                        width,
                        22f),
                    nextMilestone.HasValue
                        ? "Next milestone: producer Lv " +
                          nextMilestone.Value +
                          "  •  ×" +
                          route
                              .MilestoneProductionMultiplier
                              .ToString("0.#")
                        : "Current milestones complete",
                    _mutedStyle);
            }

            DrawUpgradeButtons(
                route,
                panelRect);
        }

        private void DrawStat(
            Rect rect,
            string label,
            string value)
        {
            GUI.Label(
                new Rect(
                    rect.x,
                    rect.y,
                    rect.width,
                    17f),
                label,
                _eyebrowStyle);

            GUI.Label(
                new Rect(
                    rect.x,
                    rect.y + 16f,
                    rect.width,
                    25f),
                value,
                _statValueStyle);
        }

        private void DrawLockedRoute(
            FrontierValleyRouteConfig route,
            float x,
            float y,
            float width,
            Rect panelRect)
        {
            var prerequisiteMet =
                !route.RequiredRoute.HasValue ||
                _simulation.State
                    .GetRoute(
                        route.RequiredRoute.Value)
                    .IsUnlocked;

            GUI.Label(
                new Rect(
                    x,
                    y,
                    width,
                    52f),
                prerequisiteMet
                    ? "Fund this railway line to bring a new district into Frontier Junction."
                    : "Open the previous railway line before expanding here.",
                _bodyStyle);

            GUI.Label(
                new Rect(
                    x,
                    y + 58f,
                    width,
                    24f),
                FormatNumber(
                    route.UnlockCost.Value) +
                " COINS",
                _statValueStyle);

            var previousEnabled =
                GUI.enabled;

            GUI.enabled =
                _simulation.CanUnlock(
                    route.Id);

            if (GUI.Button(
                new Rect(
                    panelRect.x + 16f,
                    panelRect.yMax - 52f,
                    panelRect.width - 32f,
                    38f),
                "OPEN " +
                route.DisplayName.ToUpperInvariant(),
                _buttonStrongStyle))
            {
                if (_simulation.TryUnlock(
                    route.Id))
                {
                    ShowToast(
                        route.DisplayName +
                        " connected to Frontier Junction");
                }
            }

            GUI.enabled =
                previousEnabled;
        }

        private void DrawUpgradeButtons(
            FrontierValleyRouteConfig route,
            Rect panelRect)
        {
            var producerCost =
                _simulation.GetProducerUpgradeCost(
                    route.Id);

            var trainCost =
                _simulation.GetTrainUpgradeCost(
                    route.Id);

            var x =
                panelRect.x + 16f;

            var width =
                panelRect.width - 32f;

            const float gap = 7f;
            var buttonWidth =
                (width - gap) * 0.5f;

            var y =
                panelRect.yMax - 54f;

            var previousEnabled =
                GUI.enabled;

            GUI.enabled =
                _simulation.State.Coins
                    .CanAfford(
                        producerCost);

            if (GUI.Button(
                new Rect(
                    x,
                    y,
                    buttonWidth,
                    40f),
                "PRODUCER +1\n" +
                FormatNumber(
                    producerCost.Value),
                _buttonStyle))
            {
                if (_simulation
                    .TryUpgradeProducer(
                        route.Id))
                {
                    ShowToast(
                        route.ProducerName +
                        " upgraded");
                }
            }

            GUI.enabled =
                _simulation.State.Coins
                    .CanAfford(
                        trainCost);

            if (GUI.Button(
                new Rect(
                    x + buttonWidth + gap,
                    y,
                    buttonWidth,
                    40f),
                "TRAIN +1\n" +
                FormatNumber(
                    trainCost.Value),
                _buttonStyle))
            {
                if (_simulation
                    .TryUpgradeTrain(
                        route.Id))
                {
                    ShowToast(
                        route.DisplayName +
                        " train upgraded");
                }
            }

            GUI.enabled =
                previousEnabled;
        }

        private void DrawRouteTabs()
        {
            const float gap = 7f;
            const float height = 56f;
            const float bottom = 12f;

            var totalWidth =
                Mathf.Min(
                    Screen.width - 24f,
                    620f);

            var width =
                (totalWidth - gap * 2f) /
                3f;

            var startX =
                (Screen.width - totalWidth) *
                0.5f;

            var y =
                Screen.height -
                height -
                bottom;

            for (var index = 0;
                 index < _simulation.Config.Routes.Count;
                 index++)
            {
                var route =
                    _simulation.Config.Routes[index];

                var state =
                    _simulation.State.GetRoute(
                        route.Id);

                var rect =
                    new Rect(
                        startX +
                        index * (width + gap),
                        y,
                        width,
                        height);

                var label =
                    state.IsUnlocked
                        ? route.DisplayName +
                          "\nP" +
                          state.ProducerLevel +
                          "  •  T" +
                          state.TrainLevel
                        : route.DisplayName +
                          "\nLOCKED";

                var style =
                    route.Id == _selectedRoute
                        ? _selectedTabStyle
                        : _tabStyle;

                if (GUI.Button(
                    rect,
                    label,
                    style))
                {
                    _selectedRoute =
                        route.Id;
                }
            }
        }

        private string GetObjectiveText()
        {
            foreach (var route in
                     _simulation.Config.Routes)
            {
                var state =
                    _simulation.State.GetRoute(
                        route.Id);

                if (state.IsUnlocked &&
                    _simulation.GetBottleneck(
                        route.Id) ==
                    BottleneckKind.TrainCapacity)
                {
                    var cost =
                        _simulation.GetTrainUpgradeCost(
                            route.Id);

                    return "Upgrade the " +
                           route.DisplayName +
                           " train for " +
                           FormatNumber(
                               cost.Value) +
                           " coins.";
                }
            }

            foreach (var route in
                     _simulation.Config.Routes)
            {
                var state =
                    _simulation.State.GetRoute(
                        route.Id);

                if (state.IsUnlocked)
                {
                    continue;
                }

                var prerequisiteMet =
                    !route.RequiredRoute.HasValue ||
                    _simulation.State
                        .GetRoute(
                            route.RequiredRoute.Value)
                        .IsUnlocked;

                if (!prerequisiteMet)
                {
                    continue;
                }

                var missing =
                    Math.Max(
                        0d,
                        route.UnlockCost.Value -
                        _simulation.State.Coins.Value);

                return missing <= 0d
                    ? route.DisplayName +
                      " is ready to open."
                    : "Earn " +
                      FormatNumber(missing) +
                      " more coins to open " +
                      route.DisplayName +
                      ".";
            }

            var selected =
                _simulation.Config.GetRoute(
                    _selectedRoute);

            var selectedState =
                _simulation.State.GetRoute(
                    _selectedRoute);

            var milestone =
                selected.GetNextMilestoneLevel(
                    selectedState.ProducerLevel);

            return milestone.HasValue
                ? "Grow " +
                  selected.ProducerName +
                  " to Lv " +
                  milestone.Value +
                  " for ×" +
                  selected
                      .MilestoneProductionMultiplier
                      .ToString("0.#") +
                  " output."
                : "Improve throughput across Frontier Valley.";
        }

        private void DrawProgressBar(
            Rect rect,
            float progress)
        {
            GUI.Box(
                rect,
                GUIContent.none,
                _progressBackgroundStyle);

            var fill =
                new Rect(
                    rect.x + 1f,
                    rect.y + 1f,
                    Mathf.Max(
                        0f,
                        (rect.width - 2f) *
                        Mathf.Clamp01(progress)),
                    rect.height - 2f);

            if (fill.width > 0f)
            {
                GUI.Box(
                    fill,
                    GUIContent.none,
                    _progressFillStyle);
            }
        }

        private void DrawToast()
        {
            if (Time.unscaledTime >=
                    _toastUntil ||
                string.IsNullOrEmpty(
                    _toastText))
            {
                return;
            }

            var width =
                Mathf.Min(
                    390f,
                    Screen.width - 40f);

            var rect =
                new Rect(
                    (Screen.width - width) *
                    0.5f,
                    76f,
                    width,
                    38f);

            GUI.Box(
                rect,
                _toastText,
                _toastStyle);
        }

        private void ShowToast(
            string message)
        {
            _toastText = message;
            _toastUntil =
                Time.unscaledTime + 1.65f;
        }

        private static string FormatNumber(
            double value)
        {
            if (value >= 1000000000d)
            {
                return (
                    value /
                    1000000000d)
                    .ToString("0.##") +
                    "B";
            }

            if (value >= 1000000d)
            {
                return (
                    value /
                    1000000d)
                    .ToString("0.##") +
                    "M";
            }

            if (value >= 1000d)
            {
                return (
                    value /
                    1000d)
                    .ToString("0.##") +
                    "K";
            }

            return value.ToString("0");
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            var charcoal =
                MakeTexture(
                    new Color(
                        0.08f,
                        0.105f,
                        0.10f,
                        0.93f));

            var panel =
                MakeTexture(
                    new Color(
                        0.10f,
                        0.13f,
                        0.12f,
                        0.89f));

            var tab =
                MakeTexture(
                    new Color(
                        0.11f,
                        0.15f,
                        0.14f,
                        0.93f));

            var selected =
                MakeTexture(
                    new Color(
                        0.29f,
                        0.38f,
                        0.28f,
                        0.97f));

            var button =
                MakeTexture(
                    new Color(
                        0.26f,
                        0.34f,
                        0.27f,
                        1f));

            var buttonHover =
                MakeTexture(
                    new Color(
                        0.34f,
                        0.44f,
                        0.34f,
                        1f));

            var gold =
                MakeTexture(
                    new Color(
                        0.64f,
                        0.45f,
                        0.20f,
                        1f));

            var goldHover =
                MakeTexture(
                    new Color(
                        0.76f,
                        0.56f,
                        0.25f,
                        1f));

            var progressBack =
                MakeTexture(
                    new Color(
                        0.02f,
                        0.04f,
                        0.035f,
                        0.90f));

            var progressFill =
                MakeTexture(
                    new Color(
                        0.82f,
                        0.61f,
                        0.25f,
                        1f));

            _topBarStyle =
                new GUIStyle(
                    GUI.skin.box);
            _topBarStyle.normal.background =
                charcoal;

            _panelStyle =
                new GUIStyle(
                    GUI.skin.box);
            _panelStyle.normal.background =
                panel;

            _tabStyle =
                new GUIStyle(
                    GUI.skin.button)
                {
                    fontSize = 13,
                    fontStyle =
                        FontStyle.Bold,
                    alignment =
                        TextAnchor.MiddleCenter
                };
            _tabStyle.normal.background =
                tab;
            _tabStyle.hover.background =
                selected;

            _selectedTabStyle =
                new GUIStyle(
                    _tabStyle);
            _selectedTabStyle.normal.background =
                selected;

            _titleStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 23,
                    fontStyle =
                        FontStyle.Bold,
                    alignment =
                        TextAnchor.MiddleLeft
                };
            _titleStyle.normal.textColor =
                new Color(
                    0.96f,
                    0.91f,
                    0.78f);

            _moneyStyle =
                new GUIStyle(
                    _titleStyle)
                {
                    fontSize = 20,
                    alignment =
                        TextAnchor.MiddleRight
                };

            _eyebrowStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 10,
                    fontStyle =
                        FontStyle.Bold,
                    alignment =
                        TextAnchor.MiddleLeft
                };
            _eyebrowStyle.normal.textColor =
                new Color(
                    0.73f,
                    0.78f,
                    0.72f);

            _sectionTitleStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle =
                        FontStyle.Bold
                };
            _sectionTitleStyle
                .normal.textColor =
                new Color(
                    0.95f,
                    0.89f,
                    0.74f);

            _bodyStyle =
                new GUIStyle(
                    GUI.skin.label)
                {
                    fontSize = 13,
                    wordWrap = true
                };
            _bodyStyle.normal.textColor =
                new Color(
                    0.91f,
                    0.92f,
                    0.88f);

            _mutedStyle =
                new GUIStyle(
                    _bodyStyle)
                {
                    fontSize = 11
                };
            _mutedStyle.normal.textColor =
                new Color(
                    0.69f,
                    0.74f,
                    0.71f);

            _statValueStyle =
                new GUIStyle(
                    _bodyStyle)
                {
                    fontSize = 14,
                    fontStyle =
                        FontStyle.Bold
                };
            _statValueStyle
                .normal.textColor =
                new Color(
                    0.96f,
                    0.91f,
                    0.78f);

            _buttonStyle =
                new GUIStyle(
                    GUI.skin.button)
                {
                    fontSize = 11,
                    fontStyle =
                        FontStyle.Bold,
                    alignment =
                        TextAnchor.MiddleCenter,
                    wordWrap = true
                };
            _buttonStyle.normal.background =
                button;
            _buttonStyle.hover.background =
                buttonHover;

            _buttonStrongStyle =
                new GUIStyle(
                    _buttonStyle)
                {
                    fontSize = 12
                };
            _buttonStrongStyle
                .normal.background =
                gold;
            _buttonStrongStyle
                .hover.background =
                goldHover;

            _warningStyle =
                new GUIStyle(
                    _bodyStyle)
                {
                    fontSize = 11,
                    fontStyle =
                        FontStyle.Bold
                };
            _warningStyle
                .normal.textColor =
                new Color(
                    1f,
                    0.67f,
                    0.25f);

            _toastStyle =
                new GUIStyle(
                    _panelStyle)
                {
                    fontSize = 13,
                    fontStyle =
                        FontStyle.Bold,
                    alignment =
                        TextAnchor.MiddleCenter
                };
            _toastStyle
                .normal.textColor =
                new Color(
                    1f,
                    0.91f,
                    0.67f);

            _progressBackgroundStyle =
                new GUIStyle(
                    GUI.skin.box);
            _progressBackgroundStyle
                .normal.background =
                progressBack;

            _progressFillStyle =
                new GUIStyle(
                    GUI.skin.box);
            _progressFillStyle
                .normal.background =
                progressFill;
        }

        private static Texture2D MakeTexture(
            Color color)
        {
            var texture =
                new Texture2D(
                    1,
                    1,
                    TextureFormat.RGBA32,
                    false);

            texture.SetPixel(
                0,
                0,
                color);

            texture.Apply();

            return texture;
        }
    }
}
