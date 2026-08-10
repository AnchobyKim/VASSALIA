# VASSALIA Game Design Document

## Document Information

- Document status: Work-in-progress source-of-truth GDD
- Target project: `Vassalia`
- Reference project: `GashaGame/Docs`
- Genre: Single-player roguelike auto chess
- Primary references: Slay the Spire, Auto Chess, Teamfight Tactics
- Scope: All game rules confirmed in the design discussions to date
- Principle: Unconfirmed values and content are listed separately and are not silently finalized.

---

## 1. Core Direction

This game combines a single-player roguelike progression structure with the unit shop, reroll, combination, synergy, and positioning systems of auto chess.

Before each battle, the player reviews the enemy formation and abilities, then buys, combines, equips, and positions units. Combat resolves automatically. After combat, the player strengthens the deck by choosing which units and how many copies of them may appear in future shops.

The deckbuilding target is not a hand of playable cards. It is the **unit shop deck (unit pool)**, which is defined by two elements:

1. Which unit types are allowed to appear in the shop
2. How many copies of each unit exist in the pool

The central appeal goes beyond merely completing a build. The player actively uses rerolls and synergies, removes unwanted units, and adds copies of desired units to optimize both the shop pool and the final formation.

### 1.1 Core Progression Loop

```text
Choose a character
→ Receive the starting deck and starting relic
→ Traverse a branching node map
→ Inspect enemy information
→ Buy and reroll units and relics in the Combat Shop
→ Combine, equip, and position units
→ Resolve automatic combat
→ Receive gold, unit-card, and relic rewards
→ Expand or refine the unit pool
→ Choose the next node
→ Defeat the chapter boss
→ Complete all three chapters
```

---

## 2. Characters and Unit Decks

### 2.1 Character Selection

The player chooses a character before starting a run. Each character has a different:

- 30-unit Starting Deck
- 20-unit Extra Deck
- Starting Relic

Character decks may share some units. Adding a new character does not require adding 50 entirely new units.

### 2.2 Starting Deck

The Starting Deck is the list of units that are active and eligible to appear in the Combat Shop from the beginning of the run.

| Cost | Number of unit types |
| --- | ---: |
| 1-cost | 8 |
| 2-cost | 8 |
| 3-cost | 4 |
| 4-cost | 6 |
| 5-cost | 4 |
| Total | 30 |

The Starting Deck should be configured so that it cannot readily complete high-tier synergies by itself. It provides a stable early- and mid-game foundation.

### 2.3 Extra Deck

The Extra Deck is a list of 20 unit types that begin the run inactive. A unit becomes active when copies of it are added to the unit pool through combat rewards, the Wanderer Shop, events, or specific relic effects.

Extra units unlock higher build ceilings such as:

- Powerful six-, seven-, and eight-unit synergy tiers
- Roles missing from the Starting Deck
- New connections between Lineages and Jobs
- Specialized unit combinations and positioning strategies

### 2.4 Overall Unit Foundation

The current foundation uses 50 of the 51 units designed for `GashaGame`, excluding `char_051`. The names, costs, Lineages, Jobs, combat profiles, base stats, and ability concepts of these 50 units are adopted after conversion to the current rules.

Their cost distribution is `11/10/11/11/7`. If the current Starting Deck distribution of `8/8/4/6/4` is retained, the resulting Extra Deck distribution is `3/2/7/5/3`. The exact assignment of the 30 Starting Deck units and 20 Extra Deck units remains to be finalized.

See [Vassalia_ContentBaseline_EN.md](./Vassalia_ContentBaseline_EN.md) for the detailed adoption baseline.

---

## 3. Unit Pool and Copies

### 3.1 Base Copies by Cost

Each unit type has the following base number of copies according to its cost.

| Cost | Base copies per unit type |
| --- | ---: |
| 1-cost | 20 |
| 2-cost | 20 |
| 3-cost | 15 |
| 4-cost | 10 |
| 5-cost | 10 |

- Buying a unit removes that copy from the pool.
- A shop unit that is not purchased returns to the pool when the shop is rerolled or closed.
- Selling a normal pool-sourced unit returns its copies to the pool.
- Copies of a unit removed from the pool do not return when owned units of that type are later sold; those copies are deleted instead.

### 3.2 Copies Added by Unit Rewards

Post-combat unit rewards add a Small, Medium, or Large number of copies.

| Cost | Small | Medium | Large |
| --- | ---: | ---: | ---: |
| 1- and 2-cost | 8 | 12 | 16 |
| 3-cost | 6 | 9 | 12 |
| 4- and 5-cost | 5 | 7 | 9 |

The size probabilities are:

- Small: 50%
- Medium: 30%
- Large: 20%

The reward screen explicitly states the selected unit and the number of copies that will be added.

Example:

```text
Add 10 copies of 4-cost Erel, Fallen Elementalist, to the deck.
```

### 3.3 Disabling a Three-Star Unit

When the player owns a three-star version of a unit, that unit type becomes inactive and is excluded from shop candidates. It is not deleted from the deck.

- A three-star unit consumes nine copies of the same unit.
- While the three-star unit is owned, `total copies - 9` remain in the deck but cannot appear in shops.
- Selling the three-star unit reactivates the unit type's full copy count.
- In the Deck UI, inactive units are moved behind all active units.

### 3.4 Pool Removal Permit

A Pool Removal Permit appears in every Wanderer Shop.

- It presents ten distinct, randomly selected active normal unit types.
- Curse units never appear among the removal candidates.
- If fewer than ten eligible unit types exist, all eligible types are presented.
- Selecting a unit removes all copies of that type currently present in the pool.
- Copies already owned by the player are not deleted.
- If an owned copy of a removed unit is sold, it is deleted instead of returning to the pool.
- If the removed unit is later reacquired through a reward or shop product, the newly gained copies are added to the deck and the unit can become active again.
- The price increases with the number of Pool Removal Permits already used during the current run.

The starting price and per-use increase are not yet defined.

---

## 4. Player Level and Economy

### 4.1 Level

