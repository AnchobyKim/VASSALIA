using System;
using UnityEngine;

namespace Vassalia.Run
{
    [CreateAssetMenu(menuName = "VASSALIA/Shop Balance", fileName = "ShopBalanceConfig")]
    public sealed class ShopBalanceConfig : ScriptableObject
    {
        [SerializeField] private float[] maximumOdds =
        {
            100, 0, 0, 0, 0,
            90, 10, 0, 0, 0,
            70, 25, 5, 0, 0,
            55, 30, 15, 0, 0,
            45, 33, 20, 2, 0,
            30, 40, 25, 5, 0,
            18, 30, 40, 10, 2,
            15, 20, 35, 25, 5,
            10, 17, 25, 33, 15,
            5, 10, 20, 40, 25
        };

        [SerializeField] private float[] minimumFourCostOdds = { 0, 0, 0, 0, 1, 2, 4, 7, 8, 10 };
        [SerializeField] private float[] minimumFiveCostOdds = { 0, 0, 0, 0, 0, 0, .5f, 1, 3, 5 };
        [SerializeField] private int fourCostFullActivationCount = 5;
        [SerializeField] private int fiveCostFullActivationCount = 5;
        [SerializeField] private int[] recruitmentCopies = { 20, 20, 15, 8, 5 };
        [SerializeField] private int[] reinforcementCopies = { 6, 5, 4, 2, 2 };

        public ShopBalanceData BuildData()
        {
            return new ShopBalanceData(maximumOdds, minimumFourCostOdds, minimumFiveCostOdds,
                fourCostFullActivationCount, fiveCostFullActivationCount, recruitmentCopies, reinforcementCopies);
        }
    }

    public sealed class ShopBalanceData
    {
        private static readonly float[] DefaultMaximumOdds =
        {
            100, 0, 0, 0, 0,
            90, 10, 0, 0, 0,
            70, 25, 5, 0, 0,
            55, 30, 15, 0, 0,
            45, 33, 20, 2, 0,
            30, 40, 25, 5, 0,
            18, 30, 40, 10, 2,
            15, 20, 35, 25, 5,
            10, 17, 25, 33, 15,
            5, 10, 20, 40, 25
        };

        private static readonly float[] DefaultMinimumFour = { 0, 0, 0, 0, 1, 2, 4, 7, 8, 10 };
        private static readonly float[] DefaultMinimumFive = { 0, 0, 0, 0, 0, 0, .5f, 1, 3, 5 };
        private static readonly int[] DefaultRecruitmentCopies = { 20, 20, 15, 8, 5 };
        private static readonly int[] DefaultReinforcementCopies = { 6, 5, 4, 2, 2 };

        public ShopBalanceData(float[] maximumOdds, float[] minimumFourCostOdds, float[] minimumFiveCostOdds,
            int fourCostFullActivationCount, int fiveCostFullActivationCount, int[] recruitmentCopies,
            int[] reinforcementCopies)
        {
            MaximumOdds = Clone(maximumOdds);
            MinimumFourCostOdds = Clone(minimumFourCostOdds);
            MinimumFiveCostOdds = Clone(minimumFiveCostOdds);
            FourCostFullActivationCount = fourCostFullActivationCount;
            FiveCostFullActivationCount = fiveCostFullActivationCount;
            RecruitmentCopies = Clone(recruitmentCopies);
            ReinforcementCopies = Clone(reinforcementCopies);
            Validate();
        }

        public float[] MaximumOdds { get; }
        public float[] MinimumFourCostOdds { get; }
        public float[] MinimumFiveCostOdds { get; }
        public int FourCostFullActivationCount { get; }
        public int FiveCostFullActivationCount { get; }
        public int[] RecruitmentCopies { get; }
        public int[] ReinforcementCopies { get; }

        public static ShopBalanceData CreateDefault() => new ShopBalanceData(DefaultMaximumOdds,
            DefaultMinimumFour, DefaultMinimumFive, 5, 5, DefaultRecruitmentCopies, DefaultReinforcementCopies);

        public float Maximum(int level, int cost) => MaximumOdds[(level - 1) * 5 + cost - 1];
        public float Minimum(int level, int cost) => cost == 4
            ? MinimumFourCostOdds[level - 1]
            : cost == 5 ? MinimumFiveCostOdds[level - 1] : 0f;
        public int FullActivationCount(int cost) => cost == 4
            ? FourCostFullActivationCount
            : cost == 5 ? FiveCostFullActivationCount : 1;
        public int RecruitmentCopyCount(int cost) => RecruitmentCopies[cost - 1];
        public int ReinforcementCopyCount(int cost) => ReinforcementCopies[cost - 1];

        private void Validate()
        {
            if (MaximumOdds.Length != 50 || MinimumFourCostOdds.Length != 10 || MinimumFiveCostOdds.Length != 10 ||
                RecruitmentCopies.Length != 5 || ReinforcementCopies.Length != 5)
                throw new InvalidOperationException("Shop balance arrays have invalid lengths.");
            if (FourCostFullActivationCount < 2 || FiveCostFullActivationCount < 2)
                throw new InvalidOperationException("High-cost full activation counts must be at least two.");
            for (var level = 1; level <= 10; level++)
            {
                var sum = 0f;
                for (var cost = 1; cost <= 5; cost++)
                {
                    var value = Maximum(level, cost);
                    if (value < 0f) throw new InvalidOperationException("Maximum shop odds cannot be negative.");
                    sum += value;
                }
                if (Math.Abs(sum - 100f) > .001f) throw new InvalidOperationException("Maximum shop odds rows must total 100.");
                if (Minimum(level, 4) < 0f || Minimum(level, 4) > Maximum(level, 4) ||
                    Minimum(level, 5) < 0f || Minimum(level, 5) > Maximum(level, 5))
                    throw new InvalidOperationException("High-cost minimum shop odds must be within their maximums.");
            }
            for (var i = 0; i < 5; i++)
                if (RecruitmentCopies[i] <= 0 || ReinforcementCopies[i] <= 0)
                    throw new InvalidOperationException("Copy balance values must be positive.");
        }

        private static float[] Clone(float[] values) => values == null ? Array.Empty<float>() : (float[])values.Clone();
        private static int[] Clone(int[] values) => values == null ? Array.Empty<int>() : (int[])values.Clone();
    }
}
