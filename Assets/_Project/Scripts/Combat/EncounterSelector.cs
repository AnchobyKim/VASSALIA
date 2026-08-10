using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Run;
using UnityEngine;

namespace Vassalia.Combat
{
    public static class EncounterSelector
    {
        private const string EncounterResourceRoot = "Encounter";

        public static IReadOnlyList<EnemyEncounterPoolSO> LoadPools() =>
            Resources.LoadAll<EnemyEncounterPoolSO>(EncounterResourceRoot);

        public static bool TrySelect(IReadOnlyList<EnemyEncounterPoolSO> pools, int chapter, int node,
            RunRandom random, out EnemyEncounterSO encounter, out string error)
        {
            return TrySelect(pools, chapter, node, RunNodeType.Combat, random, out encounter, out error);
        }

        public static bool TrySelect(IReadOnlyList<EnemyEncounterPoolSO> pools, int chapter, int node,
            RunNodeType nodeType, RunRandom random, out EnemyEncounterSO encounter, out string error)
        {
            encounter = null;
            error = string.Empty;
            if (!TryGetEncounterKind(nodeType, out var encounterKind))
            {
                error = $"Node type {nodeType} does not use an Enemy Encounter Pool.";
                return false;
            }

            var stage = EncounterStage.Stage5;
            if (encounterKind != EnemyEncounterKind.Boss)
            {
                try { stage = EncounterStageUtility.GetStageFromNode(node); }
                catch (ArgumentOutOfRangeException exception) { error = exception.Message; return false; }
            }

            var matches = (pools ?? Array.Empty<EnemyEncounterPoolSO>())
                .Where(pool => pool != null && pool.Chapter == chapter && pool.EncounterKind == encounterKind &&
                               (encounterKind == EnemyEncounterKind.Boss || pool.Stage == stage)).ToList();
            var key = encounterKind == EnemyEncounterKind.Boss
                ? $"Chapter {chapter}, Boss"
                : $"Chapter {chapter}, {encounterKind}, {stage} (Node {node})";
            if (matches.Count == 0)
            {
                error = $"No Enemy Encounter Pool exists for {key}.";
                return false;
            }
            if (matches.Count > 1)
            {
                error = $"Multiple Enemy Encounter Pools exist for {key}.";
                return false;
            }
            var candidates = matches[0].Encounters.Where(value => value != null).ToList();
            if (candidates.Count == 0)
            {
                error = $"Enemy Encounter Pool '{matches[0].name}' has no valid Encounters.";
                return false;
            }
            encounter = candidates[random.Range(0, candidates.Count)];
            return true;
        }

        public static bool TryGetEncounterKind(RunNodeType nodeType, out EnemyEncounterKind kind)
        {
            switch (nodeType)
            {
                case RunNodeType.Combat: kind = EnemyEncounterKind.Normal; return true;
                case RunNodeType.Elite: kind = EnemyEncounterKind.Elite; return true;
                case RunNodeType.Boss: kind = EnemyEncounterKind.Boss; return true;
                default: kind = default; return false;
            }
        }
    }
}
