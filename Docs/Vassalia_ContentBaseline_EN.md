# VASSALIA Content Adoption Baseline

## 1. Purpose

This document defines which unit, synergy, stat, ability, and relic data from `GashaGame` is adopted by `Vassalia`. The main GDD and this document take precedence over the reference project when rules conflict.

## 2. Adopted Scope

- Use `char_001` through `char_050`.
- Delete `char_051`; it cannot appear in the pool, rewards, enemies, or transformation results.
- Adopt the 50 units' names, costs, Lineages, Jobs, combat profiles, base stats, and ability concepts.
- Final assignment to the 30-unit Starting Deck and 20-unit Extra Deck remains separate content work.
- Delete all Curse Relics. Curse Units are the only curse content category.

### 2.1 Cost Distribution

| Cost | Total | Starting Deck target | Extra Deck target |
| --- | ---: | ---: | ---: |
| 1 | 11 | 8 | 3 |
| 2 | 10 | 8 | 2 |
| 3 | 11 | 4 | 7 |
| 4 | 11 | 6 | 5 |
| 5 | 7 | 4 | 3 |
| Total | 50 | 30 | 20 |

Higher-cost units and links to high-tier synergies should be prioritized for the Extra Deck.

### 2.2 Starting Deck: 30 Units

| Cost | Units |
| --- | --- |
| 1 | char_001, char_003, char_004, char_005, char_006, char_008, char_010, char_011 |
| 2 | char_012, char_013, char_014, char_016, char_017, char_018, char_019, char_020 |
| 3 | char_023, char_025, char_027, char_031 |
| 4 | char_033, char_034, char_035, char_036, char_038, char_040 |
| 5 | char_044, char_045, char_046, char_050 |

The Starting Deck contains no Commander, Ancient, or Demon Lord. It cannot reach tier 6 in any synergy that has a tier-6 threshold.

| Starting Deck Lineage population | Count |
| --- | ---: |
| Beastkin / Dark Elf / Demon / Fallen | 6 / 3 / 4 / 3 |
| Gobl / Slime / Treant / Undead | 3 / 5 / 5 / 2 |
| Ancient / Demon Lord | 0 / 0 |

| Starting Deck Job population | Count |
| --- | ---: |
| Assassin / Battle Mage / Elementalist | 4 / 2 / 3 |
| Guardian / Hunter / Necromancer | 5 / 4 / 1 |
| Shaman / Vanguard / Warrior / Commander | 3 / 3 / 5 / 0 |

### 2.3 Extra Deck: 20 Units

| Cost | Units |
| --- | --- |
| 1 | char_002, char_007, char_009 |
| 2 | char_015, char_021 |
| 3 | char_022, char_024, char_026, char_028, char_029, char_030, char_032 |
| 4 | char_037, char_039, char_041, char_042, char_043 |
| 5 | char_047, char_048, char_049 |

The Extra Deck unlocks Ancient and Demon Lord for the first time, introduces every Commander, enables Necromancer tiers 2 and 4, completes multiple tier-6 synergies, and provides multi-tag bridge units.

## 3. Stat Conversion

Use Health, Maximum Mana, Physical Attack, Magic Attack, Physical Defense, Magic Defense, Attack Range, and Lifesteal from `CharacterStatTable.asset` as the first balance baseline.

| Reference field | Current treatment |
| --- | --- |
| `maxHp` | Base Health |
| `maxMp` | Maximum Mana and ability requirement |
| `physicalAttack` | All basic attacks and physical-scaling abilities |
| `magicAttack` | Magic-scaling abilities |
| `physicalDefense`, `magicDefense` | Current damage-reduction formula |
| `attackIntervalSeconds` | Display as `Attack Speed = 1 / Attack Interval` |
| `criticalChance` | Discard; every unit starts at 20% |
| `moveIntervalSeconds` | Discard; every unit starts with Mobility 1 |
| `attackRange` | Retain; 2 or less is melee, 3 or more is ranged |
| `attackProfile` | Reference for the ability's primary damage type, not its basic attack |

