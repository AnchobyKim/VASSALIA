# VASSALIA Demo Implementation Plan

## 1. Goal and Scope

This document maps the current GDD to an implementable Unity demo, including feature scope, technical boundaries, milestones, and acceptance criteria.

### 1.1 Demo Completion

- Start a run with one playable character.
- Use the finalized 30-unit Starting Deck and 20-unit Extra Deck.
- Play through Chapters 1 and 2.
- Defeating the Chapter 2 boss completes the demo.
- Support Korean and English, with runtime language switching.
- Connect shops, pool building, positioning, combining, equipment, synergies, automatic combat, rewards, nodes, events, Curse Units, and lives into one run.

### 1.2 Excluded from the Demo

- Chapter 3
- Additional player characters
- Gacha and pre-run Extra Deck construction
- Online or competitive play
- Curse Relics
- Mid-run save and resume in the first demo milestone

The selected language is persisted locally. Run persistence remains a later feature.

## 2. Current Project Audit

- The project is close to a clean URP sample.
- No gameplay runtime, game data architecture, gameplay prefabs, or production UI exists yet.
- Input System is installed.
- Unity Localization is not installed.
- `ProjectSettings/ProjectVersion.txt` is missing, so the exact editor version must be recovered and pinned first.
- Only `SampleScene` is currently included in Build Settings.

The implementation should prioritize explicit data boundaries and a testable combat simulation instead of compatibility with nonexistent gameplay architecture.

## 3. Requirements

| ID | Feature | Requirement |
| --- | --- | --- |
| REQ-DEMO-001 | Demo run | Progress from character selection through the Chapter 2 boss in one run. |
| REQ-DEMO-002 | Content scope | Register 50 units and separate the 30 Starting and 20 Extra units. |
| REQ-DEMO-003 | Node map | Place a boss at node 16 of each chapter and apply current generation rules. |
| REQ-DEMO-004 | Preparation | Support shops, bench, 8x4 player deployment, combining, selling, equipment, and synergies. |
| REQ-DEMO-005 | Auto combat | Reproduce current targeting, movement reservations, abilities, status effects, and stalemate rules. |
| REQ-DEMO-006 | Economy | Maintain gold, interest, level, rerolls, lock, rewards, and pool copies. |
| REQ-DEMO-007 | Node content | Connect normal, Elite, Boss, Shop, Regroup, and five Event nodes. |
| REQ-DEMO-008 | Curse Units | Implement seven Curse Units and left-to-right reroll resolution. |
| REQ-DEMO-009 | Relics | Support Talisman, Equipment, and Boss Relics with no Curse Relic type. The prototype identifier `NonEquipment` maps to Talisman. |
| REQ-LOC-001 | Locales | Provide `ko` and `en`. |
| REQ-LOC-002 | String ownership | Do not hardcode production player-facing text in code or prefabs. |
| REQ-LOC-003 | Runtime switch | Changing Locale refreshes the currently visible UI. |
| REQ-LOC-004 | Formatting | Use Smart Strings or arguments for gold, odds, counts, time, and remaining copies. |

## 4. Technical Design

### 4.1 Scenes

| Scene | Responsibility |
| --- | --- |
| `Bootstrap` | Create services, initialize Locale, validate data, and enter the first screen |
| `MainMenu` | Language settings, new game, and character selection |
| `Run` | Switch between map, preparation, combat, rewards, events, and run-result states |

The `Run` scene remains loaded across nodes. A screen state machine controls presentation while a separate `RunState` owns persistent run data.

### 4.2 Run Flow

```text
CharacterSelect
-> ChapterMap
-> NodeEnter
-> Preparation/Shop
-> Combat
-> Reward
-> ChapterMap
-> ChapterBoss
-> NextChapter or DemoClear
```

Events, the Wanderer Shop, and Regroup branch from `NodeEnter` to dedicated screens and then return to the map.

### 4.3 Module Boundaries

| Module | Responsibility |
| --- | --- |
| `Run` | Chapter, node, lives, gold, level, inventory, and progression state |
| `Content` | Unit, skill, synergy, relic, curse, enemy, and event definitions |
| `Pool` | Active units, total/remaining copies, three-star disabling, removals |
| `Shop` | Cost rolls, weighted selection, rerolls, lock, purchases, curse triggers |
| `Formation` | Board and bench occupancy, placement limits, swaps, combinations |
| `Combat` | Pure combat state, ticks, targeting, reservations, damage, and abilities |
| `Synergy` | Unique-ID counting, tier resolution, combat-start snapshot |
| `Relic` | Talisman, Equipment, and Boss Relic ownership and hooks |
| `Map` | Chapter generation, connections, and node conversion |
| `Reward` | Gold, three-choice unit rewards, and relic rewards |
| `Localization` | Locales, String Tables, arguments, and font policy |
| `Presentation` | Board, units, UI, animation, effects, and audio |

Implement combat rules as ordinary C# models where practical. Unity objects handle input and presentation and subscribe to simulation results.

### 4.4 Data Assets

- `CharacterDefinition`: character, starting relic, Starting/Extra unit IDs
- `UnitDefinition`: ID, cost, tags, one-star stats, profile, skill ID
- `SkillDefinition`: targeting, anticipation, area, scaling, effect list
- `SynergyDefinition`: tag, thresholds, effect list
- `RelicDefinition`: ID, rarity, equipment flag, price, hooks, effects
- `CurseUnitDefinition`: cost, purchasability, reroll effect
- `EnemyEncounterDefinition`: formation, stars, equipment, synergies, patterns
- `EventDefinition`: localized text keys, choices, conditions, results
- `ChapterDefinition`: node rules, encounters, rewards, boss

Definitions store Localization Table references or keys instead of display strings.

