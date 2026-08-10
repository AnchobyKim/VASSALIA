# Equipment Relic Design

Status: Implemented / Balance subject to iteration  
Requirement: `REQ-DEMO-035`  
Catalog baseline: 2026-08-08  
Implementation source: `Assets/_Project/Scripts/Run/DemoNodeContent.cs`

## 1. Purpose and ID Convention

This document is the English design source for the names, prices, stats, effects, and identifiers of all 47 Equipment Relics currently registered in the game. It is semantically paired with `EquipmentRelicDesign_KR.md`.

- A `Design ID` is the stable identifier used in design documents, balance sheets, and QA checklists.
- A `Runtime ID` is the lowercase identifier used by code, save data, and localization. Do not change it merely because the display name changes.
- Design IDs use `EQ-{rarity}-{number}`.
- Rarity codes are Common `C`, Rare `R`, and Legendary `L`.
- Numbers contain three digits and are unique within each rarity. Retired IDs are not reassigned.
- The eleven Common items added on 2026-08-08 use `EQ-C-010` through `EQ-C-020`.

## 2. Shared Rules

- Equipment Relics can appear beside Talisman Relics in both the Combat Shop and Wanderer Shop.
- Prices are 3–5 Gold for Common, 5–10 Gold for Rare, and 10–15 Gold for Legendary equipment.
- Duplicate equipment may be acquired and equipped. Every copy is a separate item instance.
- A unit can equip up to three Equipment Relics.
- Inventory equipment supports both click-hold and drag placement. A click keeps the item on the pointer until the next left-click; a drag keeps it attached until release. Both attach only to an allied unit with an open equipment slot and otherwise return to inventory.
- Equipped items use small icons below the unit's Mana bar; right-clicking an icon opens the equipment tooltip.
- Using an Item Remover on a unit returns all of that unit's equipment to the inventory without merging or replacing item instances.
- Flat stats apply only to the equipped unit.
- Unless explicitly stated otherwise, combat-only stat gains and stacks reset when combat ends.
- Kill growth on Ever-Hungry Blade and Everburning Tome is permanently stored on that exact item instance.
- True Damage is not reduced by Physical Defense or Magic Defense.
- When the same source reapplies a timed Defense or Healing Received reduction, its duration refreshes instead of being added to the remaining duration. Values stack only when explicitly stated or produced by separate item copies under the combat rules.
- Percentage Max Health bonuses are applied once after all flat Health bonuses are added. The resulting bonus Health does not recursively increase itself.
- Equipment Relic icons use a gold border, distinct from the silver border used by Talisman Relics.
- Both icon background and relic-name color communicate rarity: white for Common, blue for Rare, and yellow for Legendary.
- A relic tooltip displays only name, rarity, and effect. The catalog's `Stats` and `Effect` fields are combined within the tooltip's single `Effect` area; Equipment category and price are omitted.

### 2.1 Effect-Writing Standard

- Write effects in this order whenever applicable: `equipped unit → trigger → recipient → value → duration → stacking/cooldown rule`.
- Never use the ambiguous word `Attack` for a stat. Use `Physical Attack` or `Magic Attack`.
- Identify the delivery source as `Basic Attack` or `Skill`, and the damage type as `Physical Damage`, `Magic Damage`, or `True Damage`.
- `For the rest of combat` means the value is removed before the next combat.
- `Permanently` means the value remains on that exact item instance after combat.

### 2.2 Shared Terms

| Term | Definition |
| --- | --- |
| Equipped unit | The unit currently carrying that item instance. |
| Basic Attack | The unit's standard attack performed according to its attack interval. |
| Skill | The unit's unique ability cast when its Mana reaches the required maximum. |
| True Damage | Damage that is not reduced by Physical Defense or Magic Defense. |
| Critical Strike | Damage multiplied by the critical multiplier after a successful Critical Chance roll. Skill damage requires an explicit effect before it can critically strike. |
| Shield | Temporary protection that absorbs damage before Health. |
| Healing Received reduction | Reduces all Health restoration received by the affected unit by the listed percentage. |
| Defense reduction | Reduces the affected unit's corresponding effective Defense by the listed percentage. |
| Stealth | Prevents normal enemy target selection for its duration. |
| Execute | Immediately kills the target regardless of its remaining Health. |
| Tile | Chebyshev distance: horizontal, vertical, and diagonal adjacency each count as one tile. |

## 3. Stat Display Order

Stats are displayed in this order:

