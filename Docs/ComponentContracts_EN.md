# Component Contracts

> Implementation note (2026-08-03): the playable prototype uses `DemoGameController`,
> `DemoRunState`, and `DemoLocalization` in place of the originally planned
> `GameBootstrap`, `RunState`, and `GameLocalizationService`. The contracts below
> remain the production decomposition target; current prototype targets are recorded
> in `ProjectStructureRegistry_EN.md` and `TraceabilityMatrix_EN.md`.

## COMP-DEMO-001 DemoGameController

- Path: `Assets/_Project/Scripts/Core/DemoGameController.cs`
- Requirements: REQ-DEMO-001, REQ-DEMO-004, REQ-DEMO-005, REQ-DEMO-010, REQ-DEMO-030/031/033
- Responsibility: build the centered 3D scene, route pointer input, close unit inspection on any non-unit left/right click, synchronize preview positions before combat, coordinate map/node/shop/formation/combat/reward presentation, and restart the active scene from terminal state
- Validation hook: read-only `State` property for Play Mode automation
- Runtime hooks: F12 screenshot and development-state logging are validation-only
- Validation: Windows runtime purchase, drag placement, battle, reward, and node advance tested

## COMP-PRESENT-003 DemoHud

- Path: `Assets/_Project/Scripts/Presentation/DemoHud.cs`
- Requirements: REQ-DEMO-004, REQ-DEMO-010, REQ-DEMO-011, REQ-DEMO-013, REQ-DEMO-019/020/022-025/027, REQ-DEMO-029-033/035, REQ-LOC-001-004
- Responsibility: render the runtime UI Toolkit HUD, publish player UI actions, show a scrollable left-side synergy inspector, use actual shop-panel bounds for selling, animate confirmed cards into Deck, present horizontal boss relic choices, render an adaptive ten-slots-per-column sliding inventory, expose equipment and Item-Remover pointer-following drag sources with per-instance growth tooltips, bottom-align route focus, expose terminal Retry, use one shared 4:5 unit-card view, present the Deck/Collection index tabs, consume the Run-owned purchase plan for upgrade borders and badges, and retain/refresh the selected live `Combatant` while the runtime unit-inspection panel is visible
- Non-responsibility: own combat timing or mutate simulation state directly
- Public API: `SetCombatSpeed(int multiplier)`, `IsPointerOverShop(Vector2)`, `IsPointerOverUi(Vector2)`, `SetSalePreview(bool, int)`, `OpenPoolRemovalPanel()`, `TogglePoolRemovalSelection(string)`, `ConfirmPoolRemoval()`, `ShowEventTransformation(EventTransformationResult)`, `UpdateHeldEquipmentPointer(Vector2)`, `CancelHeldEquipment()`
- Input events: `CombatSpeedRequested`, `RestartRequested`
- Equipment input events: `EquipmentDropped(int equipmentInstanceId, Vector2 panelPosition)`, `ItemRemoverDropped(Vector2 panelPosition)`
- Equipment click state: `HasHeldEquipment` and `HeldEquipmentId` expose the click-held instance to `DemoGameController`; inventory slots remove the default `Button.clickable` manipulator and receive pointer down/move/up in the trickle-down phase so click and drag cannot be consumed by button handling
- Validation hook: UI Toolkit button name `CombatSpeedButton`
- Card validation hooks: USS classes `unit-card`, `card-count-badge`, and `card-count-label`; combat-shop cards hide the count badge, deck cards use `remaining/total`, and combat-reward/Wanderer-addition cards show the copies awarded by the current choice or purchase
- Inspection validation hooks: `UnitInfoPanel`, `UnitInfoPortrait`, `UnitInfoHealthBar`, `UnitInfoManaBar`, `UnitInfoSkillSlot`, `UnitInfoEquipmentSlot_0..2`, `UnitInfoStats`, `SkillTooltip`, `SkillTooltipIcon`, `SkillTooltipDivider`, `SkillTooltipDescription`, and `SkillTooltipDetails`; shop odds hook: `ShopOddsRow`
- Synergy inspection hooks: rows use `synergy-row`, overlay `SynergyDescriptionOverlay`, internal scroll `SynergyDescriptionScroll`, portraits `SynergyPortrait_<unit-id>`, and popup `SynergyUnitInfoPopup`. Optional final portraits load from `Resources/UnitPortraits/<unit-id>`; numbered portraits remain tracked placeholders.
- Inventory validation hook: `EquipmentInventoryGrid` uses `Column` flow, 50/100px width, a 510px height, and ten 50px slot strides per column. The 10px tolerance prevents UI scaling from wrapping the tenth slot.
- Synergy validation: all tiers retain white/gray styling; left placement, compound hover survival, portraits, popup, terminology, and counter require Play Mode replay.
- Sell-drop contract: convert Input System bottom-left screen coordinates to UI Toolkit top-left panel coordinates and test against the shop panel's current `worldBound`, including the control row. Hidden sales keep the shop folded and use only geometry actually visible at the folded position.
- Validation: compile verified; Play Mode UI event confirmed `x1 -> x2 -> x4 -> x1` with matching `Time.timeScale`
- Card validation: deck, combat unit reward, Wanderer additions, and pool-removal candidates use `UnitCardView`; the refreshed per-surface count semantics are compile-verified and require a new Play Mode visual check

