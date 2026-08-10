# Traceability Matrix

| Feature | Requirement | Unity Target | Status | Validation |
| --- | --- | --- | --- | --- |
| Demo foundation | REQ-DEMO-001 | `DemoGameController`, `Demo.unity`, Windows build | Implemented | Runtime Tested |
| Unit content and decks | REQ-DEMO-002 | `DemoContentSeeds`, generated catalog/character assets | Implemented | Automated validation passed |
| Chapter route | REQ-DEMO-003 | `DemoNodeMap`, `DemoRunState`, `NodeMapGraphView` | Implemented demo | 200 seeded maps and Play Mode map rendering passed |
| Shop and formation | REQ-DEMO-004 | `DemoRunState`, `DemoHud`, `BoardView`, `UnitView` | Runtime Tested | Shared purchase plan completed a full-bench two-star-to-three-star chain with the minimum three offers; insufficient-Gold state remained unchanged in Play Mode validation |
| Auto combat | REQ-DEMO-005, REQ-DEMO-012 | `CombatSimulation`, `CombatSkillCatalog`, `AutoCombatController` | Runtime Tested | Chapter 1 node 1-2 final ally survived at 10% and won; empty deployment lost in deterministic Play Mode validation |
| Economy and pool | REQ-DEMO-006 | `ShopOddsTable`, `UnitPoolState`, `DemoRunState` | Implemented core | Automated validation passed |
| Node content | REQ-DEMO-007 | `DemoNodeContent`, `DemoRunState`, `DemoHud` | Implemented demo | Five events, Regroup and rewards runtime tested; Wanderer Shop verified with five initial unit cards, purchased-card removal, and zero Sold placeholders |
| Curse Units | REQ-DEMO-008 | `CurseUnitDefinition`, `CursePoolState`, shop hooks | Implemented core | Compile verified; runtime curse path pending |
| Relics/equipment | REQ-DEMO-009, REQ-DEMO-035 | `DemoNodeContent`, `DemoRunState`, `DemoHud`, `DemoGameController`, `OwnedUnit`, `CombatSimulation`, `UnitView`, `DemoLocalization` | Implemented; runtime validation pending | 47-item catalog (20/13/14), prices, instancing, shop eligibility, Armory Equipment rarity bands (`85/15/0` and `0/85/15`), Wanderer rarity odds (`55/35/10`), drag contracts, combat hooks and localization compile verified; Play Mode effect matrix pending |
| Korean/English | REQ-LOC-001-004 | Localization settings, `UI/System/Units/Curses` tables | Implemented current screens | Runtime Korean rendering tested |
| Combat speed control | REQ-DEMO-010 | `DemoHud`, `DemoGameController` | Validated | AC-DEMO-010 passed in Play Mode |
| Unified unit-card presentation | REQ-DEMO-011 | `DemoHud.UnitCardView`, shop/deck/reward/removal/event/Wanderer surfaces | Runtime Tested | Live Deck opened with 30 current-pool cards, Collection switched to 50 current-run cards, Back closed the panel, and later-opened Deck/unit-info panels each moved to front; three-star dimmed visual branch remains unforced |
| Shop odds and cost colors | REQ-DEMO-013 | `DemoHud.ShopOddsRow`, `ShopOddsTable`, `UnitCardView` | Implemented | Compile verified; final Play Mode visual check pending |
| Ally/enemy unit inspection | REQ-DEMO-013 | `DemoGameController`, `UnitView`, `AutoCombatController`, `DemoHud.UnitInfoPanel` | Implemented | Collider/raycast and live-stat lookup compile verified; right-click replay pending |
| Node-map scrolling and focus | REQ-DEMO-014 | `DemoHud`, `NodeMapGraphView` | Implemented | Wider vertical-only viewport and reachable-node focus compile verified; Play Mode recheck pending |
| Experience progression | REQ-DEMO-015 | `DemoRunState`, `DemoHud` | Partially Runtime Tested | Live node-1 XP button was disabled; node 1/2 lock and node-3 enable passed deterministic Play Mode validation; base XP threshold/overflow flow remains pending |
| Formation and encounter synergies | REQ-DEMO-016, REQ-DEMO-019 | `SynergySnapshot`, `DemoRunState`, `CombatSimulation`, `DemoHud`, `BoardView`, `AutoCombatController` | Corrected; compile verified | Slime five-fragment unit grants, Gobl 3/5 Physical Attack, full Fallen boss effect, and timed Vanguard shield are covered by deterministic validators; Unity execution and physical pointer replay pending |
| Shop interaction layout and sell zone | REQ-DEMO-017 | `DemoHud`, `DemoGameController`, `DemoRunState` | Implemented | Corrected screen/panel coordinate conversion, product-only hit rectangle, live preview, and stable control-row layout compile verified; Play Mode recheck pending |
| Relic icons, inspection, and unit resource bars | REQ-DEMO-018 | `DemoHud`, `UnitView` | Runtime Tested | Live UnitView reported HP 82x16, Mana 82x10, three visible slots, an exact occupied marker, and three visible empty slots after clearing; no authored EquipmentIcons Sprites exist, so the shared rarity fallback was used |
| Hover synergy tier details | REQ-DEMO-019 | `DemoHud`, `SynergySnapshot` | Superseded by REQ-DEMO-029 | Original downward extension and tier styling were runtime tested |
| Hidden-shop sale persistence | REQ-DEMO-020 | `DemoHud`, `DemoGameController` | Superseded in target geometry by REQ-DEMO-030 | Hidden state/toggle feedback remains required; fixed shown-position target was replaced |
| Movement pacing | REQ-DEMO-021 | `CombatSimulation`, `CombatSkillCatalog`, `DemoValidationRunner` | Validated | Additive speed-adjusted initial cooldown and fixed 0.01-second decrement regression passed in Unity |
| Wanderer removal modal | REQ-DEMO-022 | `DemoHud`, `DemoRunState` | Runtime Tested | 10 cards, dimming, deselection message, 8-Gold spend, and permanent removal passed |
| Event transformation reveal | REQ-DEMO-023 | `DemoRunState`, `DemoHud` | Runtime Tested | `char_019 -> char_015` result and visible before/after modal passed |
| Bottom-aligned route map | REQ-DEMO-024 | `DemoHud`, `NodeMapGraphView` | Runtime Tested | Reachable focus ended 24 px above viewport bottom with nonzero scroll offset |
| Confirmed unit-card reward | REQ-DEMO-025 | `DemoHud`, `DemoRunState` | Extended by REQ-DEMO-031 | Selection/Confirm gate passed; flight and bench/pool accounting require replay |
| Automatic row-8 deployment | REQ-DEMO-026 | `DemoRunState`, `DemoGameController` | Runtime Tested | Leftmost bench instance moved to board row-8 slot 5 before combat construction |
| Relic bag and equipment inventory | REQ-DEMO-027 | `DemoNodeContent`, `DemoRunState`, `DemoHud` | Extended by REQ-DEMO-032 | Original fixed 20-slot layout was runtime tested; adaptive layout replaces it |
| Primitive attack and skill feedback | REQ-DEMO-028 | `CombatSimulation`, `AutoCombatController`, `CombatPrimitiveVfx` | Runtime Tested | Melee swing, projectile, and area-skill primitives instantiated; 50 skill specs remain covered by validation runner |
| Synergy inspector V2 | REQ-DEMO-029 | `DemoHud`, `DemoRunState`, `SynergySnapshot` | Implemented | All 20 synergy IDs passed self-contained threshold/content regression and internal ScrollView exists in Play Mode; physical pointer/wheel replay pending |
| Combat-shop interaction V2 | REQ-DEMO-030 | `DemoHud`, `DemoGameController` | Implemented | Active lock blue state verified in Play Mode; moving `worldBound` sale replay pending |
| Reward and combat transition V2 | REQ-DEMO-031 | `DemoHud`, `DemoRunState`, `UnitPoolState`, `DemoGameController`, `BoardView` | Implemented | Deterministic reward total/remaining/bench accounting and victory-Gold regressions passed; reward flight and visual spawn replay pending |
| Boss reward and adaptive inventory | REQ-DEMO-032 | `DemoHud` | Corrected | Play Mode resolved 10 children in Column direction at 510.49px; first and tenth slot shared x=18.583 with no 9+1 wrap. The 20-slot second column and full slide remain pending. |
| Terminal run and retry | REQ-DEMO-033 | `DemoRunState`, `DemoHud`, `DemoGameController` | Implemented | Final-life and final-boss reward-skip regressions passed; folded terminal HUD and scene reload player-input replay pending |
| Combat target facing | REQ-DEMO-034 | `CombatSimulation`, `AutoCombatController`, `UnitView` | Implemented | Deterministic direction regression passed and a live two-combatant view sampled facing dot 1.0; event-target priority and death/retarget replay pending |
| Equipment relic overhaul | REQ-DEMO-035 | `EquipmentRelicDesign_KR.md`, `EquipmentRelicDesign_EN.md`, `DemoNodeContent`, `DemoRunState`, `OwnedUnit`, `DemoHud`, `DemoGameController`, `CombatSimulation`, `UnitView`, `DemoLocalization` | Corrected; compile verified | Sunder Scope, Voidbrand Scepter, Nullwave Mantle, King's Guard, and Spellbreak Bastion now refresh non-stacking reductions; Wrathbound Aegis refreshes a three-second 50% Physical Defense reduction whenever reflected true damage occurs. Deterministic validators added; Unity execution and physical pointer replay pending |
| Runtime unit inspection V2 | REQ-DEMO-036 | `DemoGameController`, `DemoHud`, `UnitView`, `AutoCombatController`, `Combatant`, `CombatSkillCatalog` | In Progress | Live stat refresh remains validated. Revised tooltip text generation passed for all 50 units, including current Runtime total substitution and preserved three-star formulas; revised icon/name/divider/description/light-gray-details visual tree is implemented. Final Unity console and Play Mode regression pending. |
| Talisman relic catalog overhaul | REQ-TALISMAN-001 through REQ-TALISMAN-006 | `TalismanRelicCatalog`, `DemoNodeContent`, `DemoRunState.TalismanEffects`, `DemoHud`, `CombatSimulation`, `DemoLocalization`, route/event/reward systems | Corrected; compile verified | Slime Coin Pouch independently grants its authored Elite/Boss victory fragment; formation relics use fixed player rows/corners and gap-separated Shieldwall segments, Precision Gear is allied-only, and Gobl Stopwatch copies Physical Attack. Deterministic validators added; Unity execution, long-form balance, and pointer/layout replay pending |

