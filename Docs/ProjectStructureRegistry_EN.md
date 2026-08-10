# Project Structure Registry

## Runtime Structure

| Path | Owner | Status | Requirements |
| --- | --- | --- | --- |
| `Assets/_Project/Scripts/Core` | Runtime orchestration | Implemented | REQ-DEMO-001 |
| `Assets/_Project/Scripts/Content` | Unit and Curse content | Implemented baseline | REQ-DEMO-002, REQ-DEMO-008 |
| `Assets/_Project/Scripts/Run` | Pool, economy, formation, branching map, node sessions, rewards, terminal state, persistent synergy resources including five-fragment eligible Slime grants, individually instanced equipment, attachment ownership, Item Removers, the 100-entry Talisman catalog/run effects, and FEAT-SHOP-001 recruitment, reinforcement, reservation, balance data, queries, and dynamic shop odds | Implemented; compile verified, runtime validation pending | REQ-DEMO-003/004/006/007/008/016, REQ-DEMO-031/033/035, REQ-SHOP-001-008, REQ-TALISMAN-001/002/003/006 |
| `Assets/_Project/Scripts/Combat` | Deterministic A* combat, reservations, statuses, 50 skill specs, target-facing presentation coordination, corrected Gobl/Fallen/Vanguard synergies, fixed-row formation talismans, refresh-only equipment reductions, and combat-triggered Talisman effects | Implemented demo | REQ-DEMO-005/012/016, REQ-DEMO-034/035, REQ-TALISMAN-002 |
| `Assets/_Project/Scripts/Presentation` | 3D board, bench, target-facing unit views, HUD, scrollable self-contained synergy inspector, current-bound shop sale feedback, reward flight, ten-per-column adaptive inventory, terminal Retry, bottom-aligned map, unified cards, dynamic odds labels, recruitment reward, separate reservation card, and primitive combat VFX | Implemented prototype; FEAT-SHOP-001 compile verified | REQ-DEMO-004, REQ-DEMO-010/011, REQ-DEMO-019/020/022-025/027-034, REQ-SHOP-003/004/008 |
| `Assets/_Project/Scripts/Localization` | Runtime Locale access | Implemented | REQ-LOC-001-004 |
| `Assets/_Project/Scripts/Editor` | Asset builder and deterministic validation including AC-SHOP A-J and accounting regressions | Implemented; compile verified | AC-CONTENT-001-003, AC-SHOP-001-A through AC-SHOP-014-REGRESSION |
| `Assets/_Project/Data` | Generated catalog and character assets | Generated | REQ-DEMO-002 |
| `Assets/_Project/Localization` | `ko`/`en` Locales and string tables | Generated | REQ-LOC-001-004 |
| `Assets/_Project/Resources` | Runtime material, PanelSettings, and generated `ShopBalanceConfig` | `ShopBalanceConfig.asset` created and load-verified 2026-08-09 | REQ-DEMO-004, REQ-LOC-001, REQ-SHOP-005/006 |
| `Assets/_Project/Scenes/Demo.unity` | Playable demo scene | Generated | REQ-DEMO-001 |
| `Builds/Vassalia` | Development Windows build | Generated and build verified 2026-08-10 | REQ-DEMO-001 |

## Content Design Sources

| Path | Owner | Status | Requirements |
| --- | --- | --- | --- |
| `Docs/EquipmentRelicDesign_KR.md` | Korean Equipment Relic catalog and terminology | Implemented source of truth | REQ-DEMO-035 |
| `Docs/EquipmentRelicDesign_EN.md` | English semantic mirror of the Equipment Relic catalog | Implemented source of truth | REQ-DEMO-035, REQ-LOC-001-004 |
| `Docs/TalismanRelicDesign_KR.md` | Korean 100-entry Talisman catalog, terminology, IDs, rarity, price, and effects | Implemented source of truth | REQ-TALISMAN-001-006 |
| `Docs/TalismanRelicDesign_EN.md` | English semantic mirror of the Talisman Relic catalog | Implemented source of truth | REQ-TALISMAN-001-006, REQ-LOC-001-004 |
| `Docs/FeatureSpec_RecruitmentReinforcementDynamicShop_KR.md` | Recruitment, reinforcement, copy accounting, reservation slot, and dynamic shop odds source of truth | Design confirmed; implementation compile verified, runtime validation pending | FEAT-SHOP-001, REQ-SHOP-001-008 |
| `Docs/DesignReview_RecruitmentReinforcementDynamicShop_KR.md` | Economy/shop design review evidence | Conditional approval | REVIEW-SHOP-001 |

## Prototype Boundaries

