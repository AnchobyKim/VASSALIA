#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Vassalia.Combat;
using Vassalia.Content;
using Vassalia.Run;
using UnityEditor;
using UnityEngine;

namespace Vassalia.Editor
{
    public static class TalismanRunStateValidation
    {
        [MenuItem("Tools/VASSALIA/Validate Talisman Run Effects")]
        public static void Validate()
        {
            ValidateCatalogIdentityAndPrices();
            ValidateAcquisitionEffects();
            ValidatePoolAndMapPrimitives();
            ValidateEmptyPurseCourage();
            ValidateConfirmedSynergyCorrections();
            ValidateFormationTalismans();
            ValidateNonStackingEquipmentBreaks();
            Debug.Log("TALISMAN_RUN_VALIDATION_PASS catalog=50 acquisition=2 pool=1 map=1 pricing=1 empty_purse=1 synergy_corrections=11 formations=4 equipment_refresh=2");
        }

        private static void ValidateCatalogIdentityAndPrices()
        {
            var expectedPrices = new[]
            {
                6,7,6,8,5,11,12,12,10,16,6,7,6,5,13,6,12,19,11,10,7,11,12,13,6,6,12,5,11,18,
                10,10,16,18,13,12,5,19,10,11,20,13,12,19,18,8,6,12,13,20
            };
            var expectedIds = new[]
            {
                "dusty_piggy_bank","bottled_change_fairy","pawnshop_seal","victory_wallet","defeat_receipt",
                "early_investment_note","compound_calculator","bounty_register","triple_ledger","empty_purse_courage",
                "restock_stamp","regulars_pushpin","bundle_purchase_string","comparison_sheet","synergy_compass",
                "recruitment_poster","appraisal_loupe","twin_price_tag","after_hours_auction_ticket","sellout_bell",
                "pruning_shears","small_copy_mold","large_copy_mold","newcomer_welcome_sign","lineage_registry",
                "job_union_card","constellation_certificate","storage_tag","selective_invitation","crooked_portal",
                "forbidden_vault","attribute_primer","smugglers_license","cracked_oracle_mirror","lead_lined_glove",
                "exorcists_tongs","illusion_turnstile","penitents_prayer_beads","black_blood_contract","curse_dividend_note",
                "crossroads_compass","red_challenge_seal","wanderers_detailed_map","collectors_showcase","quality_certificate",
                "relic_salvage_hammer","survivors_ribbon","storytellers_invitation","pilgrims_lunchbox","museum_catalogue"
            };
            var entries = TalismanRelicCatalog.Entries.Where(entry =>
                int.Parse(entry.DesignId.Substring(3)) <= 30 || int.Parse(entry.DesignId.Substring(3)) >= 81).ToArray();
            Require(entries.Length == 50, "Expected 50 run-layer talismans.");
            for (var i = 0; i < entries.Length; i++)
            {
                Require(entries[i].RuntimeId == expectedIds[i], $"Runtime ID mismatch at {entries[i].DesignId}.");
                Require(entries[i].Price == expectedPrices[i], $"Price mismatch at {entries[i].DesignId}.");
            }
        }

        private static void ValidateAcquisitionEffects()
        {
            var vault = new DemoRunState(91001);
            Grant(vault, "forbidden_vault", RelicRarity.Rare);
            Require(vault.Gold == 17, "Forbidden Vault must grant 12 Gold.");
            Require(vault.Curses.Entries.Sum(entry => entry.Copies) == 2, "Forbidden Vault must add two Curse Units.");

            var primer = new DemoRunState(91002);
            Grant(primer, "attribute_primer", RelicRarity.Rare);
            Require(primer.Level == 4 && primer.Experience == 2, "Attribute Primer must grant 12 XP through normal level progression.");
            Require(primer.Curses.Entries.Sum(entry => entry.Copies) == 1, "Attribute Primer must add one Curse Unit.");
        }

