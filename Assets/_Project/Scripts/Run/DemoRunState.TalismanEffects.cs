using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Combat;
using Vassalia.Content;

namespace Vassalia.Run
{
    public enum RegroupTalismanChoice { Gold, RemoveCurse, FreePoolRemoval }

    /// <summary>Run-layer handlers for authored talismans TA-001..030 and TA-081..100.</summary>
    public sealed partial class DemoRunState
    {
        private readonly HashSet<int> purchasedShopSlots = new HashSet<int>();
        private readonly HashSet<string> newcomerUnitsGranted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool spentGoldDuringPreparation;
        private bool firstPurchaseResolved;
        private bool firstSaleResolved;
        private bool firstXpPurchaseResolved;
        private bool firstUnitPurchaseResolved;
        private bool restockTriggered;
        private bool comparisonTriggered;
        private bool selloutTriggered;
        private bool poolRemovalDiscountUsed;
        private bool curseShieldUsed;
        private bool phantomTurnstilePaid;
        private bool selectiveRewardRerollUsed;
        private bool defeatUnitDiscountPending;
        private bool recruitmentGuaranteePending;
        private bool survivorRewardPending;
        private bool freePoolRemovalPending;
        private int unitPurchasesSinceReroll;
        private bool rerolledAtCurrentNode;
        private int shopPurchaseCount;
        private int freeRerolls;
        private int storageTagDiscountUses;
        private int curseEffectTriggerCount;
        private int pinnedShopIndex = -1;
        private int constellationRewardChapter;
        private int qualityRewardChapter;
        private int storytellerChapter;
        private int crossroadsUsedChapter;
        private int challengeUsedChapter;
        private int museumMilestonesConsumed;
        private bool oracleMirrorPending;
        private bool regroupTalismanResolved;

        public int PinnedShopIndex => pinnedShopIndex;
        public bool CanPinShopSlots => HasTalisman("regulars_pushpin");
        public bool CanRerollUnitReward => HasTalisman("selective_invitation") && PendingReward != null &&
                                           (PendingReward.Stage == CombatRewardStage.ReinforcementChoice ||
                                            PendingReward.Stage == CombatRewardStage.LootChoice && PendingReward.LootKind == LootRewardKind.Card) &&
                                           !PendingReward.PrimaryClaimed && !selectiveRewardRerollUsed;
        public bool CanSalvageCurrentRelicReward => HasTalisman("relic_salvage_hammer") && PendingReward != null &&
                                                    PendingReward.Stage != CombatRewardStage.BossRelicChoice &&
                                                    !PendingReward.RelicClaimed && PendingReward.RelicChoices.Count > 0;
        public bool CanUseCrossroadsCompass => HasTalisman("crossroads_compass") && crossroadsUsedChapter != Chapter;
        public bool CanUseChallengeSeal => HasTalisman("red_challenge_seal") && challengeUsedChapter != Chapter;
        public bool CanUseStorytellerChoice => HasTalisman("storytellers_invitation") && storytellerChapter != Chapter;
        public bool CanUseRegroupTalisman => HasTalisman("pilgrims_lunchbox") && CurrentNodeType == RunNodeType.Regroup && !regroupTalismanResolved;

        private bool HasTalisman(string effectKey) => ownedRelics.Any(relic =>
            string.Equals(relic.EffectKey, effectKey, StringComparison.Ordinal) ||
            string.Equals(relic.Id, effectKey, StringComparison.Ordinal));

        private bool IsTalismanOfferEligible(RelicDefinition relic)
        {
            var tag = relic.Id switch
            {
                "demonic_ashtray" => "Demon", "slime_coin_pouch" => "Slime", "undead_shroud" => "Undead",
                "gobl_stopwatch" => "Gobl", "darkmoon_wax_seal" => "Dark Elf", "beastkin_sachet" => "Beastkin",
                "broken_black_feather" => "Fallen", "worldtree_dew_vial" => "Treant", "ancient_gearplate" => "Ancient",
                "minor_demon_lord_decree" => "Demon Lord", "guardian_crest" => "Guardian",
                "broken_vanguard_spear" => "Vanguard", "warriors_second_grip" => "Warrior",
                "hunters_windfeather" => "Hunter", "assassins_black_coin" => "Assassin",
                "elemental_prism" => "Elementalist", "gravekeepers_nail" => "Necromancer",
                "battlemage_lightning_ring" => "Battle Mage", "shamans_tuning_fork" => "Shaman",
                "commanders_field_flag" => "Commander", _ => null
            };
            if (tag == null) return true;
            return Pool.Entries.Where(entry => entry.Active && !entry.PermanentlyRemoved)
                .Select(entry => unitLookup[entry.UnitId])
                .Any(unit => unit.Lineages.Contains(tag) || unit.Jobs.Contains(tag));
        }

