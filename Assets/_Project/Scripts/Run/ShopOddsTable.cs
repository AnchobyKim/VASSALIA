using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;

namespace Vassalia.Run
{
    public static class ShopOddsTable
    {
        public static int Get(int level, int cost) => (int)Math.Round(ShopBalanceData.CreateDefault().Maximum(level, cost));

        public static int RollCost(int level, RunRandom random)
        {
            var balance = ShopBalanceData.CreateDefault();
            var distribution = Enumerable.Range(1, 5).Select(cost => balance.Maximum(level, cost)).ToArray();
            return RollCost(distribution, random);
        }

        public static int RollCost(IReadOnlyList<float> distribution, RunRandom random)
        {
            if (distribution == null || distribution.Count != 5) throw new ArgumentException("Five cost weights are required.");
            var total = distribution.Sum(value => Math.Max(0f, value));
            if (total <= 0f) return -1;
            var roll = random.Value() * total;
            var lastDrawable = -1;
            for (var i = 0; i < distribution.Count; i++)
            {
                var weight = Math.Max(0f, distribution[i]);
                if (weight <= 0f) continue;
                lastDrawable = i + 1;
                roll -= weight;
                if (roll < 0f) return i + 1;
            }
            return lastDrawable;
        }

        public static float[] GetCurrentDistribution(int level, IReadOnlyList<UnitDefinition> units,
            UnitPoolState pool, ShopBalanceData balance = null)
        {
            balance ??= ShopBalanceData.CreateDefault();
            var drawableCounts = new int[5];
            var remainingTotals = new int[5];
            foreach (var unit in units)
            {
                if (!pool.TryGet(unit.Id, out var entry) || !entry.ShopEligible) continue;
                drawableCounts[unit.Cost - 1]++;
                remainingTotals[unit.Cost - 1] += entry.RemainingCopies;
            }
            return CalculateDistribution(level, drawableCounts, remainingTotals, balance);
        }

        public static float[] CalculateDistribution(int level, IReadOnlyList<int> drawableCounts,
            IReadOnlyList<int> remainingTotals, ShopBalanceData balance = null)
        {
            if (level < 1 || level > 10 || drawableCounts == null || drawableCounts.Count != 5 ||
                remainingTotals == null || remainingTotals.Count != 5)
                throw new ArgumentOutOfRangeException();
            balance ??= ShopBalanceData.CreateDefault();
            var result = new float[5];
            for (var cost = 4; cost <= 5; cost++)
            {
                var maximum = balance.Maximum(level, cost);
                var count = drawableCounts[cost - 1];
                if (maximum <= 0f || count <= 0 || remainingTotals[cost - 1] <= 0) continue;
                var t = Math.Clamp((count - 1f) / (balance.FullActivationCount(cost) - 1f), 0f, 1f);
                result[cost - 1] = balance.Minimum(level, cost) +
                    (maximum - balance.Minimum(level, cost)) * t;
            }

            var remainder = Math.Max(0f, 100f - result[3] - result[4]);
            var lowWeightTotal = 0f;
            for (var cost = 1; cost <= 3; cost++)
                if (balance.Maximum(level, cost) > 0f && drawableCounts[cost - 1] > 0 && remainingTotals[cost - 1] > 0)
                    lowWeightTotal += balance.Maximum(level, cost);

            if (lowWeightTotal > 0f)
            {
                var assigned = 0f;
                var lastDrawable = -1;
                for (var cost = 1; cost <= 3; cost++)
                {
                    if (balance.Maximum(level, cost) <= 0f || drawableCounts[cost - 1] <= 0 || remainingTotals[cost - 1] <= 0)
                        continue;
                    lastDrawable = cost - 1;
                    result[cost - 1] = remainder * balance.Maximum(level, cost) / lowWeightTotal;
                    assigned += result[cost - 1];
                }
                if (lastDrawable >= 0) result[lastDrawable] += remainder - assigned;
            }
            else
            {
                var highTotal = result[3] + result[4];
                if (highTotal > 0f)
                {
                    result[3] = result[3] / highTotal * 100f;
                    result[4] = 100f - result[3];
                }
            }
            return result;
        }

        public static float GetUnitProbability(int level, UnitDefinition unit, IReadOnlyList<UnitDefinition> units,
            UnitPoolState pool, ShopBalanceData balance = null)
        {
            if (unit == null || !pool.TryGet(unit.Id, out var target) || !target.ShopEligible) return 0f;
            var distribution = GetCurrentDistribution(level, units, pool, balance);
            var total = units.Where(candidate => candidate.Cost == unit.Cost &&
                    pool.TryGet(candidate.Id, out var entry) && entry.ShopEligible)
                .Sum(candidate => { pool.TryGet(candidate.Id, out var entry); return entry.RemainingCopies; });
            return total <= 0 ? 0f : distribution[unit.Cost - 1] * target.RemainingCopies / total;
        }

        public static bool IsValid(ShopBalanceData balance = null)
        {
            try
            {
                balance ??= ShopBalanceData.CreateDefault();
                for (var level = 1; level <= 10; level++)
                {
                    var sum = 0f;
                    for (var cost = 1; cost <= 5; cost++) sum += balance.Maximum(level, cost);
                    if (Math.Abs(sum - 100f) > .001f) return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
