using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;

namespace Vassalia.Run
{
    public sealed partial class DemoRunState
    {
        private CombatReward BuildCombatReward(RunNodeType type, int gold, IReadOnlyList<OwnedUnit> deployed)
        {
            var tier = type == RunNodeType.Boss ? CombatRewardTier.Boss :
                type == RunNodeType.Elite ? CombatRewardTier.Elite : CombatRewardTier.Normal;
            var snapshot = new BattleParticipantsSnapshot();
            snapshot.UnitIds.AddRange(deployed.Select(value => value.Definition.Id).Distinct(StringComparer.OrdinalIgnoreCase));
            snapshot.Tags.AddRange(deployed.SelectMany(value => value.Definition.Lineages.Concat(value.Definition.Jobs))
                .Distinct(StringComparer.OrdinalIgnoreCase));
            return new CombatReward
            {
                GoldGained = gold,
                Tier = tier,
                Stage = CombatRewardStage.StrategyChoice,
                Participants = snapshot,
                EffectiveLevel = Math.Min(10, Math.Max(1, Level + rewardBalance.LevelOffset(tier))),
                CommonBonusGold = tier == CombatRewardTier.Elite ? rewardBalance.eliteCommonGold : 0
            };
        }

        public bool ChooseCombatRewardPath(CombatRewardPath path, out string reason)
        {
            reason = string.Empty;
            var reward = PendingReward;
            if (reward == null || reward.Stage != CombatRewardStage.StrategyChoice || path == CombatRewardPath.None)
            {
                reason = "system.reward_unavailable";
                return false;
            }
            reward.SelectedPath = path;
            if (path == CombatRewardPath.Recruitment)
            {
                var choices = BuildRecruitmentCandidates(reward);
                if (choices.Count == 0) { reason = "system.reward_unavailable"; return false; }
                PendingRecruitmentReward = new RecruitmentRewardSession();
                PendingRecruitmentReward.UnitChoices.AddRange(choices);
                reward.Stage = CombatRewardStage.RecruitmentChoice;
            }
            else if (path == CombatRewardPath.Reinforcement)
            {
                FillUnifiedReinforcementChoices(reward, rewardBalance.ReinforcementCandidateCount(reward.Tier));
                if (reward.UnitChoices.Count == 0) { reason = "system.reward_unavailable"; return false; }
                reward.Stage = CombatRewardStage.ReinforcementChoice;
            }
            else
            {
                OpenLootReward(reward);
            }
            if (reward.CommonBonusGold > 0)
            {
                Gold += reward.CommonBonusGold;
                reward.GoldGained += reward.CommonBonusGold;
                reward.CommonBonusGold = 0;
            }
            Changed?.Invoke();
            return true;
        }

