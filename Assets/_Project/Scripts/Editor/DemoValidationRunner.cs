using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Vassalia.Combat;
using Vassalia.Content;
using Vassalia.Presentation;
using Vassalia.Run;
using Vassalia.Localization;
using UnityEditor;
using UnityEngine;

namespace Vassalia.Editor
{
    public static class DemoValidationRunner
    {
        [MenuItem("VASSALIA/Validate Demo")]
        public static void Validate()
        {
            var units = DemoContentSeeds.CreateUnits();
            Require(units.Count == 50, "Roster must contain 50 units.");
            Require(units.Select(unit => unit.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 50, "Unit IDs must be unique.");
            Require(DemoContentSeeds.StartingUnitIds.Length == 30, "Starting Deck must contain 30 unit types.");
            Require(DemoContentSeeds.ExtraUnitIds.Length == 20, "Extra Deck must contain 20 unit types.");
            Require(!DemoContentSeeds.StartingUnitIds.Intersect(DemoContentSeeds.ExtraUnitIds, StringComparer.OrdinalIgnoreCase).Any(),
                "Starting and Extra decks must not overlap.");
            Require(CostCounts(units, DemoContentSeeds.StartingUnitIds).SequenceEqual(new[] { 8, 8, 4, 6, 4 }),
                "Starting Deck cost distribution is invalid.");
            Require(CostCounts(units, DemoContentSeeds.ExtraUnitIds).SequenceEqual(new[] { 3, 2, 7, 5, 3 }),
                "Extra Deck cost distribution is invalid.");
            Require(ShopOddsTable.IsValid(), "Every shop odds row must total 100.");
            Require(UnitPoolState.BaseCopies(1) == 20 && UnitPoolState.BaseCopies(2) == 20 &&
                    UnitPoolState.BaseCopies(3) == 15 && UnitPoolState.BaseCopies(4) == 8 && UnitPoolState.BaseCopies(5) == 5,
                "Unit pool copy table is invalid.");
            ValidateDynamicShopAndGrowth(units);
            ValidateEarlyProgressionAndAtomicPurchase(units);
            ValidateAuthoredEncounters(units);

            RunMapValidation();

            ValidateCombatSkills(units);
            ValidateBespokeSkillBehaviors();
            ValidateChar004RunPersistence(units);
            ValidateTalismanCatalog();
            ValidateCombatTalismans(units);
            ValidateEquipmentCatalog(units);
            ValidateCloseRangeTargeting(units);
            ValidateSimultaneousMovement(units);
            ValidateRewardAndTerminalFlow();
            ValidateUnifiedCombatRewards(units);
            ValidateSynergyDescriptions();
            ValidateCombatFacing();
            RunCombatStability(units);
            Debug.Log("DEMO_VALIDATION_OK: content, decks, authored Normal/Elite/Boss encounter pools, dynamic shop A-J, recruitment/reinforcement accounting, reservation lifetime, pool regressions, early XP lock, Chapter-1 onboarding combat protection, atomic full-bench 2-to-3-star purchase, 200 branching maps, detailed synergy descriptions, target-facing presentation, close-range targeting, simultaneous movement reservations, victory Gold, terminal reward skipping, additive speed-adjusted movement cooldowns with fixed 0.01-second ticks, 50 skill casts, and 30 deterministic combats passed.");
        }

        private static void ValidateEarlyProgressionAndAtomicPurchase(IReadOnlyList<UnitDefinition> units)
        {
            var progression = new DemoRunState(28101);
            Require(!progression.CanPurchaseExperience && progression.EarlyCombatProtectionEnabled,
                "AC-DEMO-015-EARLY-LOCK failed: Chapter 1 node 1 must lock XP and enable protection.");
            SetAutoProperty(progression, "CurrentMapNode", progression.NodeMap.GetFloor(2).First());
            Require(!progression.CanPurchaseExperience && progression.EarlyCombatProtectionEnabled,
                "AC-DEMO-015-EARLY-LOCK failed: Chapter 1 node 2 must lock XP and enable protection.");
            SetAutoProperty(progression, "CurrentMapNode", progression.NodeMap.GetFloor(3).First());
            Require(progression.CanPurchaseExperience && !progression.EarlyCombatProtectionEnabled,
                "AC-DEMO-015-EARLY-LOCK failed: Chapter 1 node 3 must enable XP and disable protection.");

            var protectedUnit = new OwnedUnit(28101, units.First(unit => unit.Cost == 1), 24)
            {
                Zone = PlacementZone.Board,
                Slot = 24
            };
            var strongEnemy = units.OrderByDescending(unit => unit.BaseStats.physicalAttack + unit.BaseStats.magicAttack).First();
            var protectedCombat = new CombatSimulation(28102, new[] { protectedUnit },
                new[] { new EnemyCombatantSeed(strongEnemy, 3, EnemyBoardCoordinate.D1) }, 0f, null,
                int.MaxValue, true);
            for (var tick = 0; tick < 600 && !protectedCombat.IsComplete; tick++)
                protectedCombat.Update(CombatSimulation.TickDuration);
            var lastAlly = protectedCombat.Units.Single(unit => !unit.Enemy);
            Require(protectedCombat.IsComplete && protectedCombat.PlayerWon && lastAlly.Alive &&
                    lastAlly.Health + .01f >= lastAlly.MaxHealth * .1f,
                "AC-DEMO-005-EARLY-SAFETY failed: a deployed final ally must survive at 10% and win.");

            var emptyCombat = new CombatSimulation(28103, Array.Empty<OwnedUnit>(),
                new[] { strongEnemy }, 0f, null, int.MaxValue, true);
            emptyCombat.Update(CombatSimulation.TickDuration);
            Require(emptyCombat.IsComplete && !emptyCombat.PlayerWon,
                "AC-DEMO-005-EARLY-SAFETY failed: an empty deployment must lose normally.");

            var purchaseUnit = units.First(unit => unit.Cost == 1);
            var purchaseState = CreateFullBenchThreeStarPurchaseState(28104, units, purchaseUnit, 100);
            var plan = purchaseState.GetShopPurchasePlan(0);
            Require(plan.CanUpgrade && plan.ResultStar == 3 && plan.RequiredShopCopies == 3 &&
                    plan.CanPurchaseWithFullBench && plan.CanAfford,
                "AC-DEMO-004-ATOMIC-COMBINE failed: highlight plan must expose the minimum three-copy 3-star chain.");
            var goldBefore = purchaseState.Gold;
            Require(purchaseState.Buy(0, out _),
                "AC-DEMO-004-ATOMIC-COMBINE failed: full-bench atomic purchase was rejected.");
            Require(purchaseState.Gold == goldBefore - plan.TotalCost &&
                    purchaseState.Shop.Take(3).All(offer => offer.Sold) &&
                    purchaseState.OwnedUnits.Count(unit => unit.Definition.Id == purchaseUnit.Id && unit.Star == 3) == 1,
                "AC-DEMO-004-ATOMIC-COMBINE failed: purchase execution diverged from its shared plan.");

            var insufficient = CreateFullBenchThreeStarPurchaseState(28105, units, purchaseUnit, plan.TotalCost - 1);
            var insufficientGold = insufficient.Gold;
            var insufficientOwned = insufficient.OwnedUnits.Count;
            Require(!insufficient.Buy(0, out var reason) && reason == "system.not_enough_gold" &&
                    insufficient.Gold == insufficientGold && insufficient.OwnedUnits.Count == insufficientOwned &&
                    insufficient.Shop.Take(3).All(offer => !offer.Sold),
                "AC-DEMO-004-ATOMIC-COMBINE failed: insufficient Gold must leave the transaction unchanged.");
        }

        private static DemoRunState CreateFullBenchThreeStarPurchaseState(int seed,
            IReadOnlyList<UnitDefinition> units, UnitDefinition purchaseUnit, int gold)
        {
            var state = new DemoRunState(seed);
            SetAutoProperty(state, "Gold", gold);
            var ownedField = typeof(DemoRunState).GetField("ownedUnits", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(ownedField?.GetValue(state) is List<OwnedUnit>, "Missing owned-unit validation list.");
            var owned = (List<OwnedUnit>)ownedField.GetValue(state);
            owned.Clear();
            owned.Add(new OwnedUnit(1, purchaseUnit, 0) { Star = 2 });
            owned.Add(new OwnedUnit(2, purchaseUnit, 1) { Star = 2 });
            var filler = units.First(unit => unit.Id != purchaseUnit.Id);
            for (var slot = 2; slot < DemoRunState.BenchSize; slot++)
                owned.Add(new OwnedUnit(slot + 1, filler, slot));

            var shopField = typeof(DemoRunState).GetField("shop", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(shopField?.GetValue(state) is ShopOffer[], "Missing shop validation array.");
            var offers = (ShopOffer[])shopField.GetValue(state);
            for (var index = 0; index < offers.Length; index++)
                offers[index] = index < 3 ? new ShopOffer { Unit = purchaseUnit } : new ShopOffer { Unit = filler, Sold = true };
            return state;
        }

        private static void ValidateAuthoredEncounters(IReadOnlyList<UnitDefinition> units)
        {
            Require(EncounterStageUtility.GetStageFromNode(1) == EncounterStage.Stage1 &&
                    EncounterStageUtility.GetStageFromNode(3) == EncounterStage.Stage1 &&
                    EncounterStageUtility.GetStageFromNode(4) == EncounterStage.Stage2 &&
                    EncounterStageUtility.GetStageFromNode(15) == EncounterStage.Stage5,
                "Encounter node-to-stage mapping is invalid.");
            Require(EnemyBoardCoordinateUtility.GetCombatRow(EnemyBoardCoordinate.A1) == 0 &&
                    EnemyBoardCoordinateUtility.GetCombatColumn(EnemyBoardCoordinate.A8) == 7 &&
                    EnemyBoardCoordinateUtility.GetCombatRow(EnemyBoardCoordinate.D1) == 3,
                "Enemy A1..D8 coordinate mapping is invalid.");

            var pools = EncounterSelector.LoadPools();
            Require(pools.Count == 22, "Validation content must contain ten Normal, ten Elite, and two Boss pools.");
            Require(pools.GroupBy(pool => (pool.Chapter, pool.EncounterKind,
                        pool.EncounterKind == EnemyEncounterKind.Boss ? EncounterStage.Stage5 : pool.Stage))
                    .All(group => group.Count() == 1),
                "Chapter + Kind + Stage Encounter Pool combinations must be unique.");
            Require(pools.All(pool => pool.ValidateData().Count == 0), "Every Encounter Pool must pass data validation.");
            Require(pools.SelectMany(pool => pool.Encounters).Distinct().Count() == 44,
                "Validation content must contain forty-four pooled Encounter assets.");
            Require(pools.SelectMany(pool => pool.Encounters).All(encounter => encounter.ValidateData().Count == 0),
                "Every authored Encounter must pass data validation.");

            for (var chapter = 1; chapter <= 2; chapter++)
            for (var node = 1; node <= 15; node++)
            {
                ValidateEncounterSelection(pools, units, chapter, node, RunNodeType.Combat);
                ValidateEncounterSelection(pools, units, chapter, node, RunNodeType.Elite);
            }
            for (var chapter = 1; chapter <= 2; chapter++)
                ValidateEncounterSelection(pools, units, chapter, 16, RunNodeType.Boss);
        }

        private static void ValidateEncounterSelection(IReadOnlyList<EnemyEncounterPoolSO> pools,
            IReadOnlyList<UnitDefinition> units, int chapter, int node, RunNodeType nodeType)
        {
            var random = new RunRandom(chapter * 10000 + node * 10 + (int)nodeType);
            Require(EncounterSelector.TrySelect(pools, chapter, node, nodeType, random, out var encounter, out var error),
                $"{nodeType} Encounter selection failed for Chapter {chapter}, Node {node}: {error}");
            Require(encounter.TryBuildCombatants(units, out var seeds, out error) && seeds.Count > 0,
                $"Encounter runtime resolution failed for '{encounter.name}': {error}");
            var simulation = new CombatSimulation(30000 + chapter * 100 + node, Array.Empty<OwnedUnit>(), seeds);
            var runtimeEnemies = simulation.Units.Where(unit => unit.Enemy).ToList();
            Require(runtimeEnemies.Count == seeds.Count, "Combat Simulation must create every authored Enemy.");
            for (var index = 0; index < seeds.Count; index++)
                Require(runtimeEnemies[index].Definition == seeds[index].Definition &&
                        runtimeEnemies[index].Star == seeds[index].Star &&
                        runtimeEnemies[index].Row == seeds[index].Row &&
                        runtimeEnemies[index].Column == seeds[index].Column &&
                        runtimeEnemies[index].Equipment.Count == seeds[index].Equipment.Count,
                    "Combat Simulation did not preserve authored Unit, Star, Equipment, or Coordinate data.");
        }

        private static void ValidateTalismanCatalog()
        {
            var talismans = DemoRelicCatalog.TalismanRelics;
            Require(talismans.Count == 100, "Talisman catalog must contain exactly 100 definitions.");
            Require(talismans.All(item => item.Category == RelicCategory.NonEquipment),
                "Every authored Talisman must use the NonEquipment category.");
            Require(talismans.Select(item => item.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 100,
                "Talisman runtime IDs must be unique.");
            Require(talismans.Select(item => item.DesignId).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 100,
                "Talisman design IDs must be unique.");
            Require(talismans.All(item => item.DesignId.StartsWith("TA-", StringComparison.Ordinal)),
                "Every Talisman must have a stable TA design ID.");
            Require(talismans.All(item => item.Price >= (item.Rarity == RelicRarity.Common ? 5 : item.Rarity == RelicRarity.Rare ? 10 : 15) &&
                                          item.Price <= (item.Rarity == RelicRarity.Common ? 8 : item.Rarity == RelicRarity.Rare ? 13 : 20)),
                "Talisman prices must stay inside Common 5-8, Rare 10-13, and Legendary 15-20 Gold.");
            var removed = new[] { "kids_meal", "stamp_card", "lost_and_found", "regular_coupon_book",
                "elite_business_card", "pity_receipt", "sealed_treasure_chest", "black_friday_flyer" };
            Require(!talismans.Any(item => removed.Contains(item.Id)), "All eight prototype Talismans must be removed.");
            Require(TalismanRelicCatalog.Entries.All(item => !string.IsNullOrWhiteSpace(item.KoreanName) &&
                                                              !string.IsNullOrWhiteSpace(item.EnglishName) &&
                                                              !string.IsNullOrWhiteSpace(item.KoreanEffect) &&
                                                              !string.IsNullOrWhiteSpace(item.EnglishEffect)),
                "Every Talisman must have Korean and English authored copy.");
            var combatIds = new[] { "frontline_banner","backline_mana_lantern","loners_badge","paired_knot",
                "shieldwall_blueprint","arcane_chorus_score","corner_scope","heart_of_formation","wedge_formation_crest","open_lane_map",
                "first_funeral_bell","first_victory_bell","opening_drumstick","long_battle_hourglass","feather_of_vengeance",
                "execution_drum","tenth_beat","emergency_flare","starlight_sample_board","underdog_pennant","mages_ink",
                "surplus_mana_battery","cracked_guardstone","precision_gear","spellward_talisman","loose_shackle","chime_of_cleansing",
                "cruel_needle","healers_thread","black_flame_seal","demonic_ashtray","slime_coin_pouch","undead_shroud",
                "gobl_stopwatch","darkmoon_wax_seal","beastkin_sachet","broken_black_feather","worldtree_dew_vial",
                "ancient_gearplate","minor_demon_lord_decree","guardian_crest","broken_vanguard_spear","warriors_second_grip",
                "hunters_windfeather","assassins_black_coin","elemental_prism","gravekeepers_nail","battlemage_lightning_ring",
                "shamans_tuning_fork","commanders_field_flag" };
            var combatPrices = new[] { 7,7,6,6,11,11,12,13,18,10,6,6,7,12,11,7,12,11,8,17,20,12,6,13,19,
                7,11,12,13,20,12,11,12,10,17,11,12,11,13,18,11,11,12,12,11,13,12,17,12,13 };
            var combatEntries = TalismanRelicCatalog.Entries.Skip(30).Take(50).ToArray();
            Require(combatEntries.Select(item => item.RuntimeId).SequenceEqual(combatIds) &&
                    combatEntries.Select(item => item.Price).SequenceEqual(combatPrices) &&
                    combatEntries.Select(item => item.DesignId).SequenceEqual(Enumerable.Range(31, 50).Select(number => $"TA-{number:000}")),
                "TA-031..TA-080 IDs and prices must match the authored combat-Talisman contract.");
        }

        private static void ValidateCombatTalismans(IReadOnlyList<UnitDefinition> units)
        {
            RelicDefinition Relic(string id) => DemoRelicCatalog.TalismanRelics.First(item => item.Id == id);
            var players = new[]
            {
                new OwnedUnit(92001, units[0], 24) { Zone = PlacementZone.Board, Slot = 24 },
                new OwnedUnit(92002, units[1], 0) { Zone = PlacementZone.Board, Slot = 0 }
            };
            var relics = new[] { Relic("frontline_banner"), Relic("backline_mana_lantern"),
                Relic("opening_drumstick"), Relic("underdog_pennant") };
            var simulation = new CombatSimulation(9200, players, new[] { units[2], units[3], units[4] }, 0f, relics);
            var front = simulation.Units.First(unit => unit.Id == 92001);
            var back = simulation.Units.First(unit => unit.Id == 92002);
            Require(front.Shield >= front.MaxHealth * .099f, "Frontline Banner must grant its opening Shield.");
            Require(back.Mana >= 15f, "Backline Mana Lantern must grant 15 Starting Mana.");
            Require(front.EffectiveAttackSpeed >= front.AttackSpeed * 1.149f,
                "Opening Drumstick must grant 15% Attack Speed.");
            Require(front.MaxHealth > units[0].BaseStats.maxHealth,
                "Underdog Pennant must increase Max Health when the allied team is smaller.");
            for (var i = 0; i < 8 && !simulation.IsComplete; i++) simulation.Update(CombatSimulation.TickDuration);
            Require(simulation.Units.All(unit => !float.IsNaN(unit.Health) && !float.IsNaN(unit.Shield)),
                "Combat Talisman hooks must keep combat state finite.");
        }

        private static void ValidateEquipmentCatalog(IReadOnlyList<UnitDefinition> units)
        {
            var equipment = DemoRelicCatalog.EquipmentRelics;
            Require(equipment.Count == 47, "Equipment catalog must contain exactly 47 definitions.");
            Require(equipment.Count(item => item.Rarity == RelicRarity.Common) == 20 &&
                    equipment.Count(item => item.Rarity == RelicRarity.Rare) == 13 &&
                    equipment.Count(item => item.Rarity == RelicRarity.Legendary) == 14,
                "Equipment rarity distribution must be 20 Common, 13 Rare, and 14 Legendary.");
            Require(equipment.All(item => item.Price >= (item.Rarity == RelicRarity.Common ? 3 : item.Rarity == RelicRarity.Rare ? 5 : 10) &&
                                          item.Price <= (item.Rarity == RelicRarity.Common ? 5 : item.Rarity == RelicRarity.Rare ? 10 : 15)),
                "Equipment prices must stay inside their confirmed rarity ranges.");
            Require(!equipment.Any(item => item.Id == "training_sword" || item.Id == "iron_buckler" || item.Id == "swift_boots"),
                "The three prototype equipment relics must be removed.");
            Require(equipment.Select(item => item.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == equipment.Count,
                "Equipment definition IDs must be unique even though owned instances may repeat.");
            var addedCommonIds = new[] { "giants_greatsword", "crystal_staff", "overflowing_mana_stone", "twin_guard_emblem",
                "vanguard_helm", "twin_pole_runeblade", "berserker_gauntlet", "oracles_ring", "knight_order_insignia",
                "sages_insignia", "prism_barrier" };
            Require(addedCommonIds.All(id => equipment.Any(item => item.Id == id && item.Rarity == RelicRarity.Common &&
                                                                  item.EquipmentEffect == EquipmentEffectKind.None)),
                "All eleven confirmed Common equipment relics must exist without special effects.");
            Require(equipment.All(item => !DemoLocalization.RelicName(item.Id).StartsWith("ui.") &&
                                          !DemoLocalization.RelicDescription(item.Id).StartsWith("ui.")),
                "Every equipment item must have localized name and self-contained description text.");
            Require(DemoLocalization.RelicDescription("nullwave_mantle").Contains("3") &&
                    DemoLocalization.RelicDescription("plague_quiver").Contains("3"),
                "Equipment debuffs without an originally authored duration must display the confirmed 3-second duration.");

            var baseUnit = units[0];
            var owned = new OwnedUnit(81001, baseUnit, 24) { Zone = PlacementZone.Board, Slot = 24 };
            var vitality = equipment.First(item => item.Id == "vitality_belt");
            var giant = equipment.First(item => item.Id == "giants_core");
            owned.Equipment.Add(new EquipmentInstance(1, vitality) { AttachedUnitId = owned.InstanceId });
            owned.Equipment.Add(new EquipmentInstance(2, giant) { AttachedUnitId = owned.InstanceId });
            var combatant = new Combatant(owned.InstanceId, baseUnit, 1, false, 7, 0, default, owned.Equipment);
            var expectedHealth = (baseUnit.BaseStats.maxHealth + 850f) * 1.15f;
            Require(Mathf.Abs(combatant.MaxHealth - expectedHealth) < .01f,
                "Flat equipment Health must be added before one non-recursive percentage Max-Health multiplier.");
        }

        private static void ValidateSynergyDescriptions()
        {
            var ids = new[]
            {
                "Demon", "Slime", "Undead", "Gobl", "Dark Elf", "Beastkin", "Fallen", "Treant",
                "Ancient", "Demon Lord", "Guardian", "Vanguard", "Warrior", "Hunter", "Assassin",
                "Elementalist", "Necromancer", "Battle Mage", "Shaman", "Commander"
            };
            foreach (var id in ids)
            {
                var thresholds = SynergySnapshot.ThresholdsFor(id);
                Require(thresholds.Count > 0, $"{id} must have synergy thresholds.");
                var description = DemoHud.BuildSynergyTierDescription(
                    new SynergyProgress(id, thresholds[0], 1, thresholds[0]));
                Require(description.Length >= thresholds.Count * 80,
                    $"{id} synergy description is too short to be self-contained.");
                foreach (var threshold in thresholds)
                    Require(description.Contains($"({threshold})"), $"{id} is missing its {threshold}-unit tier description.");
                Require(!description.Contains("준비 중") && !description.Contains("not available"),
                    $"{id} must not use fallback synergy copy.");
                Require(!description.Contains("판정 기준") && !description.Contains("Activation rule"),
                    $"{id} must not display a shared activation-rule preamble.");
            }
        }

        private static void ValidateCombatFacing()
        {
            var gameObject = new GameObject("FacingValidation");
            try
            {
                var view = gameObject.AddComponent<UnitView>();
                view.FaceTowards(new Vector3(3f, 9f, 4f), 360f);
                var flatForward = Vector3.ProjectOnPlane(gameObject.transform.forward, Vector3.up).normalized;
                var expected = new Vector3(3f, 0f, 4f).normalized;
                Require(Vector3.Dot(flatForward, expected) > .999f,
                    "Combat unit facing must rotate on yaw toward its target while ignoring height.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        private static void RunMapValidation()
        {
            for (var seed = 1; seed <= 100; seed++)
            {
                for (var chapter = 1; chapter <= 2; chapter++)
                {
                    var map = DemoNodeMap.Create(seed, chapter);
                    for (var floor = 1; floor <= 15; floor++)
                    {
                        var nodes = map.GetFloor(floor);
                        Require(nodes.Count >= 3 && nodes.Count <= 5, $"Map {seed}/{chapter}/{floor} must contain 3-5 nodes.");
                        Require(nodes.All(node => node.NextNodeIds.Count > 0), $"Map {seed}/{chapter}/{floor} contains a dead end.");
                    }
                    Require(map.GetFloor(9).All(node => node.Type == RunNodeType.Shop), "Floor 9 must contain only Shops.");
                    Require(map.GetFloor(16).Count == 1 && map.GetFloor(16)[0].Type == RunNodeType.Boss, "Floor 16 must contain one Boss.");
                    Require(map.GetFloor(1).All(node => node.Type == RunNodeType.Combat), "Floor 1 must contain only Battles.");
                    if (chapter == 1) Require(map.GetFloor(2).All(node => node.Type == RunNodeType.Combat), "Chapter 1 floor 2 must contain only Battles.");

                    for (var floor = 2; floor <= 16; floor++)
                    {
                        var incoming = new HashSet<int>(map.GetFloor(floor - 1).SelectMany(node => node.NextNodeIds));
                        Require(map.GetFloor(floor).All(node => incoming.Contains(node.Id)), $"Map {seed}/{chapter}/{floor} contains an unreachable node.");
                    }

                    var routeCounts = map.GetStartingNodes().Select(node =>
                        (node.Id, elite: node.Type == RunNodeType.Elite ? 1 : 0, shop: node.Type == RunNodeType.Shop ? 1 : 0)).ToList();
                    for (var floor = 1; floor < 16; floor++)
                    {
                        routeCounts = routeCounts.SelectMany(route => map.GetNode(route.Id).NextNodeIds.Select(nextId =>
                        {
                            var next = map.GetNode(nextId);
                            return (next.Id, route.elite + (next.Type == RunNodeType.Elite ? 1 : 0),
                                route.shop + (next.Type == RunNodeType.Shop ? 1 : 0));
                        })).Distinct().ToList();
                    }
                    Require(routeCounts.All(route => route.Item2 == map.EliteTargetPerRoute && route.Item3 == map.ShopTargetPerRoute),
                        $"Map {seed}/{chapter} route special-node counts are invalid.");
                }
            }
        }

        private static void RunCombatStability(IReadOnlyList<UnitDefinition> units)
        {
            for (var seed = 1; seed <= 30; seed++)
            {
                var player = new OwnedUnit(seed, units[(seed * 3) % units.Count], 0)
                { Zone = PlacementZone.Board, Slot = 24, Star = 1 + seed % 3 };
                var enemies = new List<UnitDefinition>
                {
                    units[(seed * 7 + 1) % units.Count], units[(seed * 11 + 2) % units.Count]
                };
                var simulation = new CombatSimulation(seed, new[] { player }, enemies);
                for (var tick = 0; tick < 4000 && !simulation.IsComplete; tick++) simulation.Update(0.25f);
                Require(simulation.IsComplete, $"Combat seed {seed} did not terminate.");
            }
        }

        private static void ValidateCombatSkills(IReadOnlyList<UnitDefinition> units)
        {
            Require(CombatSkillCatalog.All.Count == 50, "AC-DEMO-034-001 requires exactly 50 structured skill specs.");
            var shield26 = CombatSkillCatalog.Get("char_026");
            Require(shield26.ShieldMaxHealthCoefficients.SequenceEqual(new[] { .25f, .32f, .45f }) &&
                    shield26.ShieldBase.All(value => Mathf.Approximately(value, 0f)) && Mathf.Approximately(shield26.EffectDuration, 3f),
                "char_026 must use star-specific max-health shield ratios and a 3-second Taunt.");
            Require(CombatSkillCatalog.Get("char_040").ShieldBase.SequenceEqual(new[] { 120f, 180f, 300f }),
                "char_040 shield bases are invalid.");
            Require(CombatSkillCatalog.Get("char_047").ShieldBase.SequenceEqual(new[] { 150f, 225f, 375f }),
                "char_047 shield bases are invalid.");
            Require(CombatSkillCatalog.Get("char_044").HealBase.All(value => Mathf.Approximately(value, 0f)),
                "char_044 conditional kill healing must not execute as unconditional cast healing.");
            Require(CombatSkillCatalog.Get("char_027").EffectDurations.SequenceEqual(new[] { 1.5f, 1.75f, 2.25f }),
                "char_027 star-specific Stun durations are invalid.");
            var durableEnemy = units.OrderByDescending(unit => unit.BaseStats.maxHealth).First();
            for (var index = 0; index < units.Count; index++)
            {
                var definition = units[index];
                Require(CombatSkillCatalog.Get(definition.Id) != null, $"Missing combat skill spec for {definition.Id}.");
                var spec = CombatSkillCatalog.Get(definition.Id);
                Require(!string.IsNullOrWhiteSpace(definition.DisplayName) && definition.SkillName == spec.KoreanName,
                    $"Workbook display/skill name mapping mismatch for {definition.Id}.");
                Require(spec.BaseDamage != null && spec.BaseDamage.Length == 3 &&
                        spec.HealBase != null && spec.HealBase.Length == 3 &&
                        spec.ShieldBase != null && spec.ShieldBase.Length == 3,
                    $"Star-scaled v2 formulas are incomplete for {definition.Id}.");
                var player = new OwnedUnit(5000 + index, definition, 24) { Zone = PlacementZone.Board, Slot = 24, Star = 3 };
                var simulation = new CombatSimulation(9000 + index, new[] { player }, new[] { durableEnemy });
                var caster = simulation.Units.First(unit => !unit.Enemy);
                Require(Mathf.Abs(caster.Mana - Mathf.Min(caster.MaxMana, definition.BaseStats.startingMana)) < .001f,
                    $"Starting Mana mismatch for {definition.Id}.");
                Require(!float.IsNaN(spec.Damage(1, caster.EffectiveAttack, caster.EffectiveMagicAttack)) &&
                        !float.IsNaN(spec.Damage(3, caster.EffectiveAttack, caster.EffectiveMagicAttack)),
                    $"Skill formula failed for {definition.Id}.");
                caster.Mana = caster.MaxMana;
                simulation.Update(CombatSimulation.TickDuration * 2f);
                Require(caster.CastSerial > 0, $"Skill for {definition.Id} did not begin casting.");
            }

            var testUnit = new Combatant(90001, units[0], 1, false, 7, 0, default);
            testUnit.AddEffect(CombatEffectType.Freeze, .2f, 2f, 1);
            testUnit.AddEffect(CombatEffectType.Freeze, .3f, 3f, 2);
            Require(Mathf.Abs(testUnit.EffectSum(CombatEffectType.Freeze) - .5f) < .001f, "Stacking stat reductions must add.");
            testUnit.AddEffect(CombatEffectType.Wound, .5f, 2f, 1);
            testUnit.AddEffect(CombatEffectType.Wound, .5f, 3f, 2);
            Require(testUnit.Effects.Single(effect => effect.Type == CombatEffectType.Wound).Remaining >= 5f,
                "Wound duration must accumulate without stacking its value.");
        }

        private static void ValidateBespokeSkillBehaviors()
        {
            var groupOne = new[] { "char_002", "char_003", "char_004", "char_005", "char_006", "char_007", "char_008", "char_009", "char_011", "char_012",
                "char_013", "char_014", "char_015", "char_016", "char_017", "char_018", "char_019", "char_020" };
            var groupTwo = new[] { "char_021", "char_022", "char_023", "char_024", "char_025", "char_026",
                "char_027", "char_028", "char_029", "char_030", "char_031", "char_032", "char_033", "char_034",
                "char_035", "char_036", "char_037", "char_038", "char_039", "char_040" };
            var groupThree = new[] { "char_041", "char_042", "char_043", "char_044", "char_045", "char_046",
                "char_047", "char_048", "char_049", "char_050" };
            Require(groupOne.All(CombatSimulation.HasBespokeSkillBehavior), "Bespoke behavior group 001-020 is incomplete.");
            Require(groupTwo.All(CombatSimulation.HasBespokeSkillBehavior), "Bespoke behavior group 021-040 is incomplete.");
            Require(groupThree.All(CombatSimulation.HasBespokeSkillBehavior), "Bespoke behavior group 041-050 is incomplete.");
            Require(Mathf.Approximately(CombatSimulation.Char043CommandMarkDamageAmplification, 0f),
                "char_043 command Mark must affect target priority without increasing incoming damage.");
            Require(Mathf.Approximately(CombatSimulation.Char036DelayedImpactSeconds, .8f),
                "char_036 impact must resolve 0.8 seconds after the shield/taunt application.");
            var char018 = CombatSkillCatalog.Get("char_018");
            Require(char018.HealBase.SequenceEqual(new[] { 45f, 70f, 120f }),
                "char_018 per-hit healing must be 45/70/120 before its AP coefficient.");
            var char043 = CombatSkillCatalog.Get("char_043");
            Require(char043.Effect == CombatEffectType.CommandMark && Mathf.Approximately(char043.EffectValue, 0f),
                "char_043 must use the damage-neutral command-priority mark identity.");
            var internallyTimed = new[] { "char_003", "char_019", "char_020", "char_021", "char_023", "char_025",
                "char_029", "char_030", "char_031", "char_038", "char_042" };
            Require(internallyTimed.All(id => Mathf.Approximately(CombatSkillCatalog.Get(id).Windup, 0f)),
                "Internally scheduled multi-stage skills must not also apply a catalog windup delay.");
        }

        private static void ValidateChar004RunPersistence(IReadOnlyList<UnitDefinition> units)
        {
            var definition = units.Single(unit => unit.Id == "char_004");
            var fresh = new OwnedUnit(94000, definition, 0);
            Require(fresh.Char004PersistentAttackBonus == 0,
                "A new run-owned char_004 instance must start with zero persistent Attack.");
            for (var index = 0; index < 35; index++) fresh.TryGainChar004PersistentAttack();
            Require(fresh.Char004PersistentAttackBonus == 30 && !fresh.TryGainChar004PersistentAttack(),
                "char_004 run-persistent Attack must cap at +30.");

            var owner = new OwnedUnit(94001, definition, 24) { Zone = PlacementZone.Board, Slot = 24 };
            for (var index = 0; index < 7; index++) owner.TryGainChar004PersistentAttack();
            var enemyDefinition = units.First(unit => unit.Id != "char_004");
            var simulation = new CombatSimulation(94001, new[] { owner }, new[] { enemyDefinition });
            var caster = simulation.Units.Single(unit => !unit.Enemy);
            var enemy = simulation.Units.Single(unit => unit.Enemy);
            Require(caster.SkillPermanentAttackStacks == 7 && Mathf.Approximately(caster.BonusAttack, 7f),
                "Combatant creation must import char_004's run-persistent Attack.");
            enemy.Health = 1f;
            caster.Mana = caster.MaxMana;
            simulation.Update(CombatSimulation.TickDuration * 2f);
            Require(owner.Char004PersistentAttackBonus == 8 && caster.SkillPermanentAttackStacks == 8,
                "A char_004 skill kill must write +1 Attack back to its run-owned instance.");

            var mergeState = new DemoRunState(94002);
            var ownedField = typeof(DemoRunState).GetField("ownedUnits", BindingFlags.Instance | BindingFlags.NonPublic);
            var owned = (List<OwnedUnit>)ownedField?.GetValue(mergeState);
            Require(owned != null, "Missing run-owned unit collection for char_004 merge validation.");
            owned.Clear();
            for (var index = 0; index < 3; index++)
            {
                var copy = new OwnedUnit(94100 + index, definition, index);
                for (var stack = 0; stack < new[] { 2, 9, 5 }[index]; stack++) copy.TryGainChar004PersistentAttack();
                owned.Add(copy);
            }
            var combine = typeof(DemoRunState).GetMethod("ResolveCombinations", BindingFlags.Instance | BindingFlags.NonPublic);
            combine?.Invoke(mergeState, new object[] { definition.Id });
            Require(owned.Count == 1 && owned[0].Star == 2 && owned[0].Char004PersistentAttackBonus == 9,
                "Synthesis must preserve the highest consumed/surviving char_004 bonus without summing it.");
        }

        private static void ValidateCloseRangeTargeting(IReadOnlyList<UnitDefinition> units)
        {
            var melee = units.First(unit => unit.BaseStats.attackRange == 1);
            var sourceOwned = new OwnedUnit(90001, melee, 0) { Zone = PlacementZone.Board, Slot = 24 };
            var blockerAOwned = new OwnedUnit(90002, melee, 1) { Zone = PlacementZone.Board, Slot = 25 };
            var blockerBOwned = new OwnedUnit(90003, melee, 2) { Zone = PlacementZone.Board, Slot = 26 };
            var simulation = new CombatSimulation(19001,
                new[] { sourceOwned, blockerAOwned, blockerBOwned }, new[] { melee, melee });
            var source = simulation.Units.First(unit => unit.Id == sourceOwned.InstanceId);
            var blockerA = simulation.Units.First(unit => unit.Id == blockerAOwned.InstanceId);
            var blockerB = simulation.Units.First(unit => unit.Id == blockerBOwned.InstanceId);
            var nearEnemy = simulation.Units.First(unit => unit.Id == 10000);
            var farEnemy = simulation.Units.First(unit => unit.Id == 10001);

            source.Row = 4; source.Column = 4;
            blockerA.Row = 3; blockerA.Column = 4;
            blockerB.Row = 4; blockerB.Column = 3;
            nearEnemy.Row = 3; nearEnemy.Column = 3;
            farEnemy.Row = 2; farEnemy.Column = 2;
            source.CurrentTargetId = farEnemy.Id;
            foreach (var unit in simulation.Units.Where(unit => unit.Id != source.Id))
                unit.AddEffect(CombatEffectType.Stun, 1f, 2f, source.Id);

            var nearHealth = nearEnemy.Health;
            simulation.Update(CombatSimulation.TickDuration);
            Require(source.Row == 4 && source.Column == 4,
                "A melee unit must not move when an enemy is already diagonally in attack range.");
            Require(nearEnemy.Health < nearHealth,
                "A melee unit must retarget and attack an enemy already in range before pathing to a farther persistent target.");
            var expectedMana = Mathf.Min(source.MaxMana, melee.BaseStats.startingMana + 10f);
            Require(Mathf.Abs(source.Mana - expectedMana) < .001f,
                "A successful basic attack must add exactly 10 Mana to the authored starting Mana.");
        }

        private static void ValidateSimultaneousMovement(IReadOnlyList<UnitDefinition> units)
        {
            var melee = units.First(unit => unit.BaseStats.attackRange == 1);
            var sourceOwned = new OwnedUnit(1, melee, 0) { Zone = PlacementZone.Board, Slot = 24 };
            var conflictSimulation = new CombatSimulation(19002, new[] { sourceOwned }, new[] { melee });
            var ally = conflictSimulation.Units.First(unit => !unit.Enemy);
            var enemy = conflictSimulation.Units.First(unit => unit.Enemy);
            ally.Row = 3; ally.Column = 0;
            enemy.Row = 1; enemy.Column = 0;

            conflictSimulation.Update(CombatSimulation.TickDuration);

            Require((ally.Row != 3 || ally.Column != 0) && (enemy.Row != 1 || enemy.Column != 0),
                "Both teams must resolve movement from the same pre-movement snapshot when their first reservations conflict.");
            Require(ally.Row != enemy.Row || ally.Column != enemy.Column,
                "Conflicting movement reservations must resolve to distinct destination tiles.");
            Require(Mathf.Abs(ally.MoveCooldown - 1f) < .001f && Mathf.Abs(enemy.MoveCooldown - 1f) < .001f,
                "Orthogonal movement must impose a 1.0 second post-move rest.");

            var diagonalSimulation = new CombatSimulation(19003, new[] { sourceOwned }, new[] { melee });
            ally = diagonalSimulation.Units.First(unit => !unit.Enemy);
            enemy = diagonalSimulation.Units.First(unit => unit.Enemy);
            ally.Row = 3; ally.Column = 0;
            enemy.Row = 1; enemy.Column = 2;
            enemy.AddEffect(CombatEffectType.Stun, 1f, 1f, ally.Id);

            diagonalSimulation.Update(CombatSimulation.TickDuration);

            Require(ally.Row == 2 && ally.Column == 1 && Mathf.Abs(ally.MoveCooldown - 1.5f) < .001f,
                "Diagonal movement must impose a 1.5 second post-move rest.");

            var speedSimulation = new CombatSimulation(19004, new[] { sourceOwned }, new[] { melee });
            ally = speedSimulation.Units.First(unit => !unit.Enemy);
            enemy = speedSimulation.Units.First(unit => unit.Enemy);
            ally.Row = 3; ally.Column = 0;
            enemy.Row = 1; enemy.Column = 0;
            enemy.AddEffect(CombatEffectType.Stun, 1f, 2f, ally.Id);
            ally.AddEffect(CombatEffectType.MoveSpeedUp, .20f, 2f, ally.Id);
            ally.AddEffect(CombatEffectType.MoveSpeedUp, .15f, 2f, ally.Id);
            ally.AddEffect(CombatEffectType.Slow, .10f, 2f, 10000);

            speedSimulation.Update(CombatSimulation.TickDuration);
            Require(ally.Row == 2 && ally.Column == 0 && Mathf.Abs(ally.MoveCooldown - .75f) < .001f,
                "A net +25% movement speed must reduce an orthogonal movement cooldown from 1.0 to 0.75 seconds.");
            speedSimulation.Update(.009f);
            Require(Mathf.Abs(ally.MoveCooldown - .75f) < .001f,
                "Movement cooldown must not decrease before a complete 0.01 second cooldown tick.");
            speedSimulation.Update(.001f);
            Require(Mathf.Abs(ally.MoveCooldown - .74f) < .001f,
                "Movement cooldown must decrease by exactly 0.01 seconds on each cooldown tick.");
            speedSimulation.Update(.09f);
            Require(Mathf.Abs(ally.MoveCooldown - .65f) < .001f,
                "Movement speed modifiers must change the assigned cooldown, not the later cooldown reduction rate.");
        }

        private static void ValidateDynamicShopAndGrowth(IReadOnlyList<UnitDefinition> units)
        {
            var balance = ShopBalanceData.CreateDefault();
            var remaining = new[] { 20, 20, 15, 8, 5 };
            var counts = new[] { 1, 1, 1, 0, 1 };
            var odds = ShopOddsTable.CalculateDistribution(10, counts, remaining, balance);
            Require(Mathf.Abs(odds[4] - 5f) < .001f, "AC-SHOP-001-A failed: one drawable 5-cost must be 5%.");

            counts[4] = 2;
            remaining[4] = 10;
            odds = ShopOddsTable.CalculateDistribution(10, counts, remaining, balance);
            Require(Mathf.Abs(odds[4] - 10f) < .001f, "AC-SHOP-002-B failed: two drawable 5-costs must be 10%.");
            counts[4] = 7;
            remaining[4] = 35;
            odds = ShopOddsTable.CalculateDistribution(10, counts, remaining, balance);
            Require(Mathf.Abs(odds[4] - 25f) < .001f, "AC-SHOP-003-C failed: 5-cost odds must cap at 25%.");

            var redistributionBalance = new ShopBalanceData(balance.MaximumOdds, balance.MinimumFourCostOdds,
                balance.MinimumFiveCostOdds, 4, 5, balance.RecruitmentCopies, balance.ReinforcementCopies);
            counts = new[] { 1, 1, 1, 2, 2 };
            remaining = new[] { 20, 20, 15, 16, 10 };
            odds = ShopOddsTable.CalculateDistribution(10, counts, remaining, redistributionBalance);
            Require(odds.Zip(new[] { 10f, 20f, 40f, 20f, 10f }, (actual, expected) => Mathf.Abs(actual - expected) < .001f).All(value => value),
                "AC-SHOP-004-D failed: 70% must redistribute as 10/20/40.");

            var pool = new UnitPoolState(units, Array.Empty<string>(), balance);
            foreach (var entry in pool.Entries)
            {
                entry.Active = false;
                entry.PermanentlyRemoved = false;
                entry.ThreeStarDisabled = false;
                entry.RemainingCopies = 0;
            }
            foreach (var cost in new[] { 1, 2, 3 })
            {
                var low = units.First(unit => unit.Cost == cost);
                pool.TryGet(low.Id, out var entry);
                entry.Active = true;
                entry.TotalCopies = 10;
                entry.RemainingCopies = 10;
            }
            var fiveCosts = units.Where(unit => unit.Cost == 5).Take(2).ToArray();
            pool.TryGet(fiveCosts[0].Id, out var demon);
            pool.TryGet(fiveCosts[1].Id, out var queen);
            demon.Active = queen.Active = true;
            demon.TotalCopies = demon.RemainingCopies = 6;
            queen.TotalCopies = queen.RemainingCopies = 4;
            var demonOdds = ShopOddsTable.GetUnitProbability(10, fiveCosts[0], units, pool, balance);
            var queenOdds = ShopOddsTable.GetUnitProbability(10, fiveCosts[1], units, pool, balance);
            Require(Mathf.Abs(demonOdds - 6f) < .001f && Mathf.Abs(queenOdds - 4f) < .001f,
                "AC-SHOP-005-E failed: 6/4 remaining copies must produce 6%/4% slot odds.");

            var recruitPool = new UnitPoolState(units, Array.Empty<string>(), balance);
            var recruit = units.First(unit => unit.Cost == 5);
            Require(recruitPool.Recruit(recruit.Id, balance.RecruitmentCopyCount(5)), "5-cost recruitment failed.");
            recruitPool.TryGet(recruit.Id, out var recruited);
            Require(recruited.TotalCopies == 5 && recruited.RemainingCopies == 4,
                "AC-SHOP-006-F failed: recruitment must consume its granted copy inside total five.");
            Require(recruitPool.Reinforce(recruit.Id, 2) && recruited.TotalCopies == 7 && recruited.RemainingCopies == 6 &&
                    recruitPool.Reinforce(recruit.Id, 2) && recruited.TotalCopies == 9 && recruited.RemainingCopies == 8,
                "AC-SHOP-007-G failed: reinforcement must change 5->7->9 without granting owned units.");

            var rerecruitPool = new UnitPoolState(units, Array.Empty<string>(), balance);
            Require(rerecruitPool.Recruit(recruit.Id, 5, 2), "Removed-unit recruitment setup failed.");
            rerecruitPool.TryGet(recruit.Id, out var rerecruited);
            Require(rerecruited.TotalCopies == 5 && rerecruited.RemainingCopies == 2,
                "AC-SHOP-006-F failed: re-recruitment must account for existing owned copies and the granted copy.");

            var reservationState = new DemoRunState(27101, balance);
            Require(reservationState.OpenRecruitmentReward(out _), "Recruitment session failed to open.");
            var reservedUnit = reservationState.PendingRecruitmentReward.UnitChoices[0];
            Require(reservationState.ClaimRecruitmentReward(0, out _), "Recruitment claim failed.");
            var remainingAfterClaim = reservationState.GetRemainingCopyCount(reservedUnit.Id);
            var firstNode = reservationState.NodeMap.GetStartingNodes().First().Id;
            Require(reservationState.SelectNode(firstNode, out _) && reservationState.Shop.Count == 5 &&
                    reservationState.RecruitmentReservationOffer?.Unit?.Id == reservedUnit.Id &&
                    reservationState.GetRemainingCopyCount(reservedUnit.Id) == remainingAfterClaim - 1,
                "AC-SHOP-008-H failed: reservation must be separate from the five normal slots.");
            reservationState.ExpireRecruitmentReservation();
            Require(reservationState.RecruitmentReservationOffer == null &&
                    reservationState.GetRemainingCopyCount(reservedUnit.Id) == remainingAfterClaim,
                "AC-SHOP-012-RESERVATION failed: unpurchased reservation copy must return.");

            counts = new[] { 1, 1, 1, 0, 0 };
            remaining = new[] { 10, 10, 10, 0, 0 };
            odds = ShopOddsTable.CalculateDistribution(10, counts, remaining, balance);
            Require(Mathf.Abs(odds[3]) < .001f && Mathf.Abs(odds[4]) < .001f,
                "AC-SHOP-009-I failed: no drawable active high-cost unit must produce 0%.");
            Require(Mathf.Abs(odds.Sum() - 100f) < .001f,
                "AC-SHOP-010-J failed: exhausted high costs must redistribute to drawable low costs.");
            odds = ShopOddsTable.CalculateDistribution(3, new[] { 1, 1, 1, 5, 5 }, new[] { 10, 10, 10, 40, 25 }, balance);
            Require(Mathf.Abs(odds[3]) < .001f && Mathf.Abs(odds[4]) < .001f,
                "AC-SHOP-013-LEVEL-GATE failed: level maximum zero must win over activation.");

            Require(pool.TryTake(fiveCosts[0].Id), "Pool purchase regression setup failed.");
            var afterTake = demon.RemainingCopies;
            pool.Return(fiveCosts[0].Id);
            Require(demon.RemainingCopies == afterTake + 1, "AC-SHOP-014-REGRESSION failed: sale/return accounting changed.");
            pool.SetThreeStarOwned(fiveCosts[0].Id, true);
            Require(!demon.ShopEligible, "AC-SHOP-014-REGRESSION failed: owned three-star must leave the shop.");
            pool.SetThreeStarOwned(fiveCosts[0].Id, false);
            Require(demon.ShopEligible, "AC-SHOP-014-REGRESSION failed: selling three-star must restore eligibility.");
        }

        private static int[] CostCounts(IReadOnlyList<UnitDefinition> units, IEnumerable<string> ids)
        {
            var lookup = units.ToDictionary(unit => unit.Id, StringComparer.OrdinalIgnoreCase);
            var result = new int[5];
            foreach (var id in ids) result[lookup[id].Cost - 1]++;
            return result;
        }

        private static void ValidateRewardAndTerminalFlow()
        {
            var winState = new DemoRunState(26001);
            var lossState = new DemoRunState(26001);
            var startNodeId = winState.NodeMap.GetStartingNodes().First().Id;
            Require(winState.SelectNode(startNodeId, out _), "Win-state combat node selection failed.");
            Require(lossState.SelectNode(startNodeId, out _), "Loss-state combat node selection failed.");
            winState.ResolveCombat(true);
            lossState.ResolveCombat(false);
            Require(winState.Gold == lossState.Gold + 1,
                "A combat victory must grant exactly one immediate bonus Gold over an equivalent defeat.");

            var reward = winState.PendingReward;
            Require(reward != null && reward.Stage == CombatRewardStage.StrategyChoice,
                "Combat must open the unified strategic reward choice.");
            Require(winState.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) && reward.UnitChoices.Count > 0,
                "Reinforcement path must produce unit candidates.");
            var choice = reward.UnitChoices[0];
            Require(winState.Pool.TryGet(choice.Unit.Id, out var before), "Reward unit must exist in the pool registry.");
            var totalBefore = before.TotalCopies;
            var remainingBefore = before.RemainingCopies;
            var ownedBefore = winState.OwnedUnits.Count;
            Require(winState.ClaimUnitReward(0, out _), "Unit reward claim failed.");
            winState.Pool.TryGet(choice.Unit.Id, out var after);
            Require(after.TotalCopies == totalBefore + choice.Copies,
                "Unit reward must add all awarded copies to the deck total.");
            Require(after.RemainingCopies == remainingBefore + choice.Copies,
                "Reinforcement must add every awarded copy to the available pool.");
            Require(winState.OwnedUnits.Count == ownedBefore,
                "Reinforcement must not grant an immediately owned unit.");

            var gameOverState = new DemoRunState(26002);
            var gameOverNodeId = gameOverState.NodeMap.GetStartingNodes().First().Id;
            Require(gameOverState.SelectNode(gameOverNodeId, out _), "Game-over combat node selection failed.");
            SetAutoProperty(gameOverState, "Lives", 1);
            gameOverState.ResolveCombat(false);
            Require(gameOverState.GameOver && gameOverState.PendingReward == null,
                "Losing the final life must end the run without opening combat rewards.");

            var clearState = new DemoRunState(26003);
            SetAutoProperty(clearState, "Chapter", 2);
            SetAutoProperty(clearState, "CurrentMapNode", clearState.NodeMap.GetFloor(16).Single());
            clearState.ResolveCombat(true);
            Require(!clearState.DemoCleared && clearState.PendingReward?.Stage == CombatRewardStage.StrategyChoice,
                "Winning the final boss must keep the node pending until both reward stages resolve.");
            Require(clearState.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) &&
                    clearState.ClaimUnitReward(0, out _) && clearState.PendingReward.Stage == CombatRewardStage.BossRelicChoice &&
                    clearState.ClaimRelicReward(0, out _), "Final boss two-stage reward resolution failed.");
            if (clearState.PendingReward.Stage == CombatRewardStage.SynergyChoice)
                Require(clearState.ChooseRoyalCrestSynergy(clearState.AvailableRoyalCrestSynergies[0], out _),
                    "Royal Crest synergy choice failed.");
            Require(clearState.CompleteCombatReward(out _) && clearState.DemoCleared && clearState.PendingReward == null,
                "Winning the final boss must clear only after its mandatory rewards complete.");
        }

        private static void ValidateUnifiedCombatRewards(IReadOnlyList<UnitDefinition> units)
        {
            var balance = RewardBalanceData.CreateDefault();
            Require(balance.LevelOffset(CombatRewardTier.Normal) == 1 &&
                    balance.LevelOffset(CombatRewardTier.Elite) == 2 && balance.LevelOffset(CombatRewardTier.Boss) == 2,
                "N1/N2/E1: reward effective-level offsets are invalid.");
            Require(balance.normalReinforcement.SequenceEqual(new[] { 6, 5, 4, 2, 2 }) &&
                    balance.eliteReinforcement.SequenceEqual(new[] { 9, 8, 6, 3, 2 }) &&
                    balance.bossReinforcement.SequenceEqual(new[] { 10, 8, 6, 3, 3 }),
                "N8/E3/B4: reinforcement tables are invalid.");
            Require(balance.normalLootWeights.Sum() == 100 && balance.eliteLootWeights.Sum() == 100 &&
                    balance.bossLootWeights.Sum() == 100, "N9/B5: loot weights must total 100.");

            var bossIds = new[] { "kings_conscription", "pioneers_compass", "royal_contract", "blacksmiths_crown",
                "obsession_hammer", "future_blueprint", "golden_display", "lock_of_fate", "merchants_crown",
                "royal_crest", "empty_throne", "greed_vault" };
            var bossRelics = DemoRelicCatalog.All.Where(value => value.Rarity == RelicRarity.Boss).ToList();
            Require(bossRelics.Count == 12 && bossIds.All(id => bossRelics.Count(value => value.Id == id) == 1) &&
                    bossRelics.All(value => value.Category == RelicCategory.Boss),
                "R1-R12/B8: boss relic catalog must contain twelve unique Boss-only definitions.");

            var normal = RewardFlowState(37101, RunNodeType.Combat, units);
            normal.ResolveCombat(true);
            Require(normal.PendingReward.Stage == CombatRewardStage.StrategyChoice && normal.PendingReward.EffectiveLevel == 2 &&
                    normal.PendingReward.Participants.UnitIds.Count == 1 && normal.PendingReward.Participants.Tags.Count >= 2,
                "N1-N4: normal reward stage/effective level/battle snapshot failed.");
            Require(normal.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) &&
                    normal.PendingReward.UnitChoices.Count <= 3 && normal.PendingReward.UnitChoices.All(choice =>
                        normal.Pool.TryGet(choice.Unit.Id, out var entry) && entry.Active && !entry.ThreeStarDisabled),
                "N5-N8: normal reinforcement eligibility failed.");

            var elite = RewardFlowState(37102, RunNodeType.Elite, units);
            elite.ResolveCombat(true);
            var eliteBefore = elite.Gold;
            Require(elite.PendingReward.EffectiveLevel == 3 && elite.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) &&
                    elite.Gold == eliteBefore + 2 && elite.PendingReward.UnitChoices.Count <= 3 &&
                    elite.PendingReward.UnitChoices.All(choice => choice.Copies == balance.eliteReinforcement[choice.Unit.Cost - 1]),
                "E1-E5: elite effective level, common Gold, count, or amount failed.");

            var boss = RewardFlowState(37103, RunNodeType.Boss, units);
            boss.ResolveCombat(true);
            Require(boss.PendingReward.EffectiveLevel == 3 && boss.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) &&
                    boss.PendingReward.UnitChoices.Count <= 4, "B1/B3/B4: boss primary reward failed.");
            Require(boss.ClaimUnitReward(0, out _) && boss.PendingReward.Stage == CombatRewardStage.BossRelicChoice &&
                    boss.PendingReward.RelicChoices.Count == 3 &&
                    boss.PendingReward.RelicChoices.Select(value => value.Id).Distinct().Count() == 3 &&
                    !boss.CompleteCombatReward(out _), "B1/B2/B6/B7: mandatory distinct boss relic stage failed.");

            var emptyThrone = bossRelics.Single(value => value.Id == "empty_throne");
            var owner = new OwnedUnit(37111, units.First(), 24) { Zone = PlacementZone.Board };
            var baseCombat = new CombatSimulation(37111, new[] { owner }, Array.Empty<UnitDefinition>());
            var throneCombat = new CombatSimulation(37111, new[] { owner }, Array.Empty<UnitDefinition>(), 0f, new[] { emptyThrone });
            Require(Mathf.Abs(throneCombat.Units.Single().MaxHealth - baseCombat.Units.Single().MaxHealth * .9f) < .01f,
                "R11: Empty Throne Max Health penalty failed.");
            var virtualTag = owner.Definition.Lineages.First();
            var natural = SynergySnapshot.ProgressFor(new[] { owner.Definition }, false).Single(value => value.Id == virtualTag);
            var virtualProgress = SynergySnapshot.ProgressFor(new[] { owner.Definition }, false, virtualTag).Single(value => value.Id == virtualTag);
            Require(virtualProgress.Count == natural.Count + 1, "R10: Royal Crest virtual synergy count failed.");

            var king = RewardFlowState(37201, RunNodeType.Combat, units);
            GrantBossRelic(king, "kings_conscription");
            king.ResolveCombat(true);
            Require(king.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) && king.PendingReward.UnitChoices.Count <= 2,
                "R1: King's Conscription reinforcement candidate penalty failed.");

            var compass = RewardFlowState(37202, RunNodeType.Combat, units);
            GrantBossRelic(compass, "pioneers_compass");
            compass.ResolveCombat(true);
            Require(compass.ChooseCombatRewardPath(CombatRewardPath.Recruitment, out _), "R2 setup failed.");
            var participantTags = new HashSet<string>(compass.PendingReward.Participants.Tags, StringComparer.OrdinalIgnoreCase);
            Require(compass.PendingRecruitmentReward.UnitChoices.Count(unit =>
                    !unit.Lineages.Concat(unit.Jobs).Any(participantTags.Contains)) == 1,
                "R2: Pioneer's Compass must supply exactly one off-synergy candidate.");

            var contract = new DemoRunState(37203);
            GrantBossRelic(contract, "royal_contract");
            Require(contract.OpenRecruitmentReward(out _), "R3 recruitment setup failed.");
            var contractUnit = contract.PendingRecruitmentReward.UnitChoices[0];
            Require(contract.ClaimRecruitmentReward(0, out _), "R3 recruitment claim failed.");
            SetAutoProperty(contract, "CurrentMapNode", null as RunMapNode);
            Require(contract.SelectNode(contract.NodeMap.GetStartingNodes().First().Id, out _) &&
                    contract.RecruitmentReservationCost == Math.Max(1, contractUnit.Cost - 1),
                "R3: Royal Contract reservation discount failed.");

            var crown = RewardFlowState(37204, RunNodeType.Elite, units);
            GrantBossRelic(crown, "blacksmiths_crown");
            crown.ResolveCombat(true);
            Require(crown.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) && crown.PendingReward.UnitChoices.Count <= 2 &&
                    crown.PendingReward.UnitChoices.All(choice => choice.Copies == balance.crownEliteReinforcement[choice.Unit.Cost - 1]),
                "R4: Blacksmith's Crown amount/candidate rules failed.");

            var obsession = new DemoRunState(37205);
            var obsessionUnit = units.First(value => obsession.Pool.TryGet(value.Id, out var entry) && entry.Active);
            typeof(DemoRunState).GetField("lastReinforcedUnitId", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(obsession, obsessionUnit.Id);
            GrantBossRelic(obsession, "obsession_hammer");
            var weightMethod = typeof(DemoRunState).GetMethod("ReinforcementCandidateWeight", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(weightMethod != null && Mathf.Abs((float)weightMethod.Invoke(obsession, new object[] { obsessionUnit }) - 2f) < .001f,
                "R5: Obsession Hammer repeat weight failed.");

            var blueprint = RewardFlowState(37206, RunNodeType.Combat, units);
            GrantBossRelic(blueprint, "future_blueprint");
            blueprint.ResolveCombat(true);
            Require(blueprint.ChooseCombatRewardPath(CombatRewardPath.Reinforcement, out _) && blueprint.PendingReward.EffectiveLevel == 3,
                "R6: Future Blueprint normal reward level failed.");

            var display = new DemoRunState(37207);
            var baseReroll = display.RerollCost;
            GrantBossRelic(display, "golden_display");
            Require(display.ActiveShopSlotCount == 6 && display.Shop.Count == 6 && display.RerollCost == baseReroll + 1,
                "R7: Golden Display slot/reroll rules failed.");

            var fate = new DemoRunState(37208);
            GrantBossRelic(fate, "lock_of_fate");
            fate.ShopLocked = true;
            Require(!fate.ShopLocked && fate.SelectNode(fate.NodeMap.GetStartingNodes().First().Id, out _) && fate.RerollCost == 0,
                "R8: Lock of Fate free reroll/shop-lock rules failed.");

            var merchant = new DemoRunState(37209);
            var saleOwner = new OwnedUnit(37209, units.First(value => value.Cost == 2), 24);
            ((List<OwnedUnit>)merchant.OwnedUnits).Add(saleOwner);
            Require(merchant.TryGetSaleValue(saleOwner.InstanceId, out var saleBefore), "R9 sale setup failed.");
            GrantBossRelic(merchant, "merchants_crown");
            Require(merchant.TryGetSaleValue(saleOwner.InstanceId, out var saleAfter) && saleAfter == Math.Max(0, saleBefore - 1),
                "R9: Merchant's Crown sale penalty failed.");

            var throneState = new DemoRunState(37211);
            var capBefore = throneState.DeploymentCap;
            GrantBossRelic(throneState, "empty_throne");
            Require(throneState.DeploymentCap == capBefore + 1, "R11: Empty Throne deployment bonus failed.");

            var vault = new DemoRunState(37212);
            var vaultGold = vault.Gold;
            var priceBefore = vault.GetShopPurchasePlan(0).TotalCost;
            GrantBossRelic(vault, "greed_vault");
            Require(vault.Gold == vaultGold + 15 && vault.GetShopPurchasePlan(0).TotalCost == priceBefore + 1,
                "R12: Greed Vault acquisition Gold/unit price failed.");
        }

        private static void GrantBossRelic(DemoRunState state, string id)
        {
            var relic = DemoRelicCatalog.All.Single(value => value.Id == id);
            var method = typeof(DemoRunState).GetMethod("AddRelic", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(method != null, "Missing relic acquisition hook.");
            method.Invoke(state, new object[] { relic });
        }

        private static DemoRunState RewardFlowState(int seed, RunNodeType type, IReadOnlyList<UnitDefinition> units)
        {
            var state = new DemoRunState(seed);
            var node = state.NodeMap.Nodes.First(value => value.Type == type);
            SetAutoProperty(state, "CurrentMapNode", node);
            ((List<OwnedUnit>)state.OwnedUnits).Add(new OwnedUnit(seed, units.First(), 24) { Zone = PlacementZone.Board });
            return state;
        }

        private static void SetAutoProperty<T>(DemoRunState state, string propertyName, T value)
        {
            var field = typeof(DemoRunState).GetField($"<{propertyName}>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Require(field != null, $"Missing validation backing field for {propertyName}.");
            field.SetValue(state, value);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
