# VASSALIA Technical Design

## FEAT-ENCOUNTER-001 Data-Driven Combat Encounter Architecture (2026-08-09)

Normal and Elite resolve `Chapter + Encounter Kind + GetStageFromNode(Node)`; Boss resolves `Chapter + Boss` because Node 16 is outside Stage1..Stage5. The selected `EnemyEncounterSO` is cached for preview/combat and supplies exact Unit, Star, Equipment, and `A1..D8` cell data without runtime difficulty transforms. Missing/duplicate Pools and invalid content block every combat kind instead of falling back to generated enemies. See `FeatureSpec_DataDrivenEnemyEncounter_EN.md` and `ComponentContract_EnemyEncounter_EN.md`.

## 1. Document Control

- Status: Approved for M0-M1 implementation
- Unity baseline: `6000.5.0f1`
- Render pipeline: URP 17.5
- Initial platform assumption: desktop with mouse and keyboard
- Design sources:
  - `Vassalia_GDD_EN.md`
  - `Vassalia_ContentBaseline_EN.md`
  - `Vassalia_DemoImplementationPlan_EN.md`
  - `FeatureSpec_RecruitmentReinforcementDynamicShop_KR.md`
- Active implementation scope: foundation, localization, content schema, deck validation, and run-state core

## 2. Architecture Goals

1. Keep deterministic game rules independent from Unity presentation.
2. Store content in serializable data with stable IDs.
3. Route every random decision through an explicit run RNG.
4. Treat Korean and English as production Locales from the first playable build.
5. Make invalid deck composition, duplicate IDs, invalid odds, and unsupported relic categories fail validation early.
6. Permit later content tuning without changing simulation code.

## 3. Layer Model

```text
Presentation (MonoBehaviour, UI, VFX)
    -> Application (run flow and use cases)
        -> Domain (pool, economy, RNG, board, combat rules)
            -> Content (ScriptableObject definitions and catalogs)
                -> Infrastructure (localization, persistence, Unity adapters)
```

Dependencies point downward. Domain classes do not depend on scenes, GameObjects, UI components, or localized display strings.

## 4. Runtime Composition

### 4.1 Bootstrap

`GameBootstrap` is the composition root. It owns serialized references to `GameContentCatalog` and `CharacterDefinition`, creates runtime services, validates content, initializes localization, and creates a new `RunState` only after validation succeeds.

### 4.2 Run State

`RunState` is a plain C# aggregate containing:

- Seed and deterministic RNG state
- Chapter and node position
- Gold, level, experience, and lives
- Unit pool state
- Owned units, bench, formation, relic inventory, and equipment inventory in later milestones
- Current screen/run phase

M0-M1 implements seed, chapter, node, gold, level, lives, and the unit pool. Later systems extend the aggregate through explicit domain owners instead of a general dictionary.

### 4.3 Content Catalog

`GameContentCatalog` contains all unit definitions and validates stable ID uniqueness. `CharacterDefinition` contains ordered Starting and Extra unit ID lists. Runtime lookup is built once into dictionaries.

### 4.4 Localization

`GameLocalizationService` wraps Unity Localization. It exposes supported Locale identifiers, asynchronous initialization, Locale changes, and persisted preference. Gameplay data stores table/key references rather than translated text.

## 5. Content Schema

### 5.1 UnitDefinition

Required fields:

- Stable unit ID
- Localization name and description keys
- Cost
- One or more Lineages
- One or more Jobs
- Distance, tempo, ability damage type, and combat role
- One-star base stats
- Skill ID
- Starting or Extra classification is not stored on the unit; it belongs to the character deck

Current conversions:

- `AttackSpeed = 1 / referenceAttackIntervalSeconds`
- Base critical chance is always 20%
- Base mobility is always 1
- All basic attacks use Physical Attack and physical damage
- Ability damage uses the unit's ability damage type

### 5.2 CharacterDefinition

The demo character must contain exactly:

- 30 unique Starting unit IDs with costs `8/8/4/6/4`
- 20 unique Extra unit IDs with costs `3/2/7/5/3`
- No overlap
- Every ID present in the unit catalog