- A new run starts at level 1 with 5 gold.
- Maximum level: 10
- Base deployment cap: Equal to the player's current level
- Relics may increase the deployment cap.
- There is no separate upper limit on deployment slots gained from relics.
- Level-up cost: 4 gold
- XP purchase is disabled on Chapter 1 nodes 1 and 2, then enabled from node 3 onward.

### 4.2 Shop Odds by Player Level

Future units above 5-cost share the `5+` probability band.

| Level | 1-cost | 2-cost | 3-cost | 4-cost | 5-cost+ |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 100% | 0% | 0% | 0% | 0% |
| 2 | 90% | 10% | 0% | 0% | 0% |
| 3 | 70% | 25% | 5% | 0% | 0% |
| 4 | 55% | 30% | 15% | 0% | 0% |
| 5 | 45% | 33% | 20% | 2% | 0% |
| 6 | 30% | 40% | 25% | 5% | 0% |
| 7 | 18% | 30% | 40% | 10% | 2% |
| 8 | 15% | 20% | 35% | 25% | 5% |
| 9 | 10% | 17% | 25% | 33% | 15% |
| 10 | 5% | 10% | 20% | 40% | 25% |

The Combat Shop first rolls a cost using the level table, then selects an active unit of that cost with weighting based on its remaining copy count. The player's current synergies and owned units do not provide a general shop-odds correction.

Post-combat unit rewards use the cost probabilities for `current level + 1`, capped at level 10.

### 4.3 Unit Prices and Rerolls

- A unit's price equals its cost.
- A 1-cost unit costs 1 gold and a 5-cost unit costs 5 gold.
- Combat Shop unit reroll: Fixed at 2 gold
- Wanderer Shop reroll: Starts at 1 gold and increases by 1 gold after each reroll in that shop
- Rerolls are unlimited while the player can afford them.

### 4.4 Interest

At the end of combat, the player gains 1 interest gold for every 10 gold held. Interest is capped at 5 gold, so holding more than 50 gold does not increase it further.

---

## 5. Run and Node Map

### 5.1 Overall Structure

- A run consists of three chapters.
- Each chapter contains approximately 15 traversal nodes followed by a boss at node 16.
- The target is roughly 45 nodes across a full run.
- The branching and connection structure broadly follows Slay the Spire.

### 5.2 Node Types

There are six node types:

1. Battle
2. Elite
3. Boss
4. Event
5. Shop
6. Regroup

### 5.3 Fixed Placement and Generation Rules

- The map uses 16 floors and seven horizontal columns.
- Floors 1-15 contain three to five occupied columns. Floor 16 contains one shared Boss node where every route converges.
- The player freely chooses one of the three to five Battle nodes generated on floor 1.
- Floor 1 of every chapter contains only Battles.
- Floors 1 and 2 of Chapter 1 contain only Battles.
- Every node generated on floor 9 is a Wanderer Shop, guaranteeing that every route visits one.
- Floor 16 is a single Boss node.
- A route contains between zero and three Elites.
- Elite-count odds are `50% for 2 / 20% for 1 / 20% for 3 / 10% for 0`.
- A route contains one or two Wanderer Shops. The demo tuning default is `70% for 1 / 30% for 2`.
- Each node connects to one or two nodes on the following floor. Every generated node has an incoming and outgoing connection, and connection lines do not cross.
- The player cannot move backward and may select only a connected node on the next floor.
- The same run seed and chapter reproduce the same node types, positions, and connections.
- The route map uses a widened viewport and scrolls vertically only. Horizontal scrolling is disabled, and opening/rebuilding the map automatically reveals a currently reachable node.
- The general placement principles for Battles, Events, and Regroup nodes follow Slay the Spire.

### 5.4 Regroup

Regroup serves a role similar to a rest site, but it does not restore lives.

- Gain 4-10 gold
- Gain two Item Removers

### 5.5 Lives and Run Failure

- The player has a maximum of three lives.
- The player may lose twice and continue the run.
- The third loss ends the run.
- There is no standard method for restoring lost player lives.
- Relics or events may provide effects that grant additional lives.

---

## 6. Shops

### 6.1 Combat Shop

The Combat Shop opens before combat upon entering a Battle, Elite, or Boss node.

Combat Shop contents and controls:

- Five units
- Three relics
- Unit reroll
- Level-up purchase
- Shop lock
- Start Battle
- Minimize shop

Combat Shop unit cards do not display remaining-copy or total-copy counts.

At the start of a node, the unit shop receives one free reroll. If the shop was locked in the previous Combat Shop, the current offers are preserved, the free reroll is prevented, and the lock automatically turns off when the new Combat Shop opens. The player may enable the lock again to preserve the offers for another shop.

The three relics are not affected by unit rerolls. Minimizing the shop allows the player to adjust positioning and equipment. The battle begins when the player presses `Start Battle`.

#### Combat Shop Relic Rarity Odds

| Chapter | Common | Rare | Legendary |
| --- | ---: | ---: | ---: |
| 1 | 75% | 20% | 5% |
| 2 | 50% | 40% | 10% |
| 3 | 20% | 50% | 30% |

### 6.2 Wanderer Shop

The Wanderer Shop supports long-term build construction and unit-pool refinement.

Base contents:

- Five relics
- Five unit products that add copies to the unit pool
- One Pool Removal Permit

Buying a unit product in the Wanderer Shop does not grant an immediately owned unit. Instead, it adds the full cost-based maximum number of copies to the deck.

The lower-right badge on each Wanderer unit product shows only the number of copies that the current purchase will add. It does not show the pool's remaining or total copies.

- 1- and 2-cost: Add 20 copies
- 3-cost: Add 15 copies
- 4- and 5-cost: Add 10 copies

Units from both the Starting Deck and Extra Deck can appear as products. A reroll refreshes both relics and unit products. The reroll price starts at 1 gold and rises by 1 gold after each use in that shop.

Each Wanderer Shop relic product uses the following rarity odds. Talisman and Equipment Relics share the eligible pool at the rolled rarity.

| Common | Rare | Legendary |
| ---: | ---: | ---: |
| 55% | 35% | 10% |

---

## 7. Combat Preparation and Positioning

### 7.1 Board

- The battlefield is an 8×8 grid.
- The upper 8×4 area is the enemy deployment zone.
- Only the lower 8×4 area is available for player deployment.
- The top row is row 1 and the bottom row is row 8.
- Moving downward increases the row number.

