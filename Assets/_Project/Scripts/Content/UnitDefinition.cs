using System;
using System.Collections.Generic;
using UnityEngine;

namespace Vassalia.Content
{
    [Serializable]
    public sealed class UnitDefinition
    {
        [SerializeField] private string id;
        [SerializeField] private LocalizedTextKey nameKey;
        [SerializeField, Range(1, 5)] private int cost;
        [SerializeField] private List<string> lineages = new List<string>();
        [SerializeField] private List<string> jobs = new List<string>();
        [SerializeField] private CombatDistance distance;
        [SerializeField] private CombatTempo tempo;
        [SerializeField] private DamageType abilityDamageType;
        [SerializeField] private CombatRole role;
        [SerializeField] private UnitBaseStats baseStats;
        [SerializeField] private string skillId;
        [SerializeField] private string displayName;
        [SerializeField] private string skillName;

        public string Id => id;
        public LocalizedTextKey NameKey => nameKey;
        public int Cost => cost;
        public IReadOnlyList<string> Lineages => lineages;
        public IReadOnlyList<string> Jobs => jobs;
        public CombatDistance Distance => distance;
        public CombatTempo Tempo => tempo;
        public DamageType AbilityDamageType => abilityDamageType;
        public CombatRole Role => role;
        public UnitBaseStats BaseStats => baseStats;
        public string SkillId => skillId;
        public string DisplayName => displayName;
        public string SkillName => skillName;

        public UnitDefinition(
            string id,
            int cost,
            IEnumerable<string> lineages,
            IEnumerable<string> jobs,
            CombatDistance distance,
            CombatTempo tempo,
            DamageType abilityDamageType,
            CombatRole role,
            UnitBaseStats baseStats,
            string skillId,
            string displayName = "",
            string skillName = "")
        {
            this.id = id;
            this.cost = cost;
            this.lineages = new List<string>(lineages);
            this.jobs = new List<string>(jobs);
            this.distance = distance;
            this.tempo = tempo;
            this.abilityDamageType = abilityDamageType;
            this.role = role;
            this.baseStats = baseStats;
            this.skillId = skillId;
            this.displayName = displayName;
            this.skillName = skillName;
            nameKey = new LocalizedTextKey("Units", $"unit.{id}.name");
        }
    }

    [Serializable]
    public struct UnitBaseStats
    {
        [Min(1)] public int maxHealth;
        [Min(1)] public int maxMana;
        [Min(0)] public int startingMana;
        [Min(0)] public int physicalAttack;
        [Min(0)] public int magicAttack;
        [Min(0)] public int physicalDefense;
        [Min(0)] public int magicDefense;
        [Min(0.01f)] public float attackSpeed;
        [Range(0f, 1f)] public float criticalChance;
        [Range(0f, 1f)] public float lifeSteal;
        [Min(1)] public int attackRange;
        [Min(0.01f)] public float mobility;

        public UnitBaseStats(
            int maxHealth,
            int maxMana,
            int startingMana,
            int physicalAttack,
            int magicAttack,
            int physicalDefense,
            int magicDefense,
            float attackSpeed,
            float lifeSteal,
            int attackRange)
        {
            this.maxHealth = maxHealth;
            this.maxMana = maxMana;
            this.startingMana = startingMana;
            this.physicalAttack = physicalAttack;
            this.magicAttack = magicAttack;
            this.physicalDefense = physicalDefense;
            this.magicDefense = magicDefense;
            this.attackSpeed = attackSpeed;
            criticalChance = 0.20f;
            this.lifeSteal = lifeSteal;
            this.attackRange = attackRange;
            mobility = 1f;
        }
    }
}