### 5.3 SkillDefinition

M1 records stable skill IDs and localization keys. M3 expands each definition with targeting, anticipation, visual kind, primary scaling, and ordered secondary effects.

### 5.4 Relic Types

The production-facing categories are Talisman, Equipment, and Boss, plus the inventory-only Consumable category. The prototype retains `NonEquipment` as the internal compatibility identifier for Talisman Relics. No `Curse` enum member or data category is permitted. A valid relic may add Curse Units as a drawback.

## 6. Determinism

`RunRandom` owns a reproducible PRNG and exposes bounded integer, unit interval, weighted index, and shuffle operations. Gameplay code must not call `UnityEngine.Random`.

Deterministic ordering rules:

- Stable IDs resolve case-insensitively but are serialized in lowercase.
- Ties use documented unit or tile ID order.
- Weighted selection iterates candidates in stable catalog order.
- A run seed is displayed in debug information and later stored with run saves.

## 7. Unit Pool

`UnitPoolState` stores a record for every catalog unit:

- Total copies
- Remaining copies
- Active/inactive Extra state
- Three-star shop-disabled state
- Permanently removed state

For `FEAT-SHOP-001`, recruitment initializes total copies at 20/20/15/8/5 by cost. The granted owned copy is consumed from that total atomically. Starting units begin active; Extra units begin inactive. Reinforcement increases total and remaining copies without changing owned copies. Existing purchase, return, removal, and three-star-disable semantics remain authoritative.

Pool operations return explicit result objects or booleans and never silently create unknown IDs.

## 8. Shop Odds

`ShopOddsTable` stores the confirmed level 1-10 maximum cost distribution. A dynamic domain calculator resolves drawable active-type counts and remaining-copy availability before each roll. Costs 4 and 5 interpolate between authored per-level minimums and the existing maximums, reaching the maximum at five drawable active types. Costs 1-3 receive the remaining probability in their original level-row ratio. Probability storage and rolling must preserve the authored 0.5% value; display rounding is a presentation concern. Cost 5 represents the future `5+` bucket.

The shop flow is implemented later, but M1 exposes deterministic cost rolling for tests and future use.

## 9. Localization Technical Policy

- Package: `com.unity.localization@1.5.12`, selected from the Unity registry for Unity 6000.5 compatibility.
- Locales: `ko` and `en`.
- Persist the selected Locale code in `PlayerPrefs` under `settings.locale`.
- First launch: Korean when the system language is Korean; English otherwise.
- Use String Tables named `UI`, `Units`, `Skills`, `Synergies`, `Relics`, `Curses`, `Events`, `Enemies`, `Tutorial`, and `System`.
- Use Smart Strings for dynamic values.
- UI controllers request localized content through table/key references.
- Domain logic never compares translated strings.
- Missing keys log a development error and display the stable key as fallback.

## 10. Scene Plan

### M0-M1

Keep `SampleScene` only as a temporary bridge scene. Add `GameBootstrap` to it after scripts compile. It is marked `Prototype Placeholder` and will be replaced by the planned scenes.

### Later Milestones

- `Assets/_Project/Scenes/Bootstrap.unity`
- `Assets/_Project/Scenes/MainMenu.unity`
- `Assets/_Project/Scenes/Run.unity`

Do not build gameplay UI into `SampleScene` beyond a diagnostics surface.

## 11. Error Handling

- Content validation returns all failures in one report.
- Bootstrap refuses to start a run when required content is invalid.
- Unknown IDs throw in development-facing APIs and return failure from player-action APIs.
- Invalid shop odds and duplicate content IDs are editor/test failures.
- Localization initialization failure falls back to English and records an error.

## 12. Test Strategy

### Edit Mode

- Starting/Extra counts and cost distributions
- No overlap and full 50-unit coverage
- Unit ID and skill ID uniqueness
- Base-copy counts by cost
- Shop odds sum to 100 for levels 1-10
- Deterministic RNG reproducibility
- Pool activation, purchase, return, removal, and three-star disabling
- No Curse Relic category

### Play Mode

- Bootstrap initializes services
- Locale switches refresh localized bindings
- Run creation produces the expected initial state