## COMP-COMBAT-001 CombatSimulation

- Path: `Assets/_Project/Scripts/Combat/CombatSimulation.cs`
- Requirements: REQ-DEMO-005, REQ-DEMO-021, REQ-DEMO-035
- Responsibility: persistent target selection, eight-way A*, simultaneous reservations, movement timing, authoritative attacks/skills, Mana, statuses, mitigation, shields, stalemate resolution, the Chapter-1-node-1/2 final-ally 10% onboarding protection, and wearer-only equipment stats/triggers including per-instance permanent growth; emit presentation-only combat visual events
- Non-responsibility: Unity rendering, VFX, and balance values beyond the confirmed content baseline
- Validation: existing combat regressions passed in Unity; corrected Gobl/Fallen/Vanguard behavior, fixed-row formation targeting, allied-only Precision Gear, and refresh-only equipment reductions compile successfully with deterministic validators added; execution of the expanded validator in Unity remains pending

## COMP-PRESENT-001 BoardView

- Path: `Assets/_Project/Scripts/Presentation/BoardView.cs`
- Requirements: REQ-DEMO-004, REQ-DEMO-031
- Responsibility: centered 8x8 3D board, player 8x4 slots, nine 3D bench slots, shared preparation/combat unit anchor height, enemy preview coordinates matching simulation spawn coordinates, primitive unit views, and placement highlighting
- Validation: Windows runtime screenshot and drag placement verified

## COMP-PRESENT-005 CombatPrimitiveVfx

- Path: `Assets/_Project/Scripts/Presentation/CombatPrimitiveVfx.cs`
- Requirements: REQ-DEMO-028
- Responsibility: render simulation-emitted melee, projectile, direct, line, area, and charge feedback using Unity primitives without mutating combat state
- Validation: melee swing, basic projectile, and area skill produced three simultaneous primitive feedback objects in Play Mode

## COMP-PRESENT-004 UnitView

- Path: `Assets/_Project/Scripts/Presentation/UnitView.cs`
- Requirements: REQ-DEMO-018, REQ-DEMO-034, REQ-DEMO-035
- Responsibility: render unit shape, visible front marker, team identity, star indicator, target-facing yaw rotation, equal-width compact gray-backed HP/Mana bars whose colored rectangles resize from the left using live normalized combat values, and three always-visible raycastable World Space UI equipment slots below Mana
- Public API: `FaceTowards(Vector3 worldPosition, float maxDegreesDelta)` ignores vertical offset and safely ignores zero-length directions
- Equipment API: `SetEquipment(IReadOnlyList<EquipmentInstance>)` refreshes the three visible slots; `EquipmentMarkerView` retains the exact instance used by right-click inspection, and `EquipmentIconProvider` supplies the same optional Sprite/fallback source used by inventory
- Validation: compile verified; live Play Mode visual regression pending