### 7.2 Bench

- The bench has nine slots.
- A purchased unit spawns in the leftmost empty bench slot.
- If the bench is full, the purchase is blocked and `The bench is full!` is shown briefly.
- If the purchase immediately creates a combination and therefore requires no empty slot, it is allowed even when the bench is full.

### 7.3 Deployment Cap

- The base deployment cap equals the player's level.
- Units may still exchange positions when the deployment cap has been reached, including exchanges between the battlefield and bench.
- Attempting to add another unit to an empty battlefield tile while at the cap fails and briefly displays `The battlefield is full!`.

### 7.4 Picking Up and Placing Units

Units can be picked up with either click placement or drag and drop.

#### Click Placement

- A short click makes the unit follow the cursor.
- Valid placement positions remain highlighted until the unit is placed.
- Clicking a valid position places the unit there.
- Clicking an invalid position returns the unit to its original position.

#### Drag and Drop

- The unit follows the cursor while the mouse button is held.
- Releasing over a valid position places the unit there.
- Releasing over an invalid position returns it to its original position.

An occupied tile is highlighted when swapping is allowed. The unit's original tile is not highlighted. When the deployment cap is full, empty battlefield tiles are not highlighted.

---

## 8. Unit Stats and Combat Profiles

### 8.1 Visible Stats

#### Physical Attack

All basic attacks deal physical damage. Basic attack damage uses the attacker's Physical Attack and the target's Physical Defense. Physical abilities may scale with Physical Attack.

#### Magic Attack

Magic Attack is used when magic abilities scale their damage or effects from it. Star promotion does not increase Magic Attack.

#### Physical Defense and Magic Defense

Physical damage uses Physical Defense, while magic damage uses Magic Defense.

```text
Final Damage = Original Damage × 100 ÷ (100 + Applicable Defense)
```

#### Attack Range

The distance from which the unit can perform basic attacks. Attack distance uses Chebyshev distance.

#### Attack Speed

The number of basic attacks the unit can perform per second.

```text
Attack Interval = 1 ÷ Attack Speed
```

#### Critical Strike

- Every unit has a base 20% critical strike chance.
- Base critical damage is 150%.
- Abilities cannot critically strike by default.
- Specific equipment relics may allow abilities to critically strike.

#### Lifesteal

The unit restores health equal to a percentage of the direct damage dealt by basic attacks and abilities. Damage over time, reflected damage, relic damage, and similar indirect sources do not benefit from lifesteal by default.

#### Health

A unit dies when its health reaches zero. Healing cannot raise health above maximum health.

#### Shield

- A shield is one-use additional durability consumed before health.
- Health is displayed in green and shields in white.
- Healing health does not restore shields.
- Multiple shields add together without a separate cap.

### 8.2 Mana and Abilities

- Every unit has an ability.
- Tanks gain 5 mana when hit by an enemy basic attack, with a 0.5-second mana-gain cooldown.
- Non-Tanks gain 10 mana when performing a basic attack against an enemy.
- A unit casts its ability upon reaching maximum mana.
- A unit cannot gain mana while its ability is active.
- Mana gained beyond the maximum is stored and granted after the ability ends.
- Each ability defines its own targeting method.
- Ability range and area are calculated from the caster's position at the time of casting.

An ability has a short pre-cast phase followed by a committed phase.

- Animation may create a pre-cast delay, but it should generally feel close to an instant cast.
- Stun or another action-blocking effect during pre-cast cancels the ability.
- A canceled ability refunds 10% of the mana spent.
- Once pre-cast ends, the committed ability resolves even if the caster later dies or becomes stunned.
- If combat ends first, all unresolved ability effects are canceled.

### 8.3 Hidden Stat: Mobility

- Every unit has a base Mobility of 1.
- Movement resolution is attempted on every 0.25-second combat tick.
- Orthogonal and diagonal steps retain path costs of 1 and 1.5 respectively.
- After a step completes, an orthogonal step applies a 1.0-second movement wait and a diagonal step applies a 1.5-second movement wait.
- Movement-speed increases and reductions modify the cooldown assigned immediately after movement: `base cooldown × (1 - total movement-speed increases + total movement-speed reductions)`.
- Multiple movement-speed increases and reductions stack additively. The final cooldown multiplier has a 5% minimum.
- The resulting movement cooldown then decreases by exactly 0.01 seconds every 0.01 seconds.

### 8.4 Combat Profile

A unit's combat profile combines four axes:

1. Distance: Melee / Ranged
2. Tempo: Heavy / Swift
3. Primary ability damage type: Physical / Magic
4. Combat role: Mage / Warrior / Assassin / Tank / Support

- Attack Range 2 or lower is Melee.
- Attack Range 3 or higher is Ranged.
- Heavy units rely on slower, larger hits.
- Swift units rely on faster, smaller hits.

Example:

```text
Melee Heavy Physical Tank - Paladin
```

---

## 9. Combat Behavior and Targeting

### 9.1 Target Selection

A unit checks for attackable enemies within range. When multiple targets are available, it uses this priority:

1. Lowest Chebyshev distance
2. Lowest absolute current health
3. Combat role priority
4. Lowest unit ID

Even while retaining a persistent target, a unit prioritizes any attackable enemy already inside its current attack range. Diagonally adjacent tiles have Chebyshev distance 1, so a melee unit attacks from its current tile instead of moving around the enemy.

Combat role priority:

```text
Assassin > Mage > Support > Warrior > Tank
```

If the current target dies or becomes untargetable, the unit immediately searches for a new target.

If the target moves out of attack range, the current attack is canceled but the unit continues to pursue that target. If the target's distance becomes at least two tiles greater than the unit's attack range, the unit drops the target and searches again.

Example: A unit with Attack Range 2 pursues its target at distance 3, but searches for a new target at distance 4 or greater.

### 9.2 Attack Resolution

- Basic attacks have no pre-attack windup.
- A melee basic attack deals damage immediately when the attack begins.
- A ranged basic attack deals damage when its projectile reaches the target.
- Basic attack projectiles do not miss due to a hit-chance roll.
- If the target dies or moves outside the attacker's range, the in-progress attack and projectile are canceled.
- Blind is the explicit exception to the rule that basic attacks do not miss.
- If both sides would score lethal hits at the same time, the player's attack resolves first.