        private void ResetTalismanNodeState()
        {
            spentGoldDuringPreparation = false;
            firstPurchaseResolved = false;
            firstSaleResolved = false;
            firstXpPurchaseResolved = false;
            firstUnitPurchaseResolved = false;
            restockTriggered = false;
            comparisonTriggered = false;
            selloutTriggered = false;
            poolRemovalDiscountUsed = false;
            curseShieldUsed = false;
            phantomTurnstilePaid = false;
            selectiveRewardRerollUsed = false;
            unitPurchasesSinceReroll = 0;
            rerolledAtCurrentNode = false;
            freeRerolls = 0;
            if (HasBossRule("lock_of_fate")) freeRerolls = 1;
            if (HasBossRule("lock_of_fate")) ShopLocked = false;
            purchasedShopSlots.Clear();
            pinnedShopIndex = -1;
            regroupTalismanResolved = false;
        }

        private void SpendPreparationGold(int amount)
        {
            if (amount > 0) spentGoldDuringPreparation = true;
        }

        private int UnitOfferCost(ShopOffer offer, bool reservation = false)
        {
            var cost = offer.Cost;
            if (offer.IsCurse)
                return cost + (HasTalisman("exorcists_tongs") ? 1 : 0);
            if (defeatUnitDiscountPending) cost -= 2;
            if (HasTalisman("bundle_purchase_string") && rerolledAtCurrentNode && unitPurchasesSinceReroll == 2) cost -= 1;
            if (HasBossRule("greed_vault")) cost += 1;
            if (reservation && HasBossRule("royal_contract")) cost -= 1;
            if (!firstUnitPurchaseResolved && HasBossRule("merchants_crown")) cost -= 1;
            return Math.Max(reservation || HasBossRule("merchants_crown") ? 1 : 0, cost);
        }

        private void ResolvePurchaseTalismans(int offerIndex, ShopOffer offer, int paidCost,
            bool countsTowardSellout = true, bool allowSelloutRefresh = true)
        {
            ResolveGenericShopPurchase(paidCost);

            if (offer.IsCurse)
            {
                if (HasTalisman("exorcists_tongs")) Curses.Remove(offer.Curse.Id);
                return;
            }

            if (defeatUnitDiscountPending) defeatUnitDiscountPending = false;
            unitPurchasesSinceReroll++;
            if (countsTowardSellout) purchasedShopSlots.Add(offerIndex);
            if (!firstUnitPurchaseResolved)
            {
                firstUnitPurchaseResolved = true;
                if (HasTalisman("twin_price_tag") && Random.Range(0, 100) < 20 && Pool.TryTake(offer.Unit.Id))
                    GrantOwnedUnit(offer.Unit);
            }
            if (HasTalisman("restock_stamp") && !restockTriggered && unitPurchasesSinceReroll >= 3)
            {
                freeRerolls++;
                restockTriggered = true;
            }
            if (allowSelloutRefresh && countsTowardSellout && HasTalisman("sellout_bell") && !selloutTriggered &&
                purchasedShopSlots.Count >= ActiveShopSlotCount)
            {
                selloutTriggered = true;
                RefreshShop(true);
                purchasedShopSlots.Clear();
                unitPurchasesSinceReroll = 0;
            }
        }

        private void ResolveGenericShopPurchase(int paidCost)
        {
            SpendPreparationGold(paidCost);
            if (!firstPurchaseResolved)
            {
                firstPurchaseResolved = true;
                if (paidCost >= 3 && HasTalisman("bottled_change_fairy")) Gold += 1;
            }
            shopPurchaseCount++;
            if (HasTalisman("triple_ledger") && shopPurchaseCount % 3 == 0) Gold += 2;
        }