All basic attacks deal physical damage. Abilities scale with Physical or Magic Attack according to the unit profile. Abilities cannot critically strike unless a synergy or relic explicitly allows it.

| Cost | Health | Max Mana | Physical Attack | Magic Attack | Physical Defense | Magic Defense | Range |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 570-1040 | 96-134 | 21-112 | 20-130 | 20-50 | 23-45 | 1-3 |
| 2 | 800-1350 | 104-142 | 27-146 | 28-168 | 31-66 | 34-60 | 1-4 |
| 3 | 1030-1660 | 112-150 | 38-180 | 37-206 | 42-82 | 45-75 | 1-4 |
| 4 | 1260-1970 | 120-158 | 46-214 | 58-244 | 53-98 | 56-90 | 1-4 |
| 5 | 1490-2280 | 146-166 | 69-248 | 68-282 | 64-114 | 67-105 | 1-4 |

## 4. Unit Roster

Combat profiles are listed as `Distance / Tempo / Ability Damage / Combat Role`. Korean display and ability names are retained as stable source identifiers until English localization is finalized.

| ID | Cost | Display name | Lineage | Job | Combat profile | Ability |
| --- | ---: | --- | --- | --- | --- | --- |
| char_001 | 1 | 잿뿔 신병 레카 | Demon | Warrior | Melee/Swift/Physical/Warrior | 잿불 돌격 베기 |
| char_002 | 1 | 오래된 송곳니 나루 | Beastkin/Ancient | Warrior | Melee/Heavy/Physical/Warrior | 고대 송곳니 각인 |
| char_003 | 1 | 빠른칼 피피 | Gobl | Assassin | Melee/Swift/Physical/Assassin | 수제 독 바르기 |
| char_004 | 1 | 돌눈 토카 | Gobl | Hunter | Ranged/Swift/Physical/Ranged Dealer | 굴절 조준탄 |
| char_005 | 1 | 이끼등 새싹병 | Treant | Guardian | Melee/Heavy/Magic/Tank | 뿌리 방벽 |
| char_006 | 1 | 말랑방패 포요 | Slime | Guardian | Melee/Heavy/Physical/Tank | 의태 갑옷 팽창 |
| char_007 | 1 | 불씨뿔 베이라 | Demon | Vanguard/Battle Mage | Melee/Heavy/Magic/Mage | 불씨 방어권 |
| char_008 | 1 | 창백한 불꽃 루메 | Undead | Elementalist | Ranged/Swift/Magic/Mage | 창백한 연쇄불 |
| char_009 | 1 | 무덤 견습생 이렌 | Fallen | Necromancer | Ranged/Heavy/Magic/Support | 무덤에서 일어나 |
| char_010 | 1 | 마력방울 미루 | Slime | Battle Mage | Melee/Swift/Magic/Mage | 산성 거품 연타 |
| char_011 | 1 | 깃방울 치리 | Beastkin | Shaman | Ranged/Swift/Magic/Support | 전투의 고음 |
| char_012 | 2 | 황혼검 카이엔 | Dark Elf | Warrior | Melee/Swift/Physical/Warrior | 황혼 결투식 |
| char_013 | 2 | 젤검 겔다 | Slime | Warrior | Melee/Heavy/Physical/Warrior | 젤리 대검 붕괴 |
| char_014 | 2 | 검은꼬리 닉스 | Demon | Assassin | Melee/Swift/Physical/Assassin | 보급로 절단 |
| char_015 | 2 | 달시위 세린 | Dark Elf | Hunter/Elementalist | Ranged/Heavy/Magic/Ranged Dealer | 월광 관통시 |
| char_016 | 2 | 꿀방패 보룬 | Beastkin | Guardian | Melee/Heavy/Physical/Tank | 꿀방패 포옹 |
| char_017 | 2 | 부러진 날개 헬가 | Fallen | Vanguard | Melee/Heavy/Physical/Warrior | 꺾인 날개 돌격 |
| char_018 | 2 | 뿌리젤 늪꼬마 | Slime/Treant | Vanguard | Melee/Swift/Magic/Tank | 늪뿌리 휘감기 |
| char_019 | 2 | 잎불 솔라 | Treant | Elementalist | Ranged/Heavy/Magic/Mage | 태양잎 폭발 |
| char_020 | 2 | 혼령젤 모르비 | Slime | Necromancer | Ranged/Swift/Magic/Support | 조용한 장례식 |
| char_021 | 2 | 휘파람 대장 노크 | Gobl/Undead | Commander | Ranged/Swift/Magic/Support | 명예의 재돌격 |
| char_022 | 3 | 백골창 모르칸 | Undead | Warrior | Melee/Heavy/Physical/Warrior | 골갑 돌파 |
| char_023 | 3 | 밤걸음 벨리스 | Dark Elf | Assassin | Melee/Swift/Physical/Assassin | 그림자 문 |
| char_024 | 3 | 붉은활 카엘 | Demon | Hunter | Ranged/Heavy/Physical/Ranged Dealer | 영혼 수확 화살 |
| char_025 | 3 | 긴수염 미리야 | Beastkin | Hunter | Ranged/Swift/Physical/Ranged Dealer | 고양이눈 연사 |
| char_026 | 3 | 맹세갑 가로스 | Undead | Guardian | Melee/Heavy/Physical/Tank | 맹세의 뼈성벽 |
| char_027 | 3 | 돌엄니 토르가 | Beastkin | Vanguard | Melee/Heavy/Physical/Tank | 돌엄니 돌파 |
| char_028 | 3 | 성채 메이드 A-17 | Ancient | Elementalist | Ranged/Swift/Magic/Mage | 성채 방어 프로토콜 |
| char_029 | 3 | 돌격장 도키 | Gobl | Necromancer | Ranged/Swift/Magic/Support | 다시 뛰어, 고블린들아 |
| char_030 | 3 | 장막대장 리트라 | Dark Elf | Battle Mage/Commander | Melee/Heavy/Magic/Mage | 장막 결투 명령 |
| char_031 | 3 | 뿌리노래 네무 | Treant | Shaman | Ranged/Swift/Magic/Support | 땅맥의 합창 |
| char_032 | 3 | 검은깃발 로웬 | Fallen | Commander | Ranged/Swift/Physical/Support | 흑기 전술 지시 |
| char_033 | 4 | 태양갈기 라그나 | Beastkin | Warrior | Melee/Heavy/Physical/Warrior | 태양갈기 처단 |
| char_034 | 4 | 잔상 세이블 | Undead | Assassin | Melee/Swift/Magic/Assassin | 뒤늦은 상처 |
| char_035 | 4 | 철궁 브라카 | Gobl | Hunter | Ranged/Heavy/Physical/Ranged Dealer | 공성 철궁 |
| char_036 | 4 | 문뿔 드로마크 | Demon | Guardian | Melee/Heavy/Physical/Tank | 요새 계약문 |
| char_037 | 4 | 방책파괴 바르쿨드 | Treant | Vanguard | Melee/Heavy/Physical/Tank | 고목 공성추 |
| char_038 | 4 | 예언의 날개 에렐 | Fallen | Elementalist | Ranged/Heavy/Magic/Mage | 예언의 균열 |
| char_039 | 4 | 묘지젤 라크리모사 | Slime | Necromancer | Ranged/Heavy/Magic/Support | 해골 지팡이 망령파 |
| char_040 | 4 | 룬손 베르단트 | Treant | Battle Mage | Melee/Heavy/Magic/Mage | 대지 룬 폭발 |
| char_041 | 4 | 피향로 말파 | Demon | Shaman | Ranged/Heavy/Magic/Support | 피의 군세 의식 |
| char_042 | 4 | 가시예언 닉사라 | Dark Elf | Shaman | Ranged/Swift/Magic/Support | 가시점 예언 |
| char_043 | 4 | 줄무늬 장군 사이라 | Beastkin | Commander | Ranged/Swift/Physical/Support | 결투 구역 지정 |
| char_044 | 5 | 붉은군주 발라쿠스 | Demon | Warrior | Melee/Heavy/Physical/Warrior | 붉은 군주의 처형식 |
| char_045 | 5 | 황혼망토 세라피나 | Dark Elf | Hunter | Ranged/Heavy/Physical/Ranged Dealer | 황혼 표식 일제사 |
| char_046 | 5 | 만피갑 아이기라 | Beastkin | Guardian | Melee/Heavy/Physical/Tank | 만피갑 전개 |
| char_047 | 5 | 빈날개 보드레이크 | Undead | Vanguard | Melee/Heavy/Magic/Tank | 무덤바람 추락 |
| char_048 | 5 | 반인반마 멀린 | Demon Lord | Elementalist | Ranged/Heavy/Magic/Mage | 청염 대마법진 |
| char_049 | 5 | 고룡 조언가 오르페온 | Ancient | Battle Mage | Melee/Heavy/Magic/Mage | 고룡 강화식 |
| char_050 | 5 | 식월맹세 브륀힐드 | Fallen | Shaman | Ranged/Heavy/Magic/Support | 식월의 축복 |