### 9.3 Selecting a Movement Destination

When no enemy can be attacked from the current position, the unit calculates every empty tile from which it could attack the nearest enemy. It selects a destination using this priority:

1. Lowest actual A* path cost
2. Lowest Chebyshev distance from the unit's current position
3. Closest to row 8
4. Within the same row, closest to column 1

If every candidate destination is unreachable, the unit performs no other action until movement becomes possible. It recalculates its path whenever it becomes ready to move.

### 9.4 A* Paths and Direction Order

- Movement uses A* with eight-directional neighbors.
- Orthogonal movement cost is 1; diagonal movement cost is 1.5.
- A diagonal move is blocked if either adjacent orthogonal tile contains a unit or impassable terrain. Units cannot cut through corners.
- If multiple paths have the same cost, the path with fewer diagonal steps is selected.
- If all conditions are equal, a fixed neighbor-search order is used.

A* neighbor-search order:

```text
Down → Down-Left → Down-Right → Left → Right
→ Up-Left → Up-Right → Up
```

### 9.5 Movement Reservations

- Units that are ready to move act first.
- At the start of a movement tick, every living unit position is captured in one immutable board snapshot.
- A unit without an attackable target selects the nearest target from that snapshot and proposes its next tile.
- If multiple units propose the same tile, the lowest unit ID wins that reservation.
- Each losing unit treats confirmed reservations as blocked tiles, recalculates its path, and proposes another tile.
- Proposal, ID ordering, and rerouting repeat until no conflict remains or a unit has no valid route.
- Reservation planning never changes live unit positions. All valid reservations commit simultaneously after resolution finishes.
- A unit cannot enter a tile reserved by another unit through normal movement.
- A later unit may enter a tile vacated by an earlier unit during the same movement resolution.
- Two units cannot exchange occupied tiles through normal movement.
- Cyclic movement is canceled, and all involved units remain in their current tiles.

### 9.6 Forced Movement

Forced movement such as dashes, knockbacks, pulls, and teleports ignores normal movement reservations.

If the intended destination is occupied, choose an alternative using this priority:

1. Empty tile closest to the intended forced-movement destination
2. Tile closest to the moved unit's position immediately before forced movement
3. Tile closest to row 8
4. Within the same row, tile closest to column 1

#### Dash

- The dash destination must be empty.
- A dash may pass through allied units.
- Allies crossed by the dash take no damage and receive no Airborne effect.
- Enemies crossed by the dash receive the ability's specified effect and a short Airborne effect.

#### Knockback

- If another unit or the board boundary blocks the knockback path, the target moves only as far as the tile immediately before the obstruction.
- If it cannot move even one tile, it remains in place.
- A short Airborne effect is applied whether or not the target actually moved.

#### Summoning

A summoned unit can appear only on an empty tile.

### 9.7 Combat End and Stalemate

- Combat has no fixed time limit.
- Combat ends when one side has no living units.
- All unresolved projectiles and committed ability effects are removed when combat ends.
- A committed effect cannot reverse the result after the last living unit has died.

Chapter 1 nodes 1 and 2 use an onboarding safety rule. If at least one allied unit was deployed, the final living ally cannot fall below 10% of maximum Health, takes no further damage at that threshold, and the combat resolves as a player victory. An empty deployment receives no protection and loses normally.

The following events count as combat progress and reset the stalemate timer:

- A unit dies
- Either side's combined current health and shields reaches a new historical low
- A summoned unit appears or disappears
- A lasting change occurs to the set of living units, such as resurrection

Movement, target changes, mana gain, repeated healing, and damage that does not establish a new durability low do not count as progress.

If no new progress occurs for 10 seconds, combat is declared a stalemate.

- A stalemate is a player loss, not a draw.
- The player loses one life.
- Display `The battle has reached a stalemate.`
- All subsequent processing follows the normal defeat flow.

---

## 10. Status Effects

### 10.1 Stun-Type Effects

| Effect | Rule |
| --- | --- |
| Stun | Cannot perform any action for n seconds |
| Airborne | Lifted into the air and treated as stunned for n seconds |
| Root | Cannot move for n seconds |

### 10.2 General Status Effects

| Effect | Rule |
| --- | --- |
| Silence | Cannot use abilities for n seconds |
| Taunt | Nearby enemies change their attack target to this unit |
| Disarm | Cannot perform basic attacks for n seconds |
| Blind | All basic attacks miss and deal no damage for n seconds |
| Mana Burn | All mana gain is reduced by half for n seconds |

### 10.3 Stat Reductions

Stat reductions may use either flat or percentage values.

| Effect | Rule |
| --- | --- |
| Spellbreak | Reduces Magic Defense for n seconds |
| Armor Break | Reduces Physical Defense for n seconds |
| Freeze | Reduces Attack Speed for n seconds |
| Slow | Reduces movement speed for n seconds |
| Grievous Wounds | Reduces all healing, including lifesteal and direct healing, by 50% for n seconds. Does not affect shields |

Stat reductions stack. Percentage reductions are additive, and each stack has an independent duration.

Grievous Wounds is an exception:

- The 50% healing reduction does not stack in magnitude.
- Reapplication adds the new duration to the remaining duration.

### 10.4 Damage over Time

Bleed, Poison, and Burn deal a specified amount of damage every 0.5 seconds for n seconds.

- Damage-over-time effects stack.
- Each stack has an independent duration.
- The damage types of Bleed, Poison, and Burn remain to be defined.

### 10.5 Stacking and Duration

- Reapplying the same named stun-type or general status effect uses the longer of the remaining duration and the new duration.
- Different status effects can coexist.
- Stat-reduction and damage-over-time stacks each track their own duration.
- Grievous Wounds uses its separate additive-duration rule.

### 10.6 Invulnerable, Untargetable, and Stealth

#### Invulnerable

- Can still be selected as a target.
- Takes no damage.
- Cannot receive new status effects.

#### Untargetable