## COMP-COMBAT-002 AutoCombatController

- Path: `Assets/_Project/Scripts/Combat/AutoCombatController.cs`
- Requirements: REQ-DEMO-005, REQ-DEMO-028, REQ-DEMO-034
- Responsibility: synchronize authoritative combat state into views, rotate living units toward `CurrentTargetId`, temporarily prioritize `CombatVisualEvent.TargetId` during attack/ability presentation, and ignore dead or inactive targets
- Non-responsibility: choose targets or alter simulation results
- Validation: compile, deterministic yaw-facing helper, visible marker, and a live two-combatant target-facing sample verified; event-target priority and retarget replay pending

## COMP-MAP-001 DemoNodeMap

- Path: `Assets/_Project/Scripts/Run/DemoNodeMap.cs`
- Requirements: REQ-DEMO-003
- Responsibility: deterministic 16-floor graph generation, seven-column coordinates, fixed floors, route connections, reachability, and next-node conversion
- Validation: 200 seeded Chapter 1/2 maps passed node-count, fixed-floor, dead-end, reachability, and route-count checks

## COMP-NODE-001 DemoNodeContent

- Path: `Assets/_Project/Scripts/Run/DemoNodeContent.cs`
- Requirements: REQ-DEMO-007, REQ-DEMO-009
- Responsibility: demo relic definitions, Wanderer offers, combat reward payloads, and five event-session types
- Validation: all event outcomes, floor-9 shop inventory, Elite reward, Boss three-choice gate, and Chapter 2 transition runtime tested

## COMP-RUN-002 TalismanRelicCatalog and Talisman Effects

- Paths: `Assets/_Project/Scripts/Run/TalismanRelicCatalog.cs`, `Assets/_Project/Scripts/Run/DemoRunState.TalismanEffects.cs`
- Requirements: REQ-TALISMAN-001 through REQ-TALISMAN-006
- Responsibility: define the 100 stable Design/Runtime ID mappings, bilingual copy, rarity, price, and effect keys; resolve economy, shop, pool, route, reward, event, formation, synergy, and combat-triggered Talisman behavior
- Presentation contract: Equipment borders are gold, Talisman borders are silver; Common/Rare/Legendary backgrounds and names are white/blue/yellow; tooltips expose name, rarity, and effect only
- Validation: previous catalog validations pass; five-fragment Slime grants, fixed formation targeting, allied-only Precision Gear, Gobl copy correction, and non-stacking equipment regressions compile successfully in the expanded `TalismanRunStateValidation`; Unity execution, long-form balance, and pointer/layout replay remain pending

## COMP-PRESENT-002 NodeMapGraphView

- Path: `Assets/_Project/Scripts/Presentation/NodeMapGraphView.cs`
- Requirements: REQ-DEMO-003
- Responsibility: render map connections and localized node buttons in a widened graph, enable only currently reachable nodes, and operate inside a vertical-only scroll viewport
- Validation: Play Mode screenshot at 1920x896 verified

## COMP-BOOT-001 GameBootstrap

- Class: `Vassalia.Core.GameBootstrap`
- Path: `Assets/_Project/Scripts/Core/GameBootstrap.cs`
- Requirements: REQ-DEMO-001, REQ-DEMO-002, REQ-LOC-001
- Responsibility: validate serialized content, initialize localization, and create the first `RunState`
- Non-responsibility: gameplay simulation, UI navigation, or content mutation
- Serialized fields: `GameContentCatalog`, `CharacterDefinition`, `autoStartDemoRun`
- Public API: `InitializeAsync()`, `StartDemoRun(seed)`
- Validation: required references present; invalid content blocks run creation

## COMP-LOC-001 GameLocalizationService

