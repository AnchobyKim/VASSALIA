using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;

namespace Vassalia.Combat
{
    public sealed class SynergySnapshot
    {
        private static readonly Dictionary<string, int[]> Thresholds = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Demon"] = new[] { 3, 5, 7 }, ["Slime"] = new[] { 2, 4, 6 }, ["Undead"] = new[] { 2, 4, 6 },
            ["Gobl"] = new[] { 1, 3, 5 }, ["Dark Elf"] = new[] { 2, 4, 6 }, ["Beastkin"] = new[] { 2, 4, 6, 8 },
            ["Fallen"] = new[] { 2, 4 }, ["Treant"] = new[] { 2, 4, 6 }, ["Ancient"] = new[] { 1, 3 }, ["Demon Lord"] = new[] { 1 },
            ["Guardian"] = new[] { 2, 4, 6 }, ["Vanguard"] = new[] { 2, 4, 6 }, ["Warrior"] = new[] { 2, 4, 6 },
            ["Hunter"] = new[] { 2, 4, 6 }, ["Assassin"] = new[] { 2, 4 }, ["Elementalist"] = new[] { 2, 4, 6 },
            ["Necromancer"] = new[] { 2, 4 }, ["Battle Mage"] = new[] { 2, 4 }, ["Shaman"] = new[] { 1, 3, 5 }, ["Commander"] = new[] { 2, 4 }
        };

        private readonly Dictionary<string, int> tiers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyDictionary<string, int> Tiers => tiers;

        public static IReadOnlyList<SynergyProgress> ProgressFor(IEnumerable<UnitDefinition> definitions, bool activeOnly, string virtualTag = null)
        {
            var counts = CountUniqueTags(definitions);
            if (!string.IsNullOrWhiteSpace(virtualTag)) counts[virtualTag] = counts.TryGetValue(virtualTag, out var count) ? count + 1 : 1;
            var result = new List<SynergyProgress>();
            foreach (var pair in counts.OrderBy(value => value.Key, StringComparer.OrdinalIgnoreCase))
            {
                if (!Thresholds.TryGetValue(pair.Key, out var thresholds)) continue;
                var tier = thresholds.Count(threshold => pair.Value >= threshold);
                if (activeOnly && tier == 0) continue;
                var next = thresholds.FirstOrDefault(threshold => pair.Value < threshold);
                if (next == 0) next = thresholds[thresholds.Length - 1];
                result.Add(new SynergyProgress(pair.Key, pair.Value, tier, next));
            }
            return result;
        }

        public static SynergySnapshot Create(IEnumerable<UnitDefinition> definitions, string virtualTag = null)
        {
            var result = new SynergySnapshot();
            var counts = CountUniqueTags(definitions);
            if (!string.IsNullOrWhiteSpace(virtualTag)) counts[virtualTag] = counts.TryGetValue(virtualTag, out var count) ? count + 1 : 1;
            foreach (var pair in counts)
            {
                if (!Thresholds.TryGetValue(pair.Key, out var thresholds)) continue;
                var tier = thresholds.Count(threshold => pair.Value >= threshold);
                if (tier > 0) result.tiers[pair.Key] = tier;
            }
            return result;
        }

        public static IReadOnlyList<int> ThresholdsFor(string id) =>
            Thresholds.TryGetValue(id, out var values) ? values : Array.Empty<int>();

        private static Dictionary<string, int> CountUniqueTags(IEnumerable<UnitDefinition> definitions)
        {
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var unit in definitions.GroupBy(unit => unit.Id, StringComparer.OrdinalIgnoreCase).Select(group => group.First()))
                foreach (var tag in unit.Lineages.Concat(unit.Jobs).Distinct(StringComparer.OrdinalIgnoreCase))
                    counts[tag] = counts.TryGetValue(tag, out var count) ? count + 1 : 1;
            return counts;
        }

        public int Tier(string tag) => tiers.TryGetValue(tag, out var tier) ? tier : 0;

        public CombatBonuses BonusesFor(UnitDefinition unit)
        {
            var bonus = new CombatBonuses();
            var beastkin = Tier("Beastkin");
            if (beastkin > 0 && unit.Lineages.Contains("Beastkin"))
            {
                bonus.HealthPercent += new[] { 0.08f, 0.12f, 0.24f, 0.40f }[beastkin - 1];
                bonus.AttackPercent += new[] { 0.10f, 0.18f, 0.24f, 0.32f }[beastkin - 1];
                bonus.AttackSpeedPercent += new[] { 0.08f, 0.15f, 0.30f, 0.40f }[beastkin - 1];
            }
            if (Tier("Demon Lord") > 0 && unit.Lineages.Contains("Demon Lord"))
            {
                bonus.HealthPercent += 0.20f;
                bonus.AttackPercent += 0.25f;
                bonus.MagicAttackPercent += 0.25f;
            }
            var demon = Tier("Demon");
            if (demon > 0 && unit.Lineages.Contains("Demon")) bonus.AttackPercent += new[] { 0.08f, 0.16f, 0.28f }[demon - 1];
            var guardian = Tier("Guardian");
            if (guardian > 0)
            {
                var guardianUnit = unit.Jobs.Contains("Guardian");
                bonus.PhysicalDefense += guardianUnit ? new[] { 30f, 60f, 100f }[guardian - 1] : new[] { 15f, 30f, 50f }[guardian - 1];
                bonus.MagicDefense += guardianUnit ? new[] { 30f, 60f, 100f }[guardian - 1] : new[] { 15f, 30f, 50f }[guardian - 1];
            }
            var commander = Tier("Commander");
            if (commander > 0) bonus.HealthPercent += commander == 1 ? 0.05f : 0.10f;
            var assassin = Tier("Assassin");
            if (assassin > 0) bonus.CriticalChance += assassin == 1 ? 0.05f : 0.10f;
            if (Tier("Hunter") > 0 && unit.Jobs.Contains("Hunter")) bonus.Range += 1;
            var elementalist = Tier("Elementalist");
            if (elementalist > 0) bonus.RequiredManaReduction += new[] { 8f, 14f, 22f }[elementalist - 1];
            var undead = Tier("Undead");
            if (undead > 0) bonus.LifeSteal += unit.Lineages.Contains("Undead")
                ? new[] { 0.06f, 0.12f, 0.20f }[undead - 1] : new[] { 0.03f, 0.06f, 0.10f }[undead - 1];
            return bonus;
        }
    }

    public readonly struct SynergyProgress
    {
        public SynergyProgress(string id, int count, int tier, int nextThreshold)
        { Id = id; Count = count; Tier = tier; NextThreshold = nextThreshold; }
        public string Id { get; }
        public int Count { get; }
        public int Tier { get; }
        public int NextThreshold { get; }
    }

    public struct CombatBonuses
    {
        public float HealthPercent, AttackPercent, MagicAttackPercent, AttackSpeedPercent;
        public float PhysicalDefense, MagicDefense, CriticalChance, LifeSteal, RequiredManaReduction;
        public int Range;
    }
}