- Immediately drops all current attackers when the state begins.
- Cannot be selected by direct attacks or targeted abilities during the effect.
- Existing damage-over-time effects continue to deal damage.
- Area attacks can still damage the unit.
- Existing status effects remain.

#### Stealth

- Immediately drops all current attackers when the state begins.
- Ends when the stealthed unit attacks.
- Area attacks can still damage the unit.

### 10.7 Cleansing Status Effects

Most status effects can be cleansed. Airborne cannot be cleansed. Individual effects may explicitly state that they are uncleansable.

---

## 11. Post-Combat Reset

The following are reset when combat ends:

- Health
- Mana
- Shields
- Temporary stats gained during combat
- Combat status effects
- Summoned units
- Temporary combat objects and effects

Pre-combat damage caused by curse units, including Self-Harm, lasts only for that battle and is reset afterward.

Equipment relics remain attached when a unit dies in combat and are still equipped during preparation for the next battle.

---

## 12. Combining, Star Levels, and Selling

### 12.1 Combining Units

```text
Three identical one-star units → One two-star unit
Three identical two-star units → One three-star unit
```

Multiple copies of the same unit may be deployed simultaneously. However, units with the same unit ID count only once toward Lineage and Job synergy population.

### 12.2 Star-Level Stats

For the demo, promoting any 1- through 5-cost unit multiplies these base stats by 1.8 at each promotion:

- Base Health
- Base Physical Attack

A three-star unit therefore has 3.24 times the relevant base stats of its one-star version. The multiplier does not apply to current health or temporary combat bonuses. Magic Attack does not increase through star promotion.

In the future, individual 5-cost three-star units may receive unique stats and special effects.

### 12.3 Sell Prices

1-cost sell prices:

| Star level | Price |
| --- | ---: |
| One-star | 1 gold |
| Two-star | 3 gold |
| Three-star | 9 gold |

Sell prices for units costing 2 or more:

```text
One-star = Cost
Two-star = Cost × 3 - 1 gold
Three-star = Cost × 9 - 1 gold
```

Examples:

- 2-cost three-star: 17 gold
- 3-cost two-star: 8 gold

### 12.4 Selecting the Center Unit

When units combine, one center unit is chosen. The combined unit appears in that unit's position.

1. If exactly one combination component is on the battlefield, that unit is the center unit.
2. If two or more components are on the battlefield, only those battlefield units compete to become the center.
3. If every component is on the bench, the bench units compete.
4. If exactly one competing unit has equipment, it becomes the center.
5. If multiple competing units have equipment, or none do, use the following priority.

Center-unit priority:

1. Most equipped items
2. Highest current health
3. Highest Physical Attack
4. On the battlefield, closest to row 8
5. Within the same row, closest to column 1
6. On the bench, closest to the left edge

### 12.5 Equipment During Combination

- The combined unit first keeps all equipment from the center unit.
- If equipment slots remain, equipment from the other component units is equipped in ascending equipment-ID order.
- Equipment beyond the three-item limit returns to the inventory.
- If the inventory is full, excess equipment enters the floor-waiting state.

### 12.6 Equipment and Copies When Selling

- Selling a unit unequips all of its equipment and returns it to the inventory.
- Copies of a normal unit return to the pool.
- Owned copies of a unit removed with a Pool Removal Permit are deleted when sold rather than returned to the pool.

---

## 13. Relics and Equipment

Relics use Common, Rare, and Legendary rarity tiers. Boss Relics form a separate reward pool.

Relics are divided only into `Talisman Relics`, `Equipment Relics`, and `Boss Relics`. Curse Relics are not used, and all Curse Relic candidates from the reference project are discarded. Curse-related risk is handled exclusively through the Curse Unit system in Chapter 14. The internal compatibility identifier `NonEquipment` maps to the player-facing Talisman category.

### 13.1 Equipment Relics

- Use a gold border around the icon.
- Enter the inventory on acquisition.
- Are equipped to units through drag and drop.
- A unit can equip up to three equipment relics.
- Identical equipment relics may be equipped more than once.
- Selling a unit returns all equipped relics to the inventory.
- Equipment remains attached when the unit dies during combat.
- Inventory equipment uses the same click-or-drag placement model as units. A click holds the item on the pointer until the next left-click; clicking an allied unit with an open equipment slot attaches it, while a full unit, enemy, UI, or empty space cancels it back to inventory. A drag follows the pointer until release and uses the same valid/invalid target rules on drop.
- Equipped items appear as up to three small icons below the unit's Mana bar. Right-clicking an icon opens that item's tooltip.

A relic tooltip displays only its name, rarity, and effect. Equipment stats and special behavior both appear within `Effect`; the tooltip does not display Equipment category or price.

### 13.2 Talisman Relics

- Use a silver border around the icon.
- Enter the relic list at the upper-left of the screen when acquired.
- When triggered, the icon grows slightly and shakes left and right.
- Remove the former eight Talisman Relics and replace them with the 100 entries `TA-001` through `TA-100`.
- New Talisman prices are 5-8 Gold for Common, 10-13 Gold for Rare, and 15-20 Gold for Legendary.
- `Docs/TalismanRelicDesign_KR.md` and `Docs/TalismanRelicDesign_EN.md` are the detailed source of truth for Design IDs, Runtime IDs, bilingual names, rarity, prices, standard terminology, and effects.

### 13.2.1 Relic Rarity Presentation and Tooltip

- Every relic communicates rarity through both the icon background and relic-name color.
- Common uses white, Rare uses blue, and Legendary uses yellow.
- A relic tooltip displays only `Name`, `Rarity`, and `Effect`.
- Category (Equipment/Talisman), price, Design ID, and Runtime ID do not appear in the tooltip.

### 13.3 Item Remover

Using an Item Remover on a unit performs the following:

- Consume one Item Remover
- Unequip every equipment relic from that unit
- Return the removed equipment to the inventory

Item Removers remain usable during a node affected by the Saturation curse.

### 13.4 Equipment Inventory and Floor Waiting

- The equipment inventory has 20 slots.
- If acquired or returned equipment would exceed 20 slots, its icon drops onto the floor near the battlefield.
- Floor equipment is in an unusable waiting state.
- When an inventory slot opens, the earliest item dropped returns first.
- The returning item plays an effect in which it flies into the inventory.