- Class: `Vassalia.Localization.GameLocalizationService`
- Path: `Assets/_Project/Scripts/Localization/GameLocalizationService.cs`
- Requirements: REQ-LOC-001-004
- Responsibility: initialize Localization, select/persist `ko` or `en`, expose Locale changes
- Non-responsibility: choosing UI copy or formatting domain values
- Public API: `InitializeAsync()`, `SetLocaleAsync(code)`, `CurrentLocaleCode`, `LocaleChanged`
- Error handling: fall back to English when the requested Locale is unavailable

### Equipment tooltip copy contract

- `DemoLocalization.BuildEquipmentDescription()` displays stats in the shared KR/EN order and obtains effect copy from `EquipmentEffectText()`.
- Korean and English effect copy must follow `equipped unit -> trigger -> recipient -> value -> duration -> stack/cooldown` and preserve identical mechanics.

## Implemented FEAT-SHOP-001 Contracts

### Dynamic shop odds domain contract

- Owner: the existing Run-domain odds path (`ShopOddsTable` or its single replacement), not `DemoHud`.
- Responsibility: return actual cost probabilities after active-type/remaining-copy checks, redistribute the remainder, and return per-unit one-slot probability.
- Planned queries: current cost probability, unit slot probability, drawable active count, remaining/total copies, three-star reachability, and probability previews after recruitment/removal.
- Precision: preserve 0.5% authored values; UI formatting must not change roll precision.
- Requirements: `REQ-SHOP-005` through `REQ-SHOP-008`.
- Implementation: `ShopBalanceConfig`, `ShopBalanceData`, and `ShopOddsTable`; `DemoRunState` exposes the required current/preview queries. Runtime and Editor assemblies compile, and the deterministic A-J runner passed in Unity on 2026-08-09.

### Recruitment reservation contract

- Owner: `DemoRunState` or a Run-domain child state; `DemoHud` only presents it.
- Responsibility: store one next-combat-shop reservation, expose it as a sixth separate offer, route a normal-price purchase, and return an unbought offered copy before clearing the reservation.
- Non-responsibility: consuming one of the normal five rolls, inheriting pin/lock behavior without an explicit implementation decision, or creating a free second owned copy.
- Requirements: `REQ-SHOP-003`, `REQ-SHOP-004`.
- Implementation: `DemoRunState.PendingRecruitmentReward`, `RecruitmentReservationOffer`, `OpenRecruitmentReward()`, `ClaimRecruitmentReward()`, `BuyRecruitmentReservation()`, and `ExpireRecruitmentReservation()`; `DemoHud` uses `RecruitmentRewardRow` and `RecruitmentReservationCard`. Play Mode input validation remains pending.
- Standard terms are Basic Attack, Skill, Physical Damage, Magic Damage, True Damage, Shield, Stealth, Execute, and their Korean equivalents defined by the paired equipment design documents.

## COMP-CONTENT-001 GameContentCatalog

- Class: `Vassalia.Content.GameContentCatalog`
- Path: `Assets/_Project/Scripts/Content/GameContentCatalog.cs`
- Requirements: REQ-DEMO-002
- Responsibility: own unit definitions and stable lookup
- Public API: `Units`, `TryGetUnit(id)`, `Validate()`
- Validation: 50 unique IDs, valid costs, valid stats, unique skill IDs

## COMP-RUN-001 RunState

- Class: `Vassalia.Run.RunState`
- Path: `Assets/_Project/Scripts/Run/RunState.cs`
- Requirements: REQ-DEMO-001, REQ-DEMO-006
- Responsibility: persistent state for one run
- Constructor inputs: seed, character definition, content catalog
- Initial values: chapter 1, node 0, level 1, 3 lives, initial gold from character definition
- Public API: read-only state and explicit mutation methods

## COMP-POOL-001 UnitPoolState

- Class: `Vassalia.Run.UnitPoolState`
- Path: `Assets/_Project/Scripts/Run/UnitPoolState.cs`
- Requirements: REQ-DEMO-002, REQ-DEMO-006
- Responsibility: copy totals, remaining counts, active state, removal, and shop eligibility
- Public API: `TryTake`, `Return`, `AddCopies`, `RemoveType`, `SetThreeStarOwned`, `IsShopEligible`
- Validation: no negative copies; unknown IDs rejected