        private static void ValidatePoolAndMapPrimitives()
        {
            var state = new DemoRunState(91003);
            var inactive = state.Units.First(unit => state.Pool.TryGet(unit.Id, out var entry) && !entry.Active);
            Require(state.Pool.Activate(inactive.Id, UnitPoolState.BaseCopies(inactive.Cost)), "Extra unit activation failed.");
            Require(state.Pool.TryGet(inactive.Id, out var activated) && activated.ShopEligible, "Activated unit must be shop eligible.");

            var map = DemoNodeMap.Create(91003, 1);
            var normal = map.Nodes.First(node => node.Type == RunNodeType.Combat && !node.Visited);
            Require(map.ChangeNodeType(normal.Id, RunNodeType.Combat, RunNodeType.Elite), "Node transformation failed.");
            Require(map.GetNode(normal.Id).Type == RunNodeType.Elite, "Node transformation did not persist.");

            var offer = new ShopOffer { Unit = state.Units.First(unit => unit.Cost >= 2), PriceAdjustment = -1 };
            Require(offer.Cost == offer.Unit.Cost - 1, "Shop price adjustment failed.");
        }

        private static void ValidateEmptyPurseCourage()
        {
            var state = new DemoRunState(91004);
            var definition = state.Units.First(unit => !unit.Jobs.Contains("Vanguard"));
            var owned = new OwnedUnit(1, definition, 0) { Zone = PlacementZone.Board, Slot = 0 };
            var relic = new RelicDefinition("empty_purse_courage", RelicRarity.Legendary,
                RelicEffectKind.AuthoredTalisman, 0, 16, RelicCategory.NonEquipment,
                effectKey: "empty_purse_courage");

            var lowGold = new CombatSimulation(91004, new[] { owned }, Array.Empty<UnitDefinition>(),
                0f, new[] { relic }, 5);
            var lowGoldUnit = lowGold.Units.Single(unit => !unit.Enemy);
            Require(Mathf.Abs(lowGoldUnit.Shield - lowGoldUnit.MaxHealth * .12f) < .01f,
                "Empty-Purse Courage must grant a 12% Max Health Shield at 5 Gold.");
            lowGoldUnit.UpdateTimedShield(7.99f);
            Require(lowGoldUnit.Shield > 0f, "Empty-Purse Courage Shield expired before 8 seconds.");
            lowGoldUnit.UpdateTimedShield(.02f);
            Require(Mathf.Abs(lowGoldUnit.Shield) < .01f,
                "Empty-Purse Courage Shield must expire at 8 seconds.");

            var highGold = new CombatSimulation(91005, new[] { owned }, Array.Empty<UnitDefinition>(),
                0f, new[] { relic }, 6);
            Require(Mathf.Abs(highGold.Units.Single(unit => !unit.Enemy).Shield) < .01f,
                "Empty-Purse Courage must not trigger above 5 Gold.");
        }