## 5. Ability Conversion

- Use the original target rule, visual type, primary multiplier, and secondary effects as the first prototype.
- Convert `AttackSlow` to Freeze and `MoveSlow` to Slow.
- Convert `DefenseDown` to Armor Break for physical-primary abilities and Spellbreak for magic-primary abilities.
- Map `Stun`, `Taunt`, and `Silence` directly.
- Register `Mark`, `DamageAmp`, `DamageReduction`, `AttackUp`, `AttackDown`, and `MoveHaste` as explicit buff/debuff effects.
- Remove the old default that allowed non-magic abilities to critically strike.
- Specify whether every ability using a `Summon` visual creates a real unit. Real summons follow empty-tile and post-combat deletion rules.

### 5.1 Ability Prototype Effects

Multipliers scale with the Physical or Magic Attack selected by the unit profile. Additional damage resolves separately from the primary hit.

| ID | Primary target and effect | Secondary effect |
| --- | --- | --- |
| char_001 | Current target dash, x1.35 | Damage taken +10% for 2.5s |
| char_002 | Enemy-path beam, x1.55 | Path damage x0.42 |
| char_003 | Current target, x1.30 | Freeze 22% for 4s |
| char_004 | Farthest enemy projectile, x1.45 | Mark 12% for 4s |
| char_005 | Self-centered area, x0.95 | Nearby ally shield 13%; area damage x0.38 |
| char_006 | Self-centered area, x1.05 | Self shield 22%; Slow 25% for 2s |
| char_007 | Enemy-path burst, x1.50 | Self shield 10%; path damage x0.35 |
| char_008 | Nearest enemies, x1.20 | Additional damage x0.45 |
| char_009 | Lowest-HP ally area, x0.95 | Heal 30%+10; shield 6%; real summon status requires review |
| char_010 | Self-centered area, x1.25 | Damage x0.36; Spellbreak 12% for 3s |
| char_011 | Ally cluster, x0.80 | Heal 24%+8; Attack +10% for 3s |
| char_012 | Current target, x1.50 | Armor Break 10% for 3s |
| char_013 | Current-target area, x1.35 | Area damage x0.48 |
| char_014 | Dash to farthest enemy, x1.60 | Damage taken +15% for 3s |
| char_015 | Enemy-path beam, x1.65 | Path damage x0.50; Mark 12% for 4s |
| char_016 | Lowest-HP ally | Area shield 18%; damage taken -18% for 2.5s |
| char_017 | Enemy-path dash, x1.55 | Path damage x0.45; Slow 20% for 2s |
| char_018 | Current-target area, x1.00 | Slow 35% for 3s; self shield 8% |
| char_019 | Enemy cluster, x1.55 | Area damage x0.50 |
| char_020 | Lowest-HP enemy, x1.05 | Low-HP enemy damage x0.36; Slow 25% for 3s |
| char_021 | Ally cluster, x0.85 | Attack +13% for 4s; enemy-frontline damage x0.32 |
| char_022 | Enemy frontline, x1.55 | Frontline damage x0.45 |
| char_023 | Dash to lowest-HP enemy, x1.75 | Damage taken +18% for 3s |
| char_024 | Lowest-HP enemy, x1.85 | Mark 18% for 4s |
| char_025 | Nearest enemies, x1.10 | Additional damage x0.40 |
| char_026 | Self-centered area, x1.00 | Nearby ally shield 18%; area damage x0.38 |
| char_027 | Enemy-path dash, x1.45 | Path damage x0.42; Freeze 18% for 2.5s |
| char_028 | Highest-Attack enemies, x1.25 | Additional damage x0.44 |
| char_029 | Enemy cluster, x1.05 | Damage x0.42; Slow 20% for 2s; real summon status requires review |
| char_030 | Enemy path, x1.45 | Path damage x0.40; nearby ally Attack +14% for 3.5s |
| char_031 | Ally cluster, x0.90 | Heal 34%+12; enemy-cluster damage x0.28 |
| char_032 | Strongest ally's target area, x0.85 | Team Attack +10% for 3s; area damage x0.34 |
| char_033 | Current target, x2.05 | Stun for 1s |
| char_034 | Dash among lowest-HP enemies, x1.45 | Additional damage x0.48 |
| char_035 | Enemy-path beam, x2.00 | Path damage x0.62; Mark 16% for 4s |
| char_036 | Self-centered area, x1.20 | Self shield 26%; area damage x0.45 |
| char_037 | Enemy-frontline dash, x1.55 | Frontline damage x0.48; Slow 30% for 3s |
| char_038 | Enemy cluster, x1.60 | Damage x0.58; Freeze 18% for 3s |
| char_039 | Current-target area, x1.40 | Damage x0.45; Spellbreak 18% for 4s |
| char_040 | Enemy-path burst, x1.55 | Path damage x0.48; Spellbreak 18% for 3.5s |
| char_041 | Ally cluster, x0.85 | Attack +18% for 4.5s; enemy-cluster damage x0.34 |
| char_042 | Highest-Attack enemies, x1.10 | Damage x0.40; Attack -16% for 4s |
| char_043 | Strongest ally's target area, x0.95 | Damage x0.42; damage taken +16% for 3.5s |
| char_044 | Enemy frontline, x2.15 | Frontline damage x0.70; current target damage taken +18% for 3s |
| char_045 | Highest-HP enemies, x1.75 | Damage x0.58; Mark 20% for 4s |
| char_046 | Self-centered area, x1.05 | Nearby ally shield 24%; damage taken -18% for 3s; damage x0.38 |
| char_047 | Enemy cluster, x1.60 | Damage x0.55; Slow 35% for 3s; self shield 12% |
| char_048 | Enemy cluster, x1.95 | Damage x0.80; Freeze 22% for 3.5s |
| char_049 | Enemy-path burst, x1.60 | Self shield 18%; Attack +20% for 4s; path damage x0.52 |
| char_050 | Lowest-HP ally area, x0.90 | Heal 48%+18; Attack +18% for 4s; enemy-cluster damage x0.32 |