- `DemoGameController` and `DemoHud` are the current single-scene demo shell.
- Board, bench, units, and combat feedback use Unity primitives and generated materials as requested.
- `CombatSimulation` owns deterministic targeting, eight-way A*, immutable-snapshot movement proposals, iterative ID-priority conflict rerouting, simultaneous movement commits, additive speed-adjusted movement cooldown assignment with fixed 0.01-second decrements, stalemate progress, status stacking, forced charges, projectile cancellation, and skill windups. `CombatSkillCatalog` contains the 50 confirmed prototype skill contracts from the content baseline; the two summon-review skills intentionally execute only their confirmed damage/heal/shield portions.
- `DemoNodeMap` provides the deterministic 16-floor, seven-column branching route used by the demo.
- `TalismanRelicCatalog` and `DemoRunState.TalismanEffects` contain the implemented 100-entry Talisman pool and run-layer effects. `CombatSimulation` owns its combat triggers. `DemoNodeContent` combines these with equipment/boss relics, rewards, Wanderer offers, and event sessions.
- `NodeMapGraphView` and `DemoHud` present route selection, all five event choices, Wanderer Shop, Regroup, and combat rewards.
- `EquipmentMarkerView` binds each of the three World Space UI slots below a unit's Mana bar to its exact `EquipmentInstance` so `DemoGameController` can route right-click inspection to the shared equipment tooltip. `EquipmentIconProvider` shares optional `Resources/EquipmentIcons/<runtime-id>` Sprites with inventory and provides the same rarity fallback when art is absent.
- `DemoRunState.GetShopPurchasePlan()` is the single source for upgrade highlighting and full-bench atomic multi-offer purchases; `DemoHud` does not independently recalculate combination eligibility.
- `DemoHud` presents one front-raised Deck/Collection panel: Deck filters the current pool, Collection reads the current run's 50-unit catalog, and three-star-disabled pool entries remain dimmed in Deck.
- `DemoHud` uses generated numbered/color-coded synergy icons until optional Sprites are supplied at `Assets/_Project/Resources/SynergyIcons/<normalized-id>/tier_<tier>.*`; adding those assets replaces the placeholders without script changes.
- Synergy member portraits use the existing numbered unit-card fallback until optional Sprites are supplied at `Assets/_Project/Resources/UnitPortraits/<unit-id>.*`.
- `CombatPrimitiveVfx` is the requested Unity-default-asset presentation layer. It consumes read-only combat events and owns no damage, targeting, or reward logic.

## Preserved Template Assets

| Path | Classification | Action |
| --- | --- | --- |
| `Assets/Scenes/SampleScene.unity` | Unity template | Not used in build settings |
| `Assets/InputSystem_Actions.inputactions` | Unity template | Preserved; runtime currently reads pointer directly |
| `Assets/TutorialInfo` | Unity template | Preserved |
| `Assets/Editor/HubForceResolve.cs` | Existing project support | Preserved |

## Naming

- Namespace root: `Vassalia`
- Runtime classes: PascalCase
- Stable IDs and localization keys: lowercase snake/dotted form
- ScriptableObject assets: `{Type}_{StableId}`
- No assembly definitions are introduced in the prototype.

## FEAT-ENCOUNTER-001 Data-Driven Enemy Encounters

| Status | Path | Purpose |
| --- | --- | --- |
| Implemented | `Assets/_Project/Scripts/Combat/EnemyEncounterSO.cs` | Encounter/spawn data, coordinates, stages, resolved combat seed |
| Implemented | `Assets/_Project/Scripts/Combat/EnemyEncounterPoolSO.cs` | Chapter + Stage Pool data |
| Implemented | `Assets/_Project/Scripts/Combat/EncounterSelector.cs` | Unique Pool lookup and Encounter selection |
| Modified | `Assets/_Project/Scripts/Combat/AutoCombatController.cs` | Authored Normal/Elite/Boss seed handoff |
| Modified | `Assets/_Project/Scripts/Combat/CombatSimulation.cs` | Exact enemy Star/Equipment/cell construction |
| Modified | `Assets/_Project/Scripts/Presentation/BoardView.cs` | Exact authored preview positions/markers |
| Modified | `Assets/_Project/Scripts/Core/DemoGameController.cs` | One cached normal Encounter per Chapter/Node |
| Editor-only | `Assets/_Project/Scripts/Editor/EnemyEncounterSOEditor.cs` | Clickable 4x8 editor and filtered selectors |
| Editor-only | `Assets/_Project/Scripts/Editor/EnemyEncounterPoolSOEditor.cs` | Node range and duplicate Pool warning |
| Validation content | `Assets/_Project/Resources/Encounter` | Chapter/Stage-organized Encounters and recursively loaded Pools; validation baseline is 44 pooled Encounters, 22 Pools, and one Duplicate workflow sample |