        private void GrantOwnedUnit(UnitDefinition unit)
        {
            var benchSlot = FindEmptyBenchSlot();
            if (benchSlot < 0 && !WouldCombine(unit.Id))
            {
                Pool.Return(unit.Id);
                return;
            }
            ownedUnits.Add(new OwnedUnit(nextInstanceId++, unit, Math.Max(0, benchSlot)));
            ResolveCombinations(unit.Id);
        }

        private void ResolveSaleTalisman(ref int value)
        {
            if (!firstSaleResolved)
            {
                firstSaleResolved = true;
                if (HasTalisman("pawnshop_seal")) value += 1;
            }
        }

        private int ExperiencePurchaseAmount()
        {
            if (!firstXpPurchaseResolved && HasTalisman("early_investment_note") &&
                (CurrentNodeType == RunNodeType.Combat || CurrentNodeType == RunNodeType.Elite || CurrentNodeType == RunNodeType.Boss))
            {
                firstXpPurchaseResolved = true;
                return 6;
            }
            firstXpPurchaseResolved = true;
            return 4;
        }

        private int EffectiveRerollCost()
        {
            if (freeRerolls > 0) return 0;
            return Math.Max(0, 2 + rerollSurcharge + (HasBossRule("golden_display") ? 1 : 0) - RelicValue(RelicEffectKind.RerollDiscount) -
                               (storageTagDiscountUses > 0 ? 1 : 0));
        }

        private void ConsumeRerollBenefit(int paidCost)
        {
            SpendPreparationGold(paidCost);
            if (freeRerolls > 0) freeRerolls--;
            if (storageTagDiscountUses > 0) storageTagDiscountUses--;
            unitPurchasesSinceReroll = 0;
            rerolledAtCurrentNode = true;
        }

        public bool TryPinShopSlot(int index, out string reason)
        {
            reason = string.Empty;
            if (!HasTalisman("regulars_pushpin") || index < 0 || index >= ActiveShopSlotCount || shop[index] == null || shop[index].IsEmpty)
            {
                reason = "system.offer_unavailable";
                return false;
            }
            pinnedShopIndex = pinnedShopIndex == index ? -1 : index;
            Changed?.Invoke();
            return true;
        }

        private void ResolveShopGuarantees(bool firstShop, bool firstReroll)
        {
            if (firstShop && recruitmentGuaranteePending && HasTalisman("recruitment_poster"))
            {
                EnsureOfferMatches(unit => unit.Cost <= 2, 2);
                recruitmentGuaranteePending = false;
            }
            if (firstShop && Level >= 7 && HasTalisman("appraisal_loupe"))
                EnsureOfferMatches(unit => unit.Cost >= 4, 1);
            if (firstReroll && HasTalisman("synergy_compass"))
            {
                var deployed = ownedUnits.Where(unit => unit.Zone == PlacementZone.Board).Select(unit => unit.Definition).ToList();
                var snapshot = SynergySnapshot.Create(deployed);
                var tags = new HashSet<string>(deployed.SelectMany(unit => unit.Lineages.Concat(unit.Jobs))
                    .Where(tag => snapshot.Tier(tag) > 0), StringComparer.OrdinalIgnoreCase);
                if (tags.Count > 0)
                    EnsureOfferMatches(unit => unit.Lineages.Concat(unit.Jobs).Any(tags.Contains), 1);
            }
            if (!comparisonTriggered && HasTalisman("comparison_sheet") &&
                Enumerable.Range(1, 5).All(cost => shop.Any(offer => offer != null && !offer.IsEmpty && !offer.IsCurse && offer.Unit.Cost == cost)))
            {
                comparisonTriggered = true;
                freeRerolls++;
            }
            if (HasTalisman("regulars_pushpin") && pinnedShopIndex < 0)
            {
                var candidate = Enumerable.Range(0, ActiveShopSlotCount).Where(i => shop[i] != null && !shop[i].IsEmpty)
                    .OrderByDescending(i => shop[i].Cost).DefaultIfEmpty(-1).First();
                pinnedShopIndex = candidate;
            }
            if (!phantomTurnstilePaid && HasTalisman("illusion_turnstile") && shop.Any(offer => offer != null && !offer.IsEmpty && offer.IsCurse && offer.Curse.Kind == CurseKind.Phantom))
            {
                phantomTurnstilePaid = true;
                Gold += 2;
            }
        }