## 6. Synergy Baseline

Bench units do not count. Duplicate unit IDs count once. Multi-tag units contribute once to each tag. Synergies lock at combat start.

### 6.1 Lineages

| Lineage | Tiers | Adopted effect |
| --- | --- | --- |
| Demon | 3/5/7 | Demon Physical Attack +8/16/28%; allied deaths grant +2/3/5%, up to 5/6/8 stacks |
| Slime | 2/4/6 | Gain 1/2/3 Slime Fragments after combat; if deployed Slimes have more than 2/4/6 total stars, gain the excess as additional Fragments; every 5 Fragments grant one random eligible Slime |
| Undead | 2/4/6 | Team Lifesteal +3/6/10%; Undead gain +6/12/20% instead |
| Gobl | 1/3/5 | Basic attacks grant +2/3/4% Attack Speed, up to 4/6/8 stacks; kills grant +20/35/50% Physical Attack and Move Speed for 2 seconds |
| Dark Elf | 2/4/6 | Mark 1/3/5 enemies at combat start; marked targets take +20/30/50% damage |
| Beastkin | 2/4/6/8 | Max Health +8/12/24/40%, Physical Attack +10/18/24/32%, Attack Speed +8/15/30/40% |
| Fallen | 2/4 | Reduce 1/2 enemies' current HP by 20/50%; the same ratio applies to bosses and cannot reduce below 1 |
| Treant | 2/4/6 | Restore 1/2/4% Max Health each second; at full Health gain 2/4/6 Mana instead |
| Ancient | 1/3 | Basic attacks grant +5/8 Mana; after casting gain +20/35% Attack Speed for 2 seconds |
| Demon Lord | 1 | Deployed Demon Lord gains +25% Physical and Magic Attack and +20% Max HP |

