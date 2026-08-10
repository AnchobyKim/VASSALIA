using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Vassalia.Combat
{
    public enum EnemyEncounterKind { Normal, Elite, Boss }

    [CreateAssetMenu(menuName = "VASSALIA/Combat/Enemy Encounter Pool", fileName = "EnemyEncounterPool")]
    public sealed class EnemyEncounterPoolSO : ScriptableObject
    {
        [SerializeField, Min(1)] private int chapter = 1;
        [SerializeField] private EnemyEncounterKind encounterKind;
        [SerializeField] private EncounterStage stage = EncounterStage.Stage1;
        [SerializeField] private List<EnemyEncounterSO> encounters = new List<EnemyEncounterSO>();

        public int Chapter => chapter;
        public EnemyEncounterKind EncounterKind => encounterKind;
        public EncounterStage Stage => stage;
        public IReadOnlyList<EnemyEncounterSO> Encounters => encounters;

        public IReadOnlyList<string> ValidateData()
        {
            var issues = new List<string>();
            if (chapter < 1) issues.Add("Chapter must be at least 1.");
            if ((int)encounterKind < 0 || (int)encounterKind > 2) issues.Add("Encounter Kind is invalid.");
            if (encounterKind != EnemyEncounterKind.Boss && ((int)stage < 1 || (int)stage > 5))
                issues.Add("Normal and Elite Stage must be Stage1..Stage5.");
            if (encounters.Count == 0) issues.Add("Encounter Pool is empty.");
            if (encounters.Any(encounter => encounter == null)) issues.Add("Encounter Pool contains a null Encounter.");
            return issues;
        }
    }
}
