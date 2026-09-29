using System;
using System.Linq;
using FrontierRail.Domain;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FrontierRail.Runtime
{
    internal sealed class FrontierValleyHud : MonoBehaviour
    {
        private static readonly Color Ink = new Color(0.035f, 0.050f, 0.045f, 0.98f);
        private static readonly Color Panel = new Color(0.050f, 0.075f, 0.065f, 0.97f);
        private static readonly Color PanelSoft = new Color(0.085f, 0.115f, 0.10f, 0.96f);
        private static readonly Color Cream = new Color(1.00f, 0.96f, 0.84f, 1f);
        private static readonly Color Muted = new Color(0.80f, 0.84f, 0.80f, 1f);
        private static readonly Color Green = new Color(0.25f, 0.43f, 0.28f, 1f);
        private static readonly Color GreenHover = new Color(0.33f, 0.54f, 0.36f, 1f);
        private static readonly Color Gold = new Color(0.78f, 0.53f, 0.20f, 1f);
        private static readonly Color GoldHover = new Color(0.90f, 0.65f, 0.27f, 1f);
        private static readonly Color Disabled = new Color(0.18f, 0.21f, 0.19f, 0.94f);
        private static readonly Color ProgressBack = new Color(0.012f, 0.022f, 0.018f, 0.98f);

        private FrontierValleySimulation _simulation;
        private RouteId _selectedRoute = RouteId.Timber;
        private Font _font;

        private Text _coinsText;
        private Text _lineCountText;
        private Text _incomePulseText;
        private Text _objectiveText;

        private Text _routeTitleText;
        private Text _routeSubtitleText;
        private Text _producerStatText;
        private Text _trainStatText;
        private Text _cargoText;
        private Text _milestoneText;
        private Text _warningText;
        private RectTransform _progressFill;

        private Button _producerButton;
        private Text _producerButtonText;
        private Button _trainButton;
        private Text _trainButtonText;
        private Button _unlockButton;
        private Text _unlockButtonText;

        private Button[] _routeButtons;
        private Text[] _routeButtonTexts;
        private Image[] _routeButtonImages;

        private GameObject _upgradeActions;
        private GameObject _unlockAction;
        private GameObject _toastRoot;
        private Text _toastText;

        private double _lastCoins;
        private float _incomePulseUntil;
        private float _toastUntil;

        public void Initialize(FrontierValleySimulation simulation)
        {
            _simulation = simulation ?? throw new ArgumentNullException(nameof(simulation));
            _lastCoins = simulation.State.Coins.Value;

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildCanvas();
            Refresh();
        }

        public void Refresh()
        {
            if (_simulation == null)
            {
                return;
            }

            UpdateIncomePulse();
            UpdateTopBar();
            UpdateObjective();
            UpdateRoutePanel();
            UpdateRouteTabs();
            UpdateToast();
        }

        private void BuildCanvas()
        {
            var canvasRoot = new GameObject(
                "Frontier Valley HUD",
                typeof(RectTransform));
            canvasRoot.transform.SetParent(transform, false);

            var canvas = canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.35f;

            canvasRoot.AddComponent<GraphicRaycaster>();

            EnsureEventSystem();
            BuildTopBar(canvasRoot.transform);
            BuildObjectiveCard(canvasRoot.transform);
            BuildBottomSheet(canvasRoot.transform);
            BuildRouteTabs(canvasRoot.transform);
            BuildToast(canvasRoot.transform);
        }

        private static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            var eventSystemRoot = new GameObject("EventSystem");
            eventSystemRoot.AddComponent<EventSystem>();
            eventSystemRoot.AddComponent<InputSystemUIInputModule>();
        }

        private void BuildTopBar(Transform parent)
        {
            var bar = CreatePanel(
                "Top Bar",
                parent,
                Ink,
                anchorMin: new Vector2(0f, 1f),
                anchorMax: new Vector2(1f, 1f),
                pivot: new Vector2(0.5f, 1f),
                offsetMin: new Vector2(20f, -96f),
                offsetMax: new Vector2(-20f, -20f));

            CreateText(
                "Region Title",
                bar.transform,
                "FRONTIER VALLEY",
                34,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                Cream,
                anchorMin: new Vector2(0f, 0f),
                anchorMax: new Vector2(0.42f, 1f),
                offsetMin: new Vector2(24f, 0f),
                offsetMax: new Vector2(0f, 0f));

            _lineCountText = CreateText(
                "Line Count",
                bar.transform,
                string.Empty,
                17,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                Muted,
                anchorMin: new Vector2(0.42f, 0f),
                anchorMax: new Vector2(0.58f, 1f),
                offsetMin: Vector2.zero,
                offsetMax: Vector2.zero);

            _incomePulseText = CreateText(
                "Income Pulse",
                bar.transform,
                string.Empty,
                18,
                FontStyle.Bold,
                TextAnchor.MiddleRight,
                Gold,
                anchorMin: new Vector2(0.58f, 0f),
                anchorMax: new Vector2(0.76f, 1f),
                offsetMin: Vector2.zero,
                offsetMax: new Vector2(-10f, 0f));

            _coinsText = CreateText(
                "Coins",
                bar.transform,
                string.Empty,
                30,
                FontStyle.Bold,
                TextAnchor.MiddleRight,
                Cream,
                anchorMin: new Vector2(0.76f, 0f),
                anchorMax: new Vector2(1f, 1f),
                offsetMin: Vector2.zero,
                offsetMax: new Vector2(-24f, 0f));
        }

        private void BuildObjectiveCard(Transform parent)
        {
            var card = CreatePanel(
                "Objective Card",
                parent,
                Panel,
                anchorMin: new Vector2(0f, 1f),
                anchorMax: new Vector2(0f, 1f),
                pivot: new Vector2(0f, 1f),
                offsetMin: new Vector2(20f, -260f),
                offsetMax: new Vector2(390f, -112f));

            CreateText(
                "Objective Eyebrow",
                card.transform,
                "NEXT GOAL",
                17,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                Gold,
                anchorMin: new Vector2(0f, 0.68f),
                anchorMax: new Vector2(1f, 1f),
                offsetMin: new Vector2(20f, 0f),
                offsetMax: new Vector2(-20f, -14f));

            _objectiveText = CreateText(
                "Objective",
                card.transform,
                string.Empty,
                22,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                Cream,
                anchorMin: new Vector2(0f, 0f),
                anchorMax: new Vector2(1f, 0.72f),
                offsetMin: new Vector2(20f, 14f),
                offsetMax: new Vector2(-20f, 0f));
        }

        private void BuildBottomSheet(Transform parent)
        {
            var sheet = CreatePanel(
                "Selected Route Sheet",
                parent,
                Panel,
                anchorMin: new Vector2(0.5f, 0f),
                anchorMax: new Vector2(0.5f, 0f),
                pivot: new Vector2(0.5f, 0f),
                offsetMin: new Vector2(-540f, 102f),
                offsetMax: new Vector2(540f, 336f));

            _routeTitleText = CreateText(
                "Route Title",
                sheet.transform,
                string.Empty,
                18,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                Gold,
                anchorMin: new Vector2(0f, 0.72f),
                anchorMax: new Vector2(0.32f, 1f),
                offsetMin: new Vector2(22f, 0f),
                offsetMax: new Vector2(0f, -18f));

            _routeSubtitleText = CreateText(
                "Route Subtitle",
                sheet.transform,
                string.Empty,
                27,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                Cream,
                anchorMin: new Vector2(0f, 0.42f),
                anchorMax: new Vector2(0.38f, 0.78f),
                offsetMin: new Vector2(22f, 0f),
                offsetMax: new Vector2(0f, 0f));

            _producerStatText = CreateText(
                "Producer Stat",
                sheet.transform,
                string.Empty,
                19,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                Cream,
                anchorMin: new Vector2(0f, 0.15f),
                anchorMax: new Vector2(0.20f, 0.46f),
                offsetMin: new Vector2(22f, 0f),
                offsetMax: Vector2.zero);

            _trainStatText = CreateText(
                "Train Stat",
                sheet.transform,
                string.Empty,
                17,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                Cream,
                anchorMin: new Vector2(0.20f, 0.15f),
                anchorMax: new Vector2(0.39f, 0.46f),
                offsetMin: new Vector2(8f, 0f),
                offsetMax: Vector2.zero);

            _cargoText = CreateText(
                "Cargo Stat",
                sheet.transform,
                string.Empty,
                15,
                FontStyle.Normal,
                TextAnchor.UpperLeft,
                Muted,
                anchorMin: new Vector2(0.39f, 0.50f),
                anchorMax: new Vector2(0.59f, 0.75f),
                offsetMin: new Vector2(12f, 0f),
                offsetMax: Vector2.zero);

            _milestoneText = CreateText(
                "Milestone",
                sheet.transform,
                string.Empty,
                15,
                FontStyle.Normal,
                TextAnchor.UpperLeft,
                Muted,
                anchorMin: new Vector2(0.39f, 0.20f),
                anchorMax: new Vector2(0.59f, 0.48f),
                offsetMin: new Vector2(12f, 0f),
                offsetMax: Vector2.zero);

            _warningText = CreateText(
                "Bottleneck",
                sheet.transform,
                string.Empty,
                15,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                Gold,
                anchorMin: new Vector2(0.39f, 0.02f),
                anchorMax: new Vector2(0.59f, 0.24f),
                offsetMin: new Vector2(12f, 0f),
                offsetMax: Vector2.zero);

            var progressBackground = CreatePanel(
                "Delivery Progress Background",
                sheet.transform,
                ProgressBack,
                anchorMin: new Vector2(0.39f, 0f),
                anchorMax: new Vector2(0.59f, 0f),
                pivot: new Vector2(0f, 0f),
                offsetMin: new Vector2(12f, 22f),
                offsetMax: new Vector2(-10f, 32f));

            var fillObject = CreatePanel(
                "Delivery Progress Fill",
                progressBackground.transform,
                Gold,
                anchorMin: new Vector2(0f, 0f),
                anchorMax: new Vector2(0f, 1f),
                pivot: new Vector2(0f, 0.5f),
                offsetMin: Vector2.zero,
                offsetMax: Vector2.zero);
            _progressFill = fillObject.GetComponent<RectTransform>();

            CreateText(
                "Upgrade Section Label",
                sheet.transform,
                "UPGRADES",
                16,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                Gold,
                anchorMin: new Vector2(0.60f, 0.86f),
                anchorMax: new Vector2(1f, 1f),
                offsetMin: new Vector2(12f, 2f),
                offsetMax: new Vector2(-18f, -8f));

            _upgradeActions = new GameObject(
                "Upgrade Actions",
                typeof(RectTransform));
            _upgradeActions.transform.SetParent(sheet.transform, false);
            StretchRect(
                _upgradeActions.GetComponent<RectTransform>(),
                new Vector2(0.60f, 0.08f),
                new Vector2(1f, 0.92f),
                new Vector2(12f, 0f),
                new Vector2(-18f, 0f));

            _producerButton = CreateButton(
                "Producer Upgrade",
                _upgradeActions.transform,
                Green,
                GreenHover,
                anchorMin: new Vector2(0f, 0.5f),
                anchorMax: new Vector2(1f, 1f),
                offsetMin: new Vector2(0f, 5f),
                offsetMax: new Vector2(0f, 0f),
                out _producerButtonText);
            _producerButton.onClick.AddListener(UpgradeProducer);

            _trainButton = CreateButton(
                "Train Upgrade",
                _upgradeActions.transform,
                Green,
                GreenHover,
                anchorMin: new Vector2(0f, 0f),
                anchorMax: new Vector2(1f, 0.5f),
                offsetMin: new Vector2(0f, 0f),
                offsetMax: new Vector2(0f, -5f),
                out _trainButtonText);
            _trainButton.onClick.AddListener(UpgradeTrain);

            _unlockAction = new GameObject(
                "Unlock Action",
                typeof(RectTransform));
            _unlockAction.transform.SetParent(sheet.transform, false);
            StretchRect(
                _unlockAction.GetComponent<RectTransform>(),
                new Vector2(0.62f, 0.18f),
                new Vector2(1f, 0.82f),
                new Vector2(12f, 0f),
                new Vector2(-18f, 0f));

            _unlockButton = CreateButton(
                "Unlock Route",
                _unlockAction.transform,
                Gold,
                GoldHover,
                anchorMin: Vector2.zero,
                anchorMax: Vector2.one,
                offsetMin: Vector2.zero,
                offsetMax: Vector2.zero,
                out _unlockButtonText);
            _unlockButton.onClick.AddListener(UnlockRoute);
        }

        private void BuildRouteTabs(Transform parent)
        {
            var container = CreatePanel(
                "Route Tabs",
                parent,
                new Color(0f, 0f, 0f, 0f),
                anchorMin: new Vector2(0.5f, 0f),
                anchorMax: new Vector2(0.5f, 0f),
                pivot: new Vector2(0.5f, 0f),
                offsetMin: new Vector2(-540f, 18f),
                offsetMax: new Vector2(540f, 90f));

            _routeButtons = new Button[3];
            _routeButtonTexts = new Text[3];
            _routeButtonImages = new Image[3];

            for (var index = 0; index < 3; index++)
            {
                var capturedIndex = index;
                var minX = index / 3f;
                var maxX = (index + 1) / 3f;

                var button = CreateButton(
                    "Route Tab " + index,
                    container.transform,
                    PanelSoft,
                    GreenHover,
                    anchorMin: new Vector2(minX, 0f),
                    anchorMax: new Vector2(maxX, 1f),
                    offsetMin: new Vector2(index == 0 ? 0f : 5f, 0f),
                    offsetMax: new Vector2(index == 2 ? 0f : -5f, 0f),
                    out var label);

                button.onClick.AddListener(
                    () => SelectRoute((RouteId)capturedIndex));

                _routeButtons[index] = button;
                _routeButtonTexts[index] = label;
                _routeButtonImages[index] = button.GetComponent<Image>();
            }
        }

        private void BuildToast(Transform parent)
        {
            _toastRoot = CreatePanel(
                "Toast",
                parent,
                Ink,
                anchorMin: new Vector2(0.5f, 1f),
                anchorMax: new Vector2(0.5f, 1f),
                pivot: new Vector2(0.5f, 1f),
                offsetMin: new Vector2(-280f, -154f),
                offsetMax: new Vector2(280f, -106f));

            _toastText = CreateText(
                "Toast Text",
                _toastRoot.transform,
                string.Empty,
                18,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                Cream,
                anchorMin: Vector2.zero,
                anchorMax: Vector2.one,
                offsetMin: new Vector2(16f, 0f),
                offsetMax: new Vector2(-16f, 0f));

            _toastRoot.SetActive(false);
        }

        private void UpdateTopBar()
        {
            var unlocked = _simulation.State.Routes.Count(route => route.IsUnlocked);
            _lineCountText.text = unlocked + " / 3 LINES";
            _coinsText.text = FormatNumber(_simulation.State.Coins.Value) + "  COINS";

            var showPulse = Time.unscaledTime < _incomePulseUntil;
            _incomePulseText.gameObject.SetActive(showPulse);
        }

        private void UpdateIncomePulse()
        {
            var currentCoins = _simulation.State.Coins.Value;
            var gained = currentCoins - _lastCoins;

            if (gained > 0.001d)
            {
                _incomePulseText.text = "+" + FormatNumber(gained);
                _incomePulseUntil = Time.unscaledTime + 1.0f;
            }

            _lastCoins = currentCoins;
        }

        private void UpdateObjective()
        {
            _objectiveText.text = GetObjectiveText();
        }

        private void UpdateRoutePanel()
        {
            var route = _simulation.Config.GetRoute(_selectedRoute);
            var state = _simulation.State.GetRoute(_selectedRoute);

            _routeTitleText.text = route.DisplayName.ToUpperInvariant();
            _routeSubtitleText.text = route.ProducerName + "  →  " + route.DestinationName;

            var locked = !state.IsUnlocked;
            _upgradeActions.SetActive(!locked);
            _unlockAction.SetActive(locked);

            if (locked)
            {
                _producerStatText.text = string.Empty;
                _trainStatText.text = string.Empty;
                _cargoText.text = "Expansion line";
                _milestoneText.text =
                    route.RequiredRoute.HasValue &&
                    !_simulation.State.GetRoute(route.RequiredRoute.Value).IsUnlocked
                        ? "Open the previous line first"
                        : FormatNumber(route.UnlockCost.Value) + " coins to connect";
                _warningText.text = string.Empty;
                _progressFill.anchorMax = new Vector2(0f, 1f);

                _unlockButton.interactable = _simulation.CanUnlock(route.Id);
                ApplyButtonVisual(_unlockButton, _unlockButton.interactable, isGold: true);
                _unlockButtonText.text =
                    "OPEN " + route.DisplayName.ToUpperInvariant() + "\n" +
                    FormatNumber(route.UnlockCost.Value) + " coins";
                return;
            }

            var production = _simulation.GetProductionPerSecond(route.Id);
            var trainCapacity = _simulation.GetTrainCapacity(route.Id);
            var producerCost = _simulation.GetProducerUpgradeCost(route.Id);
            var trainCost = _simulation.GetTrainUpgradeCost(route.Id);

            _producerStatText.text =
                "PRODUCER LV " + state.ProducerLevel + "\n" +
                production.ToString("0.0") + " " + route.CargoName + "/sec";

            _trainStatText.text =
                "TRAIN LV " + state.TrainLevel + "\n" +
                FormatNumber(trainCapacity) + " capacity";

            _cargoText.text =
                FormatNumber(state.StoredCargo.Value) +
                " waiting  •  " +
                state.SecondsUntilDelivery.ToString("0.0") +
                "s";

            var milestone = route.GetNextMilestoneLevel(state.ProducerLevel);
            _milestoneText.text = milestone.HasValue
                ? "Next milestone Lv " + milestone.Value +
                  "  •  ×" + route.MilestoneProductionMultiplier.ToString("0.#")
                : "Current milestones complete";

            var bottleneck =
                _simulation.GetBottleneck(route.Id) == BottleneckKind.TrainCapacity;
            _warningText.text = bottleneck
                ? "TRANSPORT BOTTLENECK — UPGRADE TRAIN"
                : string.Empty;

            _progressFill.anchorMax =
                new Vector2(
                    Mathf.Clamp01((float)_simulation.GetDeliveryProgress01(route.Id)),
                    1f);

            _producerButton.interactable = _simulation.State.Coins.CanAfford(producerCost);
            _trainButton.interactable = _simulation.State.Coins.CanAfford(trainCost);
            ApplyButtonVisual(_producerButton, _producerButton.interactable, isGold: false);
            ApplyButtonVisual(_trainButton, _trainButton.interactable, isGold: false);

            var nextProduction =
                route.GetProductionPerSecond(state.ProducerLevel + 1);
            var nextTrainCapacity =
                route.GetTrainCapacity(state.TrainLevel + 1);

            _producerButtonText.text =
                "UPGRADE PRODUCER\n" +
                production.ToString("0.0") + " → " +
                nextProduction.ToString("0.0") + " /sec   •   " +
                FormatNumber(producerCost.Value) + " coins";

            _trainButtonText.text =
                "UPGRADE TRAIN\n" +
                FormatNumber(trainCapacity) + " → " +
                FormatNumber(nextTrainCapacity) + " capacity   •   " +
                FormatNumber(trainCost.Value) + " coins";
        }

        private void UpdateRouteTabs()
        {
            for (var index = 0; index < _simulation.Config.Routes.Count; index++)
            {
                var route = _simulation.Config.Routes[index];
                var state = _simulation.State.GetRoute(route.Id);

                _routeButtonTexts[index].text = state.IsUnlocked
                    ? route.DisplayName.ToUpperInvariant() +
                      "\nP" + state.ProducerLevel +
                      "   •   T" + state.TrainLevel
                    : route.DisplayName.ToUpperInvariant() +
                      "\nLOCKED";

                _routeButtonImages[index].color =
                    route.Id == _selectedRoute
                        ? Green
                        : PanelSoft;
            }
        }

        private void UpdateToast()
        {
            var visible = Time.unscaledTime < _toastUntil;
            _toastRoot.SetActive(visible);
        }

        private void SelectRoute(RouteId routeId)
        {
            _selectedRoute = routeId;
            Refresh();
        }

        private void UpgradeProducer()
        {
            var route = _simulation.Config.GetRoute(_selectedRoute);

            if (_simulation.TryUpgradeProducer(_selectedRoute))
            {
                ShowToast(route.ProducerName + " upgraded");
                Refresh();
            }
        }

        private void UpgradeTrain()
        {
            var route = _simulation.Config.GetRoute(_selectedRoute);

            if (_simulation.TryUpgradeTrain(_selectedRoute))
            {
                ShowToast(route.DisplayName + " train upgraded");
                Refresh();
            }
        }

        private void UnlockRoute()
        {
            var route = _simulation.Config.GetRoute(_selectedRoute);

            if (_simulation.TryUnlock(_selectedRoute))
            {
                ShowToast(route.DisplayName + " connected to Frontier Junction");
                Refresh();
            }
        }

        private void ShowToast(string message)
        {
            _toastText.text = message;
            _toastUntil = Time.unscaledTime + 1.7f;
            _toastRoot.SetActive(true);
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
                    return "Upgrade the " + route.DisplayName +
                           " train for " + FormatNumber(cost.Value) + " coins.";
                }
            }

            foreach (var route in _simulation.Config.Routes)
            {
                var state = _simulation.State.GetRoute(route.Id);

                if (state.IsUnlocked)
                {
                    continue;
                }

                var prerequisiteMet =
                    !route.RequiredRoute.HasValue ||
                    _simulation.State.GetRoute(route.RequiredRoute.Value).IsUnlocked;

                if (!prerequisiteMet)
                {
                    continue;
                }

                var missing = Math.Max(
                    0d,
                    route.UnlockCost.Value - _simulation.State.Coins.Value);

                return missing <= 0d
                    ? route.DisplayName + " is ready to open."
                    : "Earn " + FormatNumber(missing) +
                      " more coins to open " + route.DisplayName + ".";
            }

            var selected = _simulation.Config.GetRoute(_selectedRoute);
            var stateForSelected = _simulation.State.GetRoute(_selectedRoute);
            var milestone = selected.GetNextMilestoneLevel(stateForSelected.ProducerLevel);

            return milestone.HasValue
                ? "Grow " + selected.ProducerName +
                  " to Lv " + milestone.Value +
                  " for ×" +
                  selected.MilestoneProductionMultiplier.ToString("0.#") +
                  " output."
                : "Improve throughput across Frontier Valley.";
        }

        private GameObject CreatePanel(
            string name,
            Transform parent,
            Color color,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            var root = new GameObject(
                name,
                typeof(RectTransform));
            root.transform.SetParent(parent, false);

            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            var image = root.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;

            return root;
        }

        private Text CreateText(
            string name,
            Transform parent,
            string value,
            int fontSize,
            FontStyle fontStyle,
            TextAnchor alignment,
            Color color,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            var root = new GameObject(
                name,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Text));
            root.transform.SetParent(parent, false);

            var rect = root.GetComponent<RectTransform>();
            StretchRect(rect, anchorMin, anchorMax, offsetMin, offsetMax);

            var text = root.GetComponent<Text>();
            text.font = _font;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;

            return text;
        }

        private Button CreateButton(
            string name,
            Transform parent,
            Color normalColor,
            Color hoverColor,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax,
            out Text label)
        {
            var root = new GameObject(
                name,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(Button));
            root.transform.SetParent(parent, false);

            var rect = root.GetComponent<RectTransform>();
            StretchRect(rect, anchorMin, anchorMax, offsetMin, offsetMax);

            var image = root.GetComponent<Image>();
            image.color = normalColor;

            var button = root.GetComponent<Button>();
            button.targetGraphic = image;

            var colors = button.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = hoverColor;
            colors.pressedColor = hoverColor * 0.86f;
            colors.selectedColor = hoverColor;
            colors.disabledColor = Disabled;
            colors.colorMultiplier = 1f;
            button.colors = colors;

            label = CreateText(
                "Label",
                root.transform,
                string.Empty,
                18,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                Cream,
                anchorMin: Vector2.zero,
                anchorMax: Vector2.one,
                offsetMin: new Vector2(12f, 6f),
                offsetMax: new Vector2(-12f, -6f));

            return button;
        }

        private static void StretchRect(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static void ApplyButtonVisual(
            Button button,
            bool interactable,
            bool isGold)
        {
            var image = button.GetComponent<Image>();

            if (!interactable)
            {
                image.color = Disabled;
                return;
            }

            image.color = isGold ? Gold : Green;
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
    }
}