The former two-or-more deactivation rule is removed because only one Demon Lord remains after deleting `char_051`.

### 6.2 Jobs

| Job | Tiers | Adopted effect |
| --- | --- | --- |
| Guardian | 2/4/6 | Allies gain +15/30/50 Physical and Magic Defense; Guardians gain +30/60/100 instead |
| Vanguard | 2/4/6 | Gain a 12/22/30% Max Health shield for 8 seconds; when it ends or breaks, gain +10/15/20% Physical Attack for the combat |
| Warrior | 2/4/6 | Basic attacks have a 12/22/35% chance to make an additional basic attack |
| Hunter | 2/4/6 | Range +1; +3/5/8% damage per tile, capped at +15/30/40% |
| Assassin | 2/4 | Team Critical Chance +5/10%; Assassin abilities can critically strike |
| Elementalist | 2/4/6 | Team required Mana -8/14/22; casting grants a 4/6/8% max-HP shield for 4 seconds |
| Necromancer | 2/4 | Revive the first 1/2 allied deaths at 50/40% max HP, once per unit |
| Battle Mage | 2/4 | Battle Mage ability hits Stun for 1.0/1.5 seconds |
| Shaman | 1/3/5 | Shaman casts grant all allies +1/2/3% Magic Attack, up to 3/5/8 stacks |
| Commander | 2/4 | Team Max HP +5/10% |