---

## 14. Curse Units

### 14.1 Base Rules

Curse units are special shop cards that obstruct shop slots and add risk to rerolling.

- They have costs from 1 to 5.
- Their shop odds and purchase prices follow the normal rules for their cost.
- They use a distinct black-and-red card design.
- If at least one curse unit is present in the shop, the reroll button changes color.
- Curse units can be added through event prices, relic drawbacks, and enemy special effects.
- An enemy ability adds one curse copy by default unless its description states otherwise.
- Curse units cannot be deleted with a Pool Removal Permit.

Except for Illusion, buying a curse behaves like buying a normal shop card: the shop slot becomes empty. Purchasing it has no direct effect, and the curse copy immediately returns to the deck, allowing it to appear again on later rerolls.

If the player rerolls without buying a curse, that curse's effect triggers. When multiple curses are present, they resolve from the leftmost shop slot to the rightmost.

### 14.2 Curse List

| Curse | Purchasable | Effect when left unpurchased during a reroll |
| --- | --- | --- |
| Illusion | No | Occupies a shop slot with no additional effect |
| Self-Harm | Yes | Deals a small amount of damage to all allied units |
| Weight | Yes | Increases the cost of the next reroll by 1 gold |
| Seal | Yes | Prevents further rerolls during the current node |
| Proliferation | Yes | Adds one Proliferation curse of the same cost to the deck |
| Petrification | Yes | Prevents further unit repositioning during the current node |
| Saturation | Yes | Prevents equipping new equipment relics during the current node |

Additional rules:

- Self-Harm damage is not tuned high enough to kill a unit before combat.
- The reroll that triggers Seal still completes; only later rerolls are blocked.
- Existing equipment remains attached when Saturation triggers.
- Item Removers can still be used during Saturation.
- Equipment removed during Saturation cannot be re-equipped until the node ends.
- Some relics may prevent or delete curses.

---

## 15. Combat Nodes and Rewards

### 15.1 Shared Combat Information

The following enemy information is fully revealed before combat:

- Enemy formation
- Enemy synergies
- Enemy actions and special patterns
- Enemy unit roster

Right-clicking an enemy unit displays its stats and ability. The encounter structure does not enforce one specific counter composition.

Each combat node contains one battle.

### 15.2 Normal Battle Gold

| Chapter | Base gold | Random bonus | Interest |
| --- | ---: | ---: | ---: |
| 1 | 5 | 0-5 | Up to 5 |
| 2 | 7 | 2-5 | Up to 5 |
| 3 | 10 | 3-7 | Up to 5 |

### 15.3 Normal Battle Relic Rewards

- Chapter 1: 5% chance to gain a Common Talisman Relic
- Chapter 2: 5% chance to gain a Rare Talisman Relic
- Chapter 3: 5% chance to gain a Rare Talisman Relic

### 15.4 Elite Gold

| Chapter | Base gold | Random bonus | Interest |
| --- | ---: | ---: | ---: |
| 1 | 10 | 0-5 | Up to 5 |
| 2 | 10 | 2-5 | Up to 5 |
| 3 | 15 | 3-7 | Up to 5 |

### 15.5 Elite Relic Rewards

Elite encounters always grant a relic.

| Chapter | Common | Rare | Legendary |
| --- | ---: | ---: | ---: |
| 1 | 60% | 40% | 0% |
| 2 | 30% | 60% | 10% |
| 3 | 0% | 60% | 40% |

### 15.6 Boss Rewards

- Gold and unit-card rewards follow the Elite rules for the current chapter.
- The player chooses one of three Boss Relics.

### 15.7 Unit-Card Rewards

- Present three random unit candidates.
- The candidate pool includes the entire Starting Deck and Extra Deck.
- Use the cost odds for one level above the player's current level, capped at level 10.
- Each candidate displays a Small, Medium, or Large copy addition.
- The lower-right badge shows only the number of copies added by choosing that reward, not the pool's remaining or total copies.
- Choosing a candidate adds the displayed number of copies to the deck.
- The selected unit is not granted as an immediately owned unit.
- The player may skip the unit choice, with no replacement reward.

### 15.8 Defeat Rewards

The player still receives the battle's gold, unit-card reward, and chance-based relic reward after a defeat. Losses are tracked separately, and the run ends upon the third defeat.

---

## 16. Event Nodes

The demo includes five events. The pool will later expand to at least ten.

### 16.1 Magic Performance Troupe

A group introducing themselves as a magic performance troupe offers to show the player a trick.

#### Join the Performance

- Choose one unit type from the deck.
- Delete half of that unit's current copies.

#### Leave

Nothing happens.

The demo rounds the removed amount down and removes at least one copy when at least one copy remains.

### 16.2 Fountain of Change

Warning text:

```text
Warning! Something may change.
```

#### Drink the Water

- Draw 20 random actual copies from the deck.
- Curse units are included.
- Choose one unit from among them.
- Transform all current copies of the selected unit into the same number of copies of a random normal unit.
- The resulting unit type must differ from the selected type.

#### Leave

Nothing happens.

### 16.3 Altar of Purification

An altar of purification stands before the player.

#### Make an Offering

- Lose 20 gold.
- Delete every curse unit from the deck.

#### Pray

- Choose and delete one curse unit from the deck.

#### Leave

Nothing happens.

### 16.4 Abandoned Armory

The player discovers an abandoned armory.

#### Pick Up a Weapon

- Gain one Equipment Relic.
- Rarity odds are 85% Common, 15% Rare, and 0% Legendary.

#### Search the Cursed Gear

- Gain one Equipment Relic.
- Rarity odds are 0% Common, 85% Rare, and 15% Legendary.
- Add two unpurchasable curse units of random costs to the deck.

#### Leave

Nothing happens.

### 16.5 Cursed Statue

The player discovers a cursed statue.

#### Offer Gold

- Lose 10 gold.
- Nothing else happens.

#### Leave

- Gain one random curse unit.

#### Destroy It

- Change the next node into an Elite node.
- Gain two random curse units.

If the next node is already an Elite, the node does not change and only the curses are gained. Display:

```text
Laughter echoes from the statue...
```