## 5. Localization

Install a verified Unity Localization package version compatible with the pinned editor version.

### 5.1 Tables

| Table | Content |
| --- | --- |
| `UI` | Buttons, tabs, shops, deck, formation, rewards, settings |
| `Units` | Unit names and role descriptions |
| `Skills` | Ability names and descriptions |
| `Synergies` | Lineage and Job names and tier descriptions |
| `Relics` | Relic names and effects |
| `Curses` | Curse Unit names, warnings, and effects |
| `Events` | Titles, body text, choices, and outcomes |
| `Enemies` | Enemy names, patterns, and boss descriptions |
| `Tutorial` | Tutorial text |
| `System` | Errors, warnings, confirmations, and run results |

Use `category.object_id.field` keys.

```text
unit.char_001.name
skill.skill_char_001.name
synergy.lineage_demon.tier_2.description
system.board_full
event.magic_troupe.choice_join
```

### 5.2 Presentation Rules

- TextMeshPro font assets must cover required Korean and Latin glyphs.
- Review Korean word wrapping and grammar in complete sentences.
- Define stable widths, wrapping, and line limits for longer English text.
- Pass prices, damage, time, odds, and copy counts as format arguments.
- Do not construct localized sentences by concatenating fragments.
- Localize system messages such as `Bench is full!` and `Battlefield is full!`.
- On first launch, select Korean for a Korean system Locale and English otherwise. Later launches use the last selected Locale.

## 6. Milestones

### M0. Foundation

- Recover and pin the Unity editor version
- Install Localization and create `ko`/`en` Locales
- Establish folders, namespaces, scenes, service entry points, validation, and tests

### M1. Content Data

- Create data for 50 units, 50 abilities, and 20 synergies
- Create Starting and Extra Deck assets
- Apply current stat conversions
- Register Korean and English names and descriptions

### M2. Pool, Shop, and Preparation

- Pool copies and weighted selection
- Level odds, purchases, sales, rerolls, lock, and interest
- Nine-slot bench and 8x4 deployment with click and drag input
- Combining, three-star disabling, Deck UI, and synergy preview

### M3. Combat Core

- Deterministic combat ticks and ID ordering
- Chebyshev range, A*, eight-direction movement, and reservations
- Basic attacks, projectiles, Mana, and ability anticipation
- Damage, healing, shields, statuses, and forced movement
- Combat reset, end resolution, and ten-second stalemate detection

### M4. Relics and Curses

- Shared effect interface for all three relic categories
- Three equipment slots, 20-slot inventory, Item Removers, and floor waiting
- Seven Curse Units, warning UI, and left-to-right resolution
- Data validation that rejects any Curse Relic type

### M5. Run and Chapter 1

- Node generation and route selection
- All six node types and five events
- Chapter 1 encounters, Elite encounters, boss, and rewards
- Defeat rewards, lives, and Game Over

### M6. Chapter 2

- Chapter 2 encounters, Elites, and boss
- Chapter-specific relic odds and gold rewards
- Chapter transition and Demo Clear after the Chapter 2 boss
- First economy and difficulty tuning pass

### M7. Integration and QA

- Full Korean and English UI review
- Data tests for decks, synergies, and shop odds
- At least 30 automated run simulations for stalls and exceptions
- Input validation for purchasing, positioning, rerolling, combat, rewards, and Locale switching
- Demo build and play-log collection

## 7. Acceptance Criteria

| ID | Given | When | Then |
| --- | --- | --- | --- |
| AC-DEMO-001 | A new run | The character is selected | Only 30 Starting units are active; 20 Extra units are inactive. |
| AC-DEMO-002 | An Extra unit reward | The player selects it | Copies enter the pool; no owned unit is granted. |
| AC-DEMO-003 | Chapter 1 boss victory | Rewards finish | Chapter 2 begins without losing run state. |
| AC-DEMO-004 | Chapter 2 boss victory | Rewards finish | Demo Clear is displayed. |
| AC-DEMO-005 | Third defeat | Defeat rewards finish | The run ends with Game Over. |
| AC-LOC-001 | Korean Locale | Every demo screen is visited | No missing key or temporary English production string appears. |
| AC-LOC-002 | English Locale | Every demo screen is visited | No hardcoded Korean appears and no text is clipped. |
| AC-LOC-003 | An active run | Locale changes | Current and subsequently created UI updates immediately. |
| AC-CONTENT-001 | Starting Deck data | Validation runs | It has 30 unique IDs and cost counts `8/8/4/6/4`. |
| AC-CONTENT-002 | Extra Deck data | Validation runs | It has 20 unique IDs, counts `3/2/7/5/3`, and no overlap. |
| AC-CONTENT-003 | Relic data | Validation runs | There are zero Curse Relics. |

## 8. Content Needed Before Milestones

- Before M4: Boss Relic catalog and values. The 100 Talismans and 47 Equipment Relics are defined in their detailed design documents.
- Before M5: Chapter 1 normal, Elite, and Boss encounter lists
- Before M6: Chapter 2 normal, Elite, and Boss encounter lists
- Before M5: Wanderer Shop relic rarity odds. Talisman and Equipment prices are set within confirmed ranges and remain subject to final playtest tuning.
- Before M3: Bleed, Poison, and Burn damage types plus remaining status edge cases
- Before final QA: Korean and English text for every player-facing key

## 9. Implementation Principles

- Separate game rules from presentation.
- Route every random choice through a run seed and dedicated RNG.
- Treat content IDs as stable identifiers for saves and localization keys.
- Never hardcode player-facing production strings.
- Block missing data, duplicate IDs, invalid thresholds, and missing localization keys through editor validation.
- Keep prototype effects explicitly marked instead of allowing them to silently become final rules.