## Current UX Acceptance

| Acceptance | Requirement | Given | When | Then | Status |
| --- | --- | --- | --- | --- | --- |
| AC-DEMO-014 | REQ-DEMO-014 | The route map opens at any floor. | The route screen is rebuilt. | It uses a wider viewport, has vertical scrolling only, and at least one currently reachable node is visible. | Compile verified; Play Mode blocked by Bridge transition |
| AC-DEMO-015 | REQ-DEMO-015 | A run is below level 10. | Combat ends or the player buys XP. | Combat grants 2 XP; 4 Gold grants 4 XP; level thresholds and overflow are respected. | Not tested |
| AC-DEMO-015-EARLY-LOCK | REQ-DEMO-015 | The run is on Chapter 1 node 1, 2, or 3. | The preparation shop is shown. | XP purchase is disabled on nodes 1-2 and enabled from node 3. | Passed deterministic Play Mode; live node-1 button disabled |
| AC-DEMO-005-EARLY-SAFETY | REQ-DEMO-005 | Chapter 1 node 1 or 2 begins with either one deployed ally or an empty board. | Combat resolves lethal damage. | A non-empty deployment keeps its final ally at 10% Health and wins; an empty deployment loses normally. | Passed deterministic Play Mode 2026-08-10 |
| AC-DEMO-004-ATOMIC-COMBINE | REQ-DEMO-004, REQ-SHOP-007 | The bench is full and matching board/bench copies plus visible offers can complete a two-star or three-star unit. | The player clicks one highlighted offer. | The shared plan shows `★2`/`★3`, buys only the minimum matching offers as one transaction, and changes nothing when total Gold is insufficient. | Purchase plan/execution passed deterministic Play Mode; physical pointer and yellow-border visual remain not tested |
| AC-DEMO-011-DECK-COLLECTION | REQ-DEMO-011 | The player opens Deck and switches tabs after opening other small windows. | Deck, Collection, and Back are used. | Deck shows only current-pool entries with inactive entries dimmed; Collection shows the current run's 50 units; the latest small window stays in front and Back uses the close path. | Runtime UI event passed for 30/50 cards, Back, and Z-order; physical pointer and forced inactive-card dimming remain not tested |
| AC-DEMO-018-COMPACT-EQUIPMENT | REQ-DEMO-018, REQ-DEMO-035 | A unit has zero through three equipped items. | Preparation or combat is rendered and equipment changes. | Equal-width compact HP/Mana bars remain live, three slots remain visible, and occupied slots immediately match the inventory icon source. | Runtime component test passed; authored Sprite comparison is blocked because no EquipmentIcons assets exist, shared fallback confirmed |
| AC-DEMO-016 | REQ-DEMO-016 | Units are deployed and an encounter is selected. | Preparation is shown. | Enemy active synergies appear above allied progress synergies; each list sorts higher tiers first and Lineage before Job at equal tier, then grows downward without overlap. | Compile verified; Play Mode visual check pending |
| AC-DEMO-017 | REQ-DEMO-017 | A unit is selected or dragged during preparation. | The pointer enters, exits, or releases over the shown/hidden shop product rectangle. | `+ n G` replaces products only while valid, controls remain below, release sells and restores products immediately, and every point outside the product rectangle leaves the unit unsold. | Compile verified; Play Mode blocked by Bridge transition |
| AC-DEMO-018 | REQ-DEMO-018 | Relics and units are visible. | Relics are hovered or units enter preparation/combat. | Relic tooltip and two-row star/HP/Mana UI follow the confirmed layout; damage reveals gray HP background and each basic attack's 10 Mana grows the blue fill. | Compile verified; Play Mode visual check pending |
| AC-DEMO-005-DIAGONAL | REQ-DEMO-005 | A melee unit has a diagonally adjacent enemy and a farther retained target while other direct tiles are occupied. | One simulation tick resolves. | The unit remains in place, damages the adjacent enemy, and gains exactly 10 Mana. | Passed deterministic regression 2026-08-05 |
| AC-DEMO-005-RESERVATION | REQ-DEMO-005 | Opposing melee units are two tiles apart and initially propose the same next tile. | One movement tick resolves. | The lowest-ID reservation wins, the losing unit reroutes, both sides use the same pre-movement snapshot, and all final positions commit simultaneously without overlap. | Passed deterministic regression 2026-08-07 |
| AC-DEMO-005-MOBILITY | REQ-DEMO-021 | Units have valid orthogonal or diagonal routes and may have stacked speed increases/reductions. | They complete one movement step and simulation time advances. | The 1.0/1.5-second base cooldown is adjusted once by the additive speed modifier, then decreases by exactly 0.01 every 0.01 seconds. | Passed corrected Unity regression 2026-08-07 |
| AC-DEMO-016-INSPECT | REQ-DEMO-019 | At least one allied or active enemy synergy row is visible. | The pointer enters and leaves that synergy row/extension. | Its tier icon precedes the name; all tier effects appear in an absolute overlay with only the active tier white, and leaving closes it. | Structure and tier-content runtime checks passed; physical pointer replay pending |
| AC-DEMO-029 | REQ-DEMO-029 | Any synergy row is visible. | Its inspector opens, scrolls, and a portrait is inspected. | Every threshold has self-contained copy and shared rules; internal scroll, compound hover, portrait popup, terms and counter remain usable. | All 20 IDs passed automated coverage and ScrollView exists in Play Mode; physical scroll/pointer replay pending |
| AC-DEMO-030 | REQ-DEMO-030 | A unit is held near shown or folded shop UI. | Pointer enters/releases over current panel bounds or old shown-only coordinates. | Only current visible panel geometry sells; folded state remains; active lock is blue. | Implementation complete; Play Mode boundary replay pending |
| AC-DEMO-031 | REQ-DEMO-031 | A unit reward is selected and a battle is won. | Confirm resolves and the next combat begins. | Card flies to Deck; total/remaining/bench accounting is correct; victory adds one Gold; preview and combat spawn match. | State/accounting/Gold regression passed; Play Mode animation/spawn replay pending |
| AC-DEMO-032 | REQ-DEMO-032 | Boss rewards or equipment inventory are visible. | HUD refreshes and inventory toggle is clicked. | Relics are horizontal; inventory is exactly one column of ten or two columns of ten, never 9+1, and slides fully off/on screen with 1.5x slots. | Ten-slot column geometry passed in Play Mode; 20-slot and slide branches pending |
| AC-DEMO-033 | REQ-DEMO-033 | Final life is lost or final boss is won. | Combat resolves and Retry is clicked. | Reward is skipped, shop stays folded, Deck works, and scene returns to initial run state. | Both terminal reward-skip branches passed automated regression; Retry replay pending |
| AC-DEMO-034 | REQ-DEMO-034 | A living unit has a target and emits an attack/ability event. | Combat presentation updates. | It faces the event target during priority and otherwise the current live target; invalid targets are ignored. | Live current-target facing dot 1.0; event priority and target-switch branches remain partially covered |
| AC-DEMO-035 | REQ-DEMO-035 | Equipment is offered, owned, equipped and used in combat. | Shop, drag/remover and combat trigger paths execute. | Catalog counts/prices, distinct duplicates, three-item cap, removal, temporary reset, permanent per-instance growth and all authored effects match the feature spec. | Compile verified; deterministic and Play Mode matrix pending |
| AC-TALISMAN-001-CATALOG | REQ-TALISMAN-001, REQ-TALISMAN-002 | A new run's relic data is loaded. | The Talisman catalog is inspected. | Exactly the 100 new entries exist, all Design and Runtime IDs are unique, and none of the eight retired Runtime IDs appears as a candidate. | Passed automated validation 2026-08-08 |
| AC-TALISMAN-002-PRICE | REQ-TALISMAN-003 | Every new Talisman has a rarity and price. | Data validation runs. | Common prices are 5-8, Rare prices are 10-13, and Legendary prices are 15-20 Gold. | Passed automated validation 2026-08-08 |
| AC-TALISMAN-003-VISUAL | REQ-TALISMAN-004 | Equipment and Talisman Relics are visible together. | Common, Rare, and Legendary examples are inspected. | Equipment borders are gold, Talisman borders are silver, and both backgrounds and names are white/blue/yellow for Common/Rare/Legendary. | Presentation model/style implementation verified; pointer visual replay pending |
| AC-TALISMAN-004-TOOLTIP | REQ-TALISMAN-005 | The player opens any relic tooltip. | Equipment or Talisman details are inspected. | Only name, rarity, and effect appear; category, price, Design ID, and Runtime ID do not. | Tooltip payload/style implementation verified; pointer visual replay pending |
| AC-TALISMAN-005-LOCALIZATION | REQ-TALISMAN-006 | The same relic is available in Korean and English. | Language changes and copy is compared. | Trigger, target, value, duration, and limit meanings match, with no truncation or exposed localization key. | All 100 KR/EN fields match design sources; layout replay pending |
| AC-TALISMAN-006-EFFECTS | REQ-TALISMAN-002 | A deterministic test state can reproduce every trigger. | Each of the 100 relic effects is triggered. | State changes and trigger limits match the catalog and obey combat/node reset rules. | Implemented; representative combat and run-layer deterministic validators pass; full 100-item balance replay pending |
| AC-DEMO-016-SLIME | REQ-DEMO-016 | The player finishes combat with active Slime synergy. | Fragment gain resolves. | Tier 2/4/6 grants 1/2/3 fragments plus the deployed Slimes' total stars above 2/4/6; every five fragments grants one random active, shop-eligible Slime that still has pool copies and is not excluded by a completed three-star; if no legal grant exists, fragments remain banked. | Compile verified; deterministic excess-star validator added, Unity execution pending |
| AC-DEMO-016-SYNERGY-CORRECTIONS | REQ-DEMO-016, REQ-DEMO-019 | Gobl, Fallen, or Vanguard is active. | Their combat trigger resolves. | Gobl activates at 3/5 and increases Physical Attack on kill; Fallen applies fully to bosses; Vanguard grants a timed eight-second shield and Physical Attack when it ends. | Compile verified; deterministic validator added, Unity execution pending |
| AC-TALISMAN-007-FORMATION | REQ-TALISMAN-002 | Formation talismans are owned and player units occupy the 8x4 deployment area. | Combat is constructed. | Frontline affects only row 1 farthest from the bench; Backline and Corner affect row 4 closest to the bench; Shieldwall affects every unit exactly once in each gap-separated horizontal segment of length at least three. | Compile verified; deterministic validator added, Unity execution pending |
| AC-TALISMAN-008-PRECISION | REQ-TALISMAN-002 | Precision Gear is owned and both teams can cast skills. | The first skill is cast. | Its Mana reduction can be consumed only by an allied caster. | Compile verified; deterministic validator added, Unity execution pending |
| AC-DEMO-035-NONSTACK | REQ-DEMO-035 | One of the authored defense-reduction equipment effects is triggered repeatedly before expiration. | The same effect is applied again. | Its duration refreshes without stacking; Wrathbound Aegis applies a three-second 50% Physical Defense reduction on each reflected true-damage event. | Compile verified; deterministic validator added, Unity execution pending |