`Health / Starting Mana / Physical Attack / Magic Attack / Physical Defense / Magic Defense / Critical Chance / Attack Speed`

Stats omitted from a row are zero. Critical Chance and Attack Speed are percentages.

## 4. Common Equipment Relics — 20

Common equipment grants only flat stats and has no triggered effect.

| Design ID | Runtime ID | Name | Price | Stats | Effect | Note |
| --- | --- | --- | ---: | --- | --- | --- |
| EQ-C-001 | `vitality_belt` | Vitality Belt | 3 | Health +250 | None | Original Common item |
| EQ-C-002 | `duelist_blade` | Duelist Blade | 4 | Physical Attack +20, Critical Chance +10% | None | Original Common item |
| EQ-C-003 | `apprentice_orb` | Apprentice Orb | 4 | Starting Mana +10, Magic Attack +20 | None | Original Common item |
| EQ-C-004 | `falcon_gloves` | Falcon Gloves | 4 | Critical Chance +15%, Attack Speed +10% | None | Original Common item |
| EQ-C-005 | `windup_axe` | Gale-Wound Axe | 5 | Physical Attack +10, Attack Speed +30% | None | Original Common item |
| EQ-C-006 | `plate_vest` | Plate Vest | 4 | Health +100, Physical Defense +20 | None | Original Common item |
| EQ-C-007 | `warded_cloak` | Warded Cloak | 4 | Health +100, Magic Defense +20 | None | Original Common item |
| EQ-C-008 | `ember_focus` | Ember Focus | 4 | Magic Attack +20, Attack Speed +10% | None | Original Common item |
| EQ-C-009 | `keen_lens` | Keen Lens | 3 | Critical Chance +30% | None | Original Common item |
| EQ-C-010 | `giants_greatsword` | Giant's Greatsword | 5 | Physical Attack +35 | None | Added 2026-08-08 |
| EQ-C-011 | `crystal_staff` | Crystal Staff | 5 | Magic Attack +35 | None | Added 2026-08-08 |
| EQ-C-012 | `overflowing_mana_stone` | Overflowing Mana Stone | 5 | Starting Mana +25 | None | Added 2026-08-08 |
| EQ-C-013 | `twin_guard_emblem` | Twin-Guard Emblem | 3 | Physical Defense +15, Magic Defense +15 | None | Added 2026-08-08 |
| EQ-C-014 | `vanguard_helm` | Vanguard Helm | 4 | Health +150, Starting Mana +10 | None | Added 2026-08-08 |
| EQ-C-015 | `twin_pole_runeblade` | Twin-Pole Runeblade | 4 | Physical Attack +15, Magic Attack +15 | None | Added 2026-08-08 |
| EQ-C-016 | `berserker_gauntlet` | Berserker Gauntlet | 4 | Physical Attack +15, Attack Speed +15% | None | Added 2026-08-08 |
| EQ-C-017 | `oracles_ring` | Oracle's Ring | 4 | Magic Attack +15, Critical Chance +15% | None | Added 2026-08-08 |
| EQ-C-018 | `knight_order_insignia` | Knight Order Insignia | 5 | Health +100, Physical Attack +10, Physical Defense +15 | None | Added 2026-08-08 |
| EQ-C-019 | `sages_insignia` | Sage's Insignia | 5 | Health +100, Magic Attack +10, Magic Defense +15 | None | Added 2026-08-08 |
| EQ-C-020 | `prism_barrier` | Prism Barrier | 5 | Starting Mana +10, Physical Defense +15, Magic Defense +15 | None | Added 2026-08-08 |

## 5. Rare Equipment Relics — 13