        private List<UnitDefinition> BuildRecruitmentCandidates(CombatReward reward)
        {
            var tags = new HashSet<string>(reward.Participants?.Tags ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            var eligible = Units.Where(unit => Pool.TryGet(unit.Id, out var entry) &&
                (!entry.Active || entry.PermanentlyRemoved) && !entry.ThreeStarDisabled).ToList();
            var connected = eligible.Where(unit => unit.Lineages.Concat(unit.Jobs).Any(tags.Contains)).ToList();
            var result = new List<UnitDefinition>();
            var count = rewardBalance.CandidateCount(reward.Tier) + (HasBossRule("kings_conscription") ? 1 : 0);
            if (HasBossRule("pioneers_compass"))
            {
                var offSynergy = eligible.Where(unit => !unit.Lineages.Concat(unit.Jobs).Any(tags.Contains)).ToList();
                var outsider = DrawRewardCandidate(offSynergy, reward.EffectiveLevel, null);
                if (outsider != null) result.Add(outsider);
            }
            while (result.Count < count)
            {
                var candidate = DrawRewardCandidate(connected, reward.EffectiveLevel, result);
                if (candidate == null) break;
                result.Add(candidate);
            }
            return result;
        }

        private void FillUnifiedReinforcementChoices(CombatReward reward, int requested)
        {
            reward.UnitChoices.Clear();
            var candidates = Units.Where(unit => Pool.TryGet(unit.Id, out var entry) && entry.Active &&
                !entry.PermanentlyRemoved && !entry.ThreeStarDisabled).ToList();
            var count = Math.Max(1, requested - (HasBossRule("blacksmiths_crown") ? 1 : 0) -
                (HasBossRule("kings_conscription") ? 1 : 0));
            var effectiveLevel = reward.EffectiveLevel;
            if (reward.Tier == CombatRewardTier.Normal && HasBossRule("future_blueprint"))
                effectiveLevel = Math.Min(10, Level + 2);
            reward.EffectiveLevel = effectiveLevel;
            while (reward.UnitChoices.Count < count)
            {
                var excluded = reward.UnitChoices.Select(value => value.Unit).ToList();
                var unit = DrawRewardCandidate(candidates, effectiveLevel, excluded, true);
                if (unit == null) break;
                var copies = rewardBalance.Reinforcement(reward.Tier, unit.Cost, HasBossRule("blacksmiths_crown"));
                if (reward.Tier == CombatRewardTier.Normal && HasBossRule("future_blueprint") && unit.Cost <= 2) copies--;
                reward.UnitChoices.Add(new UnitPoolReward { Unit = unit, Copies = Math.Max(1, copies) });
            }
        }

        private UnitDefinition DrawRewardCandidate(List<UnitDefinition> source, int effectiveLevel,
            IEnumerable<UnitDefinition> excluded, bool reinforcement = false)
        {
            var excludedIds = new HashSet<string>((excluded ?? Enumerable.Empty<UnitDefinition>()).Select(value => value.Id),
                StringComparer.OrdinalIgnoreCase);
            var available = source.Where(value => !excludedIds.Contains(value.Id)).ToList();
            var costs = Enumerable.Range(1, 5).Where(cost => shopBalance.Maximum(effectiveLevel, cost) > 0f &&
                available.Any(value => value.Cost == cost)).ToList();
            if (costs.Count == 0) return null;
            var chosenCost = WeightedPick(costs, cost => shopBalance.Maximum(effectiveLevel, cost));
            var sameCost = available.Where(value => value.Cost == chosenCost).ToList();
            if (!reinforcement) return sameCost[Random.Range(0, sameCost.Count)];
            return WeightedPick(sameCost, ReinforcementCandidateWeight);
        }

        private float ReinforcementCandidateWeight(UnitDefinition unit)
        {
            Pool.TryGet(unit.Id, out var entry);
            if (HasBossRule("obsession_hammer") && string.Equals(unit.Id, lastReinforcedUnitId, StringComparison.OrdinalIgnoreCase))
                return 2f;
            return 1f / (float)Math.Pow(Math.Max(1, entry.TotalCopies), rewardBalance.inverseCopyExponent);
        }

        private T WeightedPick<T>(IReadOnlyList<T> values, Func<T, float> weight)
        {
            var total = values.Sum(value => Math.Max(0f, weight(value)));
            if (total <= 0f) return default;
            var roll = Random.Value() * total;
            foreach (var value in values)
            {
                roll -= Math.Max(0f, weight(value));
                if (roll <= 0f) return value;
            }
            return values[values.Count - 1];
        }

        private void OpenLootReward(CombatReward reward)
        {
            reward.Stage = CombatRewardStage.LootChoice;
            var weights = rewardBalance.LootWeights(reward.Tier);
            var roll = Random.Range(0, weights.Sum());
            var kind = roll < weights[0] ? LootRewardKind.Gold : roll < weights[0] + weights[1] ? LootRewardKind.Card : LootRewardKind.Relic;
            reward.LootKind = kind;
            if (kind == LootRewardKind.Gold)
            {
                var amount = rewardBalance.LootGold(reward.Tier);
                Gold += amount;
                reward.GoldGained += amount;
                reward.PrimaryClaimed = true;
                AdvanceCombatRewardAfterPrimary();
                return;
            }
            if (kind == LootRewardKind.Card)
            {
                FillUnifiedReinforcementChoices(reward, reward.Tier == CombatRewardTier.Normal ? 1 : 3);
                foreach (var choice in reward.UnitChoices) choice.Copies = 1;
                if (reward.UnitChoices.Count == 0) { reward.PrimaryClaimed = true; AdvanceCombatRewardAfterPrimary(); }
                return;
            }
            var rarity = reward.Tier == CombatRewardTier.Normal ? RelicRarity.Common : ApplyRewardRarityTalismans(RollEliteRarity());
            reward.RelicChoices.Add(RollRelic(rarity));
        }

        private void AdvanceCombatRewardAfterPrimary()
        {
            var reward = PendingReward;
            if (reward == null) return;
            PendingRecruitmentReward = null;
            if (reward.Tier != CombatRewardTier.Boss)
            {
                reward.Stage = CombatRewardStage.ReadyToComplete;
                return;
            }
            reward.Stage = CombatRewardStage.BossRelicChoice;
            reward.RequiresRelicChoice = true;
            reward.RelicClaimed = false;
            reward.RelicChoices.Clear();
            reward.RelicChoices.AddRange(RollBossRelicChoices());
        }

        private IEnumerable<RelicDefinition> RollBossRelicChoices()
        {
            var available = DemoRelicCatalog.All.Where(value => value.Rarity == RelicRarity.Boss &&
                !ownedRelics.Any(owned => owned.Id == value.Id)).ToList();
            var selected = new List<RelicDefinition>();
            foreach (var category in new[] { "recruitment", "economy", "combat" })
            {
                var candidates = available.Where(value => value.EffectKey.StartsWith(category + ":", StringComparison.Ordinal)).ToList();
                if (candidates.Count == 0) candidates = available;
                if (candidates.Count == 0) break;
                var relic = candidates[Random.Range(0, candidates.Count)];
                selected.Add(relic);
                available.Remove(relic);
            }
            while (selected.Count < 3 && available.Count > 0)
            {
                var index = Random.Range(0, available.Count);
                selected.Add(available[index]);
                available.RemoveAt(index);
            }
            return selected;
        }

        private bool HasBossRule(string id) => ownedRelics.Any(value => value.Rarity == RelicRarity.Boss &&
            string.Equals(value.Id, id, StringComparison.OrdinalIgnoreCase));

        public bool ChooseRoyalCrestSynergy(string tag, out string reason)
        {
            reason = string.Empty;
            if (PendingReward == null || PendingReward.Stage != CombatRewardStage.SynergyChoice ||
                string.IsNullOrWhiteSpace(tag) || !AvailableRoyalCrestSynergies.Contains(tag, StringComparer.OrdinalIgnoreCase))
            {
                reason = "system.reward_unavailable";
                return false;
            }
            royalCrestSynergyTag = tag;
            PendingReward.Stage = CombatRewardStage.ReadyToComplete;
            Changed?.Invoke();
            return true;
        }
    }
}