## Combat Speed Acceptance

| Acceptance | Requirement | Given | When | Then | Status |
| --- | --- | --- | --- | --- | --- |
| AC-DEMO-010 | REQ-DEMO-010 | The demo HUD is visible. | The player presses `CombatSpeedButton` repeatedly. | The label and `Time.timeScale` cycle `x1 -> x2 -> x4 -> x1`; destroying the controller restores `1x`. | Cycle passed in Play Mode; teardown reset statically verified |

## Unified Unit Card Acceptance

| Acceptance | Requirement | Given | When | Then | Status |
| --- | --- | --- | --- | --- | --- |
| AC-DEMO-011-A | REQ-DEMO-011 | The preparation HUD is visible. | The player opens `DECK`. | Deck entries use the same 4:5 card as the shop and show `remaining/total` in a circular lower-right badge. | Compile verified; refreshed visual check pending |
| AC-DEMO-011-B | REQ-DEMO-011 | A combat unit reward is available. | The reward panel opens. | Every unit choice uses the shared card and its awarded copies appear in the lower-right badge. | Passed: 3 choices and badge values matched reward copy data |
| AC-DEMO-011-C | REQ-DEMO-011 | A removal or unit-selection candidate list is available. | The relevant node/event panel opens. | Every unit/curse candidate uses the shared card and any displayed count appears in the lower-right badge. | Removal passed: 10 candidates/cards; event branch statically checked through shared helper |
| AC-DEMO-011-D | REQ-DEMO-011 | The combat shop is open. | Five unit offers are displayed. | No remaining-copy or total-copy badge is shown on combat-shop cards. | Compile verified; Play Mode visual check pending |
| AC-DEMO-011-E | REQ-DEMO-011 | A Wanderer unit offer is available. | The Wanderer Shop opens. | The card badge shows only the copies added by purchasing that offer, not pool remaining/total values. | Compile verified; Play Mode visual check pending |