        private static void ValidateConfirmedSynergyCorrections()
        {
            Require(SynergySnapshot.ThresholdsFor("Demon").SequenceEqual(new[] { 3, 5, 7 }),
                "Demon thresholds must be 3/5/7.");
            Require(SynergySnapshot.ThresholdsFor("Gobl").SequenceEqual(new[] { 1, 3, 5 }),
                "Gobl thresholds must be 1/3/5.");
            Require(SynergySnapshot.ThresholdsFor("Beastkin").SequenceEqual(new[] { 2, 4, 6, 8 }),
                "Beastkin thresholds must be 2/4/6/8.");
            Require(SynergySnapshot.ThresholdsFor("Treant").SequenceEqual(new[] { 2, 4, 6 }),
                "Treant thresholds must be 2/4/6.");
            Require(SynergySnapshot.ThresholdsFor("Ancient").SequenceEqual(new[] { 1, 3 }),
                "Ancient thresholds must be 1/3.");
            Require(SynergySnapshot.ThresholdsFor("Guardian").SequenceEqual(new[] { 2, 4, 6 }),
                "Guardian thresholds must be 2/4/6.");
            Require(SynergySnapshot.ThresholdsFor("Vanguard").SequenceEqual(new[] { 2, 4, 6 }),
                "Vanguard thresholds must be 2/4/6.");
            Require(SynergySnapshot.ThresholdsFor("Shaman").SequenceEqual(new[] { 1, 3, 5 }),
                "Shaman thresholds must be 1/3/5.");

            var state = new DemoRunState(91006);
            var slimes = state.Units.Where(unit => unit.Lineages.Contains("Slime")).OrderBy(unit => unit.Id).ToList();
            Require(slimes.Count == 6, "The Slime roster must contain exactly six units.");
            var eligible = slimes.Where(unit => state.Pool.TryGet(unit.Id, out var entry) && entry.ShopEligible).ToList();
            Require(eligible.Count > 0, "At least one Slime must be eligible for the fragment reward.");
            var expected = eligible[0];
            foreach (var slime in eligible.Where(unit => unit.Id != expected.Id)) state.Pool.SetThreeStarOwned(slime.Id, true);
            var owned = (List<OwnedUnit>)state.OwnedUnits;
            owned.Add(new OwnedUnit(910061, slimes[0], 24) { Star = 2, Zone = PlacementZone.Board, Slot = 24 });
            owned.Add(new OwnedUnit(910062, slimes[1], 25) { Zone = PlacementZone.Board, Slot = 25 });
            SetAutoProperty(state, "SlimeFragments", 4);
            var ownedBefore = state.OwnedUnits.Count;
            state.ResolveCombat(true);
            Require(state.SlimeFragments == 1,
                "Two Slimes with three total stars must gain one base Fragment plus one excess-star Fragment, then consume five.");
            Require(state.OwnedUnits.Count == ownedBefore + 1 && state.OwnedUnits.Any(unit =>
                    unit.Definition.Id == expected.Id && unit.Zone == PlacementZone.Bench),
                "Five Slime Fragments must grant the only eligible non-3-star Slime.");

            var pouchState = new DemoRunState(91009);
            Grant(pouchState, "slime_coin_pouch", RelicRarity.Rare);
            var eliteNode = pouchState.NodeMap.GetStartingNodes()[0];
            eliteNode.Type = RunNodeType.Elite;
            Require(pouchState.SelectNode(eliteNode.Id, out _), "Slime Coin Pouch elite setup failed.");
            pouchState.ResolveCombat(true);
            Require(pouchState.SlimeFragments == 1,
                "Slime Coin Pouch must grant its Elite/Boss victory fragment without requiring active Slime synergy.");

            var vanguards = DemoContentSeeds.CreateUnits().Where(unit => unit.Jobs.Contains("Vanguard")).Take(2).ToArray();
            var vanguardOwners = new[]
            {
                new OwnedUnit(910063, vanguards[0], 24) { Zone = PlacementZone.Board, Slot = 24 },
                new OwnedUnit(910064, vanguards[1], 25) { Zone = PlacementZone.Board, Slot = 25 }
            };
            var vanguardSimulation = new CombatSimulation(91007, vanguardOwners, Array.Empty<UnitDefinition>());
            var vanguard = vanguardSimulation.Units.First(unit => !unit.Enemy);
            Require(vanguard.Shield >= vanguard.MaxHealth * .119f, "Vanguard must start with its timed Shield.");
            vanguard.UpdateTimedShield(8f);
            vanguardSimulation.Update(CombatSimulation.TickDuration);
            Require(vanguard.Shield <= .01f && vanguard.EffectiveAttack > vanguard.Attack,
                "Vanguard Shield expiration must grant the Physical Attack bonus.");

            var precisionRelic = DemoRelicCatalog.TalismanRelics.First(item => item.Id == "precision_gear");
            var precisionOwner = new OwnedUnit(910065, slimes[0], 24) { Zone = PlacementZone.Board, Slot = 24 };
            var precisionSimulation = new CombatSimulation(91008, new[] { precisionOwner }, new[] { slimes[1] },
                0f, new[] { precisionRelic });
            var enemy = precisionSimulation.Units.First(unit => unit.Enemy);
            enemy.Mana = Mathf.Max(0f, enemy.MaxMana - 10f);
            precisionSimulation.Update(CombatSimulation.TickDuration);
            Require(enemy.CastSerial == 0, "Precision Gear must never reduce an enemy's required Mana.");
        }