        private void EnsureOfferMatches(Func<UnitDefinition, bool> predicate, int minimum)
        {
            var present = shop.Count(offer => offer != null && !offer.IsEmpty && !offer.IsCurse && predicate(offer.Unit));
            for (var i = ActiveShopSlotCount - 1; i >= 0 && present < minimum; i--)
            {
                if (i == pinnedShopIndex || shop[i] != null && !shop[i].IsEmpty && !shop[i].IsCurse && predicate(shop[i].Unit)) continue;
                if (shop[i] != null && !shop[i].IsEmpty && !shop[i].IsCurse) Pool.Return(shop[i].Unit.Id);
                var candidates = Units.Where(unit => predicate(unit) && Pool.TryGet(unit.Id, out var entry) && entry.ShopEligible).ToList();
                if (candidates.Count == 0) break;
                var unit = candidates[Random.Range(0, candidates.Count)];
                if (!Pool.TryTake(unit.Id)) continue;
                shop[i] = new ShopOffer { Unit = unit };
                present++;
            }
        }

        private int PoolAdditionCopies(UnitDefinition unit, bool wasActive)
        {
            var copies = UnitPoolState.BaseCopies(unit.Cost);
            if (HasTalisman("small_copy_mold") && unit.Cost <= 2) copies += 4;
            if (HasTalisman("large_copy_mold") && unit.Cost >= 4) copies += 2;
            var activeUnits = ownedUnits.Where(value => value.Zone == PlacementZone.Board).Select(value => value.Definition).ToList();
            var snapshot = SynergySnapshot.Create(activeUnits);
            if (HasTalisman("lineage_registry") && unit.Lineages.Any(tag => snapshot.Tier(tag) > 0)) copies += 2;
            if (HasTalisman("job_union_card") && unit.Jobs.Any(tag => snapshot.Tier(tag) > 0)) copies += 2;
            return copies;
        }

        private void AddUnitToPool(UnitDefinition unit)
        {
            Pool.TryGet(unit.Id, out var before);
            var wasActive = before != null && before.Active && !before.PermanentlyRemoved;
            var copies = PoolAdditionCopies(unit, wasActive);
            if (wasActive) Pool.AddCopies(unit.Id, copies);
            else Pool.Activate(unit.Id, copies);
            if (!wasActive && HasTalisman("newcomer_welcome_sign") && newcomerUnitsGranted.Add(unit.Id) && Pool.TryTakeGrantedCopy(unit.Id))
                GrantOwnedUnit(unit);
        }

        private void OnThreeStarCompleted()
        {
            if (HasTalisman("constellation_certificate") && constellationRewardChapter != Chapter)
            {
                constellationRewardChapter = Chapter;
                Gold += 5;
            }
            if (HasTalisman("storage_tag")) storageTagDiscountUses += 2;
        }

        public bool RerollUnitRewards(out string reason)
        {
            reason = string.Empty;
            if (!CanRerollUnitReward) { reason = "system.reward_unavailable"; return false; }
            selectiveRewardRerollUsed = true;
            var count = PendingReward.UnitChoices.Count;
            FillUnifiedReinforcementChoices(PendingReward, count);
            if (PendingReward.SelectedPath == CombatRewardPath.Loot)
                foreach (var choice in PendingReward.UnitChoices) choice.Copies = 1;
            Changed?.Invoke();
            return true;
        }

        private void ApplyAutomaticSelectiveInvitation(CombatReward reward)
        {
            if (!HasTalisman("selective_invitation") || selectiveRewardRerollUsed) return;
            var original = reward.UnitChoices.ToList();
            var originalScore = original.Sum(value => value.Unit.Cost * 100 + value.Copies);
            reward.UnitChoices.Clear();
            FillUnitRewardChoices(reward, original.Count);
            var rerolledScore = reward.UnitChoices.Sum(value => value.Unit.Cost * 100 + value.Copies);
            if (rerolledScore < originalScore)
            {
                reward.UnitChoices.Clear();
                reward.UnitChoices.AddRange(original);
            }
            selectiveRewardRerollUsed = true;
        }