If the next node is a Boss, disable `Destroy It`. If the player lacks enough gold, disable `Offer Gold`.

---

## 17. Deck and Shop UI

### 17.1 Deck UI

Pressing the Deck button opens one panel that switches between `Deck` and `Collection`, with `Deck` selected by default.

- `Deck` shows only unit types currently included in the player's pool. Types never added to the pool remain hidden, while types made shop-ineligible by completing a three-star unit remain visible and dimmed.
- `Collection` shows all 50 unit types possible in the current run, not unrelated units from a global database.
- Protruding `Deck` and `Collection` index tabs sit at the upper-left of the panel and visually identify the selected tab. A separate lower-left `Back` index invokes the same close behavior.
- A small window opened later always renders above small windows opened earlier.

- Four cards per row
- Upper-left: Cost
- Left area: Lineage and Job synergies
- Right area: Unit illustration
- Bottom: Name
- Lower-right circular label: Remaining copies / Total copies

Example: After buying two copies of a 5-cost unit, display `8/10`. This shows remaining pool copies, not owned copies.

The same 4:5 card layout uses different count-badge semantics by context:

- Combat Shop: Hide the count badge.
- Deck UI: Show `remaining copies / total copies`.
- Combat rewards and Wanderer unit products: Show only the copies awarded by the current choice or purchase.
- Pool-removal and event-selection cards: Show the current number of copies targeted by that action.

Sorting order:

1. Sort active units by cost.
2. Move inactive units behind all active units.
3. Sort inactive units by cost within that section.

### 17.2 Curse Presentation

- Normal unit cards use cost-based colors.
- Curse cards use a unique black-and-red design.
- The reroll button changes color whenever a curse is present in the shop.

### 17.3 Communicating Rules

- Unit-card rewards explicitly state `Add to deck.`
- The shop header displays the current level's cost odds.
- Distinct UI layouts and the tutorial explain the difference between the Combat Shop and Wanderer Shop.
- Right-clicking an allied or enemy unit displays its stats and ability. While the panel is open, left- or right-clicking anywhere that is not a unit closes it.
- Allied and enemy synergy lists are sorted by highest active tier first, then Lineage before Job at the same tier. They have no fixed item-height cap and continue downward without overlap.
- Every synergy row shows an icon for its current active tier before the synergy name. Until final art exists, a tier-colored numbered placeholder is used; later tier-specific Sprites can replace it through the documented resource path.
- Hovering a synergy row reveals an absolute extension to its left, covering other UI without reflow. It remains open while the pointer crosses between the row, extension, and portrait popup, and closes after all related regions are left. Every threshold is listed as `(threshold) effect`; only the currently applied tier is white and all other tiers are gray.
- The synergy extension shows all matching unit portraits below the name and tier, framed by unit cost. Right-clicking a portrait opens a compact name/Lineage/Job popup. Only terms unique to one synergy are explained; common combat terms are not repeated. Slime grants 1/2/3 Fragments after combat, plus the deployed Slimes' total stars above the tier baseline of 2/4/6. Every 5 Fragments are consumed to grant one random eligible Slime, and the current amount is shown. Treant text says `while Health is at maximum` rather than using shorthand.
- Every tier description is self-contained: it states recipients, trigger timing, tier values, duration or combat reset, stacking cap, and relevant boss/direct-damage/tag exceptions. The inspector does not show a shared activation-rule preamble. Long content scrolls inside the inspector without moving the synergy list.
- Unit HP and Mana fills track their live normalized values from left to right over a gray background. Basic attacks grant 10 Mana and immediately grow the blue Mana fill.
- HP and Mana bars use the same width at approximately two-thirds of their previous width while retaining their existing heights, colors, fill behavior, and styling.
- Three always-visible World Space UI equipment slots appear below Mana. Equipped slots use the same icon source as inventory and update immediately; empty slots remain visible.
- A selected or dragged unit can be sold by releasing it anywhere inside the Combat Shop panel at its current on-screen position, including its header and controls. A folded shop uses only its currently visible folded bounds; the obsolete shown-position rectangle is never a target.
- While the shown shop is a valid sale target, its card products are hidden without collapsing their layout and `+ n G` appears in their exact place. For a hidden shop, the shop remains hidden and only `Show Shop` changes to `+ n G`; sale completion preserves the previous hidden state.
- Wanderer relics are arranged horizontally. Pool Removal is a button that opens a cost/candidate/action modal with up to ten candidates in two rows of five. Selection highlights one card and grays the rest; clicking it again deselects it, and Remove without a selection reports `No card selected`.
- Unit-card rewards require card selection followed by a separate Confirm action. On Confirm, the selected card clears its selection treatment, shrinks, and flies into Deck before the claim resolves. A single normal-combat relic reward remains an immediate click claim.
- Card-transforming events show the before and after cards in a result modal.
- Route-map scrolling aligns the lowest reachable row near the viewport bottom, including the new chapter's starting row.
- Battle start automatically deploys the leftmost bench unit into a random free row-8 cell when deployment is below cap.
- Combat begins at the exact allied and enemy positions shown during preparation. Each victory immediately grants one additional Gold.
- A unit-card reward adds its listed copies to the deck pool, grants one accounted copy to the bench, and subtracts that granted copy from the pool's available count.
- Boss relic rewards are horizontal and explicitly state that only one may be selected.
- Equipment relics use a left-side, vertical-first inventory with 1.5x slots: ten slots appear in one column initially and a second ten-slot column appears to the right after the first is filled. Layout height includes slot margins and UI scaling tolerance so the tenth slot never wraps early after only nine. A persistent toggle slides the complete grid off-screen and back. Talisman and Boss Relics use an eight-column wrapping bag above it.
- A shop card that can immediately produce a two-star or three-star unit uses a yellow border and a top-left `★2` or `★3` badge. The calculation counts matching units across both board and bench.
- With a full bench, clicking such a card atomically buys the minimum number of matching visible offers needed for the immediate combination, including two-star-to-three-star chains. The transaction requires the full Gold total up front and otherwise changes no Gold, offer, pool, purchase-event, or ownership state.

### 18.8 Equipment Relic Catalog Expansion