| Design ID | Runtime ID | Name | Price | Stats | Effect |
| --- | --- | --- | ---: | --- | --- |
| EQ-R-001 | `second_wind_heart` | Second-Wind Heart | 7 | Health +400 | Every 1 second, the equipped unit restores 3% of its missing Health. |
| EQ-R-002 | `giants_core` | Giant's Core | 9 | Health +600 | After all flat Health bonuses are added, the equipped unit gains 15% Max Health. This percentage bonus is calculated only once. |
| EQ-R-003 | `mana_spring` | Mana Spring | 7 | Starting Mana +30 | Every 1 second, the equipped unit gains 2 Mana. |
| EQ-R-004 | `echoing_codex` | Echoing Codex | 8 | Starting Mana +10, Magic Attack +30 | The equipped unit gains 5 additional Mana from each Basic Attack. |
| EQ-R-005 | `executioners_cleaver` | Executioner's Cleaver | 9 | Physical Attack +50 | Whenever the equipped unit kills an enemy, it gains 10 Physical Attack for the rest of combat. |
| EQ-R-006 | `bloodscript_edge` | Bloodscript Edge | 9 | Physical Attack +30, Critical Chance +30% | The equipped unit's Skill damage can critically strike. |
| EQ-R-007 | `surge_staff` | Surge Staff | 8 | Magic Attack +50, Attack Speed +10% | When the equipped unit casts a Skill, it gains 20% Attack Speed for 3 seconds. |
| EQ-R-008 | `starscript_grimoire` | Starscript Grimoire | 9 | Magic Attack +30, Critical Chance +30% | The equipped unit's Skill damage can critically strike. |
| EQ-R-009 | `adaptive_bulwark` | Adaptive Bulwark | 8 | Physical Defense +30, Magic Defense +30 | Whenever the equipped unit is hit by a Basic Attack, it gains 2 Physical Defense and 2 Magic Defense for the rest of combat, stacking up to 25 times per item copy. |
| EQ-R-010 | `thornplate` | Thornplate | 8 | Health +100, Physical Defense +50 | When the equipped unit is hit by a Basic Attack, it deals 50 True Damage to the attacker. Cooldown: 0.5 seconds. |
| EQ-R-011 | `nullwave_mantle` | Nullwave Mantle | 8 | Starting Mana +10, Magic Defense +50 | When the equipped unit takes Skill damage, all enemies within 2 tiles of it lose 20% Magic Defense for 3 seconds. This effect does not stack; applying it again refreshes its duration. |
| EQ-R-012 | `plague_quiver` | Plague Quiver | 7 | Attack Speed +30% | When the equipped unit deals damage with a Basic Attack or Skill, the target receives 50% less healing for 3 seconds. |
| EQ-R-013 | `sunder_scope` | Sunder Scope | 9 | Critical Chance +20%, Attack Speed +15% | When the equipped unit deals Physical Damage with a Basic Attack or Skill, the target loses 30% Physical Defense for 3 seconds. This effect does not stack; applying it again refreshes its duration. |

## 6. Legendary Equipment Relics — 14

| Design ID | Runtime ID | Name | Price | Stats | Effect |
| --- | --- | --- | ---: | --- | --- |
| EQ-L-001 | `wrathbound_aegis` | Wrathbound Aegis | 14 | Health +600, Physical Defense +30, Magic Defense +30 | When the equipped unit is hit by a Basic Attack, it deals 100 True Damage to the attacker. Whenever it reflects this True Damage, the attacker's Physical Defense is reduced by 50% for 3 seconds. This effect does not stack; applying it again refreshes its duration. Cooldown: 0.5 seconds. |
| EQ-L-002 | `blight_colossus_heart` | Blight Colossus Heart | 14 | Health +800, Starting Mana +10, Physical Defense +10, Magic Defense +10 | After all flat Health bonuses are added, the equipped unit gains 20% Max Health. Every 0.5 seconds, all enemies within 2 tiles of it receive 50% less healing for 1 second. |
| EQ-L-003 | `archmages_reliquary` | Archmage's Reliquary | 14 | Starting Mana +50, Magic Attack +30 | Whenever the equipped unit casts a Skill, it gains 10 Magic Attack for the rest of combat and restores 10 Mana after the cast. |
| EQ-L-004 | `everhungry_blade` | Ever-Hungry Blade | 15 | Physical Attack +70, Critical Chance +50% | The equipped unit's Skill damage can critically strike. Whenever it kills an enemy, this item instance permanently gains 1 Physical Attack. The tooltip displays its current permanent bonus. |
| EQ-L-005 | `predators_hour` | Predator's Hour | 13 | Physical Attack +50, Critical Chance +10%, Attack Speed +30% | When the equipped unit kills an enemy, it gains 10 Physical Attack, 25% Attack Speed, and 50% Movement Speed for 5 seconds. |
| EQ-L-006 | `everburning_tome` | Everburning Tome | 15 | Magic Attack +70, Critical Chance +50% | The equipped unit's Skill damage can critically strike. Whenever it kills an enemy, this item instance permanently gains 1 Magic Attack. The tooltip displays its current permanent bonus. |
| EQ-L-007 | `kings_guard` | King's Guard | 13 | Health +150, Physical Defense +60 | The equipped unit takes 10% less damage from Basic Attacks. An enemy that hits it with a Basic Attack loses 40% Physical Defense for 3 seconds. The defense reduction does not stack; applying it again refreshes its duration. |
| EQ-L-008 | `vanishing_fortress` | Vanishing Fortress | 15 | Starting Mana +10, Physical Defense +80, Critical Chance +10% | Once per combat, when the equipped unit's Health first falls to 50% of Max Health or lower, it gains a Shield equal to 25% of Max Health and Stealth for 3 seconds. |
| EQ-L-009 | `spellbreak_bastion` | Spellbreak Bastion | 13 | Health +150, Magic Defense +60 | The equipped unit takes 5% less Skill damage. An enemy that deals Skill damage to it loses 40% Magic Defense for 3 seconds. The defense reduction does not stack; applying it again refreshes its duration. |
| EQ-L-010 | `hourglass_ward` | Hourglass Ward | 14 | Starting Mana +10, Magic Defense +80, Critical Chance +10% | Whenever the equipped unit casts a Skill, it gains a Shield equal to 10% of Max Health. The Shield expires 2 seconds after it is created, regardless of its remaining amount. |
| EQ-L-011 | `limitless_repeater` | Limitless Repeater | 14 | Physical Attack +30, Critical Chance +25%, Attack Speed +30% | Whenever the equipped unit makes a Basic Attack, it gains 8% Attack Speed for the rest of combat. This effect has no stack limit. |
| EQ-L-012 | `voidbrand_scepter` | Voidbrand Scepter | 14 | Starting Mana +10, Magic Attack +40, Critical Chance +10%, Attack Speed +25% | When the equipped unit deals Magic Damage with a Basic Attack or Skill, the target loses 50% Magic Defense for 3 seconds. This effect does not stack; applying it again refreshes its duration. |
| EQ-L-013 | `horizon_hunter` | Horizon Hunter | 12 | Attack Speed +70% | Whenever the equipped unit kills an enemy, it gains 1 Attack Range for the rest of combat. |
| EQ-L-014 | `last_judgment` | Last Judgment | 15 | Health +100, Starting Mana +20, Physical Attack +35, Magic Attack +35, Physical Defense +25, Magic Defense +25, Critical Chance +25%, Attack Speed +30% | When the equipped unit damages an enemy at or below 10% of Max Health, it immediately executes that enemy. |

