using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Combat;
using Vassalia.Content;

namespace Vassalia.Run
{
    public sealed partial class DemoRunState
    {
        public const int BenchSize = 9;
        public const int BoardColumns = 8;
        public const int PlayerBoardRows = 4;

        private readonly Dictionary<string, UnitDefinition> unitLookup;
        private readonly ShopBalanceData shopBalance;
        private readonly RewardBalanceData rewardBalance;
        private readonly List<OwnedUnit> ownedUnits = new List<OwnedUnit>();
        private readonly List<RelicDefinition> ownedRelics = new List<RelicDefinition>();
        private readonly List<EquipmentInstance> ownedEquipment = new List<EquipmentInstance>();
        private readonly ShopOffer[] shop = new ShopOffer[6];
        private readonly RelicOffer[] combatRelics = new RelicOffer[3];
        private readonly RelicOffer[] wandererRelics = new RelicOffer[6];
        private readonly PoolAdditionOffer[] wandererUnits = new PoolAdditionOffer[5];
        private readonly List<string> removalCandidates = new List<string>();
        private readonly HashSet<int> reachableNodeIds = new HashSet<int>();
        private int nextInstanceId = 1;
        private int nextEquipmentInstanceId = 1;
        private int rerollSurcharge;
        private int wandererRerollCount;
        private int poolRemovalUses;
        private string pendingRecruitmentReservationId;
        private int pendingRecruitmentReservationVisits;
        private ShopOffer recruitmentReservationOffer;
        private string lastReinforcedUnitId;
        private string royalCrestSynergyTag;

        public DemoRunState(int seed, ShopBalanceData balance = null, RewardBalanceData rewards = null)
        {
            Seed = seed;
            Random = new RunRandom(seed);
            Units = DemoContentSeeds.CreateUnits();
            shopBalance = balance ?? ShopBalanceData.CreateDefault();
            rewardBalance = rewards ?? RewardBalanceData.CreateDefault();
            unitLookup = Units.ToDictionary(unit => unit.Id, StringComparer.OrdinalIgnoreCase);
            Pool = new UnitPoolState(Units, DemoContentSeeds.StartingUnitIds, shopBalance);
            Curses = new CursePoolState();
            Gold = 5;
            Level = 1;
            Lives = 3;
            Chapter = 1;
            NodeMap = DemoNodeMap.Create(seed, Chapter);
            SetReachable(NodeMap.GetStartingNodes());
            RefreshShop(false);
        }

