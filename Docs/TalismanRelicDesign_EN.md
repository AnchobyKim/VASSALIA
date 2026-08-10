# Talisman Relic Design

Status: User confirmed / Planned for implementation / Numerical balance subject to playtesting  
Baseline: 2026-08-08  
Feature: `FEAT-TALISMAN-001`  
Requirements: `REQ-TALISMAN-001` through `REQ-TALISMAN-006`

## 1. Purpose and ID Rules

This document is the English design source for the 100 Talisman Relics. It is semantically paired with `TalismanRelicDesign_KR.md`.

- `Design ID` is the stable identifier used by design, balance sheets, and QA. It uses `TA-001` through `TA-100` and does not change when rarity changes.
- `Runtime ID` is the lowercase identifier used by code, save data, and localization. It does not change when the display name changes.
- Retired IDs are never reassigned.
- Remove the eight former Talismans `kids_meal`, `stamp_card`, `lost_and_found`, `regular_coupon_book`, `elite_business_card`, `pity_receipt`, `sealed_treasure_chest`, and `black_friday_flyer` from the catalog.
- Price ranges are 5-8 Gold for Common, 10-13 Gold for Rare, and 15-20 Gold for Legendary.

## 2. Presentation and Shared Rules

- Equipment Relic icons use a gold border. Talisman Relic icons use a silver border.
- Both the icon background and relic-name color communicate rarity: white for Common, blue for Rare, and yellow for Legendary.
- A relic tooltip displays only `Name`, `Rarity`, and `Effect`. It does not display category, price, Design ID, or Runtime ID.
- A Talisman becomes active immediately when acquired and uses no unit equipment slot.
- The same Talisman cannot be acquired twice in one run.
- `Once per node`, `once per combat`, and `once per chapter` counters reset at the beginning of their respective scopes.
- Combat effects reset after combat unless stated otherwise.
- Each eligible trigger makes an independent probability roll.
- Simultaneous Talisman effects resolve in ascending Design ID order.

## 3. Standard Terminology

| Term | Definition and copy rule |
| --- | --- |
| Gold | Run currency used for purchases, rerolls, and XP purchases. Do not abbreviate it as `G`. |
| Unit Shop | The preparation shop used to buy units and reroll products. |
| Wanderer Shop | A route node that offers relics, pool additions, and pool removal. |
| Reroll | The action that redraws Unit Shop products. Do not alternate with `refresh`. |
| Unit Pool | The set of unit types and remaining copies used for shop draws. |
| Copy | One individual instance of a unit type in the Unit Pool. |
| Active Synergy | A Lineage or Job tier currently applied from unique deployed unit types. |
| Adjacent | One cell away horizontally, vertically, or diagonally. |
| Shield | Temporary value that absorbs damage before Health. |
| Direct Damage | Damage dealt directly by a basic attack or skill; excludes damage over time and reflected damage. |
| Debuff | A harmful status effect or stat reduction on a target. |
| Curse Unit | A special card that obstructs a Unit Shop slot and triggers during rerolls. There is no `Curse Relic` category. |
| Remove | Permanently delete the specified copy from the Unit Pool or curse composition. |
| Refund | Immediately return part of Gold already paid. |
| Combat Start | After formation locks and before the first combat tick resolves. |
| Kill | An event in which damage dealt by that unit reduces an enemy to zero Health. |

Effect copy should use `trigger → target → effect → value → duration → limit` where practical.

## 4. Catalog of 100 Talisman Relics