## 7. Acquisition and Ownership Data

| Data | Type | Rule |
| --- | --- | --- |
| Equipment definition | Authored Data | Contains the Design ID, Runtime ID, display name, rarity, price, flat stats, and effect kind. |
| Equipment instance | Runtime and Save Data | Has a unique instance ID even when two copies share a definition. Stores its equipped unit and permanent growth. |
| In-combat equipment state | Runtime Data | Stores trigger cooldowns, temporary stacks, durations, and once-per-combat flags. It is discarded when combat ends. |
| Shop candidate | Generated Data | Drawn from Talisman and Equipment Relics at the selected rarity. Equipment remains eligible when another copy is already owned. |

## 8. Implementation and Validation Links

| Field | Link |
| --- | --- |
| Feature | Equipment Relic Overhaul |
| Requirement | `REQ-DEMO-035` |
| Task | `TASK-DEMO-035` |
| Acceptance | `AC-DEMO-035-CATALOG`, `AC-DEMO-035-SHOP`, `AC-DEMO-035-EQUIP`, `AC-DEMO-035-COMBAT` |
| Catalog | `DemoRelicCatalog` |
| Item instances | `EquipmentInstance` |
| Combat resolution | `CombatSimulation` |
| Localization and tooltips | `DemoLocalization` |

## 9. Balance and QA Checklist

- All 47 Design IDs and all 47 Runtime IDs must be unique and map one-to-one across the Korean document, English document, and runtime catalog.
- The catalog must contain 20 Common, 13 Rare, and 14 Legendary items.
- Every price must remain inside its rarity range.
- `EQ-C-010` through `EQ-C-020` must grant only the listed flat stats and no triggered effect.
- Duplicate Runtime IDs in the inventory must still have separate slots and instance IDs.
- A fourth item must be rejected when dropped onto a unit already carrying three items.
- An Item Remover must return every equipped item, including three-item loadouts, without losing instance data.
- All temporary stacks except authored permanent-growth effects must be absent in the next combat.
- Permanent growth must remain on the exact copy that earned it and must not be shared with another copy of the same equipment.
- Korean and English tooltips must preserve the same trigger, recipient, value, duration, stack limit, and reset behavior.