## Validation Evidence

- `Logs/validate-demo.log`: roster, deck split/distribution, shop odds, pool copies, map constraints, and 30 deterministic combats.
- `Logs/build-windows.log` and later `rebuild-*.log`: successful Windows development builds.
- Player runtime log: purchase changed gold `10 -> 9`, drag placement changed deployed `0 -> 1`, battle reward changed gold `9 -> 17`, and node advanced `1 -> 2` without exceptions.
- Runtime screenshots are written to `Application.persistentDataPath/validation-screenshot.png` in development builds.
- `Logs/unified-card-removal.png`: Wanderer unit and pool-removal surfaces using the shared cards with circular lower-right copy badges.

## Remaining Gaps

- Final production art and animation for the branching map and node screens.
- Final relic/equipment catalog and authored Chapter 1/2 encounter compositions.
- Relic/equipment inventory, drag attachment, item removers, and floor overflow.
- Remaining dynamic synergy effects and final VFX/animation for the 50 skill behaviors.
- Authored Chapter 1/2 enemy, Elite, boss, relic, and equipment content.

## FEAT-SHOP-001 Recruitment, Reinforcement, and Dynamic Shop Odds

Authority: confirmed user design dated 2026-08-09. Design source: `FeatureSpec_RecruitmentReinforcementDynamicShop_KR.md`. Review: `REVIEW-SHOP-001`.

