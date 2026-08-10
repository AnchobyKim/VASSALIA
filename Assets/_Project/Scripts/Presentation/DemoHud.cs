using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Combat;
using Vassalia.Content;
using Vassalia.Localization;
using Vassalia.Run;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Vassalia.Presentation
{
    public sealed class DemoHud : MonoBehaviour
    {
        private DemoRunState state;
        private VisualElement root;
        private VisualElement topBar;
        private Label statusLabel;
        private Label selectedLabel;
        private Label notificationLabel;
        private readonly List<UnitCardView> shopCards = new List<UnitCardView>();
        private readonly List<Button> shopPinButtons = new List<Button>();
        private readonly List<Button> combatRelicButtons = new List<Button>();
        private UnitCardView recruitmentReservationCard;
        private VisualElement recruitmentReservationColumn;
        private Button rerollButton;
        private Button levelButton;
        private Button lockButton;
        private Button battleButton;
        private Button sellButton;
        private Button koreanButton;
        private Button englishButton;
        private Button combatSpeedButton;
        private Button shopToggleButton;
        private Button deckButton;
        private Button deckTabButton;
        private Button collectionTabButton;
        private Button deckBackButton;
        private IVisualElementScheduledItem shopSlideAnimation;
        private VisualElement deckPanel;
        private VisualElement deckContent;
        private VisualElement shopPanel;
        private VisualElement bottomBar;
        private VisualElement mapPanel;
        private VisualElement nodePanel;
        private VisualElement rewardPanel;
        private VisualElement nodeContent;
        private VisualElement rewardContent;
        private VisualElement shopProductContent;
        private VisualElement saleOverlay;
        private Label saleOverlayLabel;
        private ScrollView mapScroll;
        private VisualElement relicIconContainer;
        private VisualElement equipmentInventoryContainer;
        private VisualElement equipmentInventorySection;
        private Button inventoryToggleButton;
        private IVisualElementScheduledItem inventorySlideAnimation;
        private VisualElement relicTooltip;
        private Label relicTooltipTitle;
        private Label relicTooltipDescription;
        private VisualElement synergyPanel;
        private VisualElement enemySynergyList;
        private VisualElement playerSynergyList;
        private VisualElement synergyDescriptionOverlay;
        private Label synergyDescriptionTitle;
        private Label synergyDescriptionBody;
        private VisualElement synergyPortraitRow;
        private ScrollView synergyDescriptionScroll;
        private Label synergyTermBody;
        private VisualElement synergyUnitInfoPopup;
        private Label synergyUnitInfoTitle;
        private Label synergyUnitInfoTags;
        private VisualElement expandedSynergyRow;
        private string expandedSynergyKey;
        private IVisualElementScheduledItem synergyHideSchedule;
        private bool synergyRowHovered;
        private bool synergyOverlayHovered;
        private bool synergyPopupHovered;
        private VisualElement unitInfoPanel;
        private Label unitInfoTitle;
        private Label unitInfoStats;
        private Label unitInfoCost;
        private VisualElement unitInfoSynergyColumn;
        private VisualElement unitInfoPortrait;
        private Label unitInfoPortraitFallback;
        private VisualElement unitInfoHealthFill;
        private VisualElement unitInfoManaFill;
        private Label unitInfoHealthText;
        private Label unitInfoManaText;
        private Button unitInfoSkillSlot;
        private readonly Button[] unitInfoEquipmentSlots = new Button[3];
        private VisualElement skillTooltip;
        private VisualElement skillTooltipIcon;
        private Label skillTooltipIconFallback;
        private Label skillTooltipTitle;
        private Label skillTooltipDescription;
        private Label skillTooltipDetails;
        private IVisualElementScheduledItem unitInfoRefreshSchedule;
        private UnitDefinition inspectedDefinition;
        private int inspectedStar;
        private bool inspectedEnemy;
        private Combatant inspectedCombatant;
        private Combatant inspectedFallbackCombatant;
        private IReadOnlyList<EquipmentInstance> inspectedEquipment = Array.Empty<EquipmentInstance>();
        private readonly List<Label> shopOddsLabels = new List<Label>();
        private readonly Dictionary<int, VisualElement> equipmentInventorySlots = new Dictionary<int, VisualElement>();
        private NodeMapGraphView mapGraph;
        private Label relicInventoryLabel;
        private string selectedEventCandidate;
        private string selectedRemovalCandidate;
        private int selectedRewardIndex = -1;
        private readonly List<UnitCardView> rewardCards = new List<UnitCardView>();
        private IVisualElementScheduledItem rewardClaimAnimation;
        private bool rewardClaimAnimating;
        private bool selectedRewardIsRecruitment;
        private VisualElement poolRemovalPanel;
        private VisualElement poolRemovalCards;
        private Label poolRemovalCostLabel;
        private VisualElement eventTransformationPanel;
        private VisualElement eventTransformationContent;
        private int selectedInstanceId = -1;
        private bool shopHidden;
        private bool saleFeedbackActive;
        private int salePreviewGold = -1;
        private IReadOnlyList<UnitDefinition> encounterPreview = Array.Empty<UnitDefinition>();
        private float shopCurrentTop = ShopShownTop;
        private float shopLastAnimationTime;
        private float inventoryCurrentLeft = InventoryShownLeft;
        private float inventoryLastAnimationTime;
        private bool inventoryHidden;
        private RunNodeType? mapTransformMode;
        private Button equipmentPointerGhost;
        private int heldEquipmentId = -1;
        private DeckViewMode deckViewMode = DeckViewMode.Deck;

        private const float ShopShownTop = 74f;
        private const float ShopHiddenTop = -236f;
        private const float InventoryShownLeft = 18f;
        private const float InventoryHiddenLeft = -540f;

        private enum DeckViewMode { Deck, Collection }

        public event Action<int> BuyRequested;
        public event Action<int> ShopPinRequested;
        public event Action RerollRequested;
        public event Action LevelRequested;
        public event Action BattleRequested;
        public event Action<int> SellRequested;
        public event Action<int> MapNodeRequested;
        public event Action<int, RunNodeType> MapNodeTransformRequested;
        public event Action<int> CombatRelicBuyRequested;
        public event Action RegroupRequested;
        public event Action<RegroupTalismanChoice> RegroupTalismanRequested;
        public event Action<int> WandererRelicBuyRequested;
        public event Action<int> WandererUnitBuyRequested;
        public event Action WandererRerollRequested;
        public event Action<string> PoolRemovalRequested;
        public event Action WandererLeaveRequested;
        public event Action<int, string> EventChoiceRequested;
        public event Action<int> UnitRewardRequested;
        public event Action<CombatRewardPath> CombatRewardPathRequested;
        public event Action<string> RoyalCrestSynergyRequested;
        public event Action<int> RecruitmentRewardRequested;
        public event Action RecruitmentReservationBuyRequested;
        public event Action UnitRewardRerollRequested;
        public event Action<int> RelicRewardRequested;
        public event Action RelicSalvageRequested;
        public event Action RewardContinueRequested;
        public event Action CombatSpeedRequested;
        public event Action RestartRequested;
        public event Action<int, Vector2> EquipmentDropped;
        public event Action<Vector2> ItemRemoverDropped;
        public bool IsShopHidden => shopHidden;
        public bool HasHeldEquipment => heldEquipmentId >= 0;
        public int HeldEquipmentId => heldEquipmentId;
        public bool UnitInfoVisible => unitInfoPanel != null && unitInfoPanel.resolvedStyle.display != DisplayStyle.None;
        public Combatant InspectedCombatant => inspectedCombatant;

        public void Build(DemoRunState runState)
        {
            state = runState;
            var document = gameObject.AddComponent<UIDocument>();
            var settings = Resources.Load<PanelSettings>("DemoPanelSettings");
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<PanelSettings>();
                settings.name = "RuntimePanelSettingsFallback";
                settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                settings.referenceResolution = new Vector2Int(1920, 1080);
                settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
                settings.match = 0.5f;
            }
            document.panelSettings = settings;
            root = document.rootVisualElement;
            root.style.position = Position.Absolute;
            root.style.left = 0;
            root.style.right = 0;
            root.style.top = 0;
            root.style.bottom = 0;
            root.pickingMode = PickingMode.Ignore;

            BuildTopBar();
            BuildLeftPanel();
            BuildShopPanel();
            BuildBottomBar();
            BuildDeckPanel();
            BuildMapPanel();
            BuildSynergyPanel();
            BuildNodePanel();
            BuildRewardPanel();
            BuildUnitInfoPanel();
            BuildRelicTooltip();
            BuildPoolRemovalPanel();
            BuildEventTransformationPanel();
            BuildNotification();
            DemoLocalization.LocaleChanged += Refresh;
            Refresh();
        }

        public void ShowNotification(string key, params object[] arguments)
        {
            notificationLabel.text = DemoLocalization.Get("System", key, arguments);
            notificationLabel.style.display = DisplayStyle.Flex;
            CancelInvoke(nameof(HideNotification));
            Invoke(nameof(HideNotification), 2f);
        }

        public void SetSelected(OwnedUnit unit)
        {
            selectedInstanceId = unit?.InstanceId ?? -1;
            selectedLabel.text = unit == null
                ? DemoLocalization.Get("UI", "ui.unit.none_selected")
                : DemoLocalization.Get("UI", "ui.unit.selected", DemoLocalization.UnitName(unit.Definition.Id), unit.Star);
        }

        public void SetEncounterPreview(IReadOnlyList<UnitDefinition> enemies)
        {
            encounterPreview = enemies ?? Array.Empty<UnitDefinition>();
            RefreshSynergies();
        }

        public bool IsPointerOverShop(Vector2 screenPosition)
        {
            if (root?.panel == null || shopPanel == null || shopPanel.style.display == DisplayStyle.None) return false;
            var point = ScreenToPanelPosition(screenPosition);
            return root.worldBound.Contains(point) && shopPanel.worldBound.Contains(point);
        }

        public void ResetForNewRun(DemoRunState runState)
        {
            state = runState;
            selectedInstanceId = -1;
            selectedRewardIndex = -1;
            rewardClaimAnimating = false;
            rewardClaimAnimation?.Pause();
            inventoryHidden = false;
            inventoryCurrentLeft = 0f;
            inventoryCurrentLeft = InventoryShownLeft;
            if (equipmentInventorySection != null) equipmentInventorySection.style.left = InventoryShownLeft;
            SetShopHidden(false, false);
            Refresh();
        }

        public bool IsPointerOverUi(Vector2 screenPosition)
        {
            if (root?.panel == null) return false;
            return root.panel.Pick(ScreenToPanelPosition(screenPosition)) != null;
        }

        public void ShowEquipmentInfo(EquipmentInstance equipment, Vector2 screenPosition)
        {
            if (equipment == null) return;
            ShowEquipmentTooltip(equipment, ScreenToPanelPosition(screenPosition));
        }

        public void HideEquipmentInfo()
        {
            HideRelicTooltip();
        }

        public void UpdateHeldEquipmentPointer(Vector2 screenPosition)
        {
            if (equipmentPointerGhost == null || heldEquipmentId < 0 || root?.panel == null) return;
            MoveInventoryGhost(equipmentPointerGhost, ScreenToPanelPosition(screenPosition));
        }

        public void CancelHeldEquipment()
        {
            heldEquipmentId = -1;
            if (equipmentPointerGhost == null) return;
            equipmentPointerGhost.RemoveFromHierarchy();
            equipmentPointerGhost = null;
        }

        public void BeginHeldEquipment(int equipmentId, Vector2 screenPosition)
        {
            CancelHeldEquipment();
            if (equipmentId < 0 || root == null) return;
            heldEquipmentId = equipmentId;
            equipmentPointerGhost = RelicIconButton(null, 48, 48);
            equipmentPointerGhost.name = "EquipmentDragGhost";
            var equipment = state?.OwnedEquipment.FirstOrDefault(item => item.InstanceId == equipmentId);
            ApplyEquipmentIcon(equipmentPointerGhost, equipment?.Definition);
            equipmentPointerGhost.pickingMode = PickingMode.Ignore;
            equipmentPointerGhost.style.position = Position.Absolute;
            equipmentPointerGhost.style.opacity = .86f;
            root.Add(equipmentPointerGhost);
            equipmentPointerGhost.BringToFront();
            UpdateHeldEquipmentPointer(screenPosition);
        }

        public bool TryGetInventoryEquipmentAt(Vector2 screenPosition, out int equipmentId)
        {
            equipmentId = -1;
            if (root?.panel == null) return false;
            var panelPosition = ScreenToPanelPosition(screenPosition);
            foreach (var pair in equipmentInventorySlots)
            {
                var element = pair.Value;
                if (element?.panel != null && element.resolvedStyle.display != DisplayStyle.None &&
                    element.worldBound.Contains(panelPosition))
                {
                    equipmentId = pair.Key;
                    return true;
                }
            }
            return false;
        }

        private Vector2 ScreenToPanelPosition(Vector2 screenPosition)
        {
            var topLeftScreenPosition = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
            return RuntimePanelUtils.ScreenToPanel(root.panel, topLeftScreenPosition);
        }

        public void SetShopHidden(bool hidden, bool animate)
        {
            shopHidden = hidden;
            RefreshLanguageButtons();
            shopSlideAnimation?.Pause();
            var target = shopHidden ? ShopHiddenTop : ShopShownTop;
            if (!animate)
            {
                shopCurrentTop = target;
                if (shopPanel != null) shopPanel.style.top = target;
                return;
            }
            shopLastAnimationTime = Time.realtimeSinceStartup;
            shopSlideAnimation = shopPanel.schedule.Execute(AnimateShopPanel).Every(16);
        }

        public void SetSalePreview(bool visible, int gold = 0)
        {
            if (saleFeedbackActive == visible && (!visible || salePreviewGold == gold)) return;
            saleFeedbackActive = visible;
            salePreviewGold = visible ? gold : -1;
            shopSlideAnimation?.Pause();

            if (visible)
            {
                if (shopHidden)
                {
                    shopToggleButton.text = $"+ {gold} G";
                    return;
                }
                shopProductContent.style.visibility = Visibility.Hidden;
                saleOverlayLabel.text = $"+ {gold} G";
                saleOverlay.style.display = DisplayStyle.Flex;
            }
            else
            {
                shopProductContent.style.visibility = Visibility.Visible;
                saleOverlay.style.display = DisplayStyle.None;
                RefreshLanguageButtons();
            }
        }

        public void SetCombatMode(bool combat)
        {
            var preparationActionsEnabled = !combat && (state == null || !state.RunEnded);
            battleButton.SetEnabled(preparationActionsEnabled);
            rerollButton.SetEnabled(preparationActionsEnabled);
            levelButton.SetEnabled(preparationActionsEnabled && (state == null || state.CanPurchaseExperience));
            lockButton.SetEnabled(preparationActionsEnabled);
            foreach (var card in shopCards)
            {
                card.Root.SetEnabled(preparationActionsEnabled);
            }
            foreach (var button in combatRelicButtons) button.SetEnabled(preparationActionsEnabled);
        }

        public void SetCombatSpeed(int multiplier)
        {
            if (combatSpeedButton != null)
                combatSpeedButton.text = $"x{multiplier}";
        }

        public bool IsPointerOverUnitInfo(Vector2 screenPosition)
        {
            if (!UnitInfoVisible || root?.panel == null) return false;
            return unitInfoPanel.worldBound.Contains(ScreenToPanelPosition(screenPosition));
        }

        public void ShowUnitInfo(UnitDefinition definition, int star, bool enemy, Combatant live = null,
            IReadOnlyList<EquipmentInstance> equipment = null)
        {
            if (definition == null || unitInfoPanel == null) return;
            inspectedDefinition = definition;
            inspectedStar = Mathf.Clamp(star, 1, 3);
            inspectedEnemy = enemy;
            inspectedCombatant = live;
            inspectedEquipment = live?.Equipment ?? equipment ?? Array.Empty<EquipmentInstance>();
            inspectedFallbackCombatant = live == null
                ? new Combatant(-1, definition, inspectedStar, enemy, 0, 0, default, inspectedEquipment)
                : null;
            unitInfoPanel.style.display = DisplayStyle.Flex;
            RefreshUnitInfoIdentity();
            UpdateUnitInfoPresentation();
            SetPanelBorder(unitInfoPanel, 3, enemy ? new Color(0.90f, 0.20f, 0.18f) : new Color(0.12f, 0.78f, 0.68f));
            unitInfoPanel.BringToFront();
            unitInfoRefreshSchedule?.Resume();
        }

        public void HideUnitInfo()
        {
            unitInfoRefreshSchedule?.Pause();
            HideSkillTooltip();
            inspectedDefinition = null;
            inspectedCombatant = null;
            inspectedFallbackCombatant = null;
            inspectedEquipment = Array.Empty<EquipmentInstance>();
            if (unitInfoPanel != null) unitInfoPanel.style.display = DisplayStyle.None;
        }

        public void Refresh()
        {
            if (state == null)
            {
                return;
            }

            if (UnitInfoVisible && inspectedDefinition != null)
            {
                RefreshUnitInfoIdentity();
                UpdateUnitInfoPresentation();
            }

            statusLabel.text = DemoLocalization.Get("UI", "ui.status",
                state.Chapter, state.Node, state.Gold, state.Level, state.DeploymentCount, state.DeploymentCap, state.Lives,
                DemoLocalization.Get("UI", $"ui.node.{state.CurrentNodeType.ToString().ToLowerInvariant()}"));
            statusLabel.text += state.Level < 10 ? $"  XP {state.Experience}/{state.ExperienceToNextLevel}" : "  XP MAX";
            rerollButton.text = DemoLocalization.Get("UI", "ui.action.reroll", state.RerollCost);
            rerollButton.style.backgroundColor = state.Shop.Any(offer => offer != null && !offer.IsEmpty && offer.IsCurse)
                ? new Color(0.52f, 0.10f, 0.10f) : new Color(0.13f, 0.16f, 0.20f);
            levelButton.text = DemoLocalization.Get("UI", "ui.action.buy_xp");
            lockButton.text = DemoLocalization.Get("UI", state.ShopLocked ? "ui.action.unlock" : "ui.action.lock");
            lockButton.style.backgroundColor = state.ShopLocked
                ? new Color(0.08f, 0.36f, 0.72f)
                : new Color(0.13f, 0.16f, 0.20f);
            battleButton.text = state.RunEnded
                ? DemoLocalization.Get("UI", state.DemoCleared ? "ui.result.demo_clear" : "ui.result.game_over")
                : DemoLocalization.Get("UI", state.CurrentNodeType == RunNodeType.Combat || state.CurrentNodeType == RunNodeType.Elite || state.CurrentNodeType == RunNodeType.Boss
                    ? "ui.action.start_battle" : "ui.action.continue");
            battleButton.SetEnabled(!state.RunEnded);
            rerollButton.SetEnabled(!state.RunEnded);
            levelButton.SetEnabled(state.CanPurchaseExperience);
            lockButton.SetEnabled(!state.RunEnded);
            if (state.RunEnded && !shopHidden) SetShopHidden(true, false);
            RebuildOwnedRelics();
            RefreshLanguageButtons();
            for (var i = 0; i < shopCards.Count; i++)
            {
                var visible = i < state.Shop.Count;
                shopCards[i].Root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                shopPinButtons[i].style.display = visible && state.CanPinShopSlots ? DisplayStyle.Flex : DisplayStyle.None;
                if (!visible) continue;
                var offer = state.Shop[i];
                shopCards[i].Refresh(offer);
                var purchasePlan = state.GetShopPurchasePlan(i);
                shopCards[i].SetUpgradePreview(purchasePlan.CanUpgrade && purchasePlan.CanPurchaseWithFullBench,
                    purchasePlan.ResultStar);
                if (state.RunEnded) shopCards[i].Root.SetEnabled(false);
                shopPinButtons[i].text = state.PinnedShopIndex == i
                    ? (DemoLocalization.CurrentCode.StartsWith("ko") ? "고정 해제" : "UNPIN")
                    : (DemoLocalization.CurrentCode.StartsWith("ko") ? "상품 고정" : "PIN");
                shopPinButtons[i].SetEnabled(!offer.IsEmpty && !state.RunEnded);
            }
            var reservation = state.RecruitmentReservationOffer;
            recruitmentReservationColumn.style.display = reservation != null && !reservation.IsEmpty
                ? DisplayStyle.Flex : DisplayStyle.None;
            recruitmentReservationCard.Refresh(reservation, displayCost: state.RecruitmentReservationCost);
            recruitmentReservationCard.Root.SetEnabled(reservation != null && !reservation.IsEmpty && !state.RunEnded);
            RefreshShopOdds();
            RefreshSynergies();
            for (var i = 0; i < combatRelicButtons.Count; i++)
            {
                var offer = state.CombatRelics[i];
                combatRelicButtons[i].text = offer == null || offer.IsEmpty
                    ? "—"
                    : $"◆\n{offer.Cost} G";
                combatRelicButtons[i].SetEnabled(offer != null && !offer.IsEmpty);
                if (offer != null && !offer.IsEmpty) ApplyRelicVisual(combatRelicButtons[i], offer.Relic);
                if (state.RunEnded) combatRelicButtons[i].SetEnabled(false);
            }
            RefreshDeck();
            RefreshScreenState();
        }

        private void BuildTopBar()
        {
            topBar = Panel(new Color(0.055f, 0.065f, 0.08f, 0.96f));
            topBar.style.position = Position.Absolute;
            topBar.style.left = Length.Percent(18);
            topBar.style.right = Length.Percent(18);
            topBar.style.top = 16;
            topBar.style.height = 54;
            topBar.style.flexDirection = FlexDirection.Row;
            topBar.style.alignItems = Align.Center;
            topBar.style.justifyContent = Justify.SpaceBetween;
            statusLabel = Label(string.Empty, 17, FontStyle.Bold);
            statusLabel.style.marginLeft = 16;
            topBar.Add(statusLabel);

            var languages = new VisualElement { style = { flexDirection = FlexDirection.Row, marginRight = 8 } };
            koreanButton = ActionButton("한국어", () => DemoLocalization.SetLocale("ko"), 76);
            englishButton = ActionButton("EN", () => DemoLocalization.SetLocale("en"), 56);
            combatSpeedButton = ActionButton("x1", () => CombatSpeedRequested?.Invoke(), 56);
            combatSpeedButton.name = "CombatSpeedButton";
            languages.Add(combatSpeedButton);
            languages.Add(koreanButton);
            languages.Add(englishButton);
            topBar.Add(languages);
            root.Add(topBar);
        }

        private void RefreshLanguageButtons()
        {
            if (koreanButton == null || englishButton == null) return;
            var koreanSelected = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            var activeColor = new Color(0.08f, 0.36f, 0.72f);
            var inactiveColor = new Color(0.13f, 0.16f, 0.20f);
            koreanButton.style.backgroundColor = koreanSelected ? activeColor : inactiveColor;
            englishButton.style.backgroundColor = koreanSelected ? inactiveColor : activeColor;
            if (shopToggleButton != null && !saleFeedbackActive)
            {
                shopToggleButton.text = state != null && state.RunEnded
                    ? koreanSelected ? "다시 하기" : "Retry"
                    : koreanSelected
                        ? shopHidden ? "상점 보기" : "숨기기"
                        : shopHidden ? "Show Shop" : "Hide";
                shopToggleButton.style.backgroundColor = state != null && state.RunEnded
                    ? new Color(0.08f, 0.36f, 0.72f)
                    : new Color(0.13f, 0.16f, 0.20f);
            }
        }

        private void BuildLeftPanel()
        {
            var panel = Panel(new Color(0.06f, 0.07f, 0.085f, 0.94f));
            panel.style.position = Position.Absolute;
            panel.style.left = 18;
            panel.style.top = 96;
            panel.style.width = 292;
            panel.style.bottom = 24;
            var title = Label("AUTOCHESS", 20, FontStyle.Bold);
            title.style.color = new Color(0.91f, 0.70f, 0.24f);
            selectedLabel = Label(string.Empty, 15, FontStyle.Normal);
            selectedLabel.style.whiteSpace = WhiteSpace.Normal;
            selectedLabel.style.marginTop = 14;
            selectedLabel.style.color = new Color(0.78f, 0.84f, 0.88f);
            panel.Add(title);
            panel.Add(selectedLabel);
            var bagTitle = Label(DemoLocalization.CurrentCode.StartsWith("ko") ? "유물 주머니" : "RELIC BAG", 14, FontStyle.Bold);
            bagTitle.style.marginTop = 12;
            panel.Add(bagTitle);
            relicIconContainer = new VisualElement { style = { flexDirection = FlexDirection.Row, flexWrap = Wrap.Wrap, marginTop = 6, width = 264 } };
            relicIconContainer.name = "RelicBagGrid";
            panel.Add(relicIconContainer);
            inventoryToggleButton = ActionButton(
                DemoLocalization.CurrentCode.StartsWith("ko") ? "인벤토리 숨기기" : "HIDE INVENTORY",
                ToggleInventoryVisibility, 180);
            inventoryToggleButton.name = "InventoryVisibilityToggle";
            inventoryToggleButton.style.marginTop = 14;
            panel.Add(inventoryToggleButton);
            equipmentInventorySection = new VisualElement
            {
                name = "EquipmentInventorySection",
                style =
                {
                    position = Position.Absolute,
                    left = InventoryShownLeft,
                    top = 300,
                    width = 100,
                    overflow = Overflow.Visible
                }
            };
            var inventoryTitle = Label(DemoLocalization.CurrentCode.StartsWith("ko") ? "인벤토리" : "INVENTORY", 14, FontStyle.Bold);
            inventoryTitle.style.marginTop = 6;
            equipmentInventorySection.Add(inventoryTitle);
            equipmentInventoryContainer = new VisualElement
            {
                name = "EquipmentInventoryGrid",
                style =
                {
                    flexDirection = FlexDirection.Column,
                    flexWrap = Wrap.Wrap,
                    width = 50,
                    height = 510,
                    marginTop = 6,
                    alignItems = Align.FlexStart,
                    alignContent = Align.FlexStart,
                    flexShrink = 0
                }
            };
            equipmentInventorySection.Add(equipmentInventoryContainer);
            root.Add(panel);
            root.Add(equipmentInventorySection);
        }

        private void ToggleInventoryVisibility()
        {
            inventoryHidden = !inventoryHidden;
            inventoryToggleButton.text = DemoLocalization.CurrentCode.StartsWith("ko")
                ? inventoryHidden ? "인벤토리 보기" : "인벤토리 숨기기"
                : inventoryHidden ? "SHOW INVENTORY" : "HIDE INVENTORY";
            inventorySlideAnimation?.Pause();
            inventoryLastAnimationTime = Time.realtimeSinceStartup;
            inventorySlideAnimation = equipmentInventorySection.schedule.Execute(AnimateInventorySection).Every(16);
        }

        private void AnimateInventorySection()
        {
            var now = Time.realtimeSinceStartup;
            var deltaTime = Mathf.Max(0f, now - inventoryLastAnimationTime);
            inventoryLastAnimationTime = now;
            var target = inventoryHidden ? InventoryHiddenLeft : InventoryShownLeft;
            inventoryCurrentLeft = Mathf.MoveTowards(inventoryCurrentLeft, target, 900f * deltaTime);
            equipmentInventorySection.style.left = inventoryCurrentLeft;
            if (Mathf.Approximately(inventoryCurrentLeft, target)) inventorySlideAnimation?.Pause();
        }

        private void BuildDeckPanel()
        {
            deckPanel = Panel(new Color(0.045f, 0.052f, 0.065f, 0.99f));
            deckPanel.name = "DeckAndCollectionPanel";
            deckPanel.style.position = Position.Absolute;
            deckPanel.style.left = Length.Percent(20);
            deckPanel.style.right = Length.Percent(20);
            deckPanel.style.top = 84;
            deckPanel.style.bottom = 104;
            deckPanel.style.flexDirection = FlexDirection.Row;
            deckPanel.style.overflow = Overflow.Visible;
            deckPanel.style.display = DisplayStyle.None;

            var indexRail = new VisualElement
            {
                name = "DeckIndexRail",
                style =
                {
                    position = Position.Absolute,
                    left = -94,
                    top = 8,
                    bottom = 8,
                    width = 96,
                    overflow = Overflow.Visible
                }
            };
            deckTabButton = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "덱" : "DECK",
                () => SetDeckViewMode(DeckViewMode.Deck), 96);
            deckTabButton.name = "DeckIndexTab";
            deckTabButton.style.position = Position.Absolute;
            deckTabButton.style.left = 0;
            deckTabButton.style.top = 12;
            collectionTabButton = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "도감" : "INDEX",
                () => SetDeckViewMode(DeckViewMode.Collection), 96);
            collectionTabButton.name = "CollectionIndexTab";
            collectionTabButton.style.position = Position.Absolute;
            collectionTabButton.style.left = 0;
            collectionTabButton.style.top = 60;
            deckBackButton = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "돌아가기" : "BACK",
                CloseDeck, 96);
            deckBackButton.name = "DeckBackIndexTab";
            deckBackButton.style.position = Position.Absolute;
            deckBackButton.style.left = 0;
            deckBackButton.style.bottom = 12;
            indexRail.Add(deckTabButton);
            indexRail.Add(collectionTabButton);
            indexRail.Add(deckBackButton);
            deckPanel.Add(indexRail);

            deckContent = new VisualElement
            {
                name = "DeckViewContent",
                style = { flexGrow = 1, overflow = Overflow.Hidden }
            };
            deckPanel.Add(deckContent);
            root.Add(deckPanel);
            deckButton = ActionButton("DECK", ToggleDeck, 112);
            deckButton.name = "DeckButton";
            deckButton.style.position = Position.Absolute;
            deckButton.style.right = 24;
            deckButton.style.bottom = 24;
            root.Add(deckButton);
        }

        private void ToggleDeck()
        {
            if (deckPanel.style.display == DisplayStyle.None)
            {
                deckViewMode = DeckViewMode.Deck;
                deckPanel.style.display = DisplayStyle.Flex;
                deckPanel.BringToFront();
                RefreshDeck();
            }
            else CloseDeck();
        }

        private void CloseDeck()
        {
            if (deckPanel != null) deckPanel.style.display = DisplayStyle.None;
        }

        private void SetDeckViewMode(DeckViewMode mode)
        {
            deckViewMode = mode;
            deckPanel?.BringToFront();
            RefreshDeck();
        }

        private void RefreshDeck()
        {
            if (deckPanel == null || deckPanel.style.display == DisplayStyle.None) return;
            deckContent.Clear();
            ApplyDeckTabVisuals();
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1;
            var cardGrid = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexWrap = Wrap.Wrap,
                    alignContent = Align.FlexStart,
                    justifyContent = Justify.Center
                }
            };
            var visibleUnits = deckViewMode == DeckViewMode.Deck
                ? state.Units.Where(unit => state.Pool.TryGet(unit.Id, out var entry) && entry.Active && !entry.PermanentlyRemoved)
                : state.Units;
            foreach (var unit in visibleUnits
                .OrderBy(unit => deckViewMode == DeckViewMode.Deck &&
                    state.Pool.TryGet(unit.Id, out var entry) && !entry.ShopEligible)
                .ThenBy(unit => unit.Cost).ThenBy(unit => unit.Id))
            {
                state.Pool.TryGet(unit.Id, out var entry);
                var card = new UnitCardView(null);
                if (deckViewMode == DeckViewMode.Deck)
                {
                    card.Refresh(unit, entry.RemainingCopies, entry.TotalCopies);
                    card.SetDimmed(!entry.ShopEligible);
                }
                else
                {
                    card.Refresh(unit);
                    card.SetDimmed(false);
                }
                card.Root.AddToClassList("deck-card");
                card.Root.style.marginBottom = 10;
                cardGrid.Add(card.Root);
            }
            scroll.Add(cardGrid);
            deckContent.Add(scroll);
        }

        private void ApplyDeckTabVisuals()
        {
            var selected = new Color(0.18f, 0.46f, 0.78f);
            var idle = new Color(0.10f, 0.13f, 0.18f);
            deckTabButton.style.backgroundColor = deckViewMode == DeckViewMode.Deck ? selected : idle;
            collectionTabButton.style.backgroundColor = deckViewMode == DeckViewMode.Collection ? selected : idle;
            deckTabButton.style.left = deckViewMode == DeckViewMode.Deck ? -8 : 0;
            collectionTabButton.style.left = deckViewMode == DeckViewMode.Collection ? -8 : 0;
        }

        private void BuildShopPanel()
        {
            shopPanel = Panel(new Color(0.055f, 0.065f, 0.08f, 0.97f));
            shopPanel.style.position = Position.Absolute;
            shopPanel.style.left = 300;
            shopPanel.style.right = 300;
            shopPanel.style.top = ShopShownTop;
            shopPanel.style.height = 352;
            shopPanel.style.paddingBottom = 10;
            var title = Label("SHOP", 20, FontStyle.Bold);
            title.style.color = new Color(0.91f, 0.70f, 0.24f);
            shopPanel.Add(title);

            var oddsRow = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center, justifyContent = Justify.Center, height = 26 } };
            oddsRow.name = "ShopOddsRow";
            oddsRow.style.position = Position.Absolute;
            oddsRow.style.top = 8;
            oddsRow.style.left = 90;
            oddsRow.style.right = 280;
            oddsRow.style.flexShrink = 0;
            var oddsPrefix = Label(string.Empty, 13, FontStyle.Bold);
            oddsPrefix.name = "ShopOddsPrefix";
            oddsPrefix.style.marginRight = 8;
            shopOddsLabels.Add(oddsPrefix);
            oddsRow.Add(oddsPrefix);
            for (var cost = 1; cost <= 5; cost++)
            {
                var label = Label(string.Empty, 14, FontStyle.Bold);
                label.name = $"ShopOddsCost{cost}";
                label.style.color = CardColor(cost);
                label.style.marginLeft = 6;
                label.style.marginRight = 6;
                shopOddsLabels.Add(label);
                oddsRow.Add(label);
            }
            shopPanel.Add(oddsRow);

            var content = new VisualElement();
            shopProductContent = content;
            content.name = "ShopProductContent";
            content.style.flexDirection = FlexDirection.Row;
            content.style.alignItems = Align.FlexStart;
            content.style.justifyContent = Justify.Center;
            content.style.flexGrow = 1;

            var cardRow = new VisualElement();
            cardRow.style.flexDirection = FlexDirection.Row;
            cardRow.style.alignItems = Align.Center;
            cardRow.style.justifyContent = Justify.Center;
            cardRow.style.flexGrow = 1;
            for (var i = 0; i < 6; i++)
            {
                var index = i;
                var card = new UnitCardView(() => BuyRequested?.Invoke(index));
                card.Root.AddToClassList("shop-unit-card");
                shopCards.Add(card);
                var column = new VisualElement { style = { alignItems = Align.Center } };
                column.Add(card.Root);
                var pin = ActionButton("PIN", () => ShopPinRequested?.Invoke(index), 92);
                pin.style.height = 24;
                pin.style.fontSize = 11;
                pin.style.marginTop = 2;
                shopPinButtons.Add(pin);
                column.Add(pin);
                cardRow.Add(column);
            }

            content.Add(cardRow);

            recruitmentReservationColumn = new VisualElement
            {
                name = "RecruitmentReservationSlot",
                style = { alignItems = Align.Center, marginLeft = 12, marginRight = 6, display = DisplayStyle.None }
            };
            var reservationTitle = Label(DemoLocalization.CurrentCode.StartsWith("ko") ? "영입 예약" : "RECRUIT", 13, FontStyle.Bold);
            reservationTitle.style.color = new Color(.35f, .86f, 1f);
            recruitmentReservationColumn.Add(reservationTitle);
            recruitmentReservationCard = new UnitCardView(() => RecruitmentReservationBuyRequested?.Invoke());
            recruitmentReservationCard.Root.name = "RecruitmentReservationCard";
            recruitmentReservationColumn.Add(recruitmentReservationCard.Root);
            content.Add(recruitmentReservationColumn);

            var relicColumn = new VisualElement();
            relicColumn.style.width = 270;
            relicColumn.style.marginLeft = 10;
            var relicTitle = Label(DemoLocalization.Get("UI", "ui.relic.combat_shop"), 15, FontStyle.Bold);
            relicColumn.Add(relicTitle);
            for (var i = 0; i < 3; i++)
            {
                var index = i;
                var button = RelicIconButton(() => CombatRelicBuyRequested?.Invoke(index));
                button.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    var offer = state.CombatRelics[index];
                    if (offer != null && !offer.IsEmpty) ShowRelicTooltip(offer.Relic, evt.position);
                });
                button.RegisterCallback<PointerLeaveEvent>(_ => HideRelicTooltip());
                combatRelicButtons.Add(button);
                relicColumn.Add(button);
            }
            content.Add(relicColumn);
            shopPanel.Add(content);

            saleOverlay = new VisualElement { style = { position = Position.Absolute, left = 0, right = 0, top = 46, bottom = 56, alignItems = Align.Center, justifyContent = Justify.Center, display = DisplayStyle.None } };
            saleOverlay.name = "ShopSaleOverlay";
            saleOverlayLabel = Label(string.Empty, 46, FontStyle.Bold);
            saleOverlayLabel.style.color = new Color(1f, .82f, .26f);
            saleOverlay.Add(saleOverlayLabel);
            shopPanel.Add(saleOverlay);
            root.Add(shopPanel);
            topBar?.BringToFront();
            RefreshLanguageButtons();
        }

        private void ToggleShopVisibility()
        {
            if (state != null && state.RunEnded)
            {
                RestartRequested?.Invoke();
                return;
            }
            SetShopHidden(!shopHidden, true);
        }

        private void AnimateShopPanel()
        {
            if (shopPanel == null)
            {
                shopSlideAnimation?.Pause();
                return;
            }

            var targetTop = shopHidden ? ShopHiddenTop : ShopShownTop;
            var now = Time.realtimeSinceStartup;
            var deltaTime = Mathf.Max(0f, now - shopLastAnimationTime);
            shopLastAnimationTime = now;
            shopCurrentTop = Mathf.MoveTowards(shopCurrentTop, targetTop, 720f * deltaTime);
            shopPanel.style.top = shopCurrentTop;

            if (Mathf.Approximately(shopCurrentTop, targetTop))
                shopSlideAnimation?.Pause();
        }

        private void BuildBottomBar()
        {
            bottomBar = Panel(new Color(0.055f, 0.065f, 0.08f, 0.96f));
            bottomBar.name = "ShopControlRow";
            bottomBar.style.height = 50;
            bottomBar.style.flexShrink = 0;
            bottomBar.style.flexDirection = FlexDirection.Row;
            bottomBar.style.alignItems = Align.Center;
            bottomBar.style.justifyContent = Justify.Center;
            rerollButton = ActionButton(string.Empty, () => RerollRequested?.Invoke(), 150);
            levelButton = ActionButton(string.Empty, () => LevelRequested?.Invoke(), 150);
            shopToggleButton = ActionButton(string.Empty, ToggleShopVisibility, 150);
            shopToggleButton.name = "ShopVisibilityToggle";
            lockButton = ActionButton(string.Empty, () =>
            {
                state.ShopLocked = !state.ShopLocked;
                Refresh();
            }, 120);
            lockButton.name = "ShopLockButton";
            battleButton = ActionButton(string.Empty, () => BattleRequested?.Invoke(), 190, true);
            bottomBar.Add(rerollButton);
            bottomBar.Add(levelButton);
            bottomBar.Add(shopToggleButton);
            bottomBar.Add(lockButton);
            bottomBar.Add(battleButton);
            shopPanel.Add(bottomBar);
            RefreshLanguageButtons();
        }

        private void BuildMapPanel()
        {
            mapPanel = Panel(new Color(0.035f, 0.043f, 0.055f, 0.985f));
            mapPanel.style.position = Position.Absolute;
            mapPanel.style.left = Length.Percent(10);
            mapPanel.style.right = Length.Percent(10);
            mapPanel.style.bottom = 24;
            mapPanel.style.top = 78;
            mapPanel.style.alignItems = Align.Center;
            mapPanel.Add(Label(DemoLocalization.Get("UI", "ui.map.title"), 22, FontStyle.Bold));
            var transformControls = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 6, marginBottom = 4 } };
            transformControls.Add(ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "전투 → 이벤트" : "COMBAT → EVENT", () =>
            {
                mapTransformMode = RunNodeType.Event;
                RefreshScreenState();
            }, 180));
            transformControls.Add(ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "전투 → 재정비" : "COMBAT → REGROUP", () =>
            {
                mapTransformMode = RunNodeType.Regroup;
                RefreshScreenState();
            }, 190));
            transformControls.Add(ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "전투 → 엘리트" : "COMBAT → ELITE", () =>
            {
                mapTransformMode = RunNodeType.Elite;
                RefreshScreenState();
            }, 180));
            transformControls.name = "TalismanMapTransformControls";
            mapPanel.Add(transformControls);
            mapScroll = new ScrollView(ScrollViewMode.Vertical);
            mapScroll.name = "NodeMapScroll";
            mapScroll.style.flexGrow = 1;
            mapScroll.style.alignSelf = Align.Stretch;
            mapScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            mapScroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            mapGraph = new NodeMapGraphView();
            mapGraph.style.alignSelf = Align.Center;
            mapScroll.Add(mapGraph);
            mapScroll.RegisterCallback<GeometryChangedEvent>(_ => AlignReachableNodeToBottom());
            mapPanel.Add(mapScroll);
            root.Add(mapPanel);
        }

        private void BuildNodePanel()
        {
            nodePanel = Panel(new Color(0.035f, 0.043f, 0.055f, 0.99f));
            nodePanel.style.position = Position.Absolute;
            nodePanel.style.left = Length.Percent(22);
            nodePanel.style.right = Length.Percent(22);
            nodePanel.style.top = 100;
            nodePanel.style.bottom = 110;
            nodeContent = new ScrollView(ScrollViewMode.Vertical);
            nodeContent.style.flexGrow = 1;
            nodePanel.Add(nodeContent);
            root.Add(nodePanel);
        }

        private void BuildRewardPanel()
        {
            rewardPanel = Panel(new Color(0.035f, 0.043f, 0.055f, 0.99f));
            rewardPanel.style.position = Position.Absolute;
            rewardPanel.style.left = Length.Percent(24);
            rewardPanel.style.right = Length.Percent(24);
            rewardPanel.style.top = 120;
            rewardPanel.style.bottom = 130;
            rewardContent = new ScrollView(ScrollViewMode.Vertical);
            rewardContent.style.flexGrow = 1;
            rewardPanel.Add(rewardContent);
            root.Add(rewardPanel);
        }

        private void RefreshScreenState()
        {
            var showReward = state.PendingReward != null || state.PendingRecruitmentReward != null;
            var showMap = !showReward && state.AwaitingNodeSelection;
            var showNode = !showReward && !showMap && (state.CurrentNodeType == RunNodeType.Shop ||
                state.CurrentNodeType == RunNodeType.Regroup || state.CurrentNodeType == RunNodeType.Event);
            var showPreparation = !showReward && !showMap && !showNode;
            mapPanel.style.display = showMap ? DisplayStyle.Flex : DisplayStyle.None;
            nodePanel.style.display = showNode ? DisplayStyle.Flex : DisplayStyle.None;
            rewardPanel.style.display = showReward ? DisplayStyle.Flex : DisplayStyle.None;
            shopPanel.style.display = showPreparation ? DisplayStyle.Flex : DisplayStyle.None;
            if (showMap) mapGraph.Rebuild(state.NodeMap, state.ReachableNodeIds, id =>
            {
                if (mapTransformMode.HasValue)
                {
                    MapNodeTransformRequested?.Invoke(id, mapTransformMode.Value);
                    mapTransformMode = null;
                }
                else MapNodeRequested?.Invoke(id);
            });
            if (showMap)
            {
                var controls = mapPanel.Q<VisualElement>("TalismanMapTransformControls");
                if (controls != null)
                {
                    controls.style.display = state.CanUseCrossroadsCompass || state.CanUseChallengeSeal ? DisplayStyle.Flex : DisplayStyle.None;
                    if (controls.childCount >= 3)
                    {
                        controls[0].SetEnabled(state.CanUseCrossroadsCompass);
                        controls[1].SetEnabled(state.CanUseCrossroadsCompass);
                        controls[2].SetEnabled(state.CanUseChallengeSeal);
                    }
                }
            }
            if (showMap && mapGraph.FocusElement != null)
                mapScroll.schedule.Execute(AlignReachableNodeToBottom).StartingIn(50);
            if (showNode) RefreshNodePanel();
            if (showReward) RefreshRewardPanel();
        }

        private void AlignReachableNodeToBottom()
        {
            if (mapGraph?.FocusElement == null || mapScroll == null) return;
            var viewportHeight = mapScroll.contentViewport.resolvedStyle.height;
            if (float.IsNaN(viewportHeight) || viewportHeight <= 0f) return;
            var targetY = mapGraph.FocusY + 16f - Mathf.Max(80f, viewportHeight - 72f);
            mapScroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, targetY));
        }

        private void RefreshNodePanel()
        {
            nodeContent.Clear();
            if (state.CurrentNodeType == RunNodeType.Shop) BuildWandererShopContent();
            else if (state.CurrentNodeType == RunNodeType.Regroup) BuildRegroupContent();
            else BuildEventContent();
        }

        private void BuildRegroupContent()
        {
            nodeContent.Add(Label(DemoLocalization.Get("UI", "ui.regroup.title"), 24, FontStyle.Bold));
            var description = Label(DemoLocalization.Get("UI", "ui.regroup.description"), 16, FontStyle.Normal);
            description.style.whiteSpace = WhiteSpace.Normal;
            description.style.marginTop = 18;
            nodeContent.Add(description);
            if (state.CanUseRegroupTalisman)
            {
                var talismanTitle = Label(DemoLocalization.CurrentCode.StartsWith("ko") ? "순례자의 도시락 — 추가 선택" : "Pilgrim's Lunchbox — Bonus Choice", 16, FontStyle.Bold);
                talismanTitle.style.marginTop = 16;
                nodeContent.Add(talismanTitle);
                var choices = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 8 } };
                choices.Add(ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "4골드 획득" : "GAIN 4 GOLD",
                    () => RegroupTalismanRequested?.Invoke(RegroupTalismanChoice.Gold), 170));
                choices.Add(ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "저주 1개 제거" : "REMOVE 1 CURSE",
                    () => RegroupTalismanRequested?.Invoke(RegroupTalismanChoice.RemoveCurse), 190));
                choices.Add(ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "다음 풀 제거 무료" : "FREE POOL REMOVAL",
                    () => RegroupTalismanRequested?.Invoke(RegroupTalismanChoice.FreePoolRemoval), 210));
                nodeContent.Add(choices);
            }
            var button = ActionButton(DemoLocalization.Get("UI", "ui.regroup.claim"), () => RegroupRequested?.Invoke(), 260, true);
            button.style.marginTop = 24;
            nodeContent.Add(button);
        }

        private void BuildWandererShopContent()
        {
            nodeContent.Add(Label(DemoLocalization.Get("UI", "ui.wanderer.title"), 24, FontStyle.Bold));
            nodeContent.Add(Label(DemoLocalization.Get("UI", "ui.wanderer.relics"), 16, FontStyle.Bold));
            var relicRow = new VisualElement
            {
                name = "WandererRelicRow",
                style = { flexDirection = FlexDirection.Row, flexWrap = Wrap.NoWrap, alignItems = Align.Center }
            };
            for (var i = 0; i < state.WandererRelics.Count; i++)
            {
                var index = i;
                var offer = state.WandererRelics[i];
                if (offer == null || offer.IsEmpty) continue;
                var button = RelicIconButton(() => WandererRelicBuyRequested?.Invoke(index));
                if (!offer.IsEmpty) ApplyRelicVisual(button, offer.Relic);
                button.text = offer.IsEmpty ? "—" : $"◆\n{offer.Cost} G";
                button.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    if (!offer.IsEmpty) ShowRelicTooltip(offer.Relic, evt.position);
                });
                button.RegisterCallback<PointerLeaveEvent>(_ => HideRelicTooltip());
                button.SetEnabled(!offer.IsEmpty);
                relicRow.Add(button);
            }
            nodeContent.Add(relicRow);
            nodeContent.Add(Label(DemoLocalization.Get("UI", "ui.wanderer.units"), 16, FontStyle.Bold));
            var unitOfferRow = CardRow();
            for (var i = 0; i < state.WandererUnits.Count; i++)
            {
                var index = i;
                var offer = state.WandererUnits[i];
                if (offer == null || offer.IsEmpty) continue;
                var offerColumn = new VisualElement { style = { alignItems = Align.Center, marginRight = 8, marginBottom = 10 } };
                var card = new UnitCardView(() => WandererUnitBuyRequested?.Invoke(index));
                if (!offer.IsEmpty && offer.Unit != null)
                    card.Refresh(offer.Unit, offer.Copies);
                else card.Refresh(offer.Unit);
                card.Root.SetEnabled(!offer.IsEmpty);
                card.Root.AddToClassList("wander-unit-card");
                offerColumn.Add(card.Root);
                var price = Label(offer.IsEmpty ? DemoLocalization.Get("UI", "ui.shop.sold") : $"{offer.Cost} G", 15, FontStyle.Bold);
                if (!offer.IsEmpty && offer.Unit != null) price.style.color = CardColor(offer.Unit.Cost);
                offerColumn.Add(price);
                unitOfferRow.Add(offerColumn);
            }
            nodeContent.Add(unitOfferRow);
            var removalButton = ActionButton(DemoLocalization.Get("UI", "ui.wanderer.removal", state.PoolRemovalCost),
                OpenPoolRemovalPanel, 260);
            removalButton.name = "OpenPoolRemovalButton";
            removalButton.style.marginTop = 12;
            nodeContent.Add(removalButton);
            var controls = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 14 } };
            controls.Add(ActionButton(DemoLocalization.Get("UI", "ui.wanderer.reroll", state.WandererRerollCost), () => WandererRerollRequested?.Invoke(), 220));
            controls.Add(ActionButton(DemoLocalization.Get("UI", "ui.action.leave"), () => WandererLeaveRequested?.Invoke(), 180, true));
            nodeContent.Add(controls);
        }

        private void BuildEventContent()
        {
            var session = state.CurrentEvent;
            if (session == null) return;
            var prefix = $"ui.event.{session.Kind.ToString().ToLowerInvariant()}";
            nodeContent.Add(Label(DemoLocalization.Get("UI", prefix + ".title"), 24, FontStyle.Bold));
            var description = Label(DemoLocalization.Get("UI", prefix + ".description"), 16, FontStyle.Normal);
            description.style.whiteSpace = WhiteSpace.Normal;
            description.style.marginTop = 12;
            nodeContent.Add(description);
            if (session.CandidateIds.Count > 0)
            {
                var candidates = CardRow();
                candidates.style.marginTop = 14;
                foreach (var candidateId in session.CandidateIds)
                {
                    var captured = candidateId;
                    var card = CreatePoolCard(candidateId, () =>
                    {
                        selectedEventCandidate = captured;
                        RefreshNodePanel();
                    });
                    card.SetSelected(candidateId == selectedEventCandidate);
                    card.Root.AddToClassList("event-candidate-card");
                    candidates.Add(card.Root);
                }
                nodeContent.Add(candidates);
            }
            var choices = EventChoiceKeys(session.Kind);
            for (var i = 0; i < choices.Length; i++)
            {
                var choice = i;
                var button = ActionButton(DemoLocalization.Get("UI", prefix + "." + choices[i]),
                    () => EventChoiceRequested?.Invoke(choice, selectedEventCandidate), 520, i == choices.Length - 1);
                button.style.marginTop = 10;
                if (session.Kind == DemoEventKind.PurificationAltar && choice == 0 && state.Gold < 20) button.SetEnabled(false);
                if ((session.Kind == DemoEventKind.MagicTroupe || session.Kind == DemoEventKind.FountainOfChange) &&
                    choice == 0 && string.IsNullOrEmpty(selectedEventCandidate)) button.SetEnabled(false);
                if (session.Kind == DemoEventKind.PurificationAltar && choice == 1 &&
                    string.IsNullOrEmpty(selectedEventCandidate)) button.SetEnabled(false);
                if (session.Kind == DemoEventKind.CursedStatue && choice == 0 && state.Gold < 10) button.SetEnabled(false);
                if (session.Kind == DemoEventKind.CursedStatue && choice == 2 && state.CurrentMapNode.NextNodeIds.Any(id => state.NodeMap.GetNode(id).Type == RunNodeType.Boss)) button.SetEnabled(false);
                nodeContent.Add(button);
            }
            if (state.CanUseStorytellerChoice)
            {
                var story = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "이야기를 듣는다 — 8골드" : "HEAR THE STORY — 8 GOLD",
                    () => EventChoiceRequested?.Invoke(3, selectedEventCandidate), 520, true);
                story.name = "StorytellerChoiceButton";
                story.style.marginTop = 10;
                nodeContent.Add(story);
            }
        }

        private void RefreshRewardPanel()
        {
            rewardContent.Clear();
            rewardCards.Clear();
            if (state.PendingRecruitmentReward != null)
            {
                RefreshRecruitmentRewardPanel();
                return;
            }
            selectedRewardIsRecruitment = false;
            var reward = state.PendingReward;
            if (reward == null) return;
            if (reward.Stage == CombatRewardStage.StrategyChoice)
            {
                var elite = reward.Tier == CombatRewardTier.Elite;
                var boss = reward.Tier == CombatRewardTier.Boss;
                rewardContent.Add(Label(boss ? "보스 전투 보상" : elite ? "엘리트 전투 보상" : "전투 보상", 24, FontStyle.Bold));
                rewardContent.Add(Label($"유효 상점 레벨 Lv.{reward.EffectiveLevel}" +
                    (elite ? "  ·  선택 완료 시 +2 Gold" : string.Empty), 14, FontStyle.Normal));
                var prefix = boss ? "대" : elite ? "정예 " : string.Empty;
                rewardContent.Add(ActionButton(prefix + "영입", () => CombatRewardPathRequested?.Invoke(CombatRewardPath.Recruitment), 420, true));
                rewardContent.Add(ActionButton(prefix + "강화", () => CombatRewardPathRequested?.Invoke(CombatRewardPath.Reinforcement), 420, true));
                rewardContent.Add(ActionButton(boss ? "보스 전리품" : prefix + "전리품", () => CombatRewardPathRequested?.Invoke(CombatRewardPath.Loot), 420, true));
                return;
            }
            if (reward.Stage == CombatRewardStage.SynergyChoice)
            {
                rewardContent.Add(Label("왕실 문장 · 시너지 선택", 24, FontStyle.Bold));
                rewardContent.Add(Label("현재 사용 가능한 Lineage / Job 중 하나에 항상 +1을 적용합니다.", 14, FontStyle.Normal));
                foreach (var tag in state.AvailableRoyalCrestSynergies)
                {
                    var captured = tag;
                    rewardContent.Add(ActionButton(captured + "  +1", () => RoyalCrestSynergyRequested?.Invoke(captured), 360, true));
                }
                return;
            }
            if (reward.UnitClaimed) selectedRewardIndex = -1;
            rewardContent.Add(Label(DemoLocalization.Get("UI", "ui.reward.title"), 24, FontStyle.Bold));
            rewardContent.Add(Label(DemoLocalization.Get("UI", "ui.reward.gold", reward.GoldGained), 16, FontStyle.Normal));
            if (reward.UnitChoices.Count > 0)
            {
                rewardContent.Add(Label(reward.SelectedPath == CombatRewardPath.Loot ? "기물 카드" : DemoLocalization.Get("UI", "ui.reward.units"), 17, FontStyle.Bold));
                var unitRewardRow = CardRow();
                for (var i = 0; i < reward.UnitChoices.Count; i++)
                {
                    var index = i;
                    var choice = reward.UnitChoices[i];
                    var card = new UnitCardView(() =>
                    {
                        selectedRewardIndex = selectedRewardIndex == index ? -1 : index;
                        RefreshRewardPanel();
                    });
                    card.Refresh(choice.Unit, choice.Copies);
                    card.SetSelected(selectedRewardIndex == index);
                    card.SetDimmed(selectedRewardIndex >= 0 && selectedRewardIndex != index);
                    card.Root.SetEnabled(!reward.PrimaryClaimed);
                    card.Root.AddToClassList("unit-reward-card");
                    rewardCards.Add(card);
                    unitRewardRow.Add(card.Root);
                }
                rewardContent.Add(unitRewardRow);
            }
            if (state.CanRerollUnitReward)
            {
                var rerollReward = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "기물 보상 다시 추첨" : "REROLL UNIT REWARDS",
                    () => UnitRewardRerollRequested?.Invoke(), 240);
                rerollReward.name = "RerollUnitRewardButton";
                rerollReward.style.marginTop = 8;
                rewardContent.Add(rerollReward);
            }
            if (reward.UnitChoices.Count > 0 && !reward.PrimaryClaimed)
            {
                var confirmUnit = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "확인" : "CONFIRM", () =>
                {
                    if (selectedRewardIndex < 0)
                    {
                        ShowNotification("system.no_card_selected");
                        return;
                    }
                    if (!state.CanClaimUnitReward(selectedRewardIndex, out var reason))
                    {
                        ShowNotification(reason);
                        return;
                    }
                    AnimateUnitRewardClaim(selectedRewardIndex);
                }, 180, true);
                confirmUnit.name = "ConfirmUnitRewardButton";
                confirmUnit.style.marginTop = 10;
                rewardContent.Add(confirmUnit);
            }
            if (reward.RelicChoices.Count > 0)
            {
                rewardContent.Add(Label(DemoLocalization.Get("UI", "ui.reward.relics"), 17, FontStyle.Bold));
                if (reward.RequiresRelicChoice)
                {
                    var chooseOne = Label(DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase)
                        ? "한 가지만 선택할 수 있습니다."
                        : "Choose only one.", 14, FontStyle.Normal);
                    chooseOne.style.color = new Color(.72f, .80f, .88f);
                    chooseOne.style.marginTop = 4;
                    rewardContent.Add(chooseOne);
                }
                var relicRewardRow = CardRow();
                relicRewardRow.name = "RelicRewardRow";
                relicRewardRow.style.marginTop = 8;
                for (var i = 0; i < reward.RelicChoices.Count; i++)
                {
                    var index = i;
                    var relic = reward.RelicChoices[i];
                    var button = RelicIconButton(() => RelicRewardRequested?.Invoke(index));
                    ApplyRelicVisual(button, relic);
                    button.text = "◆";
                    button.RegisterCallback<PointerEnterEvent>(evt => ShowRelicTooltip(relic, evt.position));
                    button.RegisterCallback<PointerLeaveEvent>(_ => HideRelicTooltip());
                    button.SetEnabled(!reward.RelicClaimed);
                    if (reward.Stage == CombatRewardStage.BossRelicChoice)
                    {
                        var card = Panel(new Color(.08f, .10f, .14f, .96f));
                        card.style.width = 230;
                        card.style.minHeight = 210;
                        card.style.marginRight = 8;
                        card.style.paddingTop = 10;
                        card.style.paddingLeft = 10;
                        card.style.paddingRight = 10;
                        card.style.alignItems = Align.Center;
                        card.Add(button);
                        var name = Label(DemoLocalization.RelicName(relic.Id), 16, FontStyle.Bold);
                        name.style.marginTop = 8;
                        card.Add(name);
                        var effect = Label(DemoLocalization.RelicDescription(relic.Id), 13, FontStyle.Normal);
                        effect.style.whiteSpace = WhiteSpace.Normal;
                        effect.style.color = new Color(.76f, .80f, .86f);
                        effect.style.marginTop = 6;
                        card.Add(effect);
                        relicRewardRow.Add(card);
                    }
                    else relicRewardRow.Add(button);
                }
                rewardContent.Add(relicRewardRow);
                if (state.CanSalvageCurrentRelicReward)
                {
                    var salvage = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "유물 분해" : "SALVAGE RELIC",
                        () => RelicSalvageRequested?.Invoke(), 210);
                    salvage.name = "SalvageRelicRewardButton";
                    salvage.style.marginTop = 8;
                    rewardContent.Add(salvage);
                }
            }
            var continueButton = ActionButton(DemoLocalization.Get("UI", "ui.action.continue"), () => RewardContinueRequested?.Invoke(), 220, true);
            continueButton.style.marginTop = 18;
            continueButton.SetEnabled(reward.Stage == CombatRewardStage.ReadyToComplete);
            rewardContent.Add(continueButton);
        }

        private void RefreshRecruitmentRewardPanel()
        {
            var session = state.PendingRecruitmentReward;
            if (session == null) return;
            if (selectedRewardIndex >= session.UnitChoices.Count) selectedRewardIndex = -1;
            selectedRewardIsRecruitment = true;
            rewardContent.Add(Label(DemoLocalization.CurrentCode.StartsWith("ko") ? "신규 기물 영입" : "UNIT RECRUITMENT", 24, FontStyle.Bold));
            var row = CardRow();
            row.name = "RecruitmentRewardRow";
            for (var i = 0; i < session.UnitChoices.Count; i++)
            {
                var index = i;
                var unit = session.UnitChoices[i];
                var card = new UnitCardView(() =>
                {
                    selectedRewardIndex = selectedRewardIndex == index ? -1 : index;
                    RefreshRewardPanel();
                });
                card.Refresh(unit, UnitPoolState.BaseCopies(unit.Cost));
                card.SetSelected(selectedRewardIndex == index);
                card.SetDimmed(selectedRewardIndex >= 0 && selectedRewardIndex != index);
                card.Root.AddToClassList("recruitment-reward-card");
                rewardCards.Add(card);
                row.Add(card.Root);
            }
            rewardContent.Add(row);
            var description = Label(DemoLocalization.CurrentCode.StartsWith("ko")
                ? "선택한 기물 1성을 즉시 얻고 다음 전투 상점에 예약 슬롯이 생성됩니다."
                : "Gain one copy now and reserve one paid copy in the next Combat Shop.", 14, FontStyle.Normal);
            description.style.whiteSpace = WhiteSpace.Normal;
            rewardContent.Add(description);
            var confirm = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "영입" : "RECRUIT", () =>
            {
                if (selectedRewardIndex < 0)
                {
                    ShowNotification("system.no_card_selected");
                    return;
                }
                if (!state.CanClaimRecruitmentReward(selectedRewardIndex, out var reason))
                {
                    ShowNotification(reason);
                    return;
                }
                AnimateUnitRewardClaim(selectedRewardIndex);
            }, 180, true);
            confirm.name = "ConfirmRecruitmentRewardButton";
            rewardContent.Add(confirm);
        }

        private void AnimateUnitRewardClaim(int index)
        {
            if (rewardClaimAnimating || index < 0 || index >= rewardCards.Count) return;
            rewardClaimAnimating = true;
            var card = rewardCards[index];
            card.SetSelected(false);
            card.SetDimmed(false);
            foreach (var other in rewardCards) other.Root.SetEnabled(false);

            var element = card.Root;
            var start = element.worldBound;
            var rootBounds = root.worldBound;
            element.RemoveFromHierarchy();
            root.Add(element);
            element.style.position = Position.Absolute;
            element.style.left = start.xMin - rootBounds.xMin;
            element.style.top = start.yMin - rootBounds.yMin;
            element.style.width = start.width;
            element.style.height = start.height;
            element.BringToFront();

            var startTime = Time.realtimeSinceStartup;
            rewardClaimAnimation?.Pause();
            rewardClaimAnimation = root.schedule.Execute(() =>
            {
                var t = Mathf.Clamp01((Time.realtimeSinceStartup - startTime) / .42f);
                var eased = 1f - Mathf.Pow(1f - t, 3f);
                var deckBounds = deckButton.worldBound;
                var targetX = deckBounds.center.x - rootBounds.xMin;
                var targetY = deckBounds.center.y - rootBounds.yMin;
                element.style.left = Mathf.Lerp(start.xMin - rootBounds.xMin, targetX, eased);
                element.style.top = Mathf.Lerp(start.yMin - rootBounds.yMin, targetY, eased);
                element.style.width = Mathf.Lerp(start.width, 18f, eased);
                element.style.height = Mathf.Lerp(start.height, 22f, eased);
                element.style.opacity = Mathf.Lerp(1f, .25f, eased);
                if (t < 1f) return;
                rewardClaimAnimation?.Pause();
                element.RemoveFromHierarchy();
                var claimedIndex = selectedRewardIndex;
                selectedRewardIndex = -1;
                rewardClaimAnimating = false;
                if (selectedRewardIsRecruitment) RecruitmentRewardRequested?.Invoke(claimedIndex);
                else UnitRewardRequested?.Invoke(claimedIndex);
                selectedRewardIsRecruitment = false;
            }).Every(16);
        }

        private static VisualElement CardRow()
        {
            return new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexWrap = Wrap.Wrap,
                    alignItems = Align.FlexStart,
                    justifyContent = Justify.Center
                }
            };
        }

        private UnitCardView CreatePoolCard(string id, Action onClick)
        {
            var card = new UnitCardView(onClick);
            if (id.StartsWith("curse_", StringComparison.OrdinalIgnoreCase))
            {
                var curseEntry = state.Curses.Entries.FirstOrDefault(candidate => candidate.Definition.Id == id);
                card.Refresh(curseEntry?.Definition, curseEntry?.Copies);
                return card;
            }

            var unit = state.Units.FirstOrDefault(candidate => candidate.Id == id);
            if (state.Pool.TryGet(id, out var poolEntry)) card.Refresh(unit, poolEntry.RemainingCopies, poolEntry.TotalCopies);
            else card.Refresh(unit);
            return card;
        }

        private void RefreshShopOdds()
        {
            if (shopOddsLabels.Count != 6 || state == null) return;
            shopOddsLabels[0].text = DemoLocalization.Get("UI", "ui.shop.odds", state.Level);
            for (var cost = 1; cost <= 5; cost++)
            {
                var probability = state.GetCurrentCostProbability(cost);
                shopOddsLabels[cost].text = $"{cost}  {probability:0.#}%";
            }
        }

        private void BuildSynergyPanel()
        {
            synergyPanel = Panel(new Color(0.035f, 0.045f, 0.06f, 0.94f));
            synergyPanel.name = "BattleSynergyPanel";
            synergyPanel.style.position = Position.Absolute;
            synergyPanel.style.right = 24;
            synergyPanel.style.top = 96;
            synergyPanel.style.width = 280;
            synergyPanel.style.overflow = Overflow.Visible;
            synergyPanel.pickingMode = PickingMode.Ignore;

            var enemyTitle = Label("ENEMY SYNERGY", 14, FontStyle.Bold);
            enemyTitle.style.color = new Color(1f, 0.42f, 0.38f);
            synergyPanel.Add(enemyTitle);
            enemySynergyList = new VisualElement { pickingMode = PickingMode.Ignore };
            synergyPanel.Add(enemySynergyList);

            var allyTitle = Label("ALLY SYNERGY", 14, FontStyle.Bold);
            allyTitle.style.marginTop = 10;
            allyTitle.style.color = new Color(0.35f, 0.95f, 0.62f);
            synergyPanel.Add(allyTitle);
            playerSynergyList = new VisualElement { pickingMode = PickingMode.Ignore };
            synergyPanel.Add(playerSynergyList);

            synergyDescriptionOverlay = new VisualElement
            {
                name = "SynergyDescriptionOverlay",
                pickingMode = PickingMode.Position
            };
            synergyDescriptionOverlay.style.position = Position.Absolute;
            synergyDescriptionOverlay.style.display = DisplayStyle.None;
            synergyDescriptionOverlay.style.width = 460;
            synergyDescriptionOverlay.style.minHeight = 88;
            synergyDescriptionOverlay.style.maxHeight = 680;
            synergyDescriptionOverlay.style.paddingLeft = 9;
            synergyDescriptionOverlay.style.paddingRight = 9;
            synergyDescriptionOverlay.style.paddingTop = 7;
            synergyDescriptionOverlay.style.paddingBottom = 9;
            synergyDescriptionOverlay.style.borderBottomLeftRadius = 4;
            synergyDescriptionOverlay.style.borderBottomRightRadius = 4;
            synergyDescriptionTitle = Label(string.Empty, 14, FontStyle.Bold);
            synergyPortraitRow = new VisualElement
            {
                name = "SynergyPortraitRow",
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexWrap = Wrap.Wrap,
                    marginTop = 7
                }
            };
            synergyDescriptionBody = Label(string.Empty, 13, FontStyle.Normal);
            synergyDescriptionBody.enableRichText = true;
            synergyDescriptionBody.style.marginTop = 5;
            synergyDescriptionBody.style.whiteSpace = WhiteSpace.Normal;
            synergyTermBody = Label(string.Empty, 12, FontStyle.Normal);
            synergyTermBody.style.marginTop = 8;
            synergyTermBody.style.whiteSpace = WhiteSpace.Normal;
            synergyTermBody.style.color = new Color(.72f, .82f, .88f);
            synergyDescriptionScroll = new ScrollView(ScrollViewMode.Vertical)
            {
                name = "SynergyDescriptionScroll"
            };
            synergyDescriptionScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            synergyDescriptionScroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            synergyDescriptionScroll.style.maxHeight = 620;
            synergyDescriptionScroll.style.marginTop = 4;
            synergyDescriptionOverlay.Add(synergyDescriptionTitle);
            synergyDescriptionScroll.Add(synergyPortraitRow);
            synergyDescriptionScroll.Add(synergyDescriptionBody);
            synergyDescriptionScroll.Add(synergyTermBody);
            synergyDescriptionOverlay.Add(synergyDescriptionScroll);
            synergyDescriptionOverlay.RegisterCallback<PointerEnterEvent>(_ =>
            {
                synergyOverlayHovered = true;
                synergyHideSchedule?.Pause();
            });
            synergyDescriptionOverlay.RegisterCallback<PointerLeaveEvent>(_ =>
            {
                synergyOverlayHovered = false;
                ScheduleHideSynergyDescription();
            });
            synergyPanel.Add(synergyDescriptionOverlay);
            synergyPanel.style.display = DisplayStyle.None;
            root.Add(synergyPanel);

            synergyUnitInfoPopup = Panel(new Color(0.025f, 0.035f, 0.05f, 0.995f));
            synergyUnitInfoPopup.name = "SynergyUnitInfoPopup";
            synergyUnitInfoPopup.style.position = Position.Absolute;
            synergyUnitInfoPopup.style.width = 250;
            synergyUnitInfoPopup.style.display = DisplayStyle.None;
            synergyUnitInfoPopup.pickingMode = PickingMode.Position;
            synergyUnitInfoTitle = Label(string.Empty, 15, FontStyle.Bold);
            synergyUnitInfoTags = Label(string.Empty, 13, FontStyle.Normal);
            synergyUnitInfoTags.style.marginTop = 5;
            synergyUnitInfoTags.style.whiteSpace = WhiteSpace.Normal;
            synergyUnitInfoPopup.Add(synergyUnitInfoTitle);
            synergyUnitInfoPopup.Add(synergyUnitInfoTags);
            synergyUnitInfoPopup.RegisterCallback<PointerEnterEvent>(_ =>
            {
                synergyPopupHovered = true;
                synergyHideSchedule?.Pause();
            });
            synergyUnitInfoPopup.RegisterCallback<PointerLeaveEvent>(_ =>
            {
                synergyPopupHovered = false;
                synergyUnitInfoPopup.style.display = DisplayStyle.None;
                ScheduleHideSynergyDescription();
            });
            root.Add(synergyUnitInfoPopup);
        }

        private void RefreshSynergies()
        {
            if (synergyPanel == null || state == null) return;
            synergyRowHovered = false;
            synergyOverlayHovered = false;
            synergyPopupHovered = false;
            HideSynergyDescription(true);
            enemySynergyList.Clear();
            playerSynergyList.Clear();

            var enemyDefinitions = encounterPreview;
            var allyDefinitions = state.OwnedUnits.Where(unit => unit.Zone == PlacementZone.Board)
                .Select(unit => unit.Definition).ToList();
            var enemies = SortSynergies(SynergySnapshot.ProgressFor(enemyDefinitions, true), enemyDefinitions);
            var allies = SortSynergies(SynergySnapshot.ProgressFor(allyDefinitions, false, state.RoyalCrestSynergyTag), allyDefinitions);
            foreach (var progress in enemies) enemySynergyList.Add(SynergyRow(progress, true));
            foreach (var progress in allies) playerSynergyList.Add(SynergyRow(progress, false));
            synergyPanel.style.display = enemies.Count > 0 || allies.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static IReadOnlyList<SynergyProgress> SortSynergies(
            IEnumerable<SynergyProgress> values, IEnumerable<UnitDefinition> definitions)
        {
            var lineages = new HashSet<string>(definitions.SelectMany(unit => unit.Lineages), StringComparer.OrdinalIgnoreCase);
            return values.OrderByDescending(value => value.Tier)
                .ThenBy(value => lineages.Contains(value.Id) ? 0 : 1)
                .ThenBy(value => value.Id, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private VisualElement SynergyRow(SynergyProgress progress, bool enemy)
        {
            var row = new VisualElement { pickingMode = PickingMode.Position };
            row.name = $"SynergyRow_{NormalizeSynergyId(progress.Id)}_{(enemy ? "Enemy" : "Ally")}";
            row.AddToClassList("synergy-row");
            row.style.height = 30;
            row.style.marginTop = 2;
            row.style.paddingLeft = 7;
            row.style.paddingRight = 7;
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.justifyContent = Justify.SpaceBetween;
            SetRowBottomRadius(row, 3);
            row.style.borderTopLeftRadius = 3;
            row.style.borderTopRightRadius = 3;
            row.style.backgroundColor = enemy
                ? new Color(0.28f, 0.07f, 0.07f, 0.82f)
                : new Color(0.04f, 0.15f, 0.17f, 0.82f);

            var identity = new VisualElement { pickingMode = PickingMode.Ignore };
            identity.style.flexDirection = FlexDirection.Row;
            identity.style.alignItems = Align.Center;
            identity.style.flexGrow = 1;
            identity.Add(CreateSynergyIcon(progress));
            var name = Label(SynergyName(progress.Id), 14, FontStyle.Bold);
            identity.Add(name);
            var count = Label($"{progress.Count}/{progress.NextThreshold}", 14, FontStyle.Bold);
            count.style.color = progress.Tier > 0 ? new Color(1f, 0.82f, 0.27f) : new Color(0.72f, 0.78f, 0.82f);
            row.Add(identity);
            row.Add(count);
            row.RegisterCallback<PointerEnterEvent>(_ =>
            {
                synergyRowHovered = true;
                ShowSynergyDescription(progress, enemy, row);
            });
            row.RegisterCallback<PointerLeaveEvent>(_ =>
            {
                synergyRowHovered = false;
                ScheduleHideSynergyDescription();
            });
            return row;
        }

        private static VisualElement CreateSynergyIcon(SynergyProgress progress)
        {
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.name = $"SynergyIcon_{NormalizeSynergyId(progress.Id)}_Tier{progress.Tier}";
            icon.AddToClassList("synergy-icon");
            icon.style.width = 22;
            icon.style.height = 22;
            icon.style.flexShrink = 0;
            icon.style.marginRight = 7;
            icon.style.borderTopLeftRadius = 11;
            icon.style.borderTopRightRadius = 11;
            icon.style.borderBottomLeftRadius = 11;
            icon.style.borderBottomRightRadius = 11;

            // Drop a Sprite at this Resources path to replace the generated placeholder without changing code.
            var sprite = Resources.Load<Sprite>($"SynergyIcons/{NormalizeSynergyId(progress.Id)}/tier_{progress.Tier}");
            if (sprite != null)
            {
                icon.style.backgroundImage = new StyleBackground(sprite);
                return icon;
            }

            var color = SynergyTierColor(progress.Tier);
            icon.style.backgroundColor = new Color(color.r * 0.45f, color.g * 0.45f, color.b * 0.45f, 1f);
            SetPanelBorder(icon, 2, color);
            var tier = Label(progress.Tier <= 0 ? "-" : progress.Tier.ToString(), 12, FontStyle.Bold);
            tier.style.flexGrow = 1;
            tier.style.unityTextAlign = TextAnchor.MiddleCenter;
            tier.style.color = Color.white;
            icon.Add(tier);
            return icon;
        }

        private void ShowSynergyDescription(SynergyProgress progress, bool enemy, VisualElement row)
        {
            var key = $"{(enemy ? "enemy" : "ally")}:{progress.Id}";
            synergyHideSchedule?.Pause();
            if (expandedSynergyKey == key && synergyDescriptionOverlay.style.display == DisplayStyle.Flex) return;

            HideSynergyDescription(true);
            expandedSynergyKey = key;
            expandedSynergyRow = row;
            synergyDescriptionTitle.text = SynergyDescriptionTitle(progress);
            RebuildSynergyPortraits(progress.Id);
            synergyDescriptionBody.text = BuildSynergyTierDescription(progress);
            synergyTermBody.text = SynergyTermDescription(progress.Id);
            synergyTermBody.style.display = string.IsNullOrEmpty(synergyTermBody.text)
                ? DisplayStyle.None : DisplayStyle.Flex;
            var accent = enemy ? new Color(0.9f, 0.24f, 0.22f) : new Color(0.20f, 0.78f, 0.64f);
            synergyDescriptionOverlay.style.backgroundColor = enemy
                ? new Color(0.20f, 0.045f, 0.045f, 0.99f)
                : new Color(0.025f, 0.12f, 0.13f, 0.99f);
            SetPanelBorder(synergyDescriptionOverlay, 1, accent);

            var panelBounds = synergyPanel.worldBound;
            var rowBounds = row.worldBound;
            synergyDescriptionOverlay.style.left = rowBounds.xMin - panelBounds.xMin - 460f;
            var localTop = rowBounds.yMin - panelBounds.yMin;
            var availableHeight = Mathf.Max(120f, root.resolvedStyle.height - panelBounds.yMin - 12f);
            var overlayHeight = Mathf.Min(680f, availableHeight);
            synergyDescriptionOverlay.style.maxHeight = overlayHeight;
            synergyDescriptionScroll.style.maxHeight = Mathf.Max(80f, overlayHeight - 48f);
            synergyDescriptionOverlay.style.top = Mathf.Clamp(localTop, 0f,
                Mathf.Max(0f, availableHeight - overlayHeight));
            synergyDescriptionOverlay.style.display = DisplayStyle.Flex;
            synergyDescriptionOverlay.BringToFront();
        }

        private void RebuildSynergyPortraits(string synergyId)
        {
            synergyPortraitRow.Clear();
            foreach (var unit in state.Units.Where(candidate =>
                         candidate.Lineages.Contains(synergyId, StringComparer.OrdinalIgnoreCase) ||
                         candidate.Jobs.Contains(synergyId, StringComparer.OrdinalIgnoreCase))
                     .OrderBy(candidate => candidate.Cost).ThenBy(candidate => candidate.Id))
            {
                synergyPortraitRow.Add(CreateSynergyPortrait(unit));
            }
        }

        private VisualElement CreateSynergyPortrait(UnitDefinition unit)
        {
            var portrait = new Button { text = string.Empty, name = $"SynergyPortrait_{unit.Id}" };
            portrait.style.width = 58;
            portrait.style.height = 66;
            portrait.style.marginRight = 5;
            portrait.style.marginBottom = 5;
            portrait.style.paddingLeft = 0;
            portrait.style.paddingRight = 0;
            portrait.style.paddingTop = 0;
            portrait.style.paddingBottom = 0;
            portrait.style.backgroundColor = new Color(.04f, .07f, .10f);
            SetPanelBorder(portrait, 3, CardColor(unit.Cost));
            var sprite = Resources.Load<Sprite>($"UnitPortraits/{unit.Id}");
            if (sprite != null)
            {
                portrait.style.backgroundImage = new StyleBackground(sprite);
            }
            else
            {
                var symbol = Label(unit.Id.Substring(unit.Id.Length - 2), 20, FontStyle.Bold);
                symbol.style.flexGrow = 1;
                symbol.style.unityTextAlign = TextAnchor.MiddleCenter;
                symbol.pickingMode = PickingMode.Ignore;
                portrait.Add(symbol);
            }
            portrait.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 1) return;
                ShowSynergyUnitInfo(unit, evt.position);
                evt.StopPropagation();
            });
            return portrait;
        }

        private void ShowSynergyUnitInfo(UnitDefinition unit, Vector2 pointerPosition)
        {
            var korean = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            synergyUnitInfoTitle.text = DemoLocalization.UnitName(unit.Id);
            synergyUnitInfoTags.text = korean
                ? $"종족: {string.Join(", ", unit.Lineages.Select(SynergyName))}\n직업: {string.Join(", ", unit.Jobs.Select(SynergyName))}"
                : $"Lineage: {string.Join(", ", unit.Lineages.Select(SynergyName))}\nJob: {string.Join(", ", unit.Jobs.Select(SynergyName))}";
            synergyUnitInfoPopup.style.left = Mathf.Clamp(pointerPosition.x + 10f, 8f,
                Mathf.Max(8f, root.resolvedStyle.width - 258f));
            synergyUnitInfoPopup.style.top = Mathf.Clamp(pointerPosition.y + 10f, 8f,
                Mathf.Max(8f, root.resolvedStyle.height - 120f));
            synergyUnitInfoPopup.style.display = DisplayStyle.Flex;
            synergyUnitInfoPopup.BringToFront();
        }

        private void ScheduleHideSynergyDescription()
        {
            synergyHideSchedule?.Pause();
            synergyHideSchedule = synergyPanel.schedule.Execute(() => HideSynergyDescription()).StartingIn(120);
        }

        private void HideSynergyDescription(bool force = false)
        {
            synergyHideSchedule?.Pause();
            if (!force && (synergyRowHovered || synergyOverlayHovered || synergyPopupHovered)) return;
            if (expandedSynergyRow != null) SetRowBottomRadius(expandedSynergyRow, 3);
            expandedSynergyRow = null;
            expandedSynergyKey = null;
            if (synergyDescriptionOverlay != null) synergyDescriptionOverlay.style.display = DisplayStyle.None;
            if (synergyUnitInfoPopup != null) synergyUnitInfoPopup.style.display = DisplayStyle.None;
            synergyOverlayHovered = false;
            synergyPopupHovered = false;
        }

        private string SynergyTermDescription(string id)
        {
            var korean = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            return id switch
            {
                "Slime" => korean
                    ? $"슬라임 조각: 5개를 소비하면 기물 풀에서 획득 가능한 무작위 슬라임 기물 1개를 얻습니다. 현재 보유량은 {state.SlimeFragments}개입니다."
                    : $"Slime Fragment: Spend 5 to gain one random Slime currently available from the Unit Pool. Currently owned: {state.SlimeFragments}.",
                _ => string.Empty
            };
        }

        private static void SetRowBottomRadius(VisualElement row, float radius)
        {
            row.style.borderBottomLeftRadius = radius;
            row.style.borderBottomRightRadius = radius;
        }

        private static string NormalizeSynergyId(string id) => id.Trim().ToLowerInvariant().Replace(' ', '_');

        private static Color SynergyTierColor(int tier)
        {
            return tier switch
            {
                1 => new Color(0.82f, 0.58f, 0.24f),
                2 => new Color(0.24f, 0.58f, 0.96f),
                3 => new Color(0.72f, 0.34f, 0.94f),
                4 => new Color(0.95f, 0.72f, 0.18f),
                _ => new Color(0.52f, 0.58f, 0.63f)
            };
        }

        private static string SynergyDescriptionTitle(SynergyProgress progress)
        {
            var korean = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            if (korean)
                return progress.Tier > 0
                    ? $"{SynergyName(progress.Id)} · 현재 {progress.Tier}단계"
                    : $"{SynergyName(progress.Id)} · 아직 비활성";
            return progress.Tier > 0
                ? $"{SynergyName(progress.Id)} · Tier {progress.Tier} active"
                : $"{SynergyName(progress.Id)} · Inactive";
        }

        private static string SynergyEffectDescription(string id)
        {
            var korean = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            if (korean)
            {
                return id switch
                {
                    "Demon" => "3/5/7: 악마 물리 공격력 +8/16/28%. 아군 사망 시 추가 공격력, 최대 5/6/8중첩.",
                    "Slime" => "2/4/6: 전투 종료 시 슬라임 조각 1/2/3개 획득. 슬라임 성급 합계의 초과분만큼 추가 획득.",
                    "Undead" => "2/4/6: 전체 흡혈 +3/6/10%, 언데드는 +6/12/20%.",
                    "Gobl" => "1/3/5: 기본 공격마다 공격 속도 +2/3/4%, 최대 4/6/8중첩. 처치 시 물리 공격력·이동 속도 +20/35/50%.",
                    "Dark Elf" => "2/4/6: 전투 시작 시 적 1/3/5명 표식. 대상이 받는 피해 +20/30/50%.",
                    "Beastkin" => "2/4/6/8: 최대 체력 +8/12/24/40%, 물리 공격력 +10/18/24/32%, 공격 속도 +8/15/30/40%.",
                    "Fallen" => "2/4: 전투 시작 시 적 1/2명의 현재 체력 20/50% 감소. 보스에게도 동일 적용.",
                    "Treant" => "2/4/6: 매초 최대 체력의 1/2/4%를 회복합니다. 체력이 최대일 때는 마나를 2/4/6 획득합니다.",
                    "Ancient" => "1/3: 기본 공격 마나 +5/8. 스킬 후 2초간 공격 속도 +20/35%.",
                    "Demon Lord" => "1: 마왕의 물리·마법 공격력 +25%, 최대 체력 +20%.",
                    "Guardian" => "2/4/6: 아군 물리·마법 방어력 +15/30/50. 수호자는 대신 +30/60/100.",
                    "Vanguard" => "2/4/6: 전투 시작 시 8초간 최대 체력 12/22/30% 방어막. 종료 시 물리 공격력 +10/15/20%.",
                    "Warrior" => "2/4/6: 기본 공격 시 12/22/35% 확률로 추가 기본 공격.",
                    "Hunter" => "2/4/6: 사거리 +1. 거리 1칸마다 피해 +3/5/8%, 최대 +15/30/40%.",
                    "Assassin" => "2/4: 전체 치명타 확률 +5/10%. 암살자 스킬도 치명타 가능.",
                    "Elementalist" => "2/4/6: 전체 필요 마나 8/14/22 감소. 스킬 사용 시 체력 비례 방어막.",
                    "Necromancer" => "2/4: 처음 사망한 아군 1/2명을 최대 체력 50/40%로 부활.",
                    "Battle Mage" => "2/4: 전투 마법사의 스킬 피해가 적을 1.0/1.5초 기절시킴.",
                    "Shaman" => "1/3/5: 주술사 스킬 사용 시 전체 마법 공격력 +1/2/3%, 최대 3/5/8중첩.",
                    "Commander" => "2/4: 전체 최대 체력 +5/10%.",
                    _ => "시너지 효과 설명이 준비 중입니다."
                };
            }

            return id switch
            {
                "Demon" => "3/5/7: Demon Physical Attack +8/16/28%; allied deaths add Physical Attack, up to 5/6/8 stacks.",
                "Slime" => "2/4/6: Gain 1/2/3 Slime Fragments after combat, plus the Slime star total above 2/4/6.",
                "Undead" => "2/4/6: Team Lifesteal +3/6/10%; Undead gain +6/12/20% instead.",
                "Gobl" => "1/3/5: Basic attacks grant +2/3/4% Attack Speed, up to 4/6/8 stacks; kills grant +20/35/50% Physical Attack and Move Speed.",
                "Dark Elf" => "2/4/6: Mark 1/3/5 enemies; marked targets take +20/30/50% damage.",
                "Beastkin" => "2/4/6/8: Max Health +8/12/24/40%, Physical Attack +10/18/24/32%, Attack Speed +8/15/30/40%.",
                "Fallen" => "2/4: Reduce 1/2 enemies' current HP by 20/50%; bosses take half.",
                "Treant" => "2/4/6: Restore 1/2/4% Max Health each second; at full Health gain 2/4/6 Mana instead.",
                "Ancient" => "1/3: Basic attacks grant +5/8 Mana; casting grants +20/35% Attack Speed for 2 seconds.",
                "Demon Lord" => "1: Demon Lord gains +25% Physical and Magic Attack and +20% Max HP.",
                "Guardian" => "2/4/6: Allies gain +15/30/50 Physical and Magic Defense; Guardians gain +30/60/100 instead.",
                "Vanguard" => "2/4/6: Start with a 12/22/30% Max Health shield for 8 seconds; gain +10/15/20% Physical Attack when it ends.",
                "Warrior" => "2/4/6: Basic attacks have a 12/22/35% chance to attack again.",
                "Hunter" => "2/4/6: Range +1; +3/5/8% damage per tile, capped at +15/30/40%.",
                "Assassin" => "2/4: Team Critical Chance +5/10%; Assassin abilities can critically strike.",
                "Elementalist" => "2/4/6: Team required Mana -8/14/22; casting grants a max-HP shield.",
                "Necromancer" => "2/4: Revive the first 1/2 allied deaths at 50/40% max HP.",
                "Battle Mage" => "2/4: Battle Mage ability hits Stun for 1.0/1.5 seconds.",
                "Shaman" => "1/3/5: Shaman casts grant all allies +1/2/3% Magic Attack, up to 3/5/8 stacks.",
                "Commander" => "2/4: Team Max HP +5/10%.",
                _ => "Synergy effect description is not available yet."
            };
        }

        public static string BuildSynergyTierDescription(SynergyProgress progress)
        {
            var thresholds = SynergySnapshot.ThresholdsFor(progress.Id);
            var effects = SynergyTierEffects(progress.Id);
            var korean = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            var lines = new List<string>();
            for (var i = 0; i < thresholds.Count; i++)
            {
                var color = progress.Tier == i + 1 ? "#FFFFFF" : "#7A838B";
                var effect = i < effects.Length ? effects[i] : SynergyEffectDescription(progress.Id);
                lines.Add($"<color={color}>({thresholds[i]}) {effect}</color>");
            }
            return string.Join("\n", lines);
        }

        private static string[] SynergyTierEffects(string id)
        {
            var ko = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            if (ko)
            {
                return id switch
                {
                    "Demon" => new[] { "전투 시작부터 출전한 모든 아군 악마의 물리 공격력이 8% 증가합니다. 아군 기물이 사망할 때마다 살아 있는 아군 악마의 물리 공격력이 전투 종료까지 2% 추가로 증가하며 최대 5회 중첩됩니다. 중첩은 다음 전투에 유지되지 않습니다.", "전투 시작부터 출전한 모든 아군 악마의 물리 공격력이 16% 증가합니다. 아군 기물이 사망할 때마다 살아 있는 아군 악마의 물리 공격력이 전투 종료까지 3% 추가로 증가하며 최대 6회 중첩됩니다. 중첩은 다음 전투에 유지되지 않습니다.", "전투 시작부터 출전한 모든 아군 악마의 물리 공격력이 28% 증가합니다. 아군 기물이 사망할 때마다 살아 있는 아군 악마의 물리 공격력이 전투 종료까지 5% 추가로 증가하며 최대 8회 중첩됩니다. 중첩은 다음 전투에 유지되지 않습니다." },
                    "Slime" => new[] { "전투가 끝날 때 승패와 관계없이 슬라임 조각을 1개 얻습니다. 출전한 슬라임들의 성급 합계가 2를 초과하면 초과한 수만큼 조각을 추가로 얻습니다.", "전투가 끝날 때 승패와 관계없이 슬라임 조각을 2개 얻습니다. 출전한 슬라임들의 성급 합계가 4를 초과하면 초과한 수만큼 조각을 추가로 얻습니다.", "전투가 끝날 때 승패와 관계없이 슬라임 조각을 3개 얻습니다. 출전한 슬라임들의 성급 합계가 6을 초과하면 초과한 수만큼 조각을 추가로 얻습니다." },
                    "Undead" => new[] { "전투 동안 언데드가 아닌 모든 아군은 기본 공격과 스킬의 직접 피해량 중 3%만큼 체력을 회복합니다. 아군 언데드는 대신 6%를 회복하며 두 수치는 합산되지 않습니다. 지속 피해, 반사 피해, 유물 피해에는 적용되지 않습니다.", "전투 동안 언데드가 아닌 모든 아군은 직접 피해량의 6%, 아군 언데드는 대신 12%만큼 체력을 회복합니다. 두 수치는 합산되지 않으며 지속 피해, 반사 피해, 유물 피해에는 적용되지 않습니다.", "전투 동안 언데드가 아닌 모든 아군은 직접 피해량의 10%, 아군 언데드는 대신 20%만큼 체력을 회복합니다. 두 수치는 합산되지 않으며 지속 피해, 반사 피해, 유물 피해에는 적용되지 않습니다." },
                    "Gobl" => new[] { "아군 고블이 기본 공격할 때마다 해당 고블의 공격 속도가 전투 종료까지 2% 증가하며 최대 4회 중첩됩니다. 적을 직접 처치한 고블은 2초 동안 물리 공격력과 이동 속도가 20% 증가합니다. 모든 중첩은 전투가 끝나면 초기화됩니다.", "아군 고블이 기본 공격할 때마다 해당 고블의 공격 속도가 전투 종료까지 3% 증가하며 최대 6회 중첩됩니다. 적을 직접 처치한 고블은 2초 동안 물리 공격력과 이동 속도가 35% 증가합니다. 모든 중첩은 전투가 끝나면 초기화됩니다.", "아군 고블이 기본 공격할 때마다 해당 고블의 공격 속도가 전투 종료까지 4% 증가하며 최대 8회 중첩됩니다. 적을 직접 처치한 고블은 2초 동안 물리 공격력과 이동 속도가 50% 증가합니다. 모든 중첩은 전투가 끝나면 초기화됩니다." },
                    "Dark Elf" => new[] { "전투 시작 시 적 1명에게 표식을 남깁니다. 표식이 있는 적은 전투 동안 기본 공격, 스킬, 지속 피해를 포함한 모든 출처에서 받는 피해가 20% 증가합니다.", "전투 시작 시 적 3명에게 표식을 남깁니다. 표식이 있는 적은 전투 동안 모든 출처에서 받는 피해가 30% 증가합니다.", "전투 시작 시 적 5명에게 표식을 남깁니다. 표식이 있는 적은 전투 동안 모든 출처에서 받는 피해가 50% 증가합니다." },
                    "Beastkin" => new[] { "전투 동안 출전한 모든 아군 수인의 최대 체력이 8%, 물리 공격력이 10%, 공격 속도가 8% 증가합니다. 수인이 아닌 아군에게는 적용되지 않습니다.", "전투 동안 출전한 모든 아군 수인의 최대 체력이 12%, 물리 공격력이 18%, 공격 속도가 15% 증가합니다. 수인이 아닌 아군에게는 적용되지 않습니다.", "전투 동안 출전한 모든 아군 수인의 최대 체력이 24%, 물리 공격력이 24%, 공격 속도가 30% 증가합니다. 수인이 아닌 아군에게는 적용되지 않습니다.", "전투 동안 출전한 모든 아군 수인의 최대 체력이 40%, 물리 공격력이 32%, 공격 속도가 40% 증가합니다. 수인이 아닌 아군에게는 적용되지 않습니다." },
                    "Fallen" => new[] { "전투 시작 시 적 1명의 현재 체력을 20% 감소시킵니다. 보스에게도 같은 비율을 적용하며, 이 효과만으로 대상의 체력이 1 아래로 내려가거나 즉시 사망하지 않습니다.", "전투 시작 시 적 2명의 현재 체력을 각각 50% 감소시킵니다. 보스에게도 같은 비율을 적용하며, 이 효과만으로 대상의 체력이 1 아래로 내려가거나 즉시 사망하지 않습니다." },
                    "Treant" => new[] { "전투 동안 각 아군 트리언트가 1초마다 자신의 최대 체력의 1%를 회복합니다. 체력이 이미 최대라면 대신 마나를 2 얻습니다.", "전투 동안 각 아군 트리언트가 1초마다 자신의 최대 체력의 2%를 회복합니다. 체력이 이미 최대라면 대신 마나를 4 얻습니다.", "전투 동안 각 아군 트리언트가 1초마다 자신의 최대 체력의 4%를 회복합니다. 체력이 이미 최대라면 대신 마나를 6 얻습니다." },
                    "Ancient" => new[] { "아군 고대 기물이 기본 공격으로 얻는 마나가 5 추가됩니다. 해당 기물이 스킬을 사용하면 2초 동안 공격 속도가 20% 증가합니다.", "아군 고대 기물이 기본 공격으로 얻는 마나가 8 추가됩니다. 해당 기물이 스킬을 사용하면 2초 동안 공격 속도가 35% 증가합니다." },
                    "Demon Lord" => new[] { "전투 동안 출전한 아군 마왕의 물리 공격력과 마법 공격력이 각각 25% 증가하고 최대 체력이 20% 증가합니다. 마왕이 아닌 아군에게는 적용되지 않습니다." },
                    "Guardian" => new[] { "전투 동안 수호자가 아닌 모든 아군의 물리 방어력과 마법 방어력이 각각 15 증가합니다. 아군 수호자는 대신 각각 30 증가하며 두 수치는 합산되지 않습니다.", "전투 동안 수호자가 아닌 모든 아군의 물리 방어력과 마법 방어력이 각각 30 증가합니다. 아군 수호자는 대신 각각 60 증가하며 두 수치는 합산되지 않습니다.", "전투 동안 수호자가 아닌 모든 아군의 물리 방어력과 마법 방어력이 각각 50 증가합니다. 아군 수호자는 대신 각각 100 증가하며 두 수치는 합산되지 않습니다." },
                    "Vanguard" => new[] { "전투 시작 시 모든 아군 선봉대가 최대 체력의 12%만큼 방어막을 8초 동안 얻습니다. 방어막이 파괴되거나 사라지면 해당 선봉대의 물리 공격력이 전투 종료까지 10% 증가합니다.", "전투 시작 시 모든 아군 선봉대가 최대 체력의 22%만큼 방어막을 8초 동안 얻습니다. 방어막이 파괴되거나 사라지면 해당 선봉대의 물리 공격력이 전투 종료까지 15% 증가합니다.", "전투 시작 시 모든 아군 선봉대가 최대 체력의 30%만큼 방어막을 8초 동안 얻습니다. 방어막이 파괴되거나 사라지면 해당 선봉대의 물리 공격력이 전투 종료까지 20% 증가합니다." },
                    "Warrior" => new[] { "전투 동안 아군 전사가 기본 공격할 때 12% 확률로 현재 공격 대상에게 추가 기본 공격을 1회 합니다.", "전투 동안 아군 전사가 기본 공격할 때 22% 확률로 현재 공격 대상에게 추가 기본 공격을 1회 합니다.", "전투 동안 아군 전사가 기본 공격할 때 35% 확률로 현재 공격 대상에게 추가 기본 공격을 1회 합니다." },
                    "Hunter" => new[] { "전투 동안 아군 사냥꾼의 기본 공격 사거리가 1칸 증가합니다. 사냥꾼과 피해 대상 사이의 거리 1칸마다 해당 피해가 3% 증가하며, 거리 보너스는 최대 15%까지 적용됩니다.", "전투 동안 아군 사냥꾼의 기본 공격 사거리가 1칸 증가합니다. 대상과의 거리 1칸마다 해당 피해가 5% 증가하며, 거리 보너스는 최대 30%까지 적용됩니다.", "전투 동안 아군 사냥꾼의 기본 공격 사거리가 1칸 증가합니다. 대상과의 거리 1칸마다 해당 피해가 8% 증가하며, 거리 보너스는 최대 40%까지 적용됩니다." },
                    "Assassin" => new[] { "전투 동안 모든 아군의 치명타 확률이 5% 증가합니다. 또한 아군 암살자의 스킬 피해도 해당 암살자의 최종 치명타 확률로 치명타가 발생할 수 있습니다.", "전투 동안 모든 아군의 치명타 확률이 10% 증가합니다. 또한 아군 암살자의 스킬 피해도 해당 암살자의 최종 치명타 확률로 치명타가 발생할 수 있습니다." },
                    "Elementalist" => new[] { "전투 동안 모든 아군의 스킬 사용에 필요한 최대 마나가 8 감소합니다. 아군 원소술사가 스킬을 사용하면 4초 동안 자신의 최대 체력의 4%만큼 방어막을 얻습니다.", "전투 동안 모든 아군의 스킬 사용에 필요한 최대 마나가 14 감소합니다. 아군 원소술사가 스킬을 사용하면 4초 동안 자신의 최대 체력의 6%만큼 방어막을 얻습니다.", "전투 동안 모든 아군의 스킬 사용에 필요한 최대 마나가 22 감소합니다. 아군 원소술사가 스킬을 사용하면 4초 동안 자신의 최대 체력의 8%만큼 방어막을 얻습니다." },
                    "Necromancer" => new[] { "한 전투에서 처음 사망한 아군 기물 1명을 최대 체력의 50%인 상태로 부활시킵니다. 같은 기물은 한 전투에 한 번만 이 효과로 부활할 수 있습니다.", "한 전투에서 처음 사망한 서로 다른 아군 기물 2명을 각각 최대 체력의 40%인 상태로 부활시킵니다. 같은 기물은 한 전투에 한 번만 이 효과로 부활할 수 있습니다." },
                    "Battle Mage" => new[] { "전투 동안 아군 전투 마법사의 스킬 피해를 받은 적이 1초 동안 기절합니다. 기절한 기물은 이동, 기본 공격, 스킬 사용을 할 수 없습니다.", "전투 동안 아군 전투 마법사의 스킬 피해를 받은 적이 1.5초 동안 기절합니다. 기절한 기물은 이동, 기본 공격, 스킬 사용을 할 수 없습니다." },
                    "Shaman" => new[] { "아군 주술사가 스킬을 사용할 때마다 모든 아군의 마법 공격력이 전투 종료까지 1% 증가하며 최대 3회 중첩됩니다. 중첩은 전투가 끝나면 초기화됩니다.", "아군 주술사가 스킬을 사용할 때마다 모든 아군의 마법 공격력이 전투 종료까지 2% 증가하며 최대 5회 중첩됩니다. 중첩은 전투가 끝나면 초기화됩니다.", "아군 주술사가 스킬을 사용할 때마다 모든 아군의 마법 공격력이 전투 종료까지 3% 증가하며 최대 8회 중첩됩니다. 중첩은 전투가 끝나면 초기화됩니다." },
                    "Commander" => new[] { "전투 동안 출전한 모든 아군의 최대 체력이 5% 증가합니다. 증가한 최대 체력이 적용된 상태로 전투를 시작합니다.", "전투 동안 출전한 모든 아군의 최대 체력이 10% 증가합니다. 증가한 최대 체력이 적용된 상태로 전투를 시작합니다." },
                    _ => Array.Empty<string>()
                };
            }

            return id switch
            {
                "Demon" => new[] { "All allied Demons gain 8% Physical Attack from combat start. Each allied death grants surviving Demons another 2% until combat ends, up to 5 stacks; stacks reset after combat.", "All allied Demons gain 16% Physical Attack. Each allied death grants another 3%, up to 6 stacks; stacks reset after combat.", "All allied Demons gain 28% Physical Attack. Each allied death grants another 5%, up to 8 stacks; stacks reset after combat." },
                "Slime" => new[] { "After combat, win or lose, gain 1 Slime Fragment. If the total stars of deployed Slimes exceeds 2, gain the excess as additional Fragments.", "After combat, win or lose, gain 2 Slime Fragments. If the total stars of deployed Slimes exceeds 4, gain the excess as additional Fragments.", "After combat, win or lose, gain 3 Slime Fragments. If the total stars of deployed Slimes exceeds 6, gain the excess as additional Fragments." },
                "Undead" => new[] { "Non-Undead allies heal for 3% of direct basic-attack and ability damage; Undead heal for 6% instead. The values do not add together and exclude damage-over-time, reflected, and relic damage.", "Non-Undead allies heal for 6% of direct damage; Undead heal for 12% instead. The values do not add together and exclude indirect damage.", "Non-Undead allies heal for 10% of direct damage; Undead heal for 20% instead. The values do not add together and exclude indirect damage." },
                "Gobl" => new[] { "Each Gobl basic attack grants that Gobl 2% Attack Speed until combat ends, up to 4 stacks. A Gobl that lands a kill gains 20% Physical Attack and Move Speed for 2 seconds. All stacks reset after combat.", "Each Gobl basic attack grants that Gobl 3% Attack Speed until combat ends, up to 6 stacks. A Gobl that lands a kill gains 35% Physical Attack and Move Speed for 2 seconds. All stacks reset after combat.", "Each Gobl basic attack grants that Gobl 4% Attack Speed until combat ends, up to 8 stacks. A Gobl that lands a kill gains 50% Physical Attack and Move Speed for 2 seconds. All stacks reset after combat." },
                "Dark Elf" => new[] { "At combat start, Mark 1 enemy for combat. A Marked enemy takes 20% more damage from every source.", "At combat start, Mark 3 enemies for combat. Marked enemies take 30% more damage from every source.", "At combat start, Mark 5 enemies for combat. Marked enemies take 50% more damage from every source." },
                "Beastkin" => new[] { "For combat, all deployed allied Beastkin gain 8% Max Health, 10% Physical Attack, and 8% Attack Speed. Non-Beastkin allies receive none of these bonuses.", "For combat, all deployed allied Beastkin gain 12% Max Health, 18% Physical Attack, and 15% Attack Speed. Non-Beastkin allies receive none of these bonuses.", "For combat, all deployed allied Beastkin gain 24% Max Health, 24% Physical Attack, and 30% Attack Speed. Non-Beastkin allies receive none of these bonuses.", "For combat, all deployed allied Beastkin gain 40% Max Health, 32% Physical Attack, and 40% Attack Speed. Non-Beastkin allies receive none of these bonuses." },
                "Fallen" => new[] { "At combat start, reduce 1 enemy's current HP by 20%. The same ratio applies to bosses, and this effect cannot reduce the target below 1 HP or kill it immediately.", "At combat start, reduce 2 enemies' current HP by 50% each. The same ratio applies to bosses, and this effect cannot reduce a target below 1 HP." },
                "Treant" => new[] { "Each allied Treant restores 1% of its Max Health every second. If already at full Health, it gains 2 Mana instead.", "Each allied Treant restores 2% of its Max Health every second. If already at full Health, it gains 4 Mana instead.", "Each allied Treant restores 4% of its Max Health every second. If already at full Health, it gains 6 Mana instead." },
                "Ancient" => new[] { "Allied Ancient units gain 5 additional Mana from each basic attack. After an Ancient casts, it gains 20% Attack Speed for 2 seconds.", "Allied Ancient units gain 8 additional Mana from each basic attack. After an Ancient casts, it gains 35% Attack Speed for 2 seconds." },
                "Demon Lord" => new[] { "For combat, each deployed allied Demon Lord gains 25% Physical Attack, 25% Magic Attack, and 20% Max HP. Other allies receive no bonus." },
                "Guardian" => new[] { "Non-Guardian allies gain 15 Physical and Magic Defense for combat. Guardians gain 30 of each instead; the two values do not add together.", "Non-Guardian allies gain 30 Physical and Magic Defense. Guardians gain 60 of each instead; the two values do not add together.", "Non-Guardian allies gain 50 Physical and Magic Defense. Guardians gain 100 of each instead; the two values do not add together." },
                "Vanguard" => new[] { "At combat start, each allied Vanguard gains a shield equal to 12% of Max Health for 8 seconds. When it breaks or expires, that Vanguard gains 10% Physical Attack until combat ends.", "At combat start, each allied Vanguard gains a shield equal to 22% of Max Health for 8 seconds. When it breaks or expires, that Vanguard gains 15% Physical Attack until combat ends.", "At combat start, each allied Vanguard gains a shield equal to 30% of Max Health for 8 seconds. When it breaks or expires, that Vanguard gains 20% Physical Attack until combat ends." },
                "Warrior" => new[] { "Whenever an allied Warrior basic attacks, it has a 12% chance to perform one extra basic attack against its current target.", "Whenever an allied Warrior basic attacks, it has a 22% chance to perform one extra basic attack against its current target.", "Whenever an allied Warrior basic attacks, it has a 35% chance to perform one extra basic attack against its current target." },
                "Hunter" => new[] { "Allied Hunters gain 1 basic-attack Range. Their damage increases by 3% per tile between Hunter and target, up to 15%.", "Allied Hunters gain 1 Range and 5% damage per tile, up to 30%.", "Allied Hunters gain 1 Range and 8% damage per tile, up to 40%." },
                "Assassin" => new[] { "All allies gain 5% Critical Chance. Allied Assassin ability damage may also critically strike using that Assassin's final Critical Chance.", "All allies gain 10% Critical Chance. Allied Assassin ability damage may also critically strike using that Assassin's final Critical Chance." },
                "Elementalist" => new[] { "All allies need 8 less Mana to cast. After an allied Elementalist casts, it gains a shield equal to 4% of its Max Health for 4 seconds.", "All allies need 14 less Mana to cast. After an allied Elementalist casts, it gains a shield equal to 6% of its Max Health for 4 seconds.", "All allies need 22 less Mana to cast. After an allied Elementalist casts, it gains a shield equal to 8% of its Max Health for 4 seconds." },
                "Necromancer" => new[] { "The first allied unit to die each combat revives once at 50% Max HP. The same unit cannot receive this synergy revive twice in one combat.", "The first two different allied units to die each combat each revive once at 40% Max HP." },
                "Battle Mage" => new[] { "Enemies damaged by an allied Battle Mage ability are Stunned for 1 second and cannot move, basic attack, or cast.", "Enemies damaged by an allied Battle Mage ability are Stunned for 1.5 seconds and cannot move, basic attack, or cast." },
                "Shaman" => new[] { "Each allied Shaman cast grants all allies 1% Magic Attack until combat ends, up to 3 stacks. Stacks reset after combat.", "Each allied Shaman cast grants all allies 2% Magic Attack until combat ends, up to 5 stacks. Stacks reset after combat.", "Each allied Shaman cast grants all allies 3% Magic Attack until combat ends, up to 8 stacks. Stacks reset after combat." },
                "Commander" => new[] { "All deployed allies gain 5% Max HP for combat and begin with the increased maximum applied.", "All deployed allies gain 10% Max HP for combat and begin with the increased maximum applied." },
                _ => Array.Empty<string>()
            };
        }

        private void BuildRelicTooltip()
        {
            relicTooltip = Panel(new Color(0.025f, 0.035f, 0.05f, 0.99f));
            relicTooltip.name = "RelicTooltip";
            relicTooltip.style.position = Position.Absolute;
            relicTooltip.style.width = 310;
            relicTooltip.style.minHeight = 92;
            relicTooltip.style.display = DisplayStyle.None;
            relicTooltip.pickingMode = PickingMode.Ignore;
            SetPanelBorder(relicTooltip, 2, new Color(0.84f, 0.68f, 0.24f));
            relicTooltipTitle = Label(string.Empty, 17, FontStyle.Bold);
            relicTooltipDescription = Label(string.Empty, 14, FontStyle.Normal);
            relicTooltipDescription.style.marginTop = 8;
            relicTooltipDescription.style.whiteSpace = WhiteSpace.Normal;
            relicTooltip.Add(relicTooltipTitle);
            relicTooltip.Add(relicTooltipDescription);
            root.Add(relicTooltip);
        }

        private void ShowRelicTooltip(RelicDefinition relic, Vector2 pointerPosition)
        {
            if (relic == null || relicTooltip == null) return;
            relicTooltipTitle.text = DemoLocalization.RelicName(relic.Id);
            relicTooltipDescription.text = DemoLocalization.RelicDescription(relic.Id);
            ApplyRelicVisual(relicTooltip, relic, true);
            relicTooltipTitle.style.color = RelicRarityColor(relic.Rarity);
            PositionRelicTooltip(pointerPosition);
        }

        private void HideRelicTooltip()
        {
            if (relicTooltip != null) relicTooltip.style.display = DisplayStyle.None;
        }

        private void RebuildOwnedRelics()
        {
            if (relicIconContainer == null || equipmentInventoryContainer == null) return;
            relicIconContainer.Clear();
            equipmentInventoryContainer.Clear();
            equipmentInventorySlots.Clear();
            foreach (var relic in state.OwnedRelics.Where(value => value.Category != RelicCategory.Equipment))
            {
                var captured = relic;
                var icon = RelicIconButton(null, 30, 30);
                ApplyRelicVisual(icon, relic);
                icon.text = "◆";
                icon.RegisterCallback<PointerEnterEvent>(evt => ShowRelicTooltip(captured, evt.position));
                icon.RegisterCallback<PointerLeaveEvent>(_ => HideRelicTooltip());
                relicIconContainer.Add(icon);
            }
            var equipment = state.InventoryEquipment.Take(20).ToList();
            var hasRemover = state.ItemRemovers > 0;
            var occupiedSlots = equipment.Count + (hasRemover ? 1 : 0);
            var visibleSlots = occupiedSlots >= 10 ? 20 : 10;
            equipmentInventoryContainer.style.width = occupiedSlots >= 10 ? 100 : 50;
            equipmentInventoryContainer.style.height = 510;
            for (var i = 0; i < visibleSlots; i++)
            {
                var removerSlot = hasRemover && i == 0;
                var equipmentIndex = i - (hasRemover ? 1 : 0);
                var equipmentItem = equipmentIndex >= 0 && equipmentIndex < equipment.Count ? equipment[equipmentIndex] : null;
                var slot = RelicIconButton(null, 48, 48);
                slot.clickable = null;
                slot.style.flexShrink = 0;
                slot.name = $"EquipmentSlot_{i:00}";
                slot.text = removerSlot ? $"↩\n{state.ItemRemovers}" : equipmentItem == null ? "□" : "■";
                slot.style.color = removerSlot ? new Color(.35f, .78f, 1f) : equipmentItem == null
                    ? new Color(.34f, .38f, .42f) : RelicRarityColor(equipmentItem.Definition.Rarity);
                if (removerSlot)
                {
                    slot.name = "ItemRemoverSlot";
                    slot.RegisterCallback<PointerEnterEvent>(evt => ShowItemRemoverTooltip(evt.position));
                    slot.RegisterCallback<PointerLeaveEvent>(_ => HideRelicTooltip());
                    RegisterInventoryDrag(slot, -1, true);
                }
                else if (equipmentItem != null)
                {
                    ApplyRelicVisual(slot, equipmentItem.Definition);
                    ApplyEquipmentIcon(slot, equipmentItem.Definition);
                    var captured = equipmentItem;
                    slot.RegisterCallback<PointerEnterEvent>(evt => ShowEquipmentTooltip(captured, evt.position));
                    slot.RegisterCallback<PointerLeaveEvent>(_ => HideRelicTooltip());
                    equipmentInventorySlots[captured.InstanceId] = slot;
                }
                equipmentInventoryContainer.Add(slot);
            }
        }

        private void RegisterInventoryDrag(VisualElement source, int equipmentId, bool remover)
        {
            source.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 0) return;
                HideRelicTooltip();
                if (!remover) CancelHeldEquipment();
                var ghost = RelicIconButton(null, 48, 48);
                ghost.name = remover ? "ItemRemoverDragGhost" : "EquipmentDragGhost";
                if (remover) ghost.text = "↩";
                else
                {
                    var equipment = state?.OwnedEquipment.FirstOrDefault(item => item.InstanceId == equipmentId);
                    ApplyEquipmentIcon(ghost, equipment?.Definition);
                }
                ghost.pickingMode = PickingMode.Ignore;
                ghost.style.position = Position.Absolute;
                ghost.style.opacity = .86f;
                root.Add(ghost);
                ghost.BringToFront();
                var pressPosition = evt.position;
                var dragged = false;
                void Move(PointerMoveEvent move)
                {
                    if (Vector2.Distance(pressPosition, move.position) > 8f) dragged = true;
                    MoveInventoryGhost(ghost, move.position);
                }
                void Up(PointerUpEvent up)
                {
                    source.ReleasePointer(up.pointerId);
                    source.UnregisterCallback<PointerMoveEvent>(Move, TrickleDown.TrickleDown);
                    source.UnregisterCallback<PointerUpEvent>(Up, TrickleDown.TrickleDown);
                    if (remover || dragged)
                    {
                        ghost.RemoveFromHierarchy();
                        if (remover) ItemRemoverDropped?.Invoke(up.position);
                        else EquipmentDropped?.Invoke(equipmentId, up.position);
                    }
                    else
                    {
                        heldEquipmentId = equipmentId;
                        equipmentPointerGhost = ghost;
                        var mouse = Mouse.current;
                        if (mouse != null) UpdateHeldEquipmentPointer(mouse.position.ReadValue());
                    }
                    up.StopPropagation();
                }
                source.RegisterCallback<PointerMoveEvent>(Move, TrickleDown.TrickleDown);
                source.RegisterCallback<PointerUpEvent>(Up, TrickleDown.TrickleDown);
                source.CapturePointer(evt.pointerId);
                MoveInventoryGhost(ghost, evt.position);
                evt.StopPropagation();
            }, TrickleDown.TrickleDown);
        }

        private static void MoveInventoryGhost(VisualElement ghost, Vector2 panelPosition)
        {
            if (ghost == null) return;
            ghost.style.left = panelPosition.x - 24f;
            ghost.style.top = panelPosition.y - 24f;
        }

        private void ShowEquipmentTooltip(EquipmentInstance equipment, Vector2 pointerPosition)
        {
            ShowRelicTooltip(equipment.Definition, pointerPosition);
            if (equipment.Definition.EquipmentEffect == EquipmentEffectKind.PermanentAttackOnKill)
                relicTooltipDescription.text += DemoLocalization.CurrentCode.StartsWith("ko")
                    ? $"\n현재 영구 물리 공격력: +{equipment.PersistentAttack}"
                    : $"\nCurrent permanent Physical Attack: +{equipment.PersistentAttack}";
            else if (equipment.Definition.EquipmentEffect == EquipmentEffectKind.PermanentMagicOnKill)
                relicTooltipDescription.text += DemoLocalization.CurrentCode.StartsWith("ko")
                    ? $"\n현재 영구 마법 공격력: +{equipment.PersistentMagicAttack}"
                    : $"\nCurrent permanent Magic Attack: +{equipment.PersistentMagicAttack}";
        }

        private static void ApplyEquipmentIcon(Button element, RelicDefinition definition)
        {
            if (element == null) return;
            var sprite = EquipmentIconProvider.Load(definition);
            if (sprite == null) element.style.backgroundImage = StyleKeyword.None;
            else element.style.backgroundImage = new StyleBackground(sprite);
            element.text = sprite == null ? "■" : string.Empty;
            if (definition != null && sprite == null) element.style.color = EquipmentIconProvider.FallbackColor(definition.Rarity);
        }

        private void ShowItemRemoverTooltip(Vector2 pointerPosition)
        {
            relicTooltipTitle.text = DemoLocalization.CurrentCode.StartsWith("ko") ? "아이템 제거기" : "Item Remover";
            relicTooltipDescription.text = DemoLocalization.CurrentCode.StartsWith("ko")
                ? "기물에게 드래그하면 그 기물이 장착한 장비를 모두 인벤토리로 되돌립니다. 사용하면 1개가 소모됩니다."
                : "Drag onto a unit to return all of that unit's equipment to the inventory. Consumes one remover.";
            PositionRelicTooltip(pointerPosition);
        }

        private void PositionRelicTooltip(Vector2 pointerPosition)
        {
            var width = root.resolvedStyle.width;
            var height = root.resolvedStyle.height;
            relicTooltip.style.left = Mathf.Clamp(pointerPosition.x + 18f, 12f, Mathf.Max(12f, width - 330f));
            relicTooltip.style.top = Mathf.Clamp(pointerPosition.y + 18f, 12f, Mathf.Max(12f, height - 180f));
            relicTooltip.style.display = DisplayStyle.Flex;
            relicTooltip.BringToFront();
        }

        private static Color RelicRarityColor(RelicRarity rarity) => rarity switch
        {
            RelicRarity.Common => Color.white,
            RelicRarity.Rare => new Color(.25f, .55f, 1f),
            RelicRarity.Legendary => new Color(1f, .84f, .18f),
            _ => new Color(.86f, .35f, 1f)
        };

        private static void ApplyRelicVisual(VisualElement element, RelicDefinition relic, bool tooltip = false)
        {
            var rarity = RelicRarityColor(relic.Rarity);
            var background = relic.Rarity switch
            {
                RelicRarity.Common => new Color(.34f, .36f, .39f, tooltip ? .99f : 1f),
                RelicRarity.Rare => new Color(.055f, .15f, .36f, tooltip ? .99f : 1f),
                RelicRarity.Legendary => new Color(.36f, .27f, .035f, tooltip ? .99f : 1f),
                _ => new Color(.22f, .08f, .30f, tooltip ? .99f : 1f)
            };
            var categoryBorder = relic.Category == RelicCategory.Equipment
                ? new Color(1f, .72f, .16f)
                : new Color(.78f, .82f, .88f);
            element.style.backgroundColor = background;
            element.style.color = rarity;
            SetPanelBorder(element, tooltip ? 3f : 2f, categoryBorder);
        }

        private static Button RelicIconButton(Action action, float width = 70, float height = 62)
        {
            var button = ActionButton("◆", action, 70);
            button.name = "RelicIcon";
            button.style.width = width;
            button.style.height = height;
            button.style.marginLeft = 1;
            button.style.marginRight = 1;
            button.style.marginTop = 1;
            button.style.marginBottom = 1;
            button.style.fontSize = 18;
            button.style.whiteSpace = WhiteSpace.Normal;
            button.style.color = new Color(1f, 0.80f, 0.25f);
            return button;
        }

        private void BuildPoolRemovalPanel()
        {
            poolRemovalPanel = Panel(new Color(0.025f, 0.035f, 0.055f, 0.995f));
            poolRemovalPanel.name = "PoolRemovalModal";
            poolRemovalPanel.style.position = Position.Absolute;
            poolRemovalPanel.style.left = Length.Percent(16);
            poolRemovalPanel.style.right = Length.Percent(16);
            poolRemovalPanel.style.top = 92;
            poolRemovalPanel.style.bottom = 72;
            poolRemovalPanel.style.alignItems = Align.Center;
            SetPanelBorder(poolRemovalPanel, 3, new Color(0.86f, 0.62f, 0.20f));
            poolRemovalCostLabel = Label(string.Empty, 22, FontStyle.Bold);
            poolRemovalPanel.Add(poolRemovalCostLabel);
            poolRemovalCards = CardRow();
            poolRemovalCards.name = "PoolRemovalCards";
            poolRemovalCards.style.width = 920;
            poolRemovalCards.style.marginTop = 16;
            poolRemovalPanel.Add(poolRemovalCards);
            var actions = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 16 } };
            var remove = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "제거" : "REMOVE", ConfirmPoolRemoval, 180, true);
            remove.name = "ConfirmPoolRemovalButton";
            var cancel = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "취소" : "CANCEL", ClosePoolRemovalPanel, 180);
            cancel.name = "CancelPoolRemovalButton";
            actions.Add(remove);
            actions.Add(cancel);
            poolRemovalPanel.Add(actions);
            poolRemovalPanel.style.display = DisplayStyle.None;
            root.Add(poolRemovalPanel);
        }

        public void OpenPoolRemovalPanel()
        {
            selectedRemovalCandidate = null;
            poolRemovalCostLabel.text = DemoLocalization.CurrentCode.StartsWith("ko")
                ? $"소모 금액: {state.PoolRemovalCost} G"
                : $"COST: {state.PoolRemovalCost} G";
            RefreshPoolRemovalCards();
            poolRemovalPanel.style.display = DisplayStyle.Flex;
            poolRemovalPanel.BringToFront();
        }

        private void RefreshPoolRemovalCards()
        {
            poolRemovalCards.Clear();
            foreach (var unitId in state.RemovalCandidates.Take(10))
            {
                var captured = unitId;
                var card = CreatePoolCard(unitId, () => TogglePoolRemovalSelection(captured));
                card.SetSelected(selectedRemovalCandidate == captured);
                card.SetDimmed(!string.IsNullOrEmpty(selectedRemovalCandidate) && selectedRemovalCandidate != captured);
                card.Root.AddToClassList("pool-removal-card");
                poolRemovalCards.Add(card.Root);
            }
        }

        public void TogglePoolRemovalSelection(string unitId)
        {
            if (string.IsNullOrEmpty(unitId) || !state.RemovalCandidates.Contains(unitId)) return;
            selectedRemovalCandidate = selectedRemovalCandidate == unitId ? null : unitId;
            RefreshPoolRemovalCards();
        }

        public void ConfirmPoolRemoval()
        {
            if (string.IsNullOrEmpty(selectedRemovalCandidate))
            {
                ShowNotification("system.no_card_selected");
                return;
            }
            PoolRemovalRequested?.Invoke(selectedRemovalCandidate);
            ClosePoolRemovalPanel();
        }

        private void ClosePoolRemovalPanel()
        {
            selectedRemovalCandidate = null;
            poolRemovalPanel.style.display = DisplayStyle.None;
        }

        private void BuildEventTransformationPanel()
        {
            eventTransformationPanel = Panel(new Color(0.025f, 0.035f, 0.055f, 0.995f));
            eventTransformationPanel.name = "EventTransformationModal";
            eventTransformationPanel.style.position = Position.Absolute;
            eventTransformationPanel.style.left = Length.Percent(26);
            eventTransformationPanel.style.right = Length.Percent(26);
            eventTransformationPanel.style.top = 150;
            eventTransformationPanel.style.bottom = 150;
            eventTransformationPanel.style.alignItems = Align.Center;
            SetPanelBorder(eventTransformationPanel, 3, new Color(0.54f, 0.32f, 0.88f));
            eventTransformationContent = new VisualElement { style = { alignItems = Align.Center, flexGrow = 1 } };
            eventTransformationPanel.Add(eventTransformationContent);
            var close = ActionButton(DemoLocalization.CurrentCode.StartsWith("ko") ? "확인" : "OK", () =>
                eventTransformationPanel.style.display = DisplayStyle.None, 180, true);
            eventTransformationPanel.Add(close);
            eventTransformationPanel.style.display = DisplayStyle.None;
            root.Add(eventTransformationPanel);
        }

        public void ShowEventTransformation(EventTransformationResult result)
        {
            if (result == null || eventTransformationPanel == null) return;
            eventTransformationContent.Clear();
            eventTransformationContent.Add(Label(DemoLocalization.CurrentCode.StartsWith("ko")
                ? $"카드 변화  ·  {result.Copies}장"
                : $"CARD TRANSFORMATION  ·  {result.Copies} copies", 24, FontStyle.Bold));
            var row = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center, marginTop = 24 } };
            row.Add(CreateTransformationCard(result.BeforeId));
            var arrow = Label("→", 42, FontStyle.Bold);
            arrow.style.marginLeft = 28;
            arrow.style.marginRight = 28;
            row.Add(arrow);
            row.Add(CreateTransformationCard(result.AfterId));
            eventTransformationContent.Add(row);
            eventTransformationPanel.style.display = DisplayStyle.Flex;
            eventTransformationPanel.BringToFront();
        }

        private VisualElement CreateTransformationCard(string id)
        {
            var unit = state.Units.FirstOrDefault(candidate => candidate.Id == id);
            var card = new UnitCardView(null);
            if (unit != null) card.Refresh(unit);
            else if (id.StartsWith("curse_", StringComparison.OrdinalIgnoreCase))
            {
                var parts = id.Split('_');
                var kindText = string.Join("_", parts.Skip(1).Take(parts.Length - 2));
                Enum.TryParse(kindText, true, out CurseKind kind);
                int.TryParse(parts.Last(), out var cost);
                card.Refresh(new CurseUnitDefinition(kind, Mathf.Max(1, cost)));
            }
            card.Root.SetEnabled(false);
            return card.Root;
        }

        private void BuildUnitInfoPanel()
        {
            const float panelBaseHeight = 600f;
            const float panelHeightScale = 1.3f;
            const float portraitBaseHeight = 190f;
            const float portraitHeightScale = 4f / 5f;
            var portraitHeight = portraitBaseHeight * portraitHeightScale;

            unitInfoPanel = Panel(new Color(0.025f, 0.035f, 0.055f, 0.985f));
            unitInfoPanel.name = "UnitInfoPanel";
            unitInfoPanel.style.position = Position.Absolute;
            unitInfoPanel.style.right = 24;
            unitInfoPanel.style.top = Length.Percent(50);
            unitInfoPanel.style.translate = new Translate(0, Length.Percent(-50));
            unitInfoPanel.style.width = 470;
            unitInfoPanel.style.height = panelBaseHeight * panelHeightScale;
            unitInfoPanel.style.maxHeight = Length.Percent(94);
            SetPanelBorder(unitInfoPanel, 3, new Color(0.22f, 0.56f, 0.92f));

            var scroll = new ScrollView(ScrollViewMode.Vertical) { name = "UnitInfoScroll" };
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            scroll.style.flexGrow = 1;
            scroll.style.height = Length.Percent(100);
            scroll.style.maxHeight = Length.Percent(92);

            var heroRow = new VisualElement
            {
                name = "UnitInfoHeroRow",
                style =
                {
                    flexDirection = FlexDirection.Row,
                    height = portraitHeight,
                    marginBottom = 8
                }
            };
            unitInfoSynergyColumn = new VisualElement
            {
                name = "UnitInfoSynergies",
                style =
                {
                    width = 165,
                    paddingRight = 8,
                    justifyContent = Justify.Center
                }
            };
            heroRow.Add(unitInfoSynergyColumn);
            unitInfoPortrait = new VisualElement
            {
                name = "UnitInfoPortrait",
                pickingMode = PickingMode.Ignore,
                style =
                {
                    flexGrow = 1,
                    height = portraitHeight,
                    backgroundColor = new Color(.12f, .15f, .20f),
                    unityBackgroundScaleMode = ScaleMode.ScaleAndCrop,
                    justifyContent = Justify.Center,
                    alignItems = Align.Center
                }
            };
            unitInfoPortraitFallback = Label(string.Empty, 46, FontStyle.Bold);
            unitInfoPortraitFallback.style.color = new Color(.78f, .84f, .92f);
            unitInfoPortrait.Add(unitInfoPortraitFallback);
            heroRow.Add(unitInfoPortrait);
            scroll.Add(heroRow);

            var identityRow = new VisualElement
            {
                name = "UnitInfoIdentityRow",
                style =
                {
                    flexDirection = FlexDirection.Row,
                    justifyContent = Justify.SpaceBetween,
                    alignItems = Align.Center,
                    marginBottom = 8
                }
            };
            unitInfoTitle = Label(string.Empty, 22, FontStyle.Bold);
            unitInfoCost = Label(string.Empty, 20, FontStyle.Bold);
            unitInfoCost.style.color = new Color(1f, .82f, .24f);
            identityRow.Add(unitInfoTitle);
            identityRow.Add(unitInfoCost);
            scroll.Add(identityRow);

            scroll.Add(BuildUnitInfoResourceBar("UnitInfoHealthBar", new Color(.18f, .78f, .34f),
                out unitInfoHealthFill, out unitInfoHealthText));
            scroll.Add(BuildUnitInfoResourceBar("UnitInfoManaBar", new Color(.12f, .42f, .95f),
                out unitInfoManaFill, out unitInfoManaText));

            var slotRow = new VisualElement
            {
                name = "UnitInfoAbilityEquipmentRow",
                style =
                {
                    flexDirection = FlexDirection.Row,
                    justifyContent = Justify.Center,
                    marginTop = 8,
                    marginBottom = 8
                }
            };
            unitInfoSkillSlot = CreateUnitInfoSlot("UnitInfoSkillSlot", "✦");
            unitInfoSkillSlot.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 1) return;
                ShowSkillTooltip(evt.position);
                evt.StopPropagation();
            }, TrickleDown.TrickleDown);
            slotRow.Add(unitInfoSkillSlot);
            for (var i = 0; i < unitInfoEquipmentSlots.Length; i++)
            {
                unitInfoEquipmentSlots[i] = CreateUnitInfoSlot($"UnitInfoEquipmentSlot_{i}", "—");
                slotRow.Add(unitInfoEquipmentSlots[i]);
            }
            scroll.Add(slotRow);

            unitInfoStats = Label(string.Empty, 16, FontStyle.Normal);
            unitInfoStats.name = "UnitInfoStats";
            unitInfoStats.style.whiteSpace = WhiteSpace.Normal;
            unitInfoStats.style.paddingTop = 8;
            unitInfoStats.style.paddingBottom = 4;
            scroll.Add(unitInfoStats);

            var close = ActionButton("×", HideUnitInfo, 42);
            close.name = "UnitInfoCloseButton";
            close.style.position = Position.Absolute;
            close.style.right = 8;
            close.style.top = 8;
            unitInfoPanel.Add(scroll);
            unitInfoPanel.Add(close);
            unitInfoPanel.style.display = DisplayStyle.None;
            root.Add(unitInfoPanel);

            skillTooltip = Panel(new Color(.02f, .03f, .045f, .995f));
            skillTooltip.name = "SkillTooltip";
            skillTooltip.style.position = Position.Absolute;
            skillTooltip.style.width = 410;
            skillTooltip.style.maxHeight = 620;
            skillTooltip.style.display = DisplayStyle.None;
            SetPanelBorder(skillTooltip, 2, new Color(.38f, .62f, 1f));
            var tooltipHeader = new VisualElement
            {
                name = "SkillTooltipHeader",
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    marginBottom = 8
                }
            };
            skillTooltipIcon = new VisualElement
            {
                name = "SkillTooltipIcon",
                style =
                {
                    width = 56,
                    height = 56,
                    minWidth = 56,
                    marginRight = 12,
                    backgroundColor = new Color(.08f, .12f, .18f),
                    unityBackgroundScaleMode = ScaleMode.ScaleToFit
                }
            };
            skillTooltipIconFallback = Label("✦", 25, FontStyle.Bold);
            skillTooltipIconFallback.style.width = 56;
            skillTooltipIconFallback.style.height = 56;
            skillTooltipIconFallback.style.unityTextAlign = TextAnchor.MiddleCenter;
            skillTooltipIcon.Add(skillTooltipIconFallback);
            skillTooltipTitle = Label(string.Empty, 18, FontStyle.Bold);
            skillTooltipTitle.style.color = new Color(.55f, .76f, 1f);
            skillTooltipTitle.style.whiteSpace = WhiteSpace.Normal;
            skillTooltipTitle.style.flexGrow = 1;
            tooltipHeader.Add(skillTooltipIcon);
            tooltipHeader.Add(skillTooltipTitle);

            var tooltipDivider = new VisualElement
            {
                name = "SkillTooltipDivider",
                style =
                {
                    height = 1,
                    marginBottom = 10,
                    backgroundColor = new Color(.35f, .42f, .52f, .8f)
                }
            };
            var tooltipScroll = new ScrollView(ScrollViewMode.Vertical) { name = "SkillTooltipScroll" };
            tooltipScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            tooltipScroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            tooltipScroll.style.maxHeight = 550;
            var descriptionHeader = Label("스킬 설명", 13, FontStyle.Bold);
            descriptionHeader.name = "SkillTooltipDescriptionHeader";
            descriptionHeader.style.color = new Color(.55f, .76f, 1f);
            skillTooltipDescription = Label(string.Empty, 15, FontStyle.Normal);
            skillTooltipDescription.name = "SkillTooltipDescription";
            skillTooltipDescription.style.whiteSpace = WhiteSpace.Normal;
            skillTooltipDescription.style.marginTop = 4;
            skillTooltipDescription.style.marginBottom = 14;
            var detailsHeader = Label("추가 설명", 13, FontStyle.Bold);
            detailsHeader.name = "SkillTooltipDetailsHeader";
            detailsHeader.style.color = new Color(.68f, .70f, .74f);
            skillTooltipDetails = Label(string.Empty, 13, FontStyle.Normal);
            skillTooltipDetails.name = "SkillTooltipDetails";
            skillTooltipDetails.style.whiteSpace = WhiteSpace.Normal;
            skillTooltipDetails.style.color = new Color(.68f, .70f, .74f);
            skillTooltipDetails.style.marginTop = 4;
            tooltipScroll.Add(descriptionHeader);
            tooltipScroll.Add(skillTooltipDescription);
            tooltipScroll.Add(detailsHeader);
            tooltipScroll.Add(skillTooltipDetails);
            skillTooltip.Add(tooltipHeader);
            skillTooltip.Add(tooltipDivider);
            skillTooltip.Add(tooltipScroll);
            root.Add(skillTooltip);

            unitInfoRefreshSchedule = unitInfoPanel.schedule.Execute(UpdateUnitInfoPresentation).Every(50);
            unitInfoRefreshSchedule.Pause();
        }

        private static VisualElement BuildUnitInfoResourceBar(string name, Color fillColor,
            out VisualElement fill, out Label text)
        {
            var bar = new VisualElement
            {
                name = name,
                pickingMode = PickingMode.Ignore,
                style =
                {
                    height = 24,
                    marginTop = 3,
                    marginBottom = 3,
                    backgroundColor = new Color(.20f, .21f, .24f),
                    overflow = Overflow.Hidden,
                    justifyContent = Justify.Center
                }
            };
            fill = new VisualElement
            {
                name = name + "Fill",
                pickingMode = PickingMode.Ignore,
                style =
                {
                    position = Position.Absolute,
                    left = 0,
                    top = 0,
                    bottom = 0,
                    width = Length.Percent(100),
                    backgroundColor = fillColor
                }
            };
            text = Label(string.Empty, 13, FontStyle.Bold);
            text.name = name + "Text";
            text.style.unityTextAlign = TextAnchor.MiddleCenter;
            bar.Add(fill);
            bar.Add(text);
            return bar;
        }

        private static Button CreateUnitInfoSlot(string name, string fallback)
        {
            var slot = new Button { name = name, text = fallback };
            slot.style.width = 62;
            slot.style.height = 62;
            slot.style.marginLeft = 5;
            slot.style.marginRight = 5;
            slot.style.fontSize = 24;
            slot.style.color = new Color(.72f, .78f, .86f);
            slot.style.backgroundColor = new Color(.08f, .10f, .14f);
            slot.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
            SetPanelBorder(slot, 2, new Color(.30f, .34f, .40f));
            return slot;
        }

        private void RefreshUnitInfoIdentity()
        {
            if (inspectedDefinition == null) return;
            unitInfoTitle.text = $"{inspectedStar}★ {CardName(DemoLocalization.UnitName(inspectedDefinition.Id))}";
            unitInfoCost.text = $"{inspectedDefinition.Cost}G";

            var portrait = Resources.Load<Sprite>($"UnitPortraits/{inspectedDefinition.Id}");
            unitInfoPortrait.style.backgroundImage = portrait == null ? StyleKeyword.None : new StyleBackground(portrait);
            unitInfoPortrait.style.backgroundColor = portrait == null ? CardColor(inspectedDefinition.Cost) : Color.white;
            unitInfoPortraitFallback.text = portrait == null
                ? inspectedDefinition.Id.Replace("char_", string.Empty).TrimStart('0')
                : string.Empty;

            unitInfoSynergyColumn.Clear();
            foreach (var lineage in inspectedDefinition.Lineages)
                unitInfoSynergyColumn.Add(BuildUnitInfoSynergyRow(lineage, true));
            foreach (var job in inspectedDefinition.Jobs)
                unitInfoSynergyColumn.Add(BuildUnitInfoSynergyRow(job, false));

            var skillSprite = Resources.Load<Sprite>($"SkillIcons/{inspectedDefinition.SkillId}") ??
                              Resources.Load<Sprite>($"SkillIcons/{inspectedDefinition.Id}");
            unitInfoSkillSlot.style.backgroundImage = skillSprite == null ? StyleKeyword.None : new StyleBackground(skillSprite);
            unitInfoSkillSlot.text = skillSprite == null ? "✦" : string.Empty;
            unitInfoSkillSlot.tooltip = CombatSkillCatalog.Name(inspectedDefinition.Id,
                DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase));
            RefreshUnitInfoEquipment();
        }

        private VisualElement BuildUnitInfoSynergyRow(string synergyId, bool lineage)
        {
            var row = new VisualElement
            {
                name = $"UnitInfoSynergy_{NormalizeSynergyId(synergyId)}",
                pickingMode = PickingMode.Ignore,
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    minHeight = 34,
                    marginTop = 3,
                    marginBottom = 3
                }
            };
            var icon = new VisualElement
            {
                pickingMode = PickingMode.Ignore,
                style =
                {
                    width = 30,
                    height = 30,
                    marginRight = 7,
                    backgroundColor = lineage ? new Color(.12f, .42f, .62f) : new Color(.44f, .25f, .62f),
                    unityBackgroundScaleMode = ScaleMode.ScaleToFit
                }
            };
            var sprite = Resources.Load<Sprite>($"SynergyIcons/{NormalizeSynergyId(synergyId)}/tier_1");
            if (sprite != null) icon.style.backgroundImage = new StyleBackground(sprite);
            var fallback = Label(sprite == null ? (lineage ? "L" : "J") : string.Empty, 13, FontStyle.Bold);
            fallback.style.unityTextAlign = TextAnchor.MiddleCenter;
            fallback.style.width = 30;
            fallback.style.height = 30;
            icon.Add(fallback);
            var name = Label(SynergyName(synergyId), 14, FontStyle.Bold);
            name.style.whiteSpace = WhiteSpace.Normal;
            name.style.flexGrow = 1;
            row.Add(icon);
            row.Add(name);
            return row;
        }

        private void RefreshUnitInfoEquipment()
        {
            var equipment = inspectedCombatant?.Equipment ?? inspectedEquipment ?? Array.Empty<EquipmentInstance>();
            for (var i = 0; i < unitInfoEquipmentSlots.Length; i++)
            {
                var slot = unitInfoEquipmentSlots[i];
                var item = i < equipment.Count ? equipment[i] : null;
                var sprite = item == null ? null : EquipmentIconProvider.Load(item.Definition);
                slot.style.backgroundImage = sprite == null ? StyleKeyword.None : new StyleBackground(sprite);
                slot.style.backgroundColor = item == null ? new Color(.08f, .10f, .14f) :
                    sprite == null ? EquipmentIconProvider.FallbackColor(item.Definition.Rarity) : Color.white;
                slot.text = item == null ? "—" : sprite == null ? "■" : string.Empty;
                slot.tooltip = item == null ? string.Empty : DemoLocalization.RelicName(item.Definition.Id);
                slot.userData = item;
                slot.UnregisterCallback<PointerDownEvent>(OnUnitInfoEquipmentPointerDown);
                slot.RegisterCallback<PointerDownEvent>(OnUnitInfoEquipmentPointerDown, TrickleDown.TrickleDown);
            }
        }

        private void OnUnitInfoEquipmentPointerDown(PointerDownEvent evt)
        {
            if (evt.button != 1 || !(evt.currentTarget is VisualElement slot) ||
                !(slot.userData is EquipmentInstance item)) return;
            ShowEquipmentTooltip(item, evt.position);
            evt.StopPropagation();
        }

        public void UpdateUnitInfoPresentation()
        {
            if (inspectedDefinition == null || unitInfoPanel == null ||
                unitInfoPanel.style.display == DisplayStyle.None) return;
            var runtime = inspectedCombatant ?? inspectedFallbackCombatant;
            if (runtime == null) return;
            var healthRatio = UnitView.NormalizeResource(runtime.Health, runtime.MaxHealth);
            var manaRatio = UnitView.NormalizeResource(runtime.Mana, runtime.MaxMana);
            unitInfoHealthFill.style.width = Length.Percent(healthRatio * 100f);
            unitInfoManaFill.style.width = Length.Percent(manaRatio * 100f);
            unitInfoHealthText.text = $"HP  {runtime.Health:0}/{runtime.MaxHealth:0}";
            unitInfoManaText.text = $"MP  {runtime.Mana:0}/{runtime.MaxMana:0}";
            var korean = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            unitInfoStats.text = korean
                ? $"물리 공격력  {runtime.EffectiveAttack:0.#}\n마법 공격력  {runtime.EffectiveMagicAttack:0.#}\n치명타 확률  {runtime.EffectiveCriticalChance * 100f:0.#}%\n물리 방어력  {runtime.EffectivePhysicalDefense:0.#}\n마법 방어력  {runtime.EffectiveMagicDefense:0.#}\n흡혈  {runtime.LifeSteal * 100f:0.#}%\n공격 속도  {runtime.EffectiveAttackSpeed:0.##}\n사거리  {runtime.EffectiveAttackRange}"
                : $"Physical Attack  {runtime.EffectiveAttack:0.#}\nMagic Attack  {runtime.EffectiveMagicAttack:0.#}\nCritical Chance  {runtime.EffectiveCriticalChance * 100f:0.#}%\nPhysical Defense  {runtime.EffectivePhysicalDefense:0.#}\nMagic Defense  {runtime.EffectiveMagicDefense:0.#}\nLife Steal  {runtime.LifeSteal * 100f:0.#}%\nAttack Speed  {runtime.EffectiveAttackSpeed:0.##}\nRange  {runtime.EffectiveAttackRange}";
            if (skillTooltip != null && skillTooltip.style.display != DisplayStyle.None)
                RefreshSkillTooltipText();
        }

        public void ShowSkillTooltip(Vector2 pointerPosition)
        {
            if (inspectedDefinition == null || skillTooltip == null) return;
            RefreshSkillTooltipText();
            var width = root.resolvedStyle.width;
            var height = root.resolvedStyle.height;
            skillTooltip.style.left = Mathf.Clamp(pointerPosition.x - 420f, 12f, Mathf.Max(12f, width - 430f));
            skillTooltip.style.top = Mathf.Clamp(pointerPosition.y + 12f, 12f, Mathf.Max(12f, height - 630f));
            skillTooltip.style.display = DisplayStyle.Flex;
            skillTooltip.BringToFront();
        }

        private void RefreshSkillTooltipText()
        {
            if (inspectedDefinition == null) return;
            var korean = DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase);
            var skillSprite = Resources.Load<Sprite>($"SkillIcons/{inspectedDefinition.SkillId}") ??
                              Resources.Load<Sprite>($"SkillIcons/{inspectedDefinition.Id}");
            skillTooltipIcon.style.backgroundImage = skillSprite == null
                ? StyleKeyword.None
                : new StyleBackground(skillSprite);
            skillTooltipIconFallback.text = skillSprite == null ? "✦" : string.Empty;
            skillTooltipTitle.text = CombatSkillCatalog.Name(inspectedDefinition.Id, korean);
            var runtime = inspectedCombatant ?? inspectedFallbackCombatant;
            skillTooltipDescription.text = CombatSkillCatalog.RuntimeDescription(
                inspectedDefinition, inspectedStar, runtime, korean);
            skillTooltipDetails.text = CombatSkillCatalog.RuntimeDetails(
                inspectedDefinition, inspectedStar, runtime, korean);
        }

        private void HideSkillTooltip()
        {
            if (skillTooltip != null) skillTooltip.style.display = DisplayStyle.None;
        }

        private static string[] EventChoiceKeys(DemoEventKind kind)
        {
            return kind switch
            {
                DemoEventKind.MagicTroupe => new[] { "participate", "leave" },
                DemoEventKind.FountainOfChange => new[] { "drink", "leave" },
                DemoEventKind.PurificationAltar => new[] { "donate", "pray", "leave" },
                DemoEventKind.AbandonedArmory => new[] { "weapon", "relic", "leave" },
                _ => new[] { "pay", "leave", "destroy" }
            };
        }

        private void BuildNotification()
        {
            notificationLabel = Label(string.Empty, 19, FontStyle.Bold);
            notificationLabel.style.position = Position.Absolute;
            notificationLabel.style.left = Length.Percent(35);
            notificationLabel.style.right = Length.Percent(35);
            notificationLabel.style.top = 90;
            notificationLabel.style.height = 46;
            notificationLabel.style.backgroundColor = new Color(0.72f, 0.18f, 0.14f, 0.94f);
            notificationLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            notificationLabel.style.display = DisplayStyle.None;
            notificationLabel.style.borderTopLeftRadius = 4;
            notificationLabel.style.borderTopRightRadius = 4;
            notificationLabel.style.borderBottomLeftRadius = 4;
            notificationLabel.style.borderBottomRightRadius = 4;
            root.Add(notificationLabel);
        }

        private void HideNotification() => notificationLabel.style.display = DisplayStyle.None;

        private static VisualElement Panel(Color color)
        {
            var panel = new VisualElement();
            panel.pickingMode = PickingMode.Position;
            panel.style.backgroundColor = color;
            panel.style.paddingLeft = 12;
            panel.style.paddingRight = 12;
            panel.style.paddingTop = 10;
            panel.style.borderTopLeftRadius = 4;
            panel.style.borderTopRightRadius = 4;
            panel.style.borderBottomLeftRadius = 4;
            panel.style.borderBottomRightRadius = 4;
            return panel;
        }

        private static void SetPanelBorder(VisualElement element, float width, Color color)
        {
            element.style.borderLeftWidth = width;
            element.style.borderRightWidth = width;
            element.style.borderTopWidth = width;
            element.style.borderBottomWidth = width;
            element.style.borderLeftColor = color;
            element.style.borderRightColor = color;
            element.style.borderTopColor = color;
            element.style.borderBottomColor = color;
        }

        private static Label Label(string text, int size, FontStyle fontStyle)
        {
            return new Label(text)
            {
                pickingMode = PickingMode.Ignore,
                style =
                {
                    fontSize = size,
                    unityFontStyleAndWeight = fontStyle,
                    color = new Color(0.92f, 0.94f, 0.96f),
                    letterSpacing = 0
                }
            };
        }

        private static Button ActionButton(string text, Action action, float width, bool primary = false)
        {
            var button = new Button(action) { text = text };
            button.style.width = width;
            button.style.height = 42;
            button.style.marginLeft = 4;
            button.style.marginRight = 4;
            button.style.fontSize = 15;
            button.style.color = Color.white;
            button.style.backgroundColor = primary
                ? new Color(0.13f, 0.52f, 0.42f)
                : new Color(0.13f, 0.16f, 0.20f);
            button.style.borderTopLeftRadius = 3;
            button.style.borderTopRightRadius = 3;
            button.style.borderBottomLeftRadius = 3;
            button.style.borderBottomRightRadius = 3;
            return button;
        }

        private static Color CardColor(int cost)
        {
            return cost switch
            {
                1 => new Color(0.48f, 0.54f, 0.58f),
                2 => new Color(0.16f, 0.66f, 0.35f),
                3 => new Color(0.18f, 0.46f, 0.88f),
                4 => new Color(0.68f, 0.30f, 0.82f),
                _ => new Color(0.94f, 0.62f, 0.16f)
            };
        }

        private static string SynergyName(string id)
        {
            if (!DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase)) return id;
            return id switch
            {
                "Demon" => "악마", "Demon Lord" => "마왕", "Slime" => "슬라임", "Undead" => "언데드",
                "Gobl" => "고블린", "Dark Elf" => "다크 엘프", "Beastkin" => "수인", "Fallen" => "타락자",
                "Treant" => "트리언트", "Ancient" => "고대", "Guardian" => "수호자", "Vanguard" => "선봉대",
                "Warrior" => "전사", "Hunter" => "사냥꾼", "Assassin" => "암살자", "Elementalist" => "원소술사",
                "Necromancer" => "강령술사", "Battle Mage" => "전투 마법사", "Shaman" => "주술사", "Commander" => "지휘관",
                _ => id
            };
        }

        private static string CardName(string localizedName)
        {
            if (string.IsNullOrWhiteSpace(localizedName)) return localizedName;

            var trimmed = localizedName.Trim();
            if (DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase))
            {
                var lastSpace = trimmed.LastIndexOf(' ');
                return lastSpace < 0 ? trimmed : trimmed.Substring(lastSpace + 1);
            }

            var comma = trimmed.IndexOf(',');
            if (comma > 0) return trimmed.Substring(0, comma).Trim();
            var firstSpace = trimmed.IndexOf(' ');
            return firstSpace < 0 ? trimmed : trimmed.Substring(0, firstSpace);
        }

        private sealed class UnitCardView
        {
            private readonly Label costLabel;
            private readonly Label nameLabel;
            private readonly Label illustrationSymbol;
            private readonly VisualElement illustrationBody;
            private readonly VisualElement synergyContainer;
            private readonly VisualElement countBadge;
            private readonly Label countLabel;
            private readonly VisualElement upgradeBadge;
            private readonly Label upgradeLabel;
            private Color currentAccent;

            public UnitCardView(Action onClick)
            {
                Root = onClick == null ? new Button() : new Button(onClick);
                Root.text = string.Empty;
                Root.AddToClassList("unit-card");
                Root.style.position = Position.Relative;
                Root.style.width = 170;
                Root.style.height = 212.5f;
                Root.style.flexShrink = 0;
                Root.style.marginLeft = 5;
                Root.style.marginRight = 5;
                Root.style.paddingLeft = 0;
                Root.style.paddingRight = 0;
                Root.style.paddingTop = 0;
                Root.style.paddingBottom = 0;
                Root.style.overflow = Overflow.Hidden;
                SetBorder(Root, 4, new Color(0.18f, 0.46f, 0.88f));

                var illustration = new VisualElement { pickingMode = PickingMode.Ignore };
                Pin(illustration, 5, 5, 5, 49);
                illustration.style.backgroundColor = new Color(0.025f, 0.11f, 0.24f);
                Root.Add(illustration);

                var glow = new VisualElement { pickingMode = PickingMode.Ignore };
                glow.style.position = Position.Absolute;
                glow.style.width = 136;
                glow.style.height = 136;
                glow.style.left = 15;
                glow.style.top = 20;
                SetRadius(glow, 68);
                glow.style.backgroundColor = new Color(0.08f, 0.34f, 0.68f, 0.55f);
                illustration.Add(glow);

                illustrationBody = new VisualElement { pickingMode = PickingMode.Ignore };
                illustrationBody.style.position = Position.Absolute;
                illustrationBody.style.width = 126;
                illustrationBody.style.height = 106;
                illustrationBody.style.left = 23;
                illustrationBody.style.top = 54;
                SetRadius(illustrationBody, 28);
                illustration.Add(illustrationBody);

                var orb = new VisualElement { pickingMode = PickingMode.Ignore };
                orb.style.position = Position.Absolute;
                orb.style.width = 34;
                orb.style.height = 34;
                orb.style.left = 11;
                orb.style.top = 17;
                SetRadius(orb, 17);
                orb.style.backgroundColor = new Color(0.38f, 0.84f, 1f);
                illustration.Add(orb);

                illustrationSymbol = Label(string.Empty, 42, FontStyle.Bold);
                illustrationSymbol.style.position = Position.Absolute;
                illustrationSymbol.style.left = 0;
                illustrationSymbol.style.right = 0;
                illustrationSymbol.style.top = 53;
                illustrationSymbol.style.height = 70;
                illustrationSymbol.style.unityTextAlign = TextAnchor.MiddleCenter;
                illustration.Add(illustrationSymbol);

                var badge = new VisualElement { pickingMode = PickingMode.Ignore };
                badge.style.position = Position.Absolute;
                badge.style.right = 4;
                badge.style.top = 4;
                badge.style.width = 46;
                badge.style.height = 46;
                badge.style.backgroundColor = new Color(0.025f, 0.16f, 0.36f);
                SetBorder(badge, 3, new Color(0.52f, 0.82f, 1f));
                SetRadius(badge, 5);
                Root.Add(badge);

                costLabel = Label(string.Empty, 28, FontStyle.Bold);
                costLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                costLabel.style.width = Length.Percent(100);
                costLabel.style.height = Length.Percent(100);
                badge.Add(costLabel);

                upgradeBadge = new VisualElement { pickingMode = PickingMode.Ignore };
                upgradeBadge.style.position = Position.Absolute;
                upgradeBadge.style.left = 5;
                upgradeBadge.style.top = 5;
                upgradeBadge.style.width = 54;
                upgradeBadge.style.height = 34;
                upgradeBadge.style.backgroundColor = new Color(0.20f, 0.15f, 0.02f, 0.96f);
                SetBorder(upgradeBadge, 2, new Color(1f, 0.82f, 0.18f));
                SetRadius(upgradeBadge, 5);
                upgradeBadge.style.display = DisplayStyle.None;
                Root.Add(upgradeBadge);
                upgradeLabel = Label(string.Empty, 18, FontStyle.Bold);
                upgradeLabel.style.color = new Color(1f, 0.86f, 0.24f);
                upgradeLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                upgradeLabel.style.width = Length.Percent(100);
                upgradeLabel.style.height = Length.Percent(100);
                upgradeBadge.Add(upgradeLabel);

                synergyContainer = new VisualElement { pickingMode = PickingMode.Ignore };
                synergyContainer.style.position = Position.Absolute;
                synergyContainer.style.left = 8;
                synergyContainer.style.bottom = 52;
                synergyContainer.style.width = 145;
                Root.Add(synergyContainer);

                var namePanel = new VisualElement { pickingMode = PickingMode.Ignore };
                Pin(namePanel, 4, 4, StyleKeyword.Auto, 4);
                namePanel.style.height = 42;
                Root.Add(namePanel);

                nameLabel = Label(string.Empty, 20, FontStyle.Bold);
                nameLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
                nameLabel.style.whiteSpace = WhiteSpace.Normal;
                nameLabel.style.paddingLeft = 10;
                nameLabel.style.paddingRight = 58;
                nameLabel.style.width = Length.Percent(100);
                nameLabel.style.height = Length.Percent(100);
                namePanel.Add(nameLabel);

                countBadge = new VisualElement { pickingMode = PickingMode.Ignore };
                countBadge.style.position = Position.Absolute;
                countBadge.style.right = 6;
                countBadge.style.bottom = 6;
                countBadge.style.width = 48;
                countBadge.style.height = 48;
                countBadge.style.backgroundColor = new Color(0.02f, 0.035f, 0.07f, 0.96f);
                SetBorder(countBadge, 2, new Color(0.78f, 0.90f, 1f));
                SetRadius(countBadge, 24);
                countBadge.style.display = DisplayStyle.None;
                countBadge.AddToClassList("card-count-badge");
                Root.Add(countBadge);

                countLabel = Label(string.Empty, 13, FontStyle.Bold);
                countLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                countLabel.style.width = Length.Percent(100);
                countLabel.style.height = Length.Percent(100);
                countLabel.AddToClassList("card-count-label");
                countBadge.Add(countLabel);
            }

            public Button Root { get; }

            public void Refresh(UnitDefinition unit, int? remaining = null, int? total = null)
            {
                synergyContainer.Clear();
                Root.SetEnabled(unit != null);
                if (unit == null)
                {
                    ApplyColor(new Color(0.26f, 0.29f, 0.32f));
                    costLabel.text = string.Empty;
                    nameLabel.text = DemoLocalization.Get("UI", "ui.shop.sold");
                    illustrationSymbol.text = "-";
                    SetCount(null, null);
                    return;
                }

                ApplyColor(CardColor(unit.Cost));
                costLabel.text = unit.Cost.ToString();
                nameLabel.text = CardName(DemoLocalization.UnitName(unit.Id));
                illustrationSymbol.text = unit.Id.Substring(unit.Id.Length - 2);
                foreach (var lineage in unit.Lineages) AddSynergy(SynergyName(lineage), new Color(0.24f, 0.75f, 0.96f));
                foreach (var job in unit.Jobs) AddSynergy(SynergyName(job), new Color(0.58f, 0.40f, 0.94f));
                SetCount(remaining, total);
            }

            public void Refresh(CurseUnitDefinition curse, int? count = null)
            {
                synergyContainer.Clear();
                Root.SetEnabled(curse != null);
                ApplyColor(new Color(0.70f, 0.10f, 0.16f));
                costLabel.text = curse?.Cost.ToString() ?? string.Empty;
                nameLabel.text = curse == null
                    ? DemoLocalization.Get("UI", "ui.shop.sold")
                    : DemoLocalization.Get("Curses", $"curse.{curse.Kind.ToString().ToLowerInvariant()}.name");
                illustrationSymbol.text = curse == null ? "-" : "!";
                if (curse != null)
                    AddSynergy(DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase) ? "저주" : "CURSE",
                        new Color(0.92f, 0.20f, 0.25f));
                SetCount(count, null);
            }

            public void SetSelected(bool selected)
            {
                SetBorder(Root, selected ? 6 : 4, selected ? new Color(1f, 0.82f, 0.28f) : currentAccent);
            }

            public void SetUpgradePreview(bool canUpgrade, int resultStar)
            {
                upgradeBadge.style.display = canUpgrade ? DisplayStyle.Flex : DisplayStyle.None;
                upgradeLabel.text = canUpgrade ? $"★{resultStar}" : string.Empty;
                SetBorder(Root, canUpgrade ? 6 : 4,
                    canUpgrade ? new Color(1f, 0.82f, 0.18f) : currentAccent);
            }

            public void SetDimmed(bool dimmed)
            {
                Root.style.opacity = dimmed ? 0.34f : 1f;
            }

            private void SetCount(int? remaining, int? total)
            {
                countBadge.style.display = remaining.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
                countLabel.text = remaining.HasValue ? (total.HasValue ? $"{remaining.Value}/{total.Value}" : remaining.Value.ToString()) : string.Empty;
            }

            public void Refresh(ShopOffer offer, int? remaining = null, int? total = null, int? displayCost = null)
            {
                synergyContainer.Clear();
                if (offer == null || offer.IsEmpty)
                {
                    ApplyColor(new Color(0.26f, 0.29f, 0.32f));
                    costLabel.text = string.Empty;
                    nameLabel.text = DemoLocalization.Get("UI", "ui.shop.sold");
                    illustrationSymbol.text = "—";
                    SetCount(null, null);
                    Root.SetEnabled(false);
                    return;
                }

                Root.SetEnabled(true);
                costLabel.text = (displayCost ?? offer.Cost).ToString();
                if (offer.IsCurse)
                {
                    ApplyColor(new Color(0.70f, 0.10f, 0.16f));
                    nameLabel.text = DemoLocalization.Get("Curses", $"curse.{offer.Curse.Kind.ToString().ToLowerInvariant()}.name");
                    illustrationSymbol.text = "!";
                    AddSynergy(DemoLocalization.CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase) ? "저주" : "CURSE",
                        new Color(0.92f, 0.20f, 0.25f));
                    SetCount(null, null);
                    return;
                }

                var accent = CardColor(offer.Unit.Cost);
                ApplyColor(accent);
                nameLabel.text = CardName(DemoLocalization.UnitName(offer.Unit.Id));
                illustrationSymbol.text = offer.Unit.Id.Substring(offer.Unit.Id.Length - 2);
                foreach (var lineage in offer.Unit.Lineages) AddSynergy(SynergyName(lineage), new Color(0.24f, 0.75f, 0.96f));
                foreach (var job in offer.Unit.Jobs) AddSynergy(SynergyName(job), new Color(0.58f, 0.40f, 0.94f));
                SetCount(remaining, total);
            }

            private void ApplyColor(Color accent)
            {
                currentAccent = accent;
                SetBorder(Root, 4, accent);
                Root.style.backgroundColor = new Color(accent.r * 0.32f, accent.g * 0.32f, accent.b * 0.36f);
                illustrationBody.style.backgroundColor = new Color(accent.r * 0.80f, accent.g * 0.86f, accent.b * 0.92f);
                nameLabel.parent.style.backgroundColor = new Color(accent.r * 0.48f, accent.g * 0.48f, accent.b * 0.58f);
                costLabel.style.color = accent;
                countLabel.style.color = accent;
            }

            private void AddSynergy(string text, Color iconColor)
            {
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.style.height = 27;
                row.style.marginTop = 2;
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.backgroundColor = new Color(0.01f, 0.025f, 0.055f, 0.88f);
                SetRadius(row, 3);

                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.style.width = 18;
                icon.style.height = 18;
                icon.style.marginLeft = 5;
                icon.style.marginRight = 6;
                icon.style.backgroundColor = iconColor;
                SetRadius(icon, 9);
                row.Add(icon);

                var label = Label(text, 16, FontStyle.Bold);
                label.style.unityTextAlign = TextAnchor.MiddleLeft;
                label.style.flexGrow = 1;
                row.Add(label);
                synergyContainer.Add(row);
            }

            private static void Pin(VisualElement element, StyleLength left, StyleLength right, StyleLength top, StyleLength bottom)
            {
                element.style.position = Position.Absolute;
                element.style.left = left;
                element.style.right = right;
                element.style.top = top;
                element.style.bottom = bottom;
            }

            private static void SetBorder(VisualElement element, float width, Color color)
            {
                element.style.borderLeftWidth = width;
                element.style.borderRightWidth = width;
                element.style.borderTopWidth = width;
                element.style.borderBottomWidth = width;
                element.style.borderLeftColor = color;
                element.style.borderRightColor = color;
                element.style.borderTopColor = color;
                element.style.borderBottomColor = color;
            }

            private static void SetRadius(VisualElement element, float radius)
            {
                element.style.borderTopLeftRadius = radius;
                element.style.borderTopRightRadius = radius;
                element.style.borderBottomLeftRadius = radius;
                element.style.borderBottomRightRadius = radius;
            }
        }

        private void OnDestroy()
        {
            DemoLocalization.LocaleChanged -= Refresh;
        }
    }
}
