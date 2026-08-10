using System.Linq;
using System.Collections.Generic;
using Vassalia.Combat;
using Vassalia.Content;
using Vassalia.Localization;
using Vassalia.Presentation;
using Vassalia.Run;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.IO;

namespace Vassalia.Core
{
    public sealed class DemoGameController : MonoBehaviour
    {
        private DemoRunState state;
        private BoardView board;
        private DemoHud hud;
        private int selectedInstanceId = -1;
        private UnitView pressedUnit;
        private AutoCombatController combat;
        private bool inCombat;
        private bool clickPlacementMode;
        private bool dragPlacementMode;
        private Vector2 pressPosition;
        private int pressedEquipmentId = -1;
        private bool equipmentClickPlacementMode;
        private bool equipmentDragPlacementMode;
        private Vector2 equipmentPressPosition;
        private int combatSpeedIndex;
        private IReadOnlyList<UnitDefinition> encounterPreview = System.Array.Empty<UnitDefinition>();
        private IReadOnlyList<EnemyCombatantSeed> encounterCombatants = System.Array.Empty<EnemyCombatantSeed>();
        private IReadOnlyList<EnemyEncounterPoolSO> encounterPools = System.Array.Empty<EnemyEncounterPoolSO>();
        private EnemyEncounterSO selectedEncounter;
        private int selectedEncounterChapter = -1;
        private int selectedEncounterNode = -1;
        private RunNodeType selectedEncounterNodeType;

        public DemoRunState State => state;
        public int CombatSpeedMultiplier => 1 << combatSpeedIndex;

        private void Awake()
        {
            ApplyCombatSpeed(0);
            DemoLocalization.Initialize();
            var balance = Resources.Load<ShopBalanceConfig>("ShopBalanceConfig");
            state = new DemoRunState(System.Environment.TickCount, balance?.BuildData());
            encounterPools = EncounterSelector.LoadPools();
            BuildWorld();
            BuildHud();
            state.Changed += Sync;
            Sync();
            if (Debug.isDebugBuild) Invoke(nameof(CaptureValidationScreenshot), 2f);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f12Key.wasPressedThisFrame)
            {
                var path = Path.Combine(Application.persistentDataPath, "validation-screenshot.png");
                ScreenCapture.CaptureScreenshot(path);
                Debug.Log($"VALIDATION_SCREENSHOT: {path}");
            }
            var mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }
            hud.UpdateHeldEquipmentPointer(mouse.position.ReadValue());

            var pointerPressed = mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame;
            UnitView pointerUnit = null;
            EquipmentMarkerView pointerEquipment = null;
            if (pointerPressed && !hud.IsPointerOverUi(mouse.position.ReadValue()))
            {
                pointerEquipment = Raycast<EquipmentMarkerView>(mouse.position.ReadValue());
                pointerUnit = Raycast<UnitView>(mouse.position.ReadValue());
            }
            if (pointerPressed && pointerUnit == null && !hud.IsPointerOverUnitInfo(mouse.position.ReadValue()))
                hud.HideUnitInfo();
            if (pointerPressed && pointerEquipment == null) hud.HideEquipmentInfo();

            if (mouse.rightButton.wasPressedThisFrame && pointerEquipment != null)
            {
                hud.HideUnitInfo();
                hud.ShowEquipmentInfo(pointerEquipment.Equipment, mouse.position.ReadValue());
            }
            else if (mouse.rightButton.wasPressedThisFrame && pointerUnit != null)
            {
                Combatant live = null;
                if (inCombat) combat.TryGetCombatant(pointerUnit.InstanceId, out live);
                hud.ShowUnitInfo(pointerUnit.Definition, pointerUnit.Star, pointerUnit.IsEnemy, live,
                    live?.Equipment ?? pointerUnit.Equipment);
            }

            if (!CanEditFormation())
            {
                hud.CancelHeldEquipment();
                pressedEquipmentId = -1;
                equipmentClickPlacementMode = false;
                equipmentDragPlacementMode = false;
                hud.SetSalePreview(false);
                pressedUnit = null;
                clickPlacementMode = false;
                dragPlacementMode = false;
                return;
            }