| Feature | Requirement | Task | Planned Unity target | Acceptance | Status |
| --- | --- | --- | --- | --- | --- |
| `FEAT-SHOP-001` | `REQ-SHOP-001` runtime activation/copy state | `TASK-SHOP-001` | `UnitPoolState`, `DemoRunState` | `AC-SHOP-006-F`, `AC-SHOP-011-REINFORCE`, `AC-SHOP-014-REGRESSION` | Partially Covered: deterministic runner passed 2026-08-09; normal shop UI purchase changed Gold 10 -> 9 and owned 0 -> 1 in Play Mode; activation/reinforcement UI branches blocked |
| `FEAT-SHOP-001` | `REQ-SHOP-002` reinforcement reward | `TASK-SHOP-003` | `DemoRunState` reward generation/claim, shared reward card UI | `AC-SHOP-007-G`, `AC-SHOP-011-REINFORCE` | Partially Covered: deterministic accounting passed; Play Mode reward selection/Confirm/animation blocked |
| `FEAT-SHOP-001` | `REQ-SHOP-003` recruitment reward | `TASK-SHOP-004` | `DemoRunState`, `DemoHud` | `AC-SHOP-006-F` | Partially Covered: deterministic accounting passed; Play Mode recruitment session/card/Confirm blocked |
| `FEAT-SHOP-001` | `REQ-SHOP-004` next-shop reservation | `TASK-SHOP-005` | `DemoRunState`, `DemoHud`, shop purchase path | `AC-SHOP-008-H`, `AC-SHOP-012-RESERVATION` | Partially Covered: reservation visual-tree hook and deterministic lifetime passed; actual reservation display/purchase/reroll/battle-start expiry blocked |
| `FEAT-SHOP-001` | `REQ-SHOP-005` dynamic 4/5-cost probability | `TASK-SHOP-002`, `TASK-SHOP-007` | `ShopOddsTable`, `ShopBalanceConfig` | `AC-SHOP-001-A`, `002-B`, `003-C`, `009-I`, `010-J`, `013-LEVEL-GATE` | Implemented with fractional precision; deterministic runner passed 2026-08-09 |
| `FEAT-SHOP-001` | `REQ-SHOP-006` low-cost redistribution | `TASK-SHOP-002`, `TASK-SHOP-007` | `ShopOddsTable.CalculateDistribution()` | `AC-SHOP-004-D`, `010-J`, `013-LEVEL-GATE` | Implemented; deterministic runner passed 2026-08-09 |
| `FEAT-SHOP-001` | `REQ-SHOP-007` copy-weighted unit roll and regressions | `TASK-SHOP-001`, `TASK-SHOP-002`, `TASK-SHOP-008` | `UnitPoolState`, `DemoRunState.RollOffer()` | `AC-SHOP-005-E`, `014-REGRESSION` | Partially Covered: deterministic weighting/regressions passed; normal purchase HUD path passed in Play Mode; sell/combine/three-star/reroll UI regressions blocked |
| `FEAT-SHOP-001` | `REQ-SHOP-008` queries and actual-odds UI | `TASK-SHOP-006` | `DemoRunState` query API, `DemoHud.ShopOddsRow` | all odds ACs plus Play Mode presentation | Partially Covered: query calculations passed deterministically; live `ShopOddsRow` text/value comparison blocked |

