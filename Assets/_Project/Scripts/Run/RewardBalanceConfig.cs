using System;
using UnityEngine;

namespace Vassalia.Run
{
    [CreateAssetMenu(menuName = "VASSALIA/Reward Balance", fileName = "RewardBalanceConfig")]
    public sealed class RewardBalanceConfig : ScriptableObject
    {
        [SerializeField] private RewardBalanceData values = new RewardBalanceData();
        public RewardBalanceData Values => values ??= RewardBalanceData.CreateDefault();
    }

    [Serializable]
    public sealed class RewardBalanceData
    {
        public int normalLevelOffset = 1;
        public int eliteLevelOffset = 2;
        public int bossLevelOffset = 2;
        public int normalCandidateCount = 3;
        public int eliteCandidateCount = 4;
        public int bossCandidateCount = 4;
        public int[] normalReinforcement = { 6, 5, 4, 2, 2 };
        public int[] eliteReinforcement = { 9, 8, 6, 3, 2 };
        public int[] bossReinforcement = { 10, 8, 6, 3, 3 };
        public int[] crownNormalReinforcement = { 9, 7, 6, 3, 3 };
        public int[] crownEliteReinforcement = { 14, 12, 9, 5, 3 };
        public int[] crownBossReinforcement = { 15, 12, 9, 5, 5 };
        public float inverseCopyExponent = .5f;
        public int eliteCommonGold = 2;
        public int[] normalLootWeights = { 60, 35, 5 };
        public int[] eliteLootWeights = { 45, 35, 20 };
        public int[] bossLootWeights = { 50, 40, 10 };
        public int normalLootGold = 3;
        public int eliteLootGold = 5;
        public int bossLootGold = 6;

        public static RewardBalanceData CreateDefault() => new RewardBalanceData();

        public int LevelOffset(CombatRewardTier tier) => tier == CombatRewardTier.Normal ? normalLevelOffset :
            tier == CombatRewardTier.Elite ? eliteLevelOffset : bossLevelOffset;
        public int CandidateCount(CombatRewardTier tier) => tier == CombatRewardTier.Normal ? normalCandidateCount :
            tier == CombatRewardTier.Elite ? eliteCandidateCount : bossCandidateCount;
        public int ReinforcementCandidateCount(CombatRewardTier tier) => tier == CombatRewardTier.Normal ? 3 :
            tier == CombatRewardTier.Elite ? 3 : 4;
        public int Reinforcement(CombatRewardTier tier, int cost, bool crown)
        {
            var table = crown
                ? tier == CombatRewardTier.Normal ? crownNormalReinforcement : tier == CombatRewardTier.Elite ? crownEliteReinforcement : crownBossReinforcement
                : tier == CombatRewardTier.Normal ? normalReinforcement : tier == CombatRewardTier.Elite ? eliteReinforcement : bossReinforcement;
            return table[Mathf.Clamp(cost, 1, 5) - 1];
        }
        public int[] LootWeights(CombatRewardTier tier) => tier == CombatRewardTier.Normal ? normalLootWeights :
            tier == CombatRewardTier.Elite ? eliteLootWeights : bossLootWeights;
        public int LootGold(CombatRewardTier tier) => tier == CombatRewardTier.Normal ? normalLootGold :
            tier == CombatRewardTier.Elite ? eliteLootGold : bossLootGold;
    }
}