        private void ResolveRunEconomyAfterCombat(bool won, bool noAllyDeaths, bool bountyKilled, RunNodeType type)
        {
            if (won && HasTalisman("dusty_piggy_bank") && !spentGoldDuringPreparation) Gold += 2;
            if (won && noAllyDeaths && HasTalisman("victory_wallet")) Gold += 2;
            if (HasTalisman("compound_calculator") && Gold >= 30) Gold += 1;
            if (bountyKilled && HasTalisman("bounty_register")) Gold += type == RunNodeType.Boss ? 4 : 2;
            if (!won)
            {
                defeatUnitDiscountPending = HasTalisman("defeat_receipt");
                recruitmentGuaranteePending = HasTalisman("recruitment_poster");
                survivorRewardPending = HasTalisman("survivors_ribbon");
                if (HasTalisman("black_blood_contract")) AddRandomCurse();
            }
            if (won && HasTalisman("curse_dividend_note"))
                Gold += Math.Min(3, Curses.Entries.Count(entry => entry.Copies > 0));
        }

        private void ResolveAcquisitionTalisman(RelicDefinition relic)
        {
            var id = relic.EffectKey ?? relic.Id;
            switch (id)
            {
                case "forbidden_vault": Gold += 12; Curses.Add(CurseKind.Phantom, Random.Range(1, 6)); Curses.Add(CurseKind.Phantom, Random.Range(1, 6)); break;
                case "attribute_primer": AddExperience(12); Curses.Add(CurseKind.Weighted, Random.Range(1, 6)); break;
                case "cracked_oracle_mirror": oracleMirrorPending = true; AddRandomCurse(); AddRandomCurse(); break;
                case "crooked_portal": ActivateRandomExtra(); Curses.Add(CurseKind.Phantom, Random.Range(1, 6)); Curses.Add(CurseKind.Phantom, Random.Range(1, 6)); break;
            }
        }

        private void ActivateRandomExtra()
        {
            var inactive = Units.Where(unit => Pool.TryGet(unit.Id, out var entry) && (!entry.Active || entry.PermanentlyRemoved)).ToList();
            if (inactive.Count == 0) return;
            var unit = inactive[Random.Range(0, inactive.Count)];
            Pool.Activate(unit.Id, UnitPoolState.BaseCopies(unit.Cost));
        }

        private int TalismanShopCost(RelicDefinition relic, int cost) =>
            relic.Category == RelicCategory.NonEquipment && HasTalisman("smugglers_license") ? Math.Max(0, cost - 2) : cost;

        private RelicRarity UpgradeRarity(RelicRarity rarity) => rarity == RelicRarity.Common ? RelicRarity.Rare :
            rarity == RelicRarity.Rare ? RelicRarity.Legendary : rarity;

        private RelicRarity ApplyRewardRarityTalismans(RelicRarity rarity)
        {
            if (oracleMirrorPending)
            {
                oracleMirrorPending = false;
                rarity = UpgradeRarity(rarity);
            }
            if (HasTalisman("quality_certificate") && qualityRewardChapter != Chapter)
            {
                qualityRewardChapter = Chapter;
                if (rarity == RelicRarity.Common) rarity = RelicRarity.Rare;
            }
            return rarity;
        }

        private bool ShouldUpgradeMuseumOffer()
        {
            if (!HasTalisman("museum_catalogue")) return false;
            var milestones = ownedRelics.Where(relic => TalismanRelicCatalog.TryGet(relic.Id, out _))
                .Select(relic => relic.Id).Distinct(StringComparer.Ordinal).Count() / 5;
            if (milestones <= museumMilestonesConsumed) return false;
            museumMilestonesConsumed++;
            return true;
        }