            if (equipmentClickPlacementMode)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    var equipmentId = hud.HeldEquipmentId;
                    ResetEquipmentPointer();
                    ResolveEquipmentPlacement(equipmentId, mouse.position.ReadValue());
                }
                return;
            }

            if (pressedEquipmentId >= 0)
            {
                if (mouse.leftButton.isPressed &&
                    Vector2.Distance(equipmentPressPosition, mouse.position.ReadValue()) > 8f)
                    equipmentDragPlacementMode = true;
                if (mouse.leftButton.wasReleasedThisFrame)
                {
                    if (equipmentDragPlacementMode)
                    {
                        var equipmentId = pressedEquipmentId;
                        ResetEquipmentPointer();
                        ResolveEquipmentPlacement(equipmentId, mouse.position.ReadValue());
                    }
                    else
                    {
                        pressedEquipmentId = -1;
                        equipmentClickPlacementMode = true;
                    }
                }
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame &&
                hud.TryGetInventoryEquipmentAt(mouse.position.ReadValue(), out var inventoryEquipmentId))
            {
                pressedEquipmentId = inventoryEquipmentId;
                equipmentPressPosition = mouse.position.ReadValue();
                equipmentDragPlacementMode = false;
                hud.BeginHeldEquipment(inventoryEquipmentId, equipmentPressPosition);
                pressedUnit = null;
                clickPlacementMode = false;
                dragPlacementMode = false;
                Select(-1);
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame)
            {
                if (clickPlacementMode)
                {
                    pressedUnit = null;
                }
                else
                {
                    pressedUnit = pointerUnit;
                    if (pressedUnit != null && !pressedUnit.IsEnemy)
                    {
                        pressPosition = mouse.position.ReadValue();
                        dragPlacementMode = false;
                        Select(pressedUnit.InstanceId);
                    }
                }
            }

            if (pressedUnit != null && mouse.leftButton.isPressed &&
                Vector2.Distance(pressPosition, mouse.position.ReadValue()) > 8f)
            {
                dragPlacementMode = true;
            }

            var previewSaleValue = 0;
            var saleDropAvailable = selectedInstanceId >= 0 && (clickPlacementMode || pressedUnit != null) &&
                                    hud.IsPointerOverShop(mouse.position.ReadValue()) &&
                                    state.TryGetSaleValue(selectedInstanceId, out previewSaleValue);
            hud.SetSalePreview(saleDropAvailable, saleDropAvailable ? previewSaleValue : 0);

            if (!inCombat && selectedInstanceId >= 0 && (clickPlacementMode || pressedUnit != null) &&
                !saleDropAvailable &&
                TryGetBoardPoint(mouse.position.ReadValue(), out var previewPoint))
            {
                board.SetUnitPreviewPosition(selectedInstanceId, previewPoint + Vector3.up * 0.48f);
            }

            if (mouse.leftButton.wasReleasedThisFrame)
            {
                hud.SetSalePreview(false);
                if (saleDropAvailable)
                {
                    TrySellSelected();
                    pressedUnit = null;
                    clickPlacementMode = false;
                    dragPlacementMode = false;
                    return;
                }
                var hasPlacementSlot = TryGetPlacementSlot(mouse.position.ReadValue(), out var slot);
                if (clickPlacementMode)
                {
                    clickPlacementMode = false;
                    if (hasPlacementSlot)
                    {
                        TryPlaceSelected(slot);
                    }
                    Select(-1);
                }
                else if (pressedUnit != null && !dragPlacementMode)
                {
                    clickPlacementMode = true;
                }
                else if (pressedUnit != null)
                {
                    if (hasPlacementSlot)
                    {
                        TryPlaceSelected(slot);
                    }
                    Select(-1);
                }
                else
                {
                    Select(-1);
                }

                pressedUnit = null;
                dragPlacementMode = false;
            }
        }

        private void TryPlaceSelected(BoardSlotView slot)
        {
            if (selectedInstanceId >= 0 &&
                !state.MoveUnit(selectedInstanceId, slot.Zone, slot.Slot, out var reason))
            {
                hud.ShowNotification(reason);
            }
        }

        private void TrySellSelected()
        {
            if (selectedInstanceId < 0) return;
            if (!state.Sell(selectedInstanceId, out _, out var reason)) hud.ShowNotification(reason);
            Select(-1);
        }

        private void BuildWorld()
        {
            var boardObject = new GameObject("CentralBoard");
            board = boardObject.AddComponent<BoardView>();
            board.Build();
            combat = boardObject.AddComponent<AutoCombatController>();
            combat.Completed += OnCombatCompleted;

            var camera = Camera.main;
            if (camera == null)
            {
                camera = new GameObject("Main Camera").AddComponent<Camera>();
                camera.tag = "MainCamera";
            }
            camera.transform.position = new Vector3(0f, 11.5f, -11.8f);
            camera.transform.LookAt(new Vector3(0f, 0f, -0.4f));
            camera.fieldOfView = 42f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.03f, 0.04f);

            var light = FindAnyObjectByType<Light>();
            if (light == null)
            {
                light = new GameObject("Key Light").AddComponent<Light>();
                light.type = LightType.Directional;
            }
            light.transform.rotation = Quaternion.Euler(52f, -28f, 0f);
            light.color = new Color(1f, 0.92f, 0.78f);
            light.intensity = 1.5f;
        }

        private void BuildHud()
        {
            var hudObject = new GameObject("HUD");
            hud = hudObject.AddComponent<DemoHud>();
            hud.Build(state);
            hud.SetSelected(null);
            hud.BuyRequested += index =>
            {
                if (!state.Buy(index, out var reason))
                {
                    hud.ShowNotification(reason);
                }
            };
            hud.ShopPinRequested += index =>
            {
                if (!state.TryPinShopSlot(index, out var reason)) hud.ShowNotification(reason);
            };
            hud.RerollRequested += () =>
            {
                if (!state.Reroll(out var reason))
                {
                    hud.ShowNotification(reason);
                }
            };
            hud.LevelRequested += () =>
            {
                if (!state.LevelUp(out var reason))
                {
                    hud.ShowNotification(reason);
                }
            };
            hud.BattleRequested += StartBattle;
            hud.SellRequested += instanceId =>
            {
                if (!state.Sell(instanceId, out _, out var reason)) hud.ShowNotification(reason);
                Select(-1);
            };
            hud.MapNodeRequested += nodeId =>
            {
                if (!state.SelectNode(nodeId, out var reason)) hud.ShowNotification(reason);
                else if (state.CurrentNodeType == RunNodeType.Combat || state.CurrentNodeType == RunNodeType.Elite ||
                         state.CurrentNodeType == RunNodeType.Boss) hud.SetShopHidden(false, false);
                Select(-1);
            };
            hud.MapNodeTransformRequested += (nodeId, replacement) =>
            {
                if (!state.TryTransformConnectedNode(nodeId, replacement, out var reason)) hud.ShowNotification(reason);
            };
            hud.CombatRelicBuyRequested += index =>
            {
                if (!state.BuyCombatRelic(index, out var reason)) hud.ShowNotification(reason);
            };
            hud.RegroupRequested += () =>
            {
                var gold = state.ResolveRegroup();
                hud.ShowNotification("system.regroup_resolved_amount", gold);
            };
            hud.RegroupTalismanRequested += choice =>
            {
                if (!state.ResolveRegroupTalisman(choice, out var reason)) hud.ShowNotification(reason);
            };
            hud.WandererRelicBuyRequested += index =>
            {
                if (!state.BuyWandererRelic(index, out var reason)) hud.ShowNotification(reason);
            };
            hud.WandererUnitBuyRequested += index =>
            {
                if (!state.BuyWandererUnit(index, out var reason)) hud.ShowNotification(reason);
            };
            hud.WandererRerollRequested += () =>
            {
                if (!state.RerollWanderer(out var reason)) hud.ShowNotification(reason);
            };
            hud.PoolRemovalRequested += unitId =>
            {
                if (!state.RemovePoolType(unitId, out var reason)) hud.ShowNotification(reason);
            };
            hud.WandererLeaveRequested += state.LeaveWandererShop;
            hud.EventChoiceRequested += (choice, candidateId) =>
            {
                if (state.ResolveEvent(choice, candidateId, out var result))
                {
                    hud.ShowNotification(result);
                    if (state.LastEventTransformation != null)
                        hud.ShowEventTransformation(state.LastEventTransformation);
                }
                else hud.ShowNotification(result);
            };
            hud.UnitRewardRequested += index =>
            {
                if (!state.ClaimUnitReward(index, out var reason)) hud.ShowNotification(reason);
            };
            hud.CombatRewardPathRequested += path =>
            {
                if (!state.ChooseCombatRewardPath(path, out var reason)) hud.ShowNotification(reason);
            };
            hud.RoyalCrestSynergyRequested += tag =>
            {
                if (!state.ChooseRoyalCrestSynergy(tag, out var reason)) hud.ShowNotification(reason);
            };
            hud.RecruitmentRewardRequested += index =>
            {
                if (!state.ClaimRecruitmentReward(index, out var reason)) hud.ShowNotification(reason);
            };
            hud.RecruitmentReservationBuyRequested += () =>
            {
                if (!state.BuyRecruitmentReservation(out var reason)) hud.ShowNotification(reason);
            };
            hud.UnitRewardRerollRequested += () =>
            {
                if (!state.RerollUnitRewards(out var reason)) hud.ShowNotification(reason);
            };
            hud.RelicRewardRequested += index =>
            {
                if (!state.ClaimRelicReward(index, out var reason)) hud.ShowNotification(reason);
            };
            hud.RelicSalvageRequested += () =>
            {
                if (!state.SalvageRelicReward(out var reason)) hud.ShowNotification(reason);
            };
            hud.RewardContinueRequested += () =>
            {
                if (!state.CompleteCombatReward(out var reason)) hud.ShowNotification(reason);
            };
            hud.CombatSpeedRequested += CycleCombatSpeed;
            hud.RestartRequested += RestartRun;
            hud.EquipmentDropped += (equipmentId, panelPosition) =>
            {
                if (!CanEditFormation()) return;
                var screenPosition = Mouse.current?.position.ReadValue() ??
                                     new Vector2(panelPosition.x, Screen.height - panelPosition.y);
                ResolveEquipmentPlacement(equipmentId, screenPosition);
            };
            hud.ItemRemoverDropped += panelPosition =>
            {
                if (!CanEditFormation()) return;
                var screenPosition = Mouse.current?.position.ReadValue() ??
                                     new Vector2(panelPosition.x, Screen.height - panelPosition.y);
                var unit = Raycast<UnitView>(screenPosition);
                if (unit == null || unit.IsEnemy) hud.ShowNotification("system.drop_remover_on_unit");
                else if (!state.UseItemRemover(unit.InstanceId, out var reason)) hud.ShowNotification(reason);
            };
            hud.SetCombatSpeed(CombatSpeedMultiplier);
        }

        private void ResolveEquipmentPlacement(int equipmentId, Vector2 screenPosition)
        {
            var unit = Raycast<UnitView>(screenPosition);
            if (unit == null || unit.IsEnemy)
            {
                hud.ShowNotification("system.drop_equipment_on_unit");
                return;
            }
            if (!state.AttachEquipment(equipmentId, unit.InstanceId, out var reason))
                hud.ShowNotification(reason);
        }

        private void ResetEquipmentPointer()
        {
            pressedEquipmentId = -1;
            equipmentClickPlacementMode = false;
            equipmentDragPlacementMode = false;
            hud.CancelHeldEquipment();
        }

        private void RestartRun()
        {
            Time.timeScale = 1f;
            var scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }

        private void CycleCombatSpeed()
        {
            ApplyCombatSpeed((combatSpeedIndex + 1) % 3);
        }

        private void ApplyCombatSpeed(int index)
        {
            combatSpeedIndex = Mathf.Clamp(index, 0, 2);
            Time.timeScale = CombatSpeedMultiplier;
            hud?.SetCombatSpeed(CombatSpeedMultiplier);
        }

        private void StartBattle()
        {
            if (state.CurrentMapNode == null || state.CurrentNodeType == RunNodeType.Shop ||
                state.CurrentNodeType == RunNodeType.Regroup || state.CurrentNodeType == RunNodeType.Event)
            {
                hud.ShowNotification("system.invalid_node_action");
                return;
            }
            state.AutoDeployLeftmostBenchUnitToBackRow();
            if (state.DeploymentCount == 0)
            {
                hud.ShowNotification("system.no_deployed_units");
                return;
            }
            if ((state.CurrentNodeType == RunNodeType.Combat || state.CurrentNodeType == RunNodeType.Elite ||
                 state.CurrentNodeType == RunNodeType.Boss) && encounterCombatants.Count == 0)
            {
                Debug.LogError($"Cannot start {state.CurrentNodeType} combat: no valid authored Encounter for Chapter {state.Chapter}, Node {state.Node}.");
                hud.ShowNotification("system.invalid_node_action");
                return;
            }

            state.ExpireRecruitmentReservation();

            inCombat = true;
            selectedInstanceId = -1;
            pressedUnit = null;
            clickPlacementMode = false;
            dragPlacementMode = false;
            board.SetPlacementHighlights(false);
            board.Sync(state.OwnedUnits, -1);
            hud.SetSelected(null);
            hud.SetShopHidden(true, true);
            hud.SetCombatMode(true);
            board.SyncEnemyPreview(encounterPreview, false);
            combat.Begin(board, state, encounterCombatants);
        }

        private void OnCombatCompleted(bool won, bool stalemate)
        {
            inCombat = false;
            state.ResolveCombat(won, combat.PlayerCasualties == 0, combat.BountyKilled);
            hud.SetCombatMode(false);
            hud.ShowNotification(stalemate ? "system.combat_stalemate" : won ? "system.combat_victory" : "system.combat_defeat");
        }

        private bool CanEditFormation()
        {
            return !inCombat && state != null && state.CurrentMapNode != null && state.PendingReward == null &&
                   (state.CurrentNodeType == RunNodeType.Combat || state.CurrentNodeType == RunNodeType.Elite ||
                    state.CurrentNodeType == RunNodeType.Boss);
        }

        private void Select(int instanceId)
        {
            if (inCombat) return;
            selectedInstanceId = instanceId;
            board.SetPlacementHighlights(instanceId >= 0);
            var unit = state.OwnedUnits.FirstOrDefault(candidate => candidate.InstanceId == instanceId);
            hud.SetSelected(unit);
            board.Sync(state.OwnedUnits, selectedInstanceId);
        }

        private void Sync()
        {
            board.Sync(state.OwnedUnits, selectedInstanceId);
            var preparation = CanEditFormation();
            board.SetPreparationVisible(preparation);
            if (preparation)
            {
                PrepareEncounterPreview();
                board.SyncEnemyPreview(encounterCombatants, true);
                hud.SetEncounterPreview(encounterPreview);
            }
            else
            {
                encounterPreview = System.Array.Empty<UnitDefinition>();
                encounterCombatants = System.Array.Empty<EnemyCombatantSeed>();
                board.SyncEnemyPreview(encounterPreview, false);
                hud.SetEncounterPreview(encounterPreview);
            }
            hud.Refresh();
            if (Debug.isDebugBuild)
            {
                Debug.Log($"DEMO_STATE chapter={state.Chapter} node={state.Node} gold={state.Gold} owned={state.OwnedUnits.Count} deployed={state.DeploymentCount} lives={state.Lives}");
                CancelInvoke(nameof(CaptureValidationScreenshot));
                Invoke(nameof(CaptureValidationScreenshot), 0.25f);
            }
        }

        private void PrepareEncounterPreview()
        {
            if (selectedEncounterChapter != state.Chapter || selectedEncounterNode != state.Node ||
                selectedEncounterNodeType != state.CurrentNodeType)
            {
                selectedEncounterChapter = state.Chapter;
                selectedEncounterNode = state.Node;
                selectedEncounterNodeType = state.CurrentNodeType;
                if (!EncounterSelector.TrySelect(encounterPools, state.Chapter, state.Node, state.CurrentNodeType, state.Random,
                        out selectedEncounter, out var selectionError))
                {
                    Debug.LogError(selectionError);
                    selectedEncounter = null;
                }
            }

            var buildError = selectedEncounter == null ? "Encounter selection failed." : string.Empty;
            if (selectedEncounter == null || !selectedEncounter.TryBuildCombatants(state.Units,
                    out encounterCombatants, out buildError))
            {
                if (!string.IsNullOrWhiteSpace(buildError)) Debug.LogError($"Encounter '{selectedEncounter?.name}': {buildError}");
                encounterCombatants = System.Array.Empty<EnemyCombatantSeed>();
            }
            encounterPreview = encounterCombatants.Select(enemy => enemy.Definition).ToList();
        }

        private static T Raycast<T>(Vector2 screenPosition) where T : Component
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return null;
            }

            var ray = camera.ScreenPointToRay(screenPosition);
            return Physics.RaycastAll(ray, 100f)
                .OrderBy(hit => hit.distance)
                .Select(hit => hit.collider.GetComponentInParent<T>())
                .FirstOrDefault(component => component != null);
        }

        private static bool TryGetBoardPoint(Vector2 screenPosition, out Vector3 point)
        {
            point = default;
            var camera = Camera.main;
            if (camera == null) return false;
            var ray = camera.ScreenPointToRay(screenPosition);
            if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out var distance)) return false;
            point = ray.GetPoint(distance);
            return true;
        }

        private bool TryGetPlacementSlot(Vector2 screenPosition, out BoardSlotView slot)
        {
            slot = Raycast<BoardSlotView>(screenPosition);
            if (slot != null)
            {
                return true;
            }

            return TryGetBoardPoint(screenPosition, out var worldPoint) &&
                   board.TryFindPlacementSlot(worldPoint, out slot);
        }

        private void CaptureValidationScreenshot()
        {
            var path = Path.Combine(Application.persistentDataPath, "validation-screenshot.png");
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log($"VALIDATION_SCREENSHOT: {path}");
        }

        private void OnDestroy()
        {
            if (state != null)
            {
                state.Changed -= Sync;
            }
            if (combat != null) combat.Completed -= OnCombatCompleted;
            if (hud != null) hud.CombatSpeedRequested -= CycleCombatSpeed;
            if (hud != null) hud.RestartRequested -= RestartRun;
            Time.timeScale = 1f;
        }
    }
}