Play Mode input validation begins after the first UI screen exists.

## 13. Performance and NFRs

- Avoid allocations inside combat ticks.
- Build content dictionaries once during bootstrap.
- Use pooled visual objects for units, projectiles, and effects in M3.
- Keep simulation fixed-step and presentation interpolated.
- Support 1920x1080 as the first desktop reference resolution, then verify 16:10 and 1366x768.
- All visible text must support both Korean and English without clipping.

## 14. M0-M1 Tasks

| Task ID | Requirement | Output |
| --- | --- | --- |
| TASK-M0-001 | REQ-LOC-001 | Pin editor metadata and add Localization 1.5.12 |
| TASK-M0-002 | REQ-LOC-001/002 | Project folders, bootstrap, and localization service |
| TASK-M1-001 | REQ-DEMO-002 | Unit and character content schemas |
| TASK-M1-002 | REQ-DEMO-002 | Demo roster and Starting/Extra data |
| TASK-M1-003 | REQ-DEMO-006 | Run RNG, shop odds, unit pool, and run state |
| TASK-M1-004 | AC-CONTENT-001/002 | Content validator and Edit Mode tests |

## 15. Technical Risks

| Risk | Impact | Mitigation |
| --- | --- | --- |
| Missing editor version metadata | Package or serialization mismatch | Pin to the matching reference-project editor before asset generation |
| Fifty-unit data entry errors | Incorrect shops and balance | Generate from one canonical seed table and validate all IDs/counts |
| Localization added late to UI | Hardcoded text and layout regressions | Require localization keys in data contracts from M0 |
| Combat coupled to MonoBehaviours | Difficult deterministic testing | Keep simulation in ordinary C# domain classes |
| Prototype skill behavior treated as final | Design drift | Mark M1 skill data as baseline and expand through M3 contracts |

## 16. Validation Status

- Technical design: Document Review
- Unity implementation: Not Checked at document creation
- Runtime playability: Not Checked

## 17. Current Demo Combat and UI Synchronization

- `CombatSimulation` is the deterministic domain owner for persistent targets, eight-way A* path costs, immutable board-snapshot movement proposals, iterative reservation conflict rerouting, simultaneous movement commits, direction-sensitive base movement rest, additive speed adjustment when assigning the cooldown, fixed 0.01-second cooldown decrements, projectile range cancellation, skill windup/cancel/refund, status duration/stacking, and stalemate progress.
- `CombatSkillCatalog` maps all 50 units to the confirmed prototype targeting, coefficient, secondary-effect, healing, shield, and attack-buff data in `Vassalia_ContentBaseline_KR.md` section 5.1.
- Skills whose summon behavior remains explicitly unresolved do not create summons; their confirmed damage, healing, and shield effects execute normally.
- `DemoHud.UnitCardView` is the one card presentation for shop, deck, reward, removal, event, and Wanderer unit choices. The latest confirmed layout keeps cost at top-right and shows `remaining/total` in the lower-right circular badge.
- `DemoHud` owns one Deck/Collection panel. Deck filters to active pool membership and dims shop-ineligible three-star-completed entries; Collection reads the 50 definitions in `DemoRunState.Units`. Opening or switching the panel brings it to the front.
- The combat shop displays the current level's cost odds. Card border, cost, and explicit unit price text share the same cost-rarity color.
- `DemoRunState.GetShopPurchasePlan()` is the shared query for upgrade highlighting and purchase execution. It simulates matching board/bench copies plus visible matching offers, returns the resulting star, minimum copies, total cost, affordability, and whether a full-bench atomic purchase is legal. `Buy()` consumes that exact plan as one all-or-nothing transaction and defers sellout refresh until the batch is complete.
- `DemoRunState.CanPurchaseExperience` disables XP purchases on Chapter 1 nodes 1-2. `EarlyCombatProtectionEnabled` is passed through `AutoCombatController` to `CombatSimulation`, where the final allied combatant is clamped to 10% Health and the protected early encounter resolves as a win; empty deployment still uses normal elimination.
- Right-click inspection is routed by `DemoGameController` through `UnitView` colliders. During combat, current values are read from `AutoCombatController`/`Combatant`; outside combat, star-scaled authored values are shown.
- `UnitView` uses equal-width 82-unit HP/Mana bars and three World Space UI equipment slots below Mana. `EquipmentIconProvider` is shared with the inventory and loads optional Sprites from `Resources/EquipmentIcons/<runtime-id>`, falling back to the existing rarity-colored placeholder.
- The existing shop slide toggle and combat speed cycle (`x1 -> x2 -> x4 -> x1`) are confirmed production-facing demo behavior.