| Design ID | Runtime ID | Name | Rarity | Price | Effect |
| --- | --- | --- | --- | ---: | --- |
| TA-001 | `dusty_piggy_bank` | Dusty Piggy Bank | Common | 6 | Gain 2 Gold after winning without spending Gold during preparation. |
| TA-002 | `bottled_change_fairy` | Bottled Change Fairy | Common | 7 | The first time each node that one purchase costs at least 3 Gold, refund 1 Gold. |
| TA-003 | `pawnshop_seal` | Pawnshop Seal | Common | 6 | The first unit sold each node sells for 1 additional Gold. |
| TA-004 | `victory_wallet` | Victory Wallet | Common | 8 | Gain 2 Gold after winning with no allied deaths. |
| TA-005 | `defeat_receipt` | Defeat Receipt | Common | 5 | After a defeat, the next unit purchased costs 2 less Gold. This expires after that purchase or upon entering the next node. |
| TA-006 | `early_investment_note` | Early Investment Note | Rare | 11 | The first XP purchase at each combat node costs 4 Gold and grants 6 XP. |
| TA-007 | `compound_calculator` | Compound Calculator | Rare | 12 | If at least 30 Gold is held when combat ends, gain 1 additional Gold. |
| TA-008 | `bounty_register` | Bounty Register | Rare | 12 | At combat start, mark one random enemy as the bounty. Gain 2 Gold when it is killed, or 4 Gold if it is a boss. |
| TA-009 | `triple_ledger` | Triple Ledger | Rare | 10 | Refund 2 Gold after every third shop purchase. Purchase count persists between nodes. |
| TA-010 | `empty_purse_courage` | Courage of an Empty Purse | Legendary | 16 | At combat start, if no more than 5 Gold is held, all allies gain a Shield equal to 12% of maximum Health for 8 seconds. |
| TA-011 | `restock_stamp` | Restock Stamp | Common | 6 | After buying three units, the next reroll costs 0 Gold. Triggers once per node. |
| TA-012 | `regulars_pushpin` | Regular's Pushpin | Common | 7 | Pin one Unit Shop product so rerolls do not replace it. |
| TA-013 | `bundle_purchase_string` | Bundle Purchase String | Common | 6 | After one reroll, if three units are purchased, the third costs 1 less Gold. |
| TA-014 | `comparison_sheet` | Comparison Sheet | Common | 5 | If the Unit Shop contains at least one unit of every cost from 1 through 5, the next reroll costs 0 Gold. Triggers once per node. |
| TA-015 | `synergy_compass` | Synergy Compass | Rare | 13 | The first reroll of a node contains at least one unit that shares a Lineage or Job with a current Active Synergy. |
| TA-016 | `recruitment_poster` | Recruitment Poster | Common | 6 | After a defeat, the next Unit Shop contains at least two units that cost 1 or 2. |
| TA-017 | `appraisal_loupe` | Appraisal Loupe | Rare | 12 | At player level 7 or higher, the first Unit Shop of a node contains at least one unit that costs 4 or more. |
| TA-018 | `twin_price_tag` | Twin Price Tag | Legendary | 19 | The first unit purchased each node has a 20% chance to consume one additional Unit Pool copy and grant one free copy of that unit. |
| TA-019 | `after_hours_auction_ticket` | After-Hours Auction Ticket | Rare | 11 | If the Unit Shop remains locked when entering the next node, every pinned product costs 1 less Gold. |
| TA-020 | `sellout_bell` | Sellout Bell | Rare | 10 | After buying all five products from the same Unit Shop, reroll it immediately for free. Triggers once per node. |
| TA-021 | `pruning_shears` | Pruning Shears | Common | 7 | The first pool removal at each Wanderer Shop costs 3 less Gold. |
| TA-022 | `small_copy_mold` | Small Copy Mold | Rare | 11 | When adding a unit that costs 1 or 2 to the Unit Pool, add four additional copies. |
| TA-023 | `large_copy_mold` | Large Copy Mold | Rare | 12 | When adding a unit that costs 4 or 5 to the Unit Pool, add two additional copies. |
| TA-024 | `newcomer_welcome_sign` | Newcomer Welcome Sign | Rare | 13 | When an inactive Extra Deck unit is activated for the first time, gain one copy of it and reduce its remaining Unit Pool copies accordingly. |
| TA-025 | `lineage_registry` | Lineage Registry | Common | 6 | When adding a unit that matches a current Active Lineage to the Unit Pool, add two additional copies. |
| TA-026 | `job_union_card` | Job Union Card | Common | 6 | When adding a unit that matches a current Active Job to the Unit Pool, add two additional copies. |
| TA-027 | `constellation_certificate` | Constellation Certificate | Rare | 12 | The first time each chapter that a 3-star unit is completed, gain 5 Gold. |
| TA-028 | `storage_tag` | Storage Tag | Common | 5 | When completing a 3-star unit deactivates that unit type, the next two rerolls each cost 1 less Gold. |
| TA-029 | `selective_invitation` | Selective Invitation | Rare | 11 | Redraw the complete post-combat unit reward set once. |
| TA-030 | `crooked_portal` | Crooked Portal | Legendary | 18 | Add one random inactive Extra Deck unit to the Unit Pool with its base copy count, then add two Illusion Curse Units. |
| TA-031 | `frontline_banner` | Frontline Banner | Common | 7 | Allies in row 1 of the player deployment zone, the row farthest from the bench, gain a Shield equal to 10% of maximum Health for 8 seconds at combat start. |
| TA-032 | `backline_mana_lantern` | Backline Mana Lantern | Common | 7 | Allies in row 4 of the player deployment zone, the row closest to the bench, gain 15 starting Mana. |
| TA-033 | `loners_badge` | Loner's Badge | Common | 6 | A unit with no adjacent ally at combat start gains 20% Attack Speed. |
| TA-034 | `paired_knot` | Paired Knot | Common | 6 | A unit adjacent to exactly one ally at combat start takes 10% less damage. |
| TA-035 | `shieldwall_blueprint` | Shieldwall Blueprint | Rare | 11 | At combat start, empty cells divide each horizontal row into contiguous segments. Every unit in a segment of at least three occupied cells gains 15 Physical Defense, applied once per unit even when multiple three-unit combinations overlap. |
| TA-036 | `arcane_chorus_score` | Arcane Chorus Score | Rare | 11 | If at least three units occupy the same column at combat start, those units gain 15% Magic Attack. |
| TA-037 | `corner_scope` | Corner Scope | Rare | 12 | A unit that starts combat in either corner of row 4 of the player deployment zone, the row closest to the bench, gains 1 Attack Range and deals 8% more damage. |
| TA-038 | `heart_of_formation` | Heart of the Formation | Rare | 13 | A unit that starts combat in one of the four central cells of the player deployment zone gains 4 Mana every 2 seconds. |
| TA-039 | `wedge_formation_crest` | Wedge Formation Crest | Legendary | 18 | At combat start, the foremost ally gains a Shield equal to 20% of maximum Health, and up to two adjacent allies directly behind it gain 20% Attack Speed. |
| TA-040 | `open_lane_map` | Open Lane Map | Rare | 10 | A unit with no other ally in its column at combat start gains 25% Movement Speed and 10% Critical Strike Chance. |
| TA-041 | `first_funeral_bell` | First Funeral Bell | Common | 6 | When the first ally dies in combat, all surviving allies gain a Shield equal to 8% of maximum Health. |
| TA-042 | `first_victory_bell` | First Victory Bell | Common | 6 | When the first enemy dies in combat, all allies gain 10 Mana. |
| TA-043 | `opening_drumstick` | Opening Drumstick | Common | 7 | All allies gain 15% Attack Speed for the first 5 seconds of combat. |
| TA-044 | `long_battle_hourglass` | Long-Battle Hourglass | Rare | 12 | Beginning 15 seconds after combat starts, all allies deal 15% more damage. |
| TA-045 | `feather_of_vengeance` | Feather of Vengeance | Rare | 11 | When an ally dies, the nearest surviving ally gains 20% Physical Attack and Magic Attack for 6 seconds. |
| TA-046 | `execution_drum` | Execution Drum | Common | 7 | Each ally gains 20 Mana after its first kill each combat. |
| TA-047 | `tenth_beat` | Tenth Beat | Rare | 12 | Whenever allied basic attacks reach 10 cumulative hits, all allies gain 3 Mana. |
| TA-048 | `emergency_flare` | Emergency Flare | Rare | 11 | The first time each ally reaches 30% Health or lower, it gains a Shield equal to 15% of maximum Health. |
| TA-049 | `starlight_sample_board` | Starlight Sample Board | Common | 8 | At combat start, all allies deal 4% more damage for each distinct star level among deployed units. |
| TA-050 | `underdog_pennant` | Underdog Pennant | Legendary | 17 | At combat start, if fewer allies than enemies are deployed, all allies gain 10% maximum Health per missing unit, up to 20%. |
| TA-051 | `mages_ink` | Mage's Ink | Legendary | 20 | The first allied skill cast each combat immediately casts again at 40% of its original power. The additional cast cannot trigger this effect. |
| TA-052 | `surplus_mana_battery` | Surplus Mana Battery | Rare | 12 | When casting a skill, gain a Shield equal to 1% of maximum Health per 5 Mana over maximum Mana, up to 10% per cast. |
| TA-053 | `cracked_guardstone` | Cracked Guardstone | Common | 6 | Each ally gains 15 Mana the first time its Shield breaks. |
| TA-054 | `precision_gear` | Precision Gear | Rare | 13 | The first allied unit to cast a skill each combat reduces that skill's required Mana by 10, to a minimum of 0. |
| TA-055 | `spellward_talisman` | Spellward Talisman | Legendary | 19 | The first enemy skill to damage each ally deals 50% less damage and Silences its caster for 1 second. |
| TA-056 | `loose_shackle` | Loose Shackle | Common | 7 | The first timed Debuff applied by an ally each combat lasts 1.5 seconds longer. |
| TA-057 | `chime_of_cleansing` | Chime of Cleansing | Rare | 11 | The first Stun, Silence, or Root received by each ally has 50% shorter duration. |
| TA-058 | `cruel_needle` | Cruel Needle | Rare | 12 | Enemies with a Debuff take 8% more Direct Damage from allies. |
| TA-059 | `healers_thread` | Healer's Thread | Rare | 13 | Convert 50% of allied overhealing into a Shield. Shield granted by this effect cannot exceed 12% of each unit's maximum Health. |
| TA-060 | `black_flame_seal` | Black Flame Seal | Legendary | 20 | Allied skill damage can critically strike at 60% of that unit's Critical Strike Chance. |
| TA-061 | `demonic_ashtray` | Demonic Ashtray | Rare | 12 | Increase the Demon synergy's maximum Physical Attack stacks from allied deaths by 2. Offered only while Demon exists in the Unit Pool. |
| TA-062 | `slime_coin_pouch` | Slime Coin Pouch | Rare | 11 | Gain 1 additional Slime Fragment after winning an Elite or Boss combat. Offered only while Slime exists in the Unit Pool. |
| TA-063 | `undead_shroud` | Undead Shroud | Rare | 12 | Convert overhealing caused by Undead lifesteal into a Shield, up to 10% of maximum Health. Offered only while Undead exists in the Unit Pool. |
| TA-064 | `gobl_stopwatch` | Gobl Stopwatch | Rare | 10 | Increase the duration of the Gobl synergy's on-kill Physical Attack and Movement Speed bonus by 2 seconds. Offered only while Gobl exists in the Unit Pool. |
| TA-065 | `darkmoon_wax_seal` | Darkmoon Wax Seal | Legendary | 17 | The Dark Elf synergy marks one additional target at combat start. Offered only while Dark Elf exists in the Unit Pool. |
| TA-066 | `beastkin_sachet` | Beastkin Sachet | Rare | 11 | A Beastkin adjacent to another Beastkin takes 10% less damage. Offered only while Beastkin exists in the Unit Pool. |
| TA-067 | `broken_black_feather` | Broken Black Feather | Rare | 12 | When the Fallen synergy reduces enemy Health, all allied Fallen gain 15 Mana. Triggers once per combat and is offered only while Fallen exists in the Unit Pool. |
| TA-068 | `worldtree_dew_vial` | Worldtree Dew Vial | Rare | 11 | Increase Mana recovery from the Treant synergy while at maximum Health by 2. Offered only while Treant exists in the Unit Pool. |
| TA-069 | `ancient_gearplate` | Ancient Gearplate | Rare | 13 | Each Ancient gains 15 Mana after its first skill cast each combat. Offered only while Ancient exists in the Unit Pool. |
| TA-070 | `minor_demon_lord_decree` | Minor Demon Lord Decree | Legendary | 18 | While an allied Demon Lord lives, the allied Demon with the lowest Health percentage takes 15% less damage. Offered only while Demon Lord exists in the Unit Pool. |
| TA-071 | `guardian_crest` | Guardian Crest | Rare | 11 | At combat start, each Guardian grants adjacent non-Guardian allies a Shield equal to 8% of maximum Health. Offered only while Guardian exists in the Unit Pool. |
| TA-072 | `broken_vanguard_spear` | Broken Vanguard Spear | Rare | 11 | When a Vanguard's combat-start Shield breaks, that Vanguard gains 20% Attack Speed until combat ends. Offered only while Vanguard exists in the Unit Pool. |
| TA-073 | `warriors_second_grip` | Warrior's Second Grip | Rare | 12 | Whenever the Warrior synergy's additional basic attack triggers three times, that Warrior gains 10 Mana. Offered only while Warrior exists in the Unit Pool. |
| TA-074 | `hunters_windfeather` | Hunter's Windfeather | Rare | 12 | Increase the maximum distance used by the Hunter synergy's distance-based damage bonus by 1 cell. Offered only while Hunter exists in the Unit Pool. |
| TA-075 | `assassins_black_coin` | Assassin's Black Coin | Rare | 11 | Each Assassin's first critical strike grants 8 additional Mana. Offered only while Assassin exists in the Unit Pool. |
| TA-076 | `elemental_prism` | Elemental Prism | Rare | 13 | Also grant 50% of the Shield gained from an Elementalist's first skill to the other ally with the lowest Health percentage. Offered only while Elementalist exists in the Unit Pool. |
| TA-077 | `gravekeepers_nail` | Gravekeeper's Nail | Rare | 12 | A unit revived by a Necromancer effect gains 20% Physical Attack and Magic Attack for 5 seconds. Offered only while Necromancer exists in the Unit Pool. |
| TA-078 | `battlemage_lightning_ring` | Battle Mage's Lightning Ring | Legendary | 17 | Increase the Battle Mage synergy's Stun duration by 0.25 seconds. Offered only while Battle Mage exists in the Unit Pool. |
| TA-079 | `shamans_tuning_fork` | Shaman's Tuning Fork | Rare | 12 | Increase the Shaman synergy's maximum Magic Attack stacks by 2. Offered only while Shaman exists in the Unit Pool. |
| TA-080 | `commanders_field_flag` | Commander's Field Flag | Rare | 13 | Allies adjacent to a Commander gain 8% maximum Health. This does not stack on the same unit and is offered only while Commander exists in the Unit Pool. |
| TA-081 | `forbidden_vault` | Forbidden Vault | Rare | 10 | Immediately gain 12 Gold and add two Illusion Curse Units. |
| TA-082 | `attribute_primer` | Attribute Primer | Rare | 10 | Immediately gain 12 XP and add one Weight Curse Unit. |
| TA-083 | `smugglers_license` | Smuggler's License | Legendary | 16 | All Talisman Shop prices are reduced by 2 Gold. Add one random Curse Unit whenever a Wanderer Shop is entered. Prices cannot fall below 0 Gold. |
| TA-084 | `cracked_oracle_mirror` | Cracked Oracle Mirror | Legendary | 18 | Increase the rarity of the next relic reward by one tier, then add two random Curse Units. Legendary cannot be upgraded further. |
| TA-085 | `lead_lined_glove` | Lead-Lined Glove | Rare | 13 | Negate the first Curse Unit effect that would trigger from a reroll at each node. |
| TA-086 | `exorcists_tongs` | Exorcist's Tongs | Rare | 12 | Purchasable Curse Units cost 1 additional Gold, but a purchased Curse Unit is removed instead of returning to the Unit Pool. |
| TA-087 | `illusion_turnstile` | Illusion Turnstile | Common | 5 | Gain 2 Gold the first time an Illusion Curse Unit appears in the Unit Shop each node. |
| TA-088 | `penitents_prayer_beads` | Penitent's Prayer Beads | Legendary | 19 | Whenever Curse Unit effects have triggered five cumulative times, remove one random Curse Unit copy. Trigger count persists throughout the run. |
| TA-089 | `black_blood_contract` | Black Blood Contract | Rare | 10 | All allies deal 2% more damage per owned Curse Unit copy, up to 16%. After a defeat, add one random Curse Unit. |
| TA-090 | `curse_dividend_note` | Curse Dividend Note | Rare | 11 | After a victory, gain 1 Gold per distinct owned Curse Unit type, up to 3 Gold. |
| TA-091 | `crossroads_compass` | Crossroads Compass | Legendary | 20 | Once per chapter, change one connected Normal Combat node into either an Event or Regroup node. |
| TA-092 | `red_challenge_seal` | Red Challenge Seal | Rare | 13 | Once per chapter, change one connected Normal Combat node into an Elite node. The changed node grants normal Elite rewards. |
| TA-093 | `wanderers_detailed_map` | Wanderer's Detailed Map | Rare | 12 | Add one Talisman product to each Wanderer Shop. |
| TA-094 | `collectors_showcase` | Collector's Showcase | Legendary | 19 | Relic rewards offer one additional choice. |
| TA-095 | `quality_certificate` | Quality Certificate | Legendary | 18 | The first relic reward in each chapter is at least Rare. |
| TA-096 | `relic_salvage_hammer` | Relic Salvage Hammer | Common | 8 | A relic reward may be salvaged instead of selected to gain 8/12/18 Gold in Chapter 1/2/3 respectively. |
| TA-097 | `survivors_ribbon` | Survivor's Ribbon | Common | 6 | After a defeat, the next combat's unit reward offers one additional choice. |
| TA-098 | `storytellers_invitation` | Storyteller's Invitation | Rare | 12 | Add `Listen to the story` to the first Event of each chapter. Choosing it grants 8 Gold instead of resolving any other result from that Event. |
| TA-099 | `pilgrims_lunchbox` | Pilgrim's Lunchbox | Rare | 13 | At a Regroup node, add a choice of `Gain 4 Gold`, `Remove one Curse Unit copy`, or `Next pool removal costs 0 Gold`. |
| TA-100 | `museum_catalogue` | Museum Catalogue | Legendary | 20 | Whenever five distinct Talismans have been acquired cumulatively, increase one product's rarity in the next Talisman Shop by one tier. Legendary cannot be upgraded further. |