The old `Warlock` synergy is renamed and retargeted to `Battle Mage`, which is the Job actually used by the roster.

## 7. Relic Adoption

Only three relic categories are used:

- Talisman Relics: economy, shops, rerolls, pool shaping, formations, synergies, combat triggers, rewards, and routes
- Retire the former eight Talismans. `TalismanRelicDesign_KR.md` and `TalismanRelicDesign_EN.md` define the detailed catalog of 100 replacements.
- Equipment Relics: unit-bound stats and effects, up to three per unit
- Boss Relics: effects that substantially alter run rules or build limits

Reconsider legacy relics tied to the bench, rerolls, or equipment slots because all three systems exist in the current design. Prioritize shop economy, 8x8 formation effects, synergy modifiers, combat event triggers, stat equipment, deployment-cap increases, reward choices, rarity odds, and node manipulation.

Discard:

- Every Curse Relic
- Hand, card-draw, and card-mana effects that do not map to the shop deck
- Effects tied to absent resources or slots with little conversion value

A Talisman or Boss Relic may still add Curse Units as a drawback. This does not create a Curse Relic category.

## 8. Source Priority

1. `Vassalia_GDD_EN.md`
2. This document
3. `GashaGame/Assets/Resources/AutoBattler/CharacterStatTable.asset`
4. The 50 unit ability definitions in `GashaGame/Assets/Scripts/Gameplay/AutoBattler/AutoBattleCombat.cs`
5. The 51-unit roster, combat-profile, synergy, and relic documents under `GashaGame/Docs`

Reference values and implementations are initial baselines, not final balance values.