## 18. Synergy and Relic Correction Tasks

| Task ID | Requirement | Output | Validation |
| --- | --- | --- | --- |
| TASK-SYN-001 | REQ-DEMO-016, REQ-DEMO-019 | Five-fragment eligible Slime grants; Gobl 3/5 Physical Attack; full Fallen boss effect; timed Vanguard shield expiration bonus | Runtime and editor projects compile; deterministic validators added, Unity execution pending |
| TASK-TALISMAN-007 | REQ-TALISMAN-002 | Independent Slime Coin Pouch Elite/Boss victory fragment; allied-only Precision Gear; fixed player row 1/row 4 and row-4 corners; gap-separated Shieldwall segments; Gobl Stopwatch Physical Attack copy | Runtime and editor projects compile; deterministic validators added, Unity execution pending |
| TASK-EQUIP-002 | REQ-DEMO-035 | Non-stacking refresh for the five authored equipment reductions and Wrathbound Aegis's three-second 50% Physical Defense reduction on reflected true damage | Runtime and editor projects compile; deterministic validators added, Unity execution pending |

## 19. Recruitment, Reinforcement, and Dynamic Shop Tasks

`FEAT-SHOP-001` extends `REQ-DEMO-006` and supersedes the growth semantics of the single mixed unit reward in `REQ-DEMO-025/031`. Shared card selection/confirmation feedback may remain. Current static analysis found four implementation mismatches: `ShopOddsTable` rolls a fixed integer row; `UnitPoolState.BaseCopies()` gives costs 4 and 5 ten copies; `FillUnitRewardChoices()` draws from the whole roster; and `ClaimUnitReward()` both adds copies and grants one owned unit.

| Task ID | Requirement | Planned target | Definition of Done |
| --- | --- | --- | --- |
| `TASK-SHOP-001` | `REQ-SHOP-001/003/007` | `UnitPoolState`, `DemoRunState` | Atomic recruitment accounting and reinforcement operations pass copy invariants. |
| `TASK-SHOP-002` | `REQ-SHOP-005/006/007` | `ShopOddsTable` or one replacement domain calculator, `DemoRunState.RollOffer()` | A-E and I-J pass with deterministic fractional rolls and no duplicate parallel odds path. |
| `TASK-SHOP-003` | `REQ-SHOP-002` | `DemoRunState` reward generation/claim | Normal-combat reinforcement offers active units only, applies authored copy amount, and grants no owned unit. |
| `TASK-SHOP-004` | `REQ-SHOP-003` | `DemoRunState` recruitment session | Three distinct inactive candidates can be opened independently and Test F passes. |
| `TASK-SHOP-005` | `REQ-SHOP-004` | `DemoRunState`, `DemoHud` | One next-shop-only separate reservation slot supports normal purchase and unbought return without changing five normal rolls. |
| `TASK-SHOP-006` | `REQ-SHOP-008` | domain queries, `DemoHud.ShopOddsRow` | Current actual odds and preview query models are available to UI. |
| `TASK-SHOP-007` | `REQ-SHOP-005/006` | existing serializable balance-data pattern | Maximum/minimum/full-activation/recruit/reinforcement values are authored and validated outside behavior code. |
| `TASK-SHOP-008` | all | validation runner/Edit Mode/Play Mode tests | A-J plus purchase, sale, combination, reroll, lock, reward, removal, and three-star regressions pass. |

Technical review remains required before selecting the exact serialized data asset and fractional-roll representation. This is not a design blocker because data ownership, validation constraints, and behavior are fixed.