The full bilingual equipment catalog, stable design IDs, standardized terminology, prices, stats, and effect wording are maintained in `Docs/EquipmentRelicDesign_KR.md` and `Docs/EquipmentRelicDesign_EN.md`.

- The catalog contains 47 Equipment Relics: 20 Common, 13 Rare, and 14 Legendary.
- The eleven additional Common items have no special effects and use only authored combat stats: Giant's Greatsword, Crystal Staff, Overflowing Mana Stone, Twin-Guard Emblem, Vanguard Helm, Twin-Pole Runeblade, Berserker Gauntlet, Oracle's Ring, Knight Order Insignia, Sage's Insignia, and Prism Barrier.
- Their prices remain within the confirmed Common range of 3-5 Gold and they use the existing Combat/Wanderer shop equipment path.
- An active shop lock is blue.
- Losing the last life or winning the final encounter skips combat rewards and immediately presents Game Over or Clear. Deck remains inspectable, the shop stays folded and disabled, and its blue button becomes Retry; Retry reloads the run from its initial setup.
- All 50 planned skills use delivery-specific Unity primitive feedback. Ranged basic attacks use primitive projectiles and melee basic attacks swing a primitive weapon.
- During combat, each living unit faces its current basic-attack target on the horizontal plane. When an attack or ability visual fires, its actual event target temporarily takes facing priority; dead or inactive targets are never followed.

---

## 18. Demo Content Scope

### 18.1 Confirmed Demo Systems

- Character selection
- Finalized 30-unit Starting Deck and 20-unit Extra Deck
- Unit pool and copy counts
- Combat Shop and Wanderer Shop
- Reroll, lock, level, and interest systems
- 8×8 board and nine-slot bench
- Buying, positioning, combining, and selling
- Automatic combat and reserved A* movement
- Stats, abilities, and status effects
- Content baseline for units `char_001` through `char_050`
- Baseline effects for 10 Lineages and 10 Jobs
- Equipment and Talisman Relics
- Seven curse units
- Chapter 1 and Chapter 2 node-map progression in the demo
- Normal, Elite, and Boss encounters
- Regroup and five demo events
- Rewards and lives system
- No Curse Relic category
- Korean and English localization

### 18.2 Demo Implementation Baseline

- The demo ends in victory after defeating the Chapter 2 boss.
- Korean and English Locales are included by default.
- All player-facing production text is managed through Localization Tables.
- See [Vassalia_DemoImplementationPlan_EN.md](./Vassalia_DemoImplementationPlan_EN.md) for architecture, milestones, and acceptance criteria.

### 18.3 Content Still to Be Designed

- Starting and Extra Decks for additional characters
- Final numerical tuning and detailed ability resolution for the adopted 50 units
- Playtesting and numerical review of the adopted synergy effects
- Boss Relic catalog and final playtest-based tuning for Talisman and Equipment Relics
- Normal enemy, Elite, and Boss rosters and chapter encounter compositions
- Enemy-exclusive abilities and curse-injection patterns
- Chapter difficulty and encounter tables
- Chapter 3 implementation and content for the full release

---

## 19. Unresolved and Follow-Up Design

The following items remain unconfirmed in the current source-of-truth design.

### 19.1 Balance Values

- Wanderer Shop relic rarity odds
- Final playtest-based Talisman and Equipment Relic price tuning
- Pool Removal Permit starting price and per-use increase
- Self-Harm damage
- Cost distribution of curse units
- Final balance tuning for the adopted base stats and ability scaling
- Exact values and durations for status effects
- Damage types for Bleed, Poison, and Burn
- Rounding for mana reduced by Mana Burn
- Minimum limits for Attack Speed and movement-speed reductions

### 19.2 Edge Cases

- Whether status effects applied before Invulnerability remain active and functional
- How non-targeted projectiles and special effects interact with Stealth
- Ability failure and mana handling when no valid summon tile exists
- Handling floor equipment beyond the amount the presentation can display
- Exact ordering of the third-defeat reward presentation and run termination

### 19.3 System Details

- Mid-run save, quit, and resume rules
- Tutorial sequence and information UI
- Combat camera, sound, and effect feedback
- Accessibility and input settings
- Character Extra Deck construction rules for a future gacha version

---

## 20. Current Design Definition

The deck in this game is not a hand of cards that the player directly plays during combat. The player constructs the shop deck that determines which units can appear and how many copies of each unit exist.

```text
Before combat: Buy and combine units, form synergies, and position a formation like auto chess.
During combat: Units fight automatically according to deterministic combat rules.
After combat: Choose future shop units and copy counts like a roguelike deckbuilder.
```

At every node, the player decides whether to save gold with the current deck, spend on rerolls to strengthen the immediate formation, add new units to unlock higher synergy tiers, or remove unwanted units to refine the shop pool. The accumulation of these decisions produces a different final deck and formation in every run.

---

## 21. 2026-08-09 Confirmed Amendment: Recruitment, Reinforcement, and Dynamic Shop Odds

This amendment supersedes conflicting copy-count, post-combat unit-card reward, and static high-cost shop-odds behavior elsewhere in this English mirror. The detailed source is `FeatureSpec_RecruitmentReinforcementDynamicShop_KR.md` (`FEAT-SHOP-001`).

- Recruitment and reinforcement are separate reward sessions. Reinforcement offers active units only and adds `6/5/4/2/2` total and remaining copies by cost without granting an owned unit.
- Recruitment offers three inactive units. Selecting one activates total copies `20/20/15/8/5`, grants one owned copy from that total, and reserves one separately priced appearance in the next combat shop without changing the normal five slots.
- The 4- and 5-cost rows in the level table are maximum probabilities. Actual high-cost probability linearly interpolates from authored minimums according to drawable active type count, reaching the maximum at five types. A cost with no drawable type or no remaining copies has 0% probability.
- After actual 4- and 5-cost probabilities are resolved, the remainder is redistributed across level-eligible costs 1-3 while preserving their original relative ratio. Within a cost, remaining copies determine unit weight.
- Base totals of 8 for cost 4 and 5 for cost 5 make reinforcement necessary before nine-copy three-star construction is possible; reaching nine total copies never auto-grants a three-star unit.