Lineage- or Job-specific restrictions are recorded as offer conditions in effect copy and are not separate rarity tiers.

## 5. Data and Presentation Contract

| Field | Type | Default | Validation | Ownership | Status |
| --- | --- | --- | --- | --- | --- |
| `design_id` | string | none | Unique `TA-001` through `TA-100`; immutable | Authored Data | Confirmed |
| `runtime_id` | string | none | Unique lowercase snake_case | Authored/Runtime Data | Confirmed |
| `name_ko`, `name_en` | localized string | none | Both languages required | Localization Data | Confirmed |
| `rarity` | enum | none | Common, Rare, or Legendary | Authored Data | Confirmed |
| `price` | int | none | Must satisfy the confirmed rarity range | Authored Data | Confirmed |
| `effect` | structured effect + localized text | none | Same values and meaning in both languages | Authored/Runtime Data | Confirmed |
| `offer_condition` | optional condition | none | Used only by restricted relics | Authored Data | Confirmed |
| `owned` | bool | false | Prevent duplicate ownership within a run | Runtime State | Planned |

Save data must preserve Runtime IDs, ownership, and persistent per-relic counters. Tooltips do not expose save or price fields.

## 6. Requirements, Tasks, and Acceptance Criteria

| ID | Definition | Status |
| --- | --- | --- |
| FEAT-TALISMAN-001 | Bilingual catalog of 100 Talisman Relics replacing the former eight, plus shared relic presentation rules | User confirmed |
| REQ-TALISMAN-001 | Remove the former eight Talismans from acquisition and reward candidates; never reuse their retired IDs. | Planned |
| REQ-TALISMAN-002 | Each of the 100 new relics has a unique Design ID and Runtime ID, name, rarity, price, and structured effect. | Planned |
| REQ-TALISMAN-003 | Prices stay within 5-8 Common, 10-13 Rare, and 15-20 Legendary Gold. | Planned |
| REQ-TALISMAN-004 | Equipment uses gold borders, Talismans use silver borders, and background/name colors communicate rarity. | Planned |
| REQ-TALISMAN-005 | A tooltip displays only name, rarity, and effect; it omits category, price, and IDs. | Planned |
| REQ-TALISMAN-006 | Korean and English names/effects convey identical triggers, targets, values, durations, and limits. | Planned |
| TASK-TALISMAN-001 | Retire the former eight runtime definitions and localization entries. | Unity Agent planned |
| TASK-TALISMAN-002 | Implement the new data, effect hooks, offer conditions, and persistent counters for all 100 relics. | Unity Agent planned |
| TASK-TALISMAN-003 | Implement borders, rarity background/name colors, and the three-field tooltip. | Unity Agent planned |
| TASK-TALISMAN-004 | Add Korean/English localization tables and verify semantic equivalence. | Unity/Input Agent planned |
| TASK-TALISMAN-005 | Run catalog, price, duplication, trigger, save, and UI regression coverage. | Unity/Input Agent planned |