        public bool TryTransformConnectedNode(int nodeId, RunNodeType replacement, out string reason)
        {
            reason = string.Empty;
            var connected = CurrentMapNode != null ? CurrentMapNode.NextNodeIds.Contains(nodeId) : reachableNodeIds.Contains(nodeId);
            if (!connected) { reason = "system.node_unreachable"; return false; }
            if (replacement == RunNodeType.Elite)
            {
                if (!HasTalisman("red_challenge_seal") || challengeUsedChapter == Chapter) { reason = "system.invalid_node_action"; return false; }
                if (!NodeMap.ChangeNodeType(nodeId, RunNodeType.Combat, RunNodeType.Elite)) { reason = "system.invalid_node_action"; return false; }
                challengeUsedChapter = Chapter;
            }
            else
            {
                if (!HasTalisman("crossroads_compass") || crossroadsUsedChapter == Chapter ||
                    replacement != RunNodeType.Event && replacement != RunNodeType.Regroup)
                { reason = "system.invalid_node_action"; return false; }
                if (!NodeMap.ChangeNodeType(nodeId, RunNodeType.Combat, replacement)) { reason = "system.invalid_node_action"; return false; }
                crossroadsUsedChapter = Chapter;
            }
            Changed?.Invoke();
            return true;
        }

        private void ApplyAutomaticConnectedNodeTransforms()
        {
            if (CurrentMapNode == null) return;
            var normal = CurrentMapNode.NextNodeIds.Select(NodeMap.GetNode)
                .Where(node => node != null && node.Type == RunNodeType.Combat).OrderBy(node => node.Id).ToList();
            if (HasTalisman("red_challenge_seal") && challengeUsedChapter != Chapter && normal.Count > 0)
            {
                NodeMap.ChangeNodeType(normal[0].Id, RunNodeType.Combat, RunNodeType.Elite);
                challengeUsedChapter = Chapter;
                normal.RemoveAt(0);
            }
            if (HasTalisman("crossroads_compass") && crossroadsUsedChapter != Chapter && normal.Count > 0)
            {
                NodeMap.ChangeNodeType(normal[0].Id, RunNodeType.Combat,
                    (Chapter + CurrentMapNode.Floor) % 2 == 0 ? RunNodeType.Event : RunNodeType.Regroup);
                crossroadsUsedChapter = Chapter;
            }
        }

        public bool SalvageRelicReward(out string reason)
        {
            reason = string.Empty;
            if (!HasTalisman("relic_salvage_hammer") || PendingReward == null || PendingReward.RelicClaimed || PendingReward.RelicChoices.Count == 0)
            { reason = "system.reward_unavailable"; return false; }
            Gold += Chapter <= 1 ? 8 : Chapter == 2 ? 12 : 18;
            PendingReward.RelicClaimed = true;
            PendingReward.RequiresRelicChoice = false;
            PendingReward.PrimaryClaimed = true;
            AdvanceCombatRewardAfterPrimary();
            Changed?.Invoke();
            return true;
        }

        public bool ResolveRegroupTalisman(RegroupTalismanChoice choice, out string reason)
        {
            reason = string.Empty;
            if (!HasTalisman("pilgrims_lunchbox") || CurrentNodeType != RunNodeType.Regroup)
            { reason = "system.invalid_node_action"; return false; }
            if (regroupTalismanResolved) { reason = "system.invalid_node_action"; return false; }
            switch (choice)
            {
                case RegroupTalismanChoice.Gold: Gold += 4; break;
                case RegroupTalismanChoice.RemoveCurse:
                    if (!Curses.RemoveOne()) { reason = "system.curse_unavailable"; return false; }
                    break;
                case RegroupTalismanChoice.FreePoolRemoval: freePoolRemovalPending = true; break;
            }
            regroupTalismanResolved = true;
            Changed?.Invoke();
            return true;
        }

        private bool ResolveStorytellerChoice(int choice, out string key)
        {
            key = "system.invalid_node_action";
            if (choice != 3 || !HasTalisman("storytellers_invitation") || storytellerChapter == Chapter) return false;
            storytellerChapter = Chapter;
            Gold += 8;
            key = "system.event_storyteller_gold";
            return true;
        }

        private void RegisterCurseEffectTrigger()
        {
            curseEffectTriggerCount++;
            if (HasTalisman("penitents_prayer_beads") && curseEffectTriggerCount % 5 == 0)
            {
                var choices = Curses.Entries.Where(entry => entry.Copies > 0).ToList();
                if (choices.Count > 0) Curses.Remove(choices[Random.Range(0, choices.Count)].Definition.Id);
            }
        }
    }
}