Validation status for `AC-SHOP-*`: Unity executed `DemoValidationRunner.ValidateDynamicShopAndGrowth()` on 2026-08-09; deterministic A-J, recruitment/reinforcement and re-recruitment accounting, reservation lifetime, level-gate, and pool return/three-star assertions passed. Unity compilation completed with zero errors. In Play Mode, an enabled normal `shop-unit-card` was submitted through the real HUD event route using a UI Toolkit `NavigationSubmitEvent`; Gold changed `10 -> 9` and owned units changed `0 -> 1`, so only the normal purchase branch of `AC-SHOP-014-REGRESSION` is Play Mode Passed. Physical mouse input was not tested. Reinforcement/recruitment selection and animation, reservation display/purchase/reroll/battle-start expiry, actual odds text, and sell/combine/three-star/reroll UI branches remain Partially Covered or Blocked.

Operational note: no ProjectState, Production State Graph, Project Dashboard, Studio Playbook, or existing review/governance artifact is present in this workspace. Therefore the readable source documents and this matrix are synchronized, and no unavailable graph node or implementation status was fabricated.

## FEAT-ENCOUNTER-001 Data-Driven Normal, Elite, and Boss Encounters

| Requirement | Task | Unity targets | Acceptance | Validation |
| --- | --- | --- | --- | --- |
| `REQ-ENCOUNTER-001` complete formation | `TASK-ENCOUNTER-001` | Encounter SO/spawn data | `AC-ENCOUNTER-004-SPAWN` | Play Mode Passed |
| `REQ-ENCOUNTER-002` A1-D8 mapping/uniqueness | `TASK-ENCOUNTER-002` | coordinate utility, validator, Inspector | `AC-ENCOUNTER-002-COORD` | Automated + Play Mode Passed |
| `REQ-ENCOUNTER-003` Kind/Stage/Boss Pool lookup | `TASK-ENCOUNTER-003` | stage utility, Pool SO, selector | `AC-ENCOUNTER-001-STAGE`, `003-POOL` | Normal/Elite Chapter 1/2 x Node 1-15 and Boss Node 16 Passed |
| `REQ-ENCOUNTER-004` all combat kinds use authored source | `TASK-ENCOUNTER-004` | controller, board, auto combat, simulation | `AC-ENCOUNTER-004-SPAWN`, `007-ELITE-BOSS` | Play Mode + regressions Passed |
| `REQ-ENCOUNTER-005` visual authoring | `TASK-ENCOUNTER-005` | custom Inspectors | `AC-ENCOUNTER-005-EDITOR` | Compile/Inspection; click replay pending |
| `REQ-ENCOUNTER-006` safety/Duplicate | `TASK-ENCOUNTER-006` | validators, runner, sample assets | `AC-ENCOUNTER-006-DUPLICATE` | AssetDatabase Duplicate Passed |