        public event Action Changed;
        public int Seed { get; }
        public RunRandom Random { get; }
        public IReadOnlyList<UnitDefinition> Units { get; }
        public UnitPoolState Pool { get; }
        public CursePoolState Curses { get; }
        public DemoNodeMap NodeMap { get; private set; }
        public RunMapNode CurrentMapNode { get; private set; }
        public IReadOnlyCollection<int> ReachableNodeIds => reachableNodeIds;
        public IReadOnlyList<OwnedUnit> OwnedUnits => ownedUnits;
        public IReadOnlyList<RelicDefinition> OwnedRelics => ownedRelics;
        public IReadOnlyList<EquipmentInstance> OwnedEquipment => ownedEquipment;
        public IEnumerable<EquipmentInstance> InventoryEquipment => ownedEquipment.Where(item => item.AttachedUnitId < 0);
        public IReadOnlyList<ShopOffer> Shop => shop.Take(ActiveShopSlotCount).ToArray();
        public ShopOffer RecruitmentReservationOffer => recruitmentReservationOffer;
        public int RecruitmentReservationCost => recruitmentReservationOffer == null ? 0 : UnitOfferCost(recruitmentReservationOffer, true);
        public IReadOnlyList<RelicOffer> CombatRelics => combatRelics;
        public IReadOnlyList<RelicOffer> WandererRelics => wandererRelics;
        public IReadOnlyList<PoolAdditionOffer> WandererUnits => wandererUnits;
        public IReadOnlyList<string> RemovalCandidates => removalCandidates;
        public string RoyalCrestSynergyTag => royalCrestSynergyTag;
        public IReadOnlyList<string> AvailableRoyalCrestSynergies => Units.Where(unit => Pool.TryGet(unit.Id, out var entry) && entry.Active && !entry.PermanentlyRemoved)
            .SelectMany(unit => unit.Lineages.Concat(unit.Jobs)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToList();
        public DemoEventSession CurrentEvent { get; private set; }
        public EventTransformationResult LastEventTransformation { get; private set; }
        public CombatReward PendingReward { get; private set; }
        public RecruitmentRewardSession PendingRecruitmentReward { get; private set; }
        public int Gold { get; private set; }
        public int Level { get; private set; }
        public int Experience { get; private set; }
        public int ExperienceToNextLevel => Level >= 10 ? 0 : RequiredExperience(Level);
        public bool CanPurchaseExperience => !RunEnded && !(Chapter == 1 && Node <= 2);
        public bool EarlyCombatProtectionEnabled => Chapter == 1 && Node <= 2;
        public int Lives { get; private set; }
        public int Chapter { get; private set; }
        public int Node => CurrentMapNode?.Floor ?? Math.Min(16, NodeMap.Nodes.Where(node => !node.Visited).Select(node => node.Floor).DefaultIfEmpty(16).Min());
        private bool shopLocked;
        public bool ShopLocked { get => shopLocked; set => shopLocked = value && !HasBossRule("lock_of_fate"); }
        public int ActiveShopSlotCount => HasBossRule("golden_display") ? 6 : 5;
        public int DeploymentCount => ownedUnits.Count(unit => unit.Zone == PlacementZone.Board);
        public int DeploymentCap => Level + RelicValue(RelicEffectKind.DeploymentCap) + (HasBossRule("empty_throne") ? 1 : 0);
        public RunNodeType CurrentNodeType => CurrentMapNode?.Type ?? RunNodeType.Combat;
        public int ItemRemovers { get; private set; }
        public int SlimeFragments { get; private set; }
        public bool DemoCleared { get; private set; }
        public bool GameOver => Lives <= 0;
        public bool RunEnded => DemoCleared || GameOver;
        public bool AwaitingNodeSelection => CurrentMapNode == null && !RunEnded;
        public bool PlacementLocked { get; private set; }
        public bool EquipmentAttachmentLocked { get; private set; }
        public bool RerollLocked { get; private set; }
        public float PendingCombatDamageRatio { get; private set; }
        public int RerollCost => EffectiveRerollCost();
        public int WandererRerollCost => Math.Max(1, 1 + wandererRerollCount - RelicValue(RelicEffectKind.RerollDiscount));
        public int PoolRemovalCost => freePoolRemovalPending ? 0 : Math.Max(0, 8 + poolRemovalUses * 4 -
            (HasTalisman("pruning_shears") && !poolRemovalDiscountUsed ? 3 : 0));

        public bool SelectNode(int nodeId, out string reason)
        {
            reason = string.Empty;
            if (!AwaitingNodeSelection || !reachableNodeIds.Contains(nodeId))
            {
                reason = "system.node_unreachable";
                return false;
            }

            CurrentMapNode = NodeMap.GetNode(nodeId);
            reachableNodeIds.Clear();
            ResetNodeRestrictions();
            ResetTalismanNodeState();
            if (CurrentNodeType != RunNodeType.Combat && CurrentNodeType != RunNodeType.Elite && CurrentNodeType != RunNodeType.Boss)
                defeatUnitDiscountPending = false;
            if (CurrentNodeType == RunNodeType.Combat || CurrentNodeType == RunNodeType.Elite || CurrentNodeType == RunNodeType.Boss)
            {
                EnterCombatShop();
            }
            else if (CurrentNodeType == RunNodeType.Shop)
            {
                BeginWandererShop();
            }
            else if (CurrentNodeType == RunNodeType.Event)
            {
                BeginEvent();
            }
            Changed?.Invoke();
            return true;
        }

        public bool Buy(int offerIndex, out string reason)
        {
            reason = string.Empty;
            if (offerIndex < 0 || offerIndex >= ActiveShopSlotCount || shop[offerIndex].IsEmpty)
            {
                reason = "system.offer_unavailable";
                return false;
            }

            var offer = shop[offerIndex];
            if (offer.IsCurse && !offer.Curse.Purchasable)
            {
                reason = "system.curse_unpurchasable";
                return false;
            }

            if (offer.IsCurse)
            {
                var curseCost = UnitOfferCost(offer);
                if (Gold < curseCost)
                {
                    reason = "system.not_enough_gold";
                    return false;
                }
                Gold -= curseCost;
                offer.Sold = true;
                ResolvePurchaseTalismans(offerIndex, offer, curseCost);
                Changed?.Invoke();
                return true;
            }

            var plan = GetShopPurchasePlan(offerIndex);
            var benchFull = FindEmptyBenchSlot() < 0;
            if (benchFull && !plan.CanPurchaseWithFullBench)
            {
                reason = "system.bench_full";
                return false;
            }
            if (Gold < plan.TotalCost)
            {
                reason = "system.not_enough_gold";
                return false;
            }

            var purchasedOffers = plan.OfferIndices.Select(index => (index, offer: shop[index],
                paidCost: SequentialUnitOfferCost(shop[index], Array.IndexOf(plan.OfferIndices, index)))).ToList();
            Gold -= plan.TotalCost;
            for (var i = 0; i < purchasedOffers.Count; i++)
            {
                var purchased = purchasedOffers[i];
                purchased.offer.Sold = true;
                var benchSlot = FindEmptyBenchSlot();
                ownedUnits.Add(new OwnedUnit(nextInstanceId++, purchased.offer.Unit,
                    benchSlot >= 0 ? benchSlot : BenchSize + i));
            }
            ResolveCombinations(offer.Unit.Id);
            NormalizeTemporaryBenchSlots();
            for (var i = 0; i < purchasedOffers.Count; i++)
            {
                var purchased = purchasedOffers[i];
                ResolvePurchaseTalismans(purchased.index, purchased.offer, purchased.paidCost, true,
                    i == purchasedOffers.Count - 1);
            }
            Changed?.Invoke();
            return true;
        }

        public ShopPurchasePlan GetShopPurchasePlan(int offerIndex)
        {
            if (offerIndex < 0 || offerIndex >= ActiveShopSlotCount || shop[offerIndex] == null ||
                shop[offerIndex].IsEmpty || shop[offerIndex].IsCurse)
                return new ShopPurchasePlan(offerIndex, Array.Empty<int>(), false, 0, 0, 0, false, false);

            var unitId = shop[offerIndex].Unit.Id;
            var matchingIndices = Enumerable.Range(0, ActiveShopSlotCount)
                .Where(index => index == offerIndex || index != offerIndex && shop[index] != null && !shop[index].IsEmpty &&
                    !shop[index].IsCurse && string.Equals(shop[index].Unit.Id, unitId, StringComparison.OrdinalIgnoreCase))
                .OrderBy(index => index == offerIndex ? 0 : 1).ThenBy(index => index).ToArray();
            var benchFull = FindEmptyBenchSlot() < 0;
            var requiredCopies = 1;
            var result = SimulatePurchases(unitId, 1);
            var canPurchaseWithFullBench = !benchFull;
            if (benchFull)
            {
                canPurchaseWithFullBench = false;
                for (var count = 1; count <= matchingIndices.Length; count++)
                {
                    var candidate = SimulatePurchases(unitId, count);
                    if (!candidate.CanUpgrade || candidate.FinalInstanceCount > candidate.InitialInstanceCount) continue;
                    requiredCopies = count;
                    result = candidate;
                    canPurchaseWithFullBench = true;
                    break;
                }
            }

            var selectedIndices = matchingIndices.Take(requiredCopies).ToArray();
            var totalCost = selectedIndices.Select((index, offset) => SequentialUnitOfferCost(shop[index], offset)).Sum();
            return new ShopPurchasePlan(offerIndex, selectedIndices, result.CanUpgrade, result.ResultStar,
                requiredCopies, totalCost, canPurchaseWithFullBench, Gold >= totalCost);
        }

        public bool BuyRecruitmentReservation(out string reason)
        {
            reason = string.Empty;
            var offer = recruitmentReservationOffer;
            if (offer == null || offer.IsEmpty || offer.IsCurse)
            {
                reason = "system.offer_unavailable";
                return false;
            }
            var paidCost = UnitOfferCost(offer, true);
            if (Gold < paidCost)
            {
                reason = "system.not_enough_gold";
                return false;
            }
            var benchSlot = FindEmptyBenchSlot();
            if (benchSlot < 0 && !WouldCombine(offer.Unit.Id))
            {
                reason = "system.bench_full";
                return false;
            }

            Gold -= paidCost;
            ownedUnits.Add(new OwnedUnit(nextInstanceId++, offer.Unit, Math.Max(0, benchSlot)));
            ResolveCombinations(offer.Unit.Id);
            ResolvePurchaseTalismans(-1, offer, paidCost, false);
            recruitmentReservationOffer = null;
            pendingRecruitmentReservationVisits = Math.Max(0, pendingRecruitmentReservationVisits - 1);
            if (pendingRecruitmentReservationVisits == 0) pendingRecruitmentReservationId = null;
            Changed?.Invoke();
            return true;
        }

        public bool BuyCombatRelic(int index, out string reason)
        {
            reason = string.Empty;
            if (index < 0 || index >= combatRelics.Length || combatRelics[index].IsEmpty)
            {
                reason = "system.offer_unavailable";
                return false;
            }
            var paidCost = combatRelics[index].Cost;
            if (Gold < paidCost)
            {
                reason = "system.not_enough_gold";
                return false;
            }
            Gold -= paidCost;
            ResolveGenericShopPurchase(paidCost);
            AddRelic(combatRelics[index].Relic);
            combatRelics[index].Sold = true;
            Changed?.Invoke();
            return true;
        }

        public bool Reroll(out string reason)
        {
            reason = string.Empty;
            if (RerollLocked)
            {
                reason = "system.reroll_sealed";
                return false;
            }
            var cost = RerollCost;
            if (Gold < cost)
            {
                reason = "system.not_enough_gold";
                return false;
            }
            Gold -= cost;
            ConsumeRerollBenefit(cost);
            rerollSurcharge = 0;
            ResolveCurseRerollEffects();
            ExpireRecruitmentReservation();
            RefreshShop(true);
            ResolveShopGuarantees(false, true);
            Changed?.Invoke();
            return true;
        }

        public bool LevelUp(out string reason)
        {
            reason = string.Empty;
            if (!CanPurchaseExperience) { reason = "system.xp_purchase_locked"; return false; }
            if (Level >= 10) { reason = "system.max_level"; return false; }
            if (Gold < 4) { reason = "system.not_enough_gold"; return false; }
            Gold -= 4;
            SpendPreparationGold(4);
            AddExperience(ExperiencePurchaseAmount());
            Changed?.Invoke();
            return true;
        }

        public static int RequiredExperience(int level)
        {
            var requirements = new[] { 0, 2, 2, 6, 10, 20, 36, 60, 68, 68 };
            return level >= 1 && level < requirements.Length ? requirements[level] : 0;
        }

        private void AddExperience(int amount)
        {
            Experience += Math.Max(0, amount);
            while (Level < 10)
            {
                var required = RequiredExperience(Level);
                if (Experience < required) break;
                Experience -= required;
                Level++;
            }
            if (Level >= 10) Experience = 0;
        }

        public bool MoveUnit(int instanceId, PlacementZone destinationZone, int destinationSlot, out string reason)
        {
            reason = string.Empty;
            var unit = ownedUnits.FirstOrDefault(candidate => candidate.InstanceId == instanceId);
            if (unit == null) { reason = "system.unit_missing"; return false; }
            if (PlacementLocked) { reason = "system.placement_petrified"; return false; }
            if (!IsValidSlot(destinationZone, destinationSlot)) { reason = "system.invalid_position"; return false; }

            var occupant = ownedUnits.FirstOrDefault(candidate => candidate.Zone == destinationZone && candidate.Slot == destinationSlot);
            if (occupant == null && destinationZone == PlacementZone.Board && unit.Zone != PlacementZone.Board && DeploymentCount >= DeploymentCap)
            {
                reason = "system.board_full";
                return false;
            }
            if (occupant != null)
            {
                (occupant.Zone, unit.Zone) = (unit.Zone, occupant.Zone);
                (occupant.Slot, unit.Slot) = (unit.Slot, occupant.Slot);
            }
            else
            {
                unit.Zone = destinationZone;
                unit.Slot = destinationSlot;
            }
            Changed?.Invoke();
            return true;
        }

        public bool AttachEquipment(int equipmentInstanceId, int unitInstanceId, out string reason)
        {
            reason = string.Empty;
            if (EquipmentAttachmentLocked) { reason = "system.equipment_attachment_locked"; return false; }
            var equipment = ownedEquipment.FirstOrDefault(item => item.InstanceId == equipmentInstanceId);
            var unit = ownedUnits.FirstOrDefault(candidate => candidate.InstanceId == unitInstanceId);
            if (equipment == null || equipment.AttachedUnitId >= 0) { reason = "system.equipment_unavailable"; return false; }
            if (unit == null) { reason = "system.unit_missing"; return false; }
            if (unit.Equipment.Count >= 3) { reason = "system.equipment_full"; return false; }
            equipment.AttachedUnitId = unit.InstanceId;
            unit.Equipment.Add(equipment);
            Changed?.Invoke();
            return true;
        }

        public bool UseItemRemover(int unitInstanceId, out string reason)
        {
            reason = string.Empty;
            var unit = ownedUnits.FirstOrDefault(candidate => candidate.InstanceId == unitInstanceId);
            if (unit == null) { reason = "system.unit_missing"; return false; }
            if (ItemRemovers <= 0) { reason = "system.item_remover_missing"; return false; }
            if (unit.Equipment.Count == 0) { reason = "system.unit_has_no_equipment"; return false; }
            ItemRemovers--;
            ReturnEquipmentToInventory(unit);
            Changed?.Invoke();
            return true;
        }

        public bool AutoDeployLeftmostBenchUnitToBackRow()
        {
            if (DeploymentCount >= DeploymentCap) return false;
            var unit = ownedUnits.Where(candidate => candidate.Zone == PlacementZone.Bench)
                .OrderBy(candidate => candidate.Slot).FirstOrDefault();
            if (unit == null) return false;
            var freeBackRow = Enumerable.Range(0, BoardColumns)
                .Where(slot => ownedUnits.All(candidate => candidate.Zone != PlacementZone.Board || candidate.Slot != slot))
                .ToList();
            if (freeBackRow.Count == 0) return false;
            unit.Zone = PlacementZone.Board;
            unit.Slot = freeBackRow[Random.Range(0, freeBackRow.Count)];
            Changed?.Invoke();
            return true;
        }

        public bool Sell(int instanceId, out int value, out string reason)
        {
            reason = string.Empty;
            var unit = ownedUnits.FirstOrDefault(candidate => candidate.InstanceId == instanceId);
            if (unit == null) { value = 0; reason = "system.unit_missing"; return false; }
            TryGetSaleValue(instanceId, out value);
            ResolveSaleTalisman(ref value);
            var copies = StarCopies(unit.Star);
            if (unit.Star == 3) Pool.SetThreeStarOwned(unit.Definition.Id, false);
            Pool.Return(unit.Definition.Id, copies);
            ReturnEquipmentToInventory(unit);
            ownedUnits.Remove(unit);
            Gold += value;
            Changed?.Invoke();
            return true;
        }

        public bool Sell(int instanceId, out string reason) => Sell(instanceId, out _, out reason);

        public bool TryGetSaleValue(int instanceId, out int value)
        {
            value = 0;
            var unit = ownedUnits.FirstOrDefault(candidate => candidate.InstanceId == instanceId);
            if (unit == null) return false;
            var copies = StarCopies(unit.Star);
            value = unit.Definition.Cost == 1 ? copies : unit.Definition.Cost * copies - (unit.Star == 1 ? 0 : 1);
            if (HasBossRule("merchants_crown")) value = Math.Max(0, value - 1);
            return true;
        }

        private static int StarCopies(int star) => star == 1 ? 1 : star == 2 ? 3 : 9;

        public void ResolveCombat(bool won) => ResolveCombat(won, false, won);

        public void ResolveCombat(bool won, bool noAllyDeaths) => ResolveCombat(won, noAllyDeaths, won);

        public void ResolveCombat(bool won, bool noAllyDeaths, bool bountyKilled)
        {
            var type = CurrentNodeType;
            var eliteReward = type == RunNodeType.Elite || type == RunNodeType.Boss;
            var gold = AwardCombatGold(eliteReward);
            if (won)
            {
                Gold += 1;
                gold += 1;
            }
            var deployedUnits = ownedUnits.Where(unit => unit.Zone == PlacementZone.Board).ToList();
            var deployedSynergies = SynergySnapshot.Create(deployedUnits.Select(unit => unit.Definition), royalCrestSynergyTag);
            var slimeTier = deployedSynergies.Tier("Slime");
            var slimeFragmentsGained = 0;
            if (slimeTier > 0)
            {
                var slimeStarTotal = deployedUnits.Where(unit => unit.Definition.Lineages.Contains("Slime"))
                    .Sum(unit => unit.Star);
                var starThreshold = new[] { 2, 4, 6 }[slimeTier - 1];
                slimeFragmentsGained = slimeTier + Math.Max(0, slimeStarTotal - starThreshold);
            }
            if (won && eliteReward && HasTalisman("slime_coin_pouch")) slimeFragmentsGained++;
            if (slimeFragmentsGained > 0)
            {
                SlimeFragments += slimeFragmentsGained;
                ResolveSlimeFragmentRewards();
            }
            AddExperience(2);
            if (!won) Lives = Math.Max(0, Lives - 1);
            if ((Node + Chapter) % 4 == 0)
                Curses.Add((CurseKind)((Node + Chapter) % 7), Math.Min(5, Math.Max(1, Chapter + Node / 5)));
            ResolveRunEconomyAfterCombat(won, noAllyDeaths, bountyKilled, type);
            defeatUnitDiscountPending = !won && HasTalisman("defeat_receipt");
            if (GameOver)
            {
                PendingReward = null;
                ResetNodeRestrictions();
                FinishCurrentNode();
                return;
            }
            PendingReward = BuildCombatReward(type, gold, deployedUnits);
            ResetNodeRestrictions();
            Changed?.Invoke();
        }

        private void ResolveSlimeFragmentRewards()
        {
            while (SlimeFragments >= 5)
            {
                var hasBenchSpace = FindEmptyBenchSlot() >= 0;
                var candidates = Units.Where(unit => unit.Lineages.Contains("Slime") &&
                        Pool.TryGet(unit.Id, out var entry) && entry.ShopEligible &&
                        (hasBenchSpace || WouldCombine(unit.Id)))
                    .OrderBy(unit => unit.Id, StringComparer.Ordinal)
                    .ToList();
                if (candidates.Count == 0) return;

                var unit = candidates[Random.Range(0, candidates.Count)];
                if (!Pool.TryTake(unit.Id)) return;
                SlimeFragments -= 5;
                GrantOwnedUnit(unit);
            }
        }

        public bool ClaimUnitReward(int index, out string reason)
        {
            if (!CanClaimUnitReward(index, out reason)) return false;
            var reward = PendingReward.UnitChoices[index];
            if (!Pool.Reinforce(reward.Unit.Id, reward.Copies))
            {
                reason = "system.reward_unavailable";
                return false;
            }
            PendingReward.UnitClaimed = true;
            PendingReward.PrimaryClaimed = true;
            lastReinforcedUnitId = reward.Unit.Id;
            AdvanceCombatRewardAfterPrimary();
            Changed?.Invoke();
            return true;
        }

        public bool CanClaimUnitReward(int index, out string reason)
        {
            reason = string.Empty;
            if (PendingReward == null || PendingReward.UnitClaimed || index < 0 || index >= PendingReward.UnitChoices.Count)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            return true;
        }

        public bool OpenReinforcementReward(out string reason)
        {
            reason = string.Empty;
            if (PendingReward != null || PendingRecruitmentReward != null)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            var reward = new CombatReward();
            FillUnitRewardChoices(reward, 3);
            if (reward.UnitChoices.Count == 0)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            PendingReward = reward;
            Changed?.Invoke();
            return true;
        }

        public bool OpenRecruitmentReward(out string reason)
        {
            reason = string.Empty;
            if (PendingReward != null || PendingRecruitmentReward != null ||
                pendingRecruitmentReservationId != null || recruitmentReservationOffer != null)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            var candidates = Units.Where(unit => Pool.TryGet(unit.Id, out var entry) &&
                    (!entry.Active || entry.PermanentlyRemoved) && !entry.ThreeStarDisabled)
                .OrderBy(_ => Random.NextUInt()).Take(3).ToList();
            if (candidates.Count == 0)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            PendingRecruitmentReward = new RecruitmentRewardSession();
            PendingRecruitmentReward.UnitChoices.AddRange(candidates);
            Changed?.Invoke();
            return true;
        }

        public bool CanClaimRecruitmentReward(int index, out string reason)
        {
            reason = string.Empty;
            if (PendingRecruitmentReward == null || index < 0 || index >= PendingRecruitmentReward.UnitChoices.Count ||
                pendingRecruitmentReservationId != null || recruitmentReservationOffer != null)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            var unit = PendingRecruitmentReward.UnitChoices[index];
            if (FindEmptyBenchSlot() < 0 && !WouldCombine(unit.Id))
            {
                reason = "system.bench_full";
                return false;
            }
            return true;
        }

        public bool ClaimRecruitmentReward(int index, out string reason)
        {
            if (!CanClaimRecruitmentReward(index, out reason)) return false;
            var unit = PendingRecruitmentReward.UnitChoices[index];
            var totalCopies = shopBalance.RecruitmentCopyCount(unit.Cost);
            if (!Pool.Recruit(unit.Id, totalCopies, GetOwnedCopyCount(unit.Id)))
            {
                reason = "system.reward_unavailable";
                return false;
            }
            var benchSlot = FindEmptyBenchSlot();
            ownedUnits.Add(new OwnedUnit(nextInstanceId++, unit, Math.Max(0, benchSlot)));
            ResolveCombinations(unit.Id);
            pendingRecruitmentReservationId = unit.Id;
            pendingRecruitmentReservationVisits = PendingReward != null && PendingReward.Tier == CombatRewardTier.Boss ? 2 : 1;
            PendingRecruitmentReward = null;
            if (PendingReward != null)
            {
                PendingReward.PrimaryClaimed = true;
                AdvanceCombatRewardAfterPrimary();
            }
            Changed?.Invoke();
            return true;
        }

        public bool ClaimRelicReward(int index, out string reason)
        {
            reason = string.Empty;
            if (PendingReward == null || PendingReward.RelicClaimed || index < 0 || index >= PendingReward.RelicChoices.Count)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            var claimedRelic = PendingReward.RelicChoices[index];
            AddRelic(claimedRelic);
            PendingReward.RelicClaimed = true;
            PendingReward.PrimaryClaimed = true;
            if (PendingReward.Stage == CombatRewardStage.BossRelicChoice)
                PendingReward.Stage = claimedRelic.Id == "royal_crest" ? CombatRewardStage.SynergyChoice : CombatRewardStage.ReadyToComplete;
            else
                AdvanceCombatRewardAfterPrimary();
            Changed?.Invoke();
            return true;
        }

        public bool CompleteCombatReward(out string reason)
        {
            reason = string.Empty;
            if (PendingReward == null) { reason = "system.reward_unavailable"; return false; }
            if (!PendingReward.RelicClaimed && PendingReward.RelicChoices.Count > 0 && HasTalisman("relic_salvage_hammer"))
                SalvageRelicReward(out _);
            if (PendingReward.Stage != CombatRewardStage.ReadyToComplete)
            {
                reason = PendingReward.Stage == CombatRewardStage.BossRelicChoice ? "system.boss_relic_required" : "system.reward_unavailable";
                return false;
            }
            PendingReward = null;
            FinishCurrentNode();
            return true;
        }

        public int ResolveRegroup()
        {
            if (HasTalisman("pilgrims_lunchbox") && !regroupTalismanResolved)
            {
                if (Curses.Entries.Any()) Curses.RemoveOne();
                else if (!freePoolRemovalPending) freePoolRemovalPending = true;
                else Gold += 4;
            }
            var gold = Random.Range(4, 11) + RelicValue(RelicEffectKind.RegroupGold);
            Gold += gold;
            ItemRemovers += 2;
            FinishCurrentNode();
            return gold;
        }

        public bool BuyWandererRelic(int index, out string reason)
        {
            reason = string.Empty;
            if (index < 0 || index >= wandererRelics.Length || wandererRelics[index] == null || wandererRelics[index].IsEmpty)
            {
                reason = "system.offer_unavailable";
                return false;
            }
            var offer = wandererRelics[index];
            if (Gold < offer.Cost) { reason = "system.not_enough_gold"; return false; }
            Gold -= offer.Cost;
            ResolveGenericShopPurchase(offer.Cost);
            AddRelic(offer.Relic);
            offer.Sold = true;
            Changed?.Invoke();
            return true;
        }

        public bool BuyWandererUnit(int index, out string reason)
        {
            reason = string.Empty;
            if (index < 0 || index >= wandererUnits.Length || wandererUnits[index] == null || wandererUnits[index].IsEmpty)
            {
                reason = "system.offer_unavailable";
                return false;
            }
            var offer = wandererUnits[index];
            if (Gold < offer.Cost) { reason = "system.not_enough_gold"; return false; }
            Gold -= offer.Cost;
            ResolveGenericShopPurchase(offer.Cost);
            AddUnitToPool(offer.Unit);
            offer.Sold = true;
            Changed?.Invoke();
            return true;
        }

        public bool RerollWanderer(out string reason)
        {
            reason = string.Empty;
            var cost = WandererRerollCost;
            if (Gold < cost) { reason = "system.not_enough_gold"; return false; }
            Gold -= cost;
            SpendPreparationGold(cost);
            wandererRerollCount++;
            RefreshWandererOffers();
            Changed?.Invoke();
            return true;
        }

        public bool RemovePoolType(string unitId, out string reason)
        {
            reason = string.Empty;
            if (!removalCandidates.Contains(unitId)) { reason = "system.removal_unavailable"; return false; }
            var removalCost = PoolRemovalCost;
            if (Gold < removalCost) { reason = "system.not_enough_gold"; return false; }
            Gold -= removalCost;
            SpendPreparationGold(removalCost);
            if (freePoolRemovalPending) freePoolRemovalPending = false;
            if (HasTalisman("pruning_shears")) poolRemovalDiscountUsed = true;
            poolRemovalUses++;
            Pool.RemoveType(unitId);
            BuildRemovalCandidates();
            Changed?.Invoke();
            return true;
        }

        public float GetCurrentCostProbability(int cost)
        {
            if (cost < 1 || cost > 5) return 0f;
            return ShopOddsTable.GetCurrentDistribution(Level, Units, Pool, shopBalance)[cost - 1];
        }

        public float GetUnitShopProbability(string unitId)
        {
            return unitLookup.TryGetValue(unitId, out var unit)
                ? ShopOddsTable.GetUnitProbability(Level, unit, Units, Pool, shopBalance)
                : 0f;
        }

        public int GetActiveUnitCount(int cost)
        {
            return Units.Count(unit => unit.Cost == cost && Pool.TryGet(unit.Id, out var entry) && entry.ShopEligible);
        }

        public int GetRemainingCopyCount(string unitId) => Pool.TryGet(unitId, out var entry) ? entry.RemainingCopies : 0;
        public int GetTotalCopyCount(string unitId) => Pool.TryGet(unitId, out var entry) ? entry.TotalCopies : 0;
        public int GetOwnedCopyCount(string unitId) => ownedUnits.Where(unit =>
            string.Equals(unit.Definition.Id, unitId, StringComparison.OrdinalIgnoreCase)).Sum(unit => StarCopies(unit.Star));
        public bool CanReachThreeStar(string unitId) => GetTotalCopyCount(unitId) >= 9;

        public float GetProbabilityAfterRecruit(string unitId)
        {
            if (!unitLookup.TryGetValue(unitId, out var unit) || !Pool.TryGet(unitId, out var entry) ||
                entry.Active && !entry.PermanentlyRemoved) return GetCurrentCostProbability(unit?.Cost ?? 1);
            BuildShopSnapshot(out var counts, out var remaining);
            counts[unit.Cost - 1]++;
            remaining[unit.Cost - 1] += shopBalance.RecruitmentCopyCount(unit.Cost) - 1;
            return ShopOddsTable.CalculateDistribution(Level, counts, remaining, shopBalance)[unit.Cost - 1];
        }

        public float GetProbabilityAfterRemove(string unitId)
        {
            if (!unitLookup.TryGetValue(unitId, out var unit)) return 0f;
            BuildShopSnapshot(out var counts, out var remaining);
            if (Pool.TryGet(unitId, out var entry) && entry.ShopEligible)
            {
                counts[unit.Cost - 1] = Math.Max(0, counts[unit.Cost - 1] - 1);
                remaining[unit.Cost - 1] = Math.Max(0, remaining[unit.Cost - 1] - entry.RemainingCopies);
            }
            return ShopOddsTable.CalculateDistribution(Level, counts, remaining, shopBalance)[unit.Cost - 1];
        }

        public void ExpireRecruitmentReservation()
        {
            var hadOffer = recruitmentReservationOffer != null;
            if (recruitmentReservationOffer != null && !recruitmentReservationOffer.IsEmpty &&
                !recruitmentReservationOffer.IsCurse)
                Pool.Return(recruitmentReservationOffer.Unit.Id);
            recruitmentReservationOffer = null;
            if (hadOffer) pendingRecruitmentReservationVisits = Math.Max(0, pendingRecruitmentReservationVisits - 1);
            if (pendingRecruitmentReservationVisits == 0) pendingRecruitmentReservationId = null;
        }

        public void LeaveWandererShop() => FinishCurrentNode();

        public bool ResolveEvent(int choice, string candidateId, out string resultKey)
        {
            resultKey = "system.invalid_node_action";
            if (CurrentEvent == null || CurrentEvent.Resolved) return false;
            LastEventTransformation = null;
            if (ResolveStorytellerChoice(choice, out resultKey))
            {
                CurrentEvent.Resolved = true;
                FinishCurrentNode();
                return true;
            }
            var success = CurrentEvent.Kind switch
            {
                DemoEventKind.MagicTroupe => ResolveMagicTroupe(choice, candidateId, out resultKey),
                DemoEventKind.FountainOfChange => ResolveFountain(choice, candidateId, out resultKey),
                DemoEventKind.PurificationAltar => ResolveAltar(choice, candidateId, out resultKey),
                DemoEventKind.AbandonedArmory => ResolveArmory(choice, out resultKey),
                DemoEventKind.CursedStatue => ResolveStatue(choice, out resultKey),
                _ => false
            };
            if (!success) return false;
            CurrentEvent.Resolved = true;
            FinishCurrentNode();
            return true;
        }

        private int AwardCombatGold(bool elite)
        {
            var baseGold = Chapter == 1 ? (elite ? 10 : 5) : elite ? 10 : 7;
            var randomMin = Chapter == 1 ? 0 : 2;
            var randomMax = 6;
            var interestCap = 5 + RelicValue(RelicEffectKind.InterestCap);
            var interest = Math.Min(interestCap, Gold / 10);
            var relicBonus = RelicValue(RelicEffectKind.CombatGold) + (elite ? RelicValue(RelicEffectKind.EliteGold) : 0);
            var gained = baseGold + Random.Range(randomMin, randomMax) + interest + relicBonus;
            Gold += gained;
            return gained;
        }

        private CombatReward BuildLegacyCombatReward(RunNodeType type, int gold)
        {
            var reward = new CombatReward { GoldGained = gold };
            FillUnitRewardChoices(reward, survivorRewardPending ? 4 : 3);
            survivorRewardPending = false;

            if (type == RunNodeType.Boss)
            {
                reward.RequiresRelicChoice = true;
                reward.RelicChoices.AddRange(RollDistinctRelics(RelicRarity.Boss, 3));
            }
            else if (type == RunNodeType.Elite)
            {
                reward.RelicChoices.Add(RollRelic(ApplyRewardRarityTalismans(RollEliteRarity())));
            }
            else if (Random.Range(0, 100) < 5)
            {
                reward.RelicChoices.Add(RollRelic(ApplyRewardRarityTalismans(Chapter == 1 ? RelicRarity.Common : RelicRarity.Rare)));
            }
            var additional = HasTalisman("collectors_showcase") && reward.RelicChoices.Count > 0 ? 1 : 0;
            while (additional-- > 0)
            {
                var baseRarity = reward.RelicChoices[0].Rarity;
                reward.RelicChoices.Add(RollRelic(baseRarity, new HashSet<string>(reward.RelicChoices.Select(value => value.Id))));
            }
            return reward;
        }

        private void FillUnitRewardChoices(CombatReward reward, int count)
        {
            var candidates = Units.Where(unit => Pool.TryGet(unit.Id, out var entry) && entry.ShopEligible)
                .OrderBy(_ => Random.NextUInt()).Take(count).ToList();
            foreach (var unit in candidates)
                reward.UnitChoices.Add(new UnitPoolReward
                {
                    Unit = unit,
                    Copies = shopBalance.ReinforcementCopyCount(unit.Cost)
                });
        }

        private void EnterCombatShop()
        {
            var carriedLockedShop = ShopLocked;
            if (carriedLockedShop) ShopLocked = false;
            else RefreshShop(true);
            if (carriedLockedShop && HasTalisman("after_hours_auction_ticket"))
                foreach (var offer in shop) if (offer != null && !offer.IsEmpty) offer.PriceAdjustment -= 1;
            ResolveShopGuarantees(true, false);
            MaterializeRecruitmentReservation();
            var used = new HashSet<string>();
            for (var i = 0; i < combatRelics.Length; i++)
            {
                var rarity = RollCombatShopRarity();
                var museumUpgrade = i == 0 && ShouldUpgradeMuseumOffer();
                if (museumUpgrade) rarity = UpgradeRarity(rarity);
                var relic = museumUpgrade ? RollRelic(rarity, used) : RollShopRelic(rarity, used);
                used.Add(relic.Id);
                combatRelics[i] = new RelicOffer { Relic = relic, Cost = TalismanShopCost(relic, relic.Price) };
            }
        }

        private void BeginWandererShop()
        {
            wandererRerollCount = 0;
            if (HasTalisman("smugglers_license")) AddRandomCurse();
            RefreshWandererOffers();
            BuildRemovalCandidates();
        }

        private void RefreshWandererOffers()
        {
            var usedRelics = new HashSet<string>();
            var relicCount = HasTalisman("wanderers_detailed_map") ? wandererRelics.Length : wandererRelics.Length - 1;
            for (var i = 0; i < wandererRelics.Length; i++)
            {
                if (i >= relicCount) { wandererRelics[i] = new RelicOffer(); continue; }
                var rarity = RollWandererRarity();
                var museumUpgrade = i == 0 && ShouldUpgradeMuseumOffer();
                if (museumUpgrade) rarity = UpgradeRarity(rarity);
                var relic = museumUpgrade ? RollRelic(rarity, usedRelics) : RollShopRelic(rarity, usedRelics);
                usedRelics.Add(relic.Id);
                wandererRelics[i] = new RelicOffer { Relic = relic, Cost = TalismanShopCost(relic, DiscountWanderer(relic.Price)) };
            }
            var unitCount = wandererUnits.Length;
            var available = Units.OrderBy(_ => Random.NextUInt()).Take(unitCount).ToList();
            for (var i = 0; i < wandererUnits.Length; i++)
            {
                if (i >= unitCount) { wandererUnits[i] = new PoolAdditionOffer(); continue; }
                var unit = available[i];
                wandererUnits[i] = new PoolAdditionOffer
                {
                    Unit = unit,
                    Cost = DiscountWanderer(unit.Cost * 3 + 2)
                };
            }
        }

        private void BuildRemovalCandidates()
        {
            removalCandidates.Clear();
            removalCandidates.AddRange(Units
                .Where(unit => Pool.TryGet(unit.Id, out var entry) && entry.Active && !entry.PermanentlyRemoved)
                .OrderBy(_ => Random.NextUInt())
                .Take(10)
                .Select(unit => unit.Id));
        }

        private void BeginEvent()
        {
            var eventHash = unchecked((uint)(Seed + Chapter * 31 + CurrentMapNode.Id * 17));
            CurrentEvent = new DemoEventSession
            {
                Kind = (DemoEventKind)(eventHash % 5u)
            };
            switch (CurrentEvent.Kind)
            {
                case DemoEventKind.MagicTroupe:
                    CurrentEvent.CandidateIds.AddRange(Pool.Entries.Where(entry => entry.Active && entry.RemainingCopies > 0).Select(entry => entry.UnitId));
                    break;
                case DemoEventKind.FountainOfChange:
                    BuildFountainCandidates();
                    break;
                case DemoEventKind.PurificationAltar:
                    CurrentEvent.CandidateIds.AddRange(Curses.Entries.Select(entry => entry.Definition.Id));
                    break;
            }
        }

        private void BuildFountainCandidates()
        {
            var weighted = new List<(string id, int copies)>();
            weighted.AddRange(Pool.Entries.Where(entry => entry.Active && entry.RemainingCopies > 0)
                .Select(entry => (entry.UnitId, entry.RemainingCopies)));
            weighted.AddRange(Curses.Entries.Where(entry => entry.Copies > 0)
                .Select(entry => (entry.Definition.Id, entry.Copies)));
            var total = weighted.Sum(entry => entry.copies);
            for (var draw = 0; draw < 20 && total > 0; draw++)
            {
                var roll = Random.Range(0, total);
                foreach (var entry in weighted)
                {
                    if (roll < entry.copies)
                    {
                        if (!CurrentEvent.CandidateIds.Contains(entry.id)) CurrentEvent.CandidateIds.Add(entry.id);
                        break;
                    }
                    roll -= entry.copies;
                }
            }
        }

        private bool ResolveMagicTroupe(int choice, string candidateId, out string key)
        {
            key = "system.event_left";
            if (choice == 1) return true;
            if (choice != 0 || !CurrentEvent.CandidateIds.Contains(candidateId) || !Pool.TryGet(candidateId, out var entry)) return false;
            Pool.RemoveCopies(candidateId, Math.Max(1, entry.RemainingCopies / 2));
            key = "system.event_magic_resolved";
            return true;
        }

        private bool ResolveFountain(int choice, string candidateId, out string key)
        {
            key = "system.event_left";
            if (choice == 1) return true;
            if (choice != 0 || !CurrentEvent.CandidateIds.Contains(candidateId)) return false;
            var count = 0;
            if (candidateId.StartsWith("curse_", StringComparison.OrdinalIgnoreCase))
                count = Curses.RemoveAll(candidateId);
            else if (Pool.TryGet(candidateId, out var entry))
            {
                count = entry.RemainingCopies;
                Pool.RemoveType(candidateId);
            }
            if (count <= 0) return false;
            var replacement = Units.Where(unit => !string.Equals(unit.Id, candidateId, StringComparison.OrdinalIgnoreCase))
                .OrderBy(_ => Random.NextUInt()).First();
            Pool.AddCopies(replacement.Id, count);
            LastEventTransformation = new EventTransformationResult
            {
                BeforeId = candidateId,
                AfterId = replacement.Id,
                Copies = count
            };
            key = "system.event_fountain_resolved";
            return true;
        }

        private bool ResolveAltar(int choice, string candidateId, out string key)
        {
            key = "system.event_left";
            if (choice == 2) return true;
            if (choice == 0)
            {
                if (Gold < 20) { key = "system.not_enough_gold"; return false; }
                Gold -= 20;
                Curses.RemoveAll();
                key = "system.event_altar_all";
                return true;
            }
            if (choice != 1 || !CurrentEvent.CandidateIds.Contains(candidateId) || !Curses.Remove(candidateId)) return false;
            key = "system.event_altar_one";
            return true;
        }

        private bool ResolveArmory(int choice, out string key)
        {
            key = "system.event_left";
            if (choice == 2) return true;
            if (choice == 0)
            {
                AddRelic(RollEquipmentRelic(RollArmoryEquipmentRarity(false)));
                key = "system.event_armory_common";
                return true;
            }
            if (choice != 1) return false;
            AddRelic(RollEquipmentRelic(RollArmoryEquipmentRarity(true)));
            Curses.Add(CurseKind.Phantom, Random.Range(1, 6));
            Curses.Add(CurseKind.Phantom, Random.Range(1, 6));
            key = "system.event_armory_rare";
            return true;
        }

        private bool ResolveStatue(int choice, out string key)
        {
            key = "system.event_left";
            if (choice == 0)
            {
                if (Gold < 10) { key = "system.not_enough_gold"; return false; }
                Gold -= 10;
                key = "system.event_statue_paid";
                return true;
            }
            if (choice == 1)
            {
                AddRandomCurse();
                key = "system.event_statue_left";
                return true;
            }
            if (choice != 2 || CurrentMapNode.NextNodeIds.Any(id => NodeMap.GetNode(id).Type == RunNodeType.Boss)) return false;
            NodeMap.ChangeFollowingNodesToElite(CurrentMapNode.Id, out var alreadyElite);
            AddRandomCurse();
            AddRandomCurse();
            key = alreadyElite ? "system.event_statue_laughs" : "system.event_statue_broken";
            return true;
        }

        private void AddRandomCurse()
        {
            Curses.Add((CurseKind)Random.Range(0, Enum.GetValues(typeof(CurseKind)).Length), Random.Range(1, 6));
        }

        private void FinishCurrentNode()
        {
            if (CurrentMapNode == null) return;
            CurrentMapNode.Visited = true;
            CurrentEvent = null;
            if (GameOver)
            {
                CurrentMapNode = null;
                Changed?.Invoke();
                return;
            }
            if (CurrentMapNode.Type == RunNodeType.Boss)
            {
                if (Chapter >= 2)
                {
                    DemoCleared = true;
                    CurrentMapNode = null;
                }
                else
                {
                    Chapter++;
                    NodeMap = DemoNodeMap.Create(Seed, Chapter);
                    CurrentMapNode = null;
                    SetReachable(NodeMap.GetStartingNodes());
                }
            }
            else
            {
                var next = CurrentMapNode.NextNodeIds.Select(NodeMap.GetNode).ToList();
                CurrentMapNode = null;
                SetReachable(next);
            }
            ResetNodeRestrictions();
            Changed?.Invoke();
        }

        private void SetReachable(IEnumerable<RunMapNode> nodes)
        {
            reachableNodeIds.Clear();
            foreach (var node in nodes) reachableNodeIds.Add(node.Id);
        }

        private void AddRelic(RelicDefinition relic)
        {
            if (relic == null) return;
            if (relic.Category == RelicCategory.Equipment)
            {
                ownedEquipment.Add(new EquipmentInstance(nextEquipmentInstanceId++, relic));
                return;
            }
            if (ownedRelics.Any(candidate => candidate.Id == relic.Id)) return;
            ownedRelics.Add(relic);
            if (relic.Effect == RelicEffectKind.GoldOnAcquire) Gold += relic.Value;
            if (relic.Id == "lock_of_fate") { ShopLocked = false; RerollLocked = false; }
            if (relic.Id == "golden_display" && shop[5] == null) shop[5] = RollOffer();
            ResolveAcquisitionTalisman(relic);
        }

        private int RelicValue(RelicEffectKind effect) => ownedRelics.Where(relic => relic.Effect == effect).Sum(relic => relic.Value);
        private int DiscountWanderer(int cost) => Math.Max(1, cost - RelicValue(RelicEffectKind.WandererDiscount));

        private RelicDefinition RollRelic(RelicRarity rarity, ISet<string> excluded = null)
        {
            var candidates = DemoRelicCatalog.All
                .Where(relic => relic.Category != RelicCategory.Equipment && relic.Rarity == rarity && IsTalismanOfferEligible(relic) && !ownedRelics.Any(owned => owned.Id == relic.Id) && (excluded == null || !excluded.Contains(relic.Id)))
                .ToList();
            if (candidates.Count == 0)
                candidates = DemoRelicCatalog.All.Where(relic => relic.Category != RelicCategory.Equipment && relic.Rarity == rarity && IsTalismanOfferEligible(relic) && (excluded == null || !excluded.Contains(relic.Id))).ToList();
            if (candidates.Count == 0)
                candidates = DemoRelicCatalog.All.Where(relic => relic.Category != RelicCategory.Equipment && relic.Rarity == rarity && IsTalismanOfferEligible(relic)).ToList();
            return candidates[Random.Range(0, candidates.Count)];
        }

        private RelicDefinition RollShopRelic(RelicRarity rarity, ISet<string> excluded = null)
        {
            var candidates = DemoRelicCatalog.All.Where(relic => relic.Rarity == rarity && relic.Category != RelicCategory.Boss &&
                IsTalismanOfferEligible(relic) &&
                (excluded == null || !excluded.Contains(relic.Id)) &&
                (relic.Category == RelicCategory.Equipment || !ownedRelics.Any(owned => owned.Id == relic.Id))).ToList();
            if (candidates.Count == 0)
                candidates = DemoRelicCatalog.All.Where(relic => relic.Rarity == rarity && relic.Category != RelicCategory.Boss &&
                    IsTalismanOfferEligible(relic) &&
                    (excluded == null || !excluded.Contains(relic.Id))).ToList();
            return candidates[Random.Range(0, candidates.Count)];
        }

        private RelicDefinition RollEquipmentRelic(RelicRarity rarity)
        {
            var candidates = DemoRelicCatalog.EquipmentRelics.Where(relic => relic.Rarity == rarity).ToList();
            return candidates[Random.Range(0, candidates.Count)];
        }

        private RelicRarity RollArmoryEquipmentRarity(bool cursedChoice)
        {
            var roll = Random.Range(0, 100);
            if (cursedChoice) return roll < 85 ? RelicRarity.Rare : RelicRarity.Legendary;
            return roll < 85 ? RelicRarity.Common : RelicRarity.Rare;
        }

        private IEnumerable<RelicDefinition> RollDistinctRelics(RelicRarity rarity, int count)
        {
            var excluded = new HashSet<string>();
            for (var i = 0; i < count; i++)
            {
                var relic = RollRelic(rarity, excluded);
                excluded.Add(relic.Id);
                yield return relic;
            }
        }

        private RelicRarity RollCombatShopRarity()
        {
            var roll = Random.Range(0, 100);
            if (Chapter == 1) return roll < 75 ? RelicRarity.Common : roll < 95 ? RelicRarity.Rare : RelicRarity.Legendary;
            return roll < 50 ? RelicRarity.Common : roll < 90 ? RelicRarity.Rare : RelicRarity.Legendary;
        }

        private RelicRarity RollWandererRarity()
        {
            var roll = Random.Range(0, 100);
            return roll < 55 ? RelicRarity.Common : roll < 90 ? RelicRarity.Rare : RelicRarity.Legendary;
        }

        private RelicRarity RollEliteRarity()
        {
            var roll = Random.Range(0, 100);
            if (Chapter == 1) return roll < 60 ? RelicRarity.Common : RelicRarity.Rare;
            return roll < 30 ? RelicRarity.Common : roll < 90 ? RelicRarity.Rare : RelicRarity.Legendary;
        }

        private void RefreshShop(bool returnExisting)
        {
            if (returnExisting)
            {
                for (var i = 0; i < ActiveShopSlotCount; i++)
                {
                    if (i == pinnedShopIndex) continue;
                    var offer = shop[i];
                    if (offer != null && !offer.IsEmpty && !offer.IsCurse) Pool.Return(offer.Unit.Id);
                }
            }
            for (var i = 0; i < ActiveShopSlotCount; i++)
                if (i != pinnedShopIndex || shop[i] == null || shop[i].IsEmpty) shop[i] = RollOffer();
            for (var i = ActiveShopSlotCount; i < shop.Length; i++) shop[i] = new ShopOffer();
            ResolveShopGuarantees(false, false);
        }

        private void MaterializeRecruitmentReservation()
        {
            if (recruitmentReservationOffer != null || string.IsNullOrEmpty(pendingRecruitmentReservationId)) return;
            if (!unitLookup.TryGetValue(pendingRecruitmentReservationId, out var unit) || !Pool.TryTake(unit.Id))
            {
                pendingRecruitmentReservationId = null;
                pendingRecruitmentReservationVisits = 0;
                return;
            }
            recruitmentReservationOffer = new ShopOffer { Unit = unit };
        }

        private void BuildShopSnapshot(out int[] counts, out int[] remaining)
        {
            counts = new int[5];
            remaining = new int[5];
            foreach (var unit in Units)
            {
                if (!Pool.TryGet(unit.Id, out var entry) || !entry.ShopEligible) continue;
                counts[unit.Cost - 1]++;
                remaining[unit.Cost - 1] += entry.RemainingCopies;
            }
        }

        private ShopOffer RollOffer()
        {
            var distribution = ShopOddsTable.GetCurrentDistribution(Level, Units, Pool, shopBalance);
            var cost = ShopOddsTable.RollCost(distribution, Random);
            if (cost < 1) return new ShopOffer();
            var candidates = Units.Where(unit => unit.Cost == cost && Pool.TryGet(unit.Id, out var entry) && entry.ShopEligible).ToList();
            var unitCopies = candidates.Sum(unit => { Pool.TryGet(unit.Id, out var entry); return entry.RemainingCopies; });
            if (unitCopies <= 0) return new ShopOffer();
            var curseCopies = Curses.CopiesAtCost(cost);
            var roll = Random.Range(0, unitCopies + curseCopies);
            if (roll >= unitCopies) return new ShopOffer { Curse = Curses.PickAtCost(cost, roll - unitCopies) };
            UnitDefinition selected = null;
            foreach (var candidate in candidates.OrderBy(value => value.Id))
            {
                Pool.TryGet(candidate.Id, out var entry);
                if (roll < entry.RemainingCopies) { selected = candidate; break; }
                roll -= entry.RemainingCopies;
            }
            if (selected != null && Pool.TryTake(selected.Id)) return new ShopOffer { Unit = selected };
            return new ShopOffer();
        }

        private void ResolveCurseRerollEffects()
        {
            foreach (var offer in shop)
            {
                if (offer == null || offer.IsEmpty || !offer.IsCurse) continue;
                if (HasTalisman("lead_lined_glove") && !curseShieldUsed)
                {
                    curseShieldUsed = true;
                    continue;
                }
                RegisterCurseEffectTrigger();
                switch (offer.Curse.Kind)
                {
                    case CurseKind.SelfHarm: PendingCombatDamageRatio += 0.04f; break;
                    case CurseKind.Weighted: rerollSurcharge += 1; break;
                    case CurseKind.Seal: RerollLocked = true; break;
                    case CurseKind.Proliferation: Curses.Add(CurseKind.Proliferation, offer.Curse.Cost); break;
                    case CurseKind.Petrification: PlacementLocked = true; break;
                    case CurseKind.Saturation: EquipmentAttachmentLocked = true; break;
                }
            }
        }

        private void ResetNodeRestrictions()
        {
            PlacementLocked = false;
            EquipmentAttachmentLocked = false;
            RerollLocked = false;
            PendingCombatDamageRatio = 0f;
            rerollSurcharge = 0;
        }

        private int FindEmptyBenchSlot()
        {
            for (var slot = 0; slot < BenchSize; slot++)
                if (ownedUnits.All(unit => unit.Zone != PlacementZone.Bench || unit.Slot != slot)) return slot;
            return -1;
        }

        private bool WouldCombine(string unitId) =>
            ownedUnits.Count(unit => unit.Definition.Id == unitId && unit.Star == 1) >= 2 ||
            ownedUnits.Count(unit => unit.Definition.Id == unitId && unit.Star == 2) >= 2;

        private int SequentialUnitOfferCost(ShopOffer offer, int purchaseOffset)
        {
            var cost = offer.Cost;
            if (defeatUnitDiscountPending && purchaseOffset == 0) cost -= 2;
            if (HasTalisman("bundle_purchase_string") && rerolledAtCurrentNode &&
                unitPurchasesSinceReroll + purchaseOffset == 2) cost -= 1;
            if (HasBossRule("greed_vault")) cost += 1;
            if (!firstUnitPurchaseResolved && purchaseOffset == 0 && HasBossRule("merchants_crown")) cost -= 1;
            return Math.Max(HasBossRule("merchants_crown") ? 1 : 0, cost);
        }

        private PurchaseSimulation SimulatePurchases(string unitId, int purchasedCopies)
        {
            var oneStar = ownedUnits.Count(unit => string.Equals(unit.Definition.Id, unitId,
                StringComparison.OrdinalIgnoreCase) && unit.Star == 1) + purchasedCopies;
            var twoStar = ownedUnits.Count(unit => string.Equals(unit.Definition.Id, unitId,
                StringComparison.OrdinalIgnoreCase) && unit.Star == 2);
            var threeStar = ownedUnits.Count(unit => string.Equals(unit.Definition.Id, unitId,
                StringComparison.OrdinalIgnoreCase) && unit.Star == 3);
            var initialCount = oneStar - purchasedCopies + twoStar + threeStar;
            var createdTwoStar = oneStar / 3;
            oneStar %= 3;
            twoStar += createdTwoStar;
            var createdThreeStar = twoStar / 3;
            twoStar %= 3;
            threeStar += createdThreeStar;
            return new PurchaseSimulation(createdTwoStar > 0 || createdThreeStar > 0,
                createdThreeStar > 0 ? 3 : createdTwoStar > 0 ? 2 : 0,
                initialCount, oneStar + twoStar + threeStar);
        }

        private void NormalizeTemporaryBenchSlots()
        {
            foreach (var unit in ownedUnits.Where(unit => unit.Zone == PlacementZone.Bench && unit.Slot >= BenchSize).ToList())
            {
                var slot = FindEmptyBenchSlot();
                if (slot >= 0) unit.Slot = slot;
            }
        }

        private readonly struct PurchaseSimulation
        {
            public PurchaseSimulation(bool canUpgrade, int resultStar, int initialInstanceCount, int finalInstanceCount)
            {
                CanUpgrade = canUpgrade;
                ResultStar = resultStar;
                InitialInstanceCount = initialInstanceCount;
                FinalInstanceCount = finalInstanceCount;
            }

            public bool CanUpgrade { get; }
            public int ResultStar { get; }
            public int InitialInstanceCount { get; }
            public int FinalInstanceCount { get; }
        }

        private void ResolveCombinations(string unitId)
        {
            for (var star = 1; star <= 2; star++)
            {
                while (true)
                {
                    var matches = ownedUnits.Where(unit => unit.Definition.Id == unitId && unit.Star == star)
                        .OrderByDescending(unit => unit.Zone == PlacementZone.Board)
                        .ThenByDescending(unit => unit.EquipmentCount)
                        .ThenBy(unit => unit.Slot).Take(3).ToList();
                    if (matches.Count < 3) break;
                    var center = matches[0];
                    // The existing center instance survives synthesis. Preserve the highest earned run bonus
                    // without summing consumed copies, avoiding both history loss and merge multiplication exploits.
                    center.PreserveHighestChar004PersistentAttack(matches.Max(unit => unit.Char004PersistentAttackBonus));
                    center.Star++;
                    foreach (var removed in matches.Skip(1)) ReturnEquipmentToInventory(removed);
                    ownedUnits.Remove(matches[1]);
                    ownedUnits.Remove(matches[2]);
                    if (center.Star == 3)
                    {
                        Pool.SetThreeStarOwned(unitId, true);
                        OnThreeStarCompleted();
                    }
                }
            }
        }

        private static bool IsValidSlot(PlacementZone zone, int slot) => zone == PlacementZone.Bench
            ? slot >= 0 && slot < BenchSize
            : slot >= 0 && slot < BoardColumns * PlayerBoardRows;

        private static void ReturnEquipmentToInventory(OwnedUnit unit)
        {
            foreach (var equipment in unit.Equipment) equipment.AttachedUnitId = -1;
            unit.Equipment.Clear();
        }
    }
}