        private static void ValidateFormationTalismans()
        {
            var units = DemoContentSeeds.CreateUnits().Take(8).ToArray();
            RelicDefinition Relic(string id) => DemoRelicCatalog.TalismanRelics.First(item => item.Id == id);
            OwnedUnit At(int index, int slot) => new OwnedUnit(92000 + index, units[index], slot)
                { Zone = PlacementZone.Board, Slot = slot };

            var rowSimulation = new CombatSimulation(92010,
                new[] { At(0, 24), At(1, 16), At(2, 0), At(3, 8) }, Array.Empty<UnitDefinition>(), 0f,
                new[] { Relic("frontline_banner"), Relic("backline_mana_lantern"), Relic("corner_scope") });
            var front = rowSimulation.Units.First(unit => unit.Id == 92000);
            var middleFront = rowSimulation.Units.First(unit => unit.Id == 92001);
            var backCorner = rowSimulation.Units.First(unit => unit.Id == 92002);
            var middleBack = rowSimulation.Units.First(unit => unit.Id == 92003);
            Require(front.Shield >= front.MaxHealth * .099f && middleFront.Shield < .01f,
                "Frontline Banner must affect only fixed row 1 farthest from the bench.");
            Require(backCorner.Mana >= 15f && middleBack.Mana < 15f,
                "Backline Mana Lantern must affect only fixed row 4 closest to the bench.");
            Require(backCorner.BonusRange == 1 && front.BonusRange == 0,
                "Corner Scope must affect only the two corners of fixed row 4.");

            var formation = new[] { At(0, 0), At(1, 1), At(2, 2), At(3, 3), At(4, 4), At(5, 6) };
            var wallSimulation = new CombatSimulation(92011, formation, Array.Empty<UnitDefinition>(), 0f,
                new[] { Relic("shieldwall_blueprint") });
            foreach (var member in wallSimulation.Units.Where(unit => unit.Column <= 4))
                Require(Mathf.Abs(member.BonusPhysicalDefense - 15f) < .01f,
                    "Every member of a five-unit contiguous Shieldwall must receive exactly one bonus.");
            Require(Mathf.Abs(wallSimulation.Units.First(unit => unit.Column == 6).BonusPhysicalDefense) < .01f,
                "A gap must split Shieldwall segments.");
        }

        private static void ValidateNonStackingEquipmentBreaks()
        {
            var unit = DemoContentSeeds.CreateUnits()[0];
            var combatant = new Combatant(93001, unit, 1, false, 7, 0, default);
            combatant.AddNonStackingEffect(CombatEffectType.ArmorBreak, .30f, 3f, -9001);
            combatant.UpdateEffects(1f, null);
            combatant.AddNonStackingEffect(CombatEffectType.ArmorBreak, .30f, 3f, -9001);
            Require(Mathf.Abs(combatant.EffectSum(CombatEffectType.ArmorBreak) - .30f) < .001f &&
                    combatant.Effects.Single(effect => effect.Type == CombatEffectType.ArmorBreak).Remaining >= 2.99f,
                "Equipment Physical Defense reduction must refresh without stacking.");
            combatant.AddNonStackingEffect(CombatEffectType.MagicBreak, .20f, 3f, -9002);
            combatant.AddNonStackingEffect(CombatEffectType.MagicBreak, .50f, 3f, -9002);
            Require(Mathf.Abs(combatant.EffectSum(CombatEffectType.MagicBreak) - .50f) < .001f,
                "Equipment Magic Defense reduction must keep one strongest non-stacking value.");
        }

        private static void Grant(DemoRunState state, string id, RelicRarity rarity)
        {
            var method = typeof(DemoRunState).GetMethod("AddRelic", BindingFlags.Instance | BindingFlags.NonPublic);
            Require(method != null, "DemoRunState.AddRelic reflection hook missing.");
            method.Invoke(state, new object[] { new RelicDefinition(id, rarity, RelicEffectKind.AuthoredTalisman,
                0, 0, RelicCategory.NonEquipment, effectKey: id) });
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
#endif