Evidence: `DEMO_VALIDATION_OK` and `ENCOUNTER_RUNTIME_OK asset=Chapter1_Stage1_Encounter02 enemies=3 chapter=1 node=1 stage=Stage1`, 2026-08-09.

Elite/Boss evidence: `ELITE_RUNTIME_OK asset=Chapter1_Stage3_EliteEncounter02 enemies=6 node=7`; `BOSS_RUNTIME_OK asset=Chapter1_BossEncounter02 enemies=8 node=16`, 2026-08-09.

Current build evidence: Windows x64 development player, `Builds/Vassalia/Vassalia.exe`, 2026-08-10. The post-rename namespace, serialized type identifiers, product name, and build output compiled with zero errors; the player completed an eight-second startup smoke test without logged runtime exceptions. The 2026-08-09 pre-rename build remains historical evidence only.

Elite/Boss extension build evidence: `ELITE_BOSS_BUILD_OK`, size 210,388,416 bytes, 486 existing/package warnings, zero build errors, 2026-08-09.

## 50-Unit Skill Spec v2 Integration

Authority: `GashaGame_50Units_Complete_SkillSpec_v2.xlsx`; readable contract: `FeatureSpec_50UnitSkillSpecV2_EN.md`.

| Feature | Requirements | Tasks | Unity targets | Acceptance | Status |
| --- | --- | --- | --- | --- | --- |
| `FEAT-UNIT-SKILL-V2-001` | `REQ-DEMO-034`, `REQ-DEMO-028`, `REQ-UNITV2-001`-`007` | `TASK-DEMO-034-IMPL`, `TASK-DEMO-028-STATUSVFX` | `DemoContentSeeds`, `CombatSkillCatalog`, `CombatSimulation`, `AutoCombatController`, `CombatPrimitiveVfx`, `UnitView` | `AC-UNITV2-001-CATALOG` through `AC-UNITV2-007-COMPILE-RUNTIME` | Implemented; exact 50-row comparison, bespoke-rule matrix, compile evidence, and Play Mode status-VFX lifecycle validation pending |
# Unified Combat Rewards

| Feature | Requirement | Runtime owner | UI owner | Validation |
|---|---|---|---|---|
| FEAT-REWARD-001 | REQ-REWARD-001..010 | `DemoRunState.CombatRewards`, `RewardBalanceData`, `UnitPoolState` | `DemoHud.RefreshRewardPanel` | `DemoValidationRunner.ValidateUnifiedCombatRewards` |
| FEAT-REWARD-001 | REQ-REWARD-011 | `DemoRelicCatalog`, existing shop/combat calculation hooks | relic cards/tooltips | R1..R12 deterministic checks |
| FEAT-REWARD-001 | REQ-REWARD-012 | `CombatReward`, reservation visits, last reinforcement, Royal Crest tag | staged reward gating | terminal flow regression |