| Acceptance ID | Requirement | Given | When | Then | Status |
| --- | --- | --- | --- | --- | --- |
| AC-TALISMAN-001-CATALOG | REQ-TALISMAN-001, REQ-TALISMAN-002 | A new run's relic data is loaded. | The Talisman catalog is inspected. | Exactly the 100 new entries exist, all Design and Runtime IDs are unique, and none of the eight retired Runtime IDs appears as a candidate. | Not tested |
| AC-TALISMAN-002-PRICE | REQ-TALISMAN-003 | Every new Talisman has a rarity and price. | Data validation runs. | Common prices are 5-8, Rare prices are 10-13, and Legendary prices are 15-20 Gold. | Document review passed |
| AC-TALISMAN-003-VISUAL | REQ-TALISMAN-004 | Equipment and Talisman Relics are visible together. | Common, Rare, and Legendary examples are inspected. | Equipment borders are gold, Talisman borders are silver, and both backgrounds and names are white/blue/yellow for Common/Rare/Legendary. | Not tested |
| AC-TALISMAN-004-TOOLTIP | REQ-TALISMAN-005 | The player opens any relic tooltip. | Equipment or Talisman details are inspected. | Only name, rarity, and effect appear; category, price, Design ID, and Runtime ID do not. | Not tested |
| AC-TALISMAN-005-LOCALIZATION | REQ-TALISMAN-006 | The same relic is available in Korean and English. | Language changes and copy is compared. | Trigger, target, value, duration, and limit meanings match, with no truncation or exposed localization key. | Not tested |
| AC-TALISMAN-006-EFFECTS | REQ-TALISMAN-002 | A deterministic test state can reproduce every trigger. | Each of the 100 relic effects is triggered. | State changes and trigger limits match the catalog and obey combat/node reset rules. | Not tested |

## 7. Implementation Handoff and Remaining Validation

- Recommended implementation order: data/IDs → shared effect modules → synergy-specific hooks → route/reward mutations → UI/localization → 100-effect validation matrix.
- Prices and effect values may change through playtesting, but stable IDs and standard terminology remain fixed.
- Validation: Document Review.
- Confidence: High. Runtime implementation, compilation, Play Mode, save/load, and the 100-effect matrix remain untested.

