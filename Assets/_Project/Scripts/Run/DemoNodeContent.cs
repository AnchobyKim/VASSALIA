using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;

namespace Vassalia.Run
{
    public enum RelicRarity { Common, Rare, Legendary, Boss }

    public enum RelicEffectKind
    {
        AuthoredTalisman,
        GoldOnAcquire,
        CombatGold,
        EliteGold,
        RegroupGold,
        RerollDiscount,
        RewardCopies,
        DeploymentCap,
        InterestCap,
        WandererDiscount,
        Equipment,
        BossRewardRule
    }

    public enum EquipmentEffectKind
    {
        None,
        MissingHealthRegen,
        BonusMaxHealth,
        ManaPerSecond,
        BasicAttackMana,
        AttackPerKill,
        AbilityCanCrit,
        AttackSpeedAfterCast,
        DefenseOnBasicHit,
        BasicReflectTrue,
        MagicDefensePulseOnSkillHit,
        HealingReductionOnDamage,
        PhysicalShredOnDamage,
        LegendaryBasicReflectShred,
        HealingReductionAura,
        SpellPowerOnCastManaRefund,
        PermanentAttackOnKill,
        KillFrenzy,
        PermanentMagicOnKill,
        BasicDamageReductionShred,
        EmergencyShieldStealth,
        SkillDamageReductionShred,
        TimedShieldOnCast,
        InfiniteAttackSpeed,
        MagicShredOnDamage,
        RangeOnKill,
        Execute
    }

    public readonly struct EquipmentStats
    {
        public EquipmentStats(float health = 0f, float startingMana = 0f, float attack = 0f,
            float magicAttack = 0f, float physicalDefense = 0f, float magicDefense = 0f,
            float criticalChance = 0f, float attackSpeed = 0f)
        {
            Health = health;
            StartingMana = startingMana;
            Attack = attack;
            MagicAttack = magicAttack;
            PhysicalDefense = physicalDefense;
            MagicDefense = magicDefense;
            CriticalChance = criticalChance;
            AttackSpeed = attackSpeed;
        }

        public float Health { get; }
        public float StartingMana { get; }
        public float Attack { get; }
        public float MagicAttack { get; }
        public float PhysicalDefense { get; }
        public float MagicDefense { get; }
        public float CriticalChance { get; }
        public float AttackSpeed { get; }
    }

    public sealed class RelicDefinition
    {
        public RelicDefinition(string id, RelicRarity rarity, RelicEffectKind effect, int value, int price,
            RelicCategory category = RelicCategory.NonEquipment, EquipmentStats equipmentStats = default,
            EquipmentEffectKind equipmentEffect = EquipmentEffectKind.None, string designId = null,
            string effectKey = null)
        {
            Id = id;
            Rarity = rarity;
            Effect = effect;
            Value = value;
            Price = price;
            Category = category;
            EquipmentStats = equipmentStats;
            EquipmentEffect = equipmentEffect;
            DesignId = string.IsNullOrWhiteSpace(designId) ? id : designId;
            EffectKey = effectKey ?? string.Empty;
        }

        public string Id { get; }
        public RelicRarity Rarity { get; }
        public RelicEffectKind Effect { get; }
        public int Value { get; }
        public int Price { get; }
        public RelicCategory Category { get; }
        public EquipmentStats EquipmentStats { get; }
        public EquipmentEffectKind EquipmentEffect { get; }
        public string DesignId { get; }
        public string EffectKey { get; }
    }

    public enum BossRelicCategory { Recruitment, Economy, Combat }

    public enum CombatRewardTier { Normal, Elite, Boss }
    public enum CombatRewardStage { StrategyChoice, RecruitmentChoice, ReinforcementChoice, LootChoice, BossRelicChoice, SynergyChoice, ReadyToComplete }
    public enum CombatRewardPath { None, Recruitment, Reinforcement, Loot }
    public enum LootRewardKind { None, Gold, Card, Relic }

    [System.Serializable]
    public sealed class BattleParticipantsSnapshot
    {
        public List<string> UnitIds { get; } = new List<string>();
        public List<string> Tags { get; } = new List<string>();
    }

    public sealed class EquipmentInstance
    {
        public EquipmentInstance(int instanceId, RelicDefinition definition)
        {
            InstanceId = instanceId;
            Definition = definition;
        }

        public int InstanceId { get; }
        public RelicDefinition Definition { get; }
        public int AttachedUnitId { get; set; } = -1;
        public int PersistentAttack { get; set; }
        public int PersistentMagicAttack { get; set; }
    }

    public sealed class RelicOffer
    {
        public RelicDefinition Relic { get; set; }
        public bool Sold { get; set; }
        public int Cost { get; set; }
        public bool IsEmpty => Relic == null || Sold;
    }

    public sealed class PoolAdditionOffer
    {
        public UnitDefinition Unit { get; set; }
        public bool Sold { get; set; }
        public int Copies => Unit == null ? 0 : UnitPoolState.BaseCopies(Unit.Cost);
        public int Cost { get; set; }
        public bool IsEmpty => Unit == null || Sold;
    }

    [System.Serializable]
    public sealed class UnitPoolReward
    {
        public UnitDefinition Unit { get; set; }
        public int Copies { get; set; }
    }

    [System.Serializable]
    public sealed class CombatReward
    {
        public List<UnitPoolReward> UnitChoices { get; } = new List<UnitPoolReward>();
        public List<RelicDefinition> RelicChoices { get; } = new List<RelicDefinition>();
        public int GoldGained { get; set; }
        public bool UnitClaimed { get; set; }
        public bool RelicClaimed { get; set; }
        public bool RequiresRelicChoice { get; set; }
        public CombatRewardTier Tier { get; set; }
        public CombatRewardStage Stage { get; set; }
        public CombatRewardPath SelectedPath { get; set; }
        public LootRewardKind LootKind { get; set; }
        public BattleParticipantsSnapshot Participants { get; set; }
        public int EffectiveLevel { get; set; }
        public int CommonBonusGold { get; set; }
        public bool PrimaryClaimed { get; set; }
    }

    [System.Serializable]
    public sealed class RecruitmentRewardSession
    {
        public List<UnitDefinition> UnitChoices { get; } = new List<UnitDefinition>();
    }

    public enum DemoEventKind { MagicTroupe, FountainOfChange, PurificationAltar, AbandonedArmory, CursedStatue }

    public sealed class DemoEventSession
    {
        public DemoEventKind Kind { get; set; }
        public bool Resolved { get; set; }
        public List<string> CandidateIds { get; } = new List<string>();
    }

    public sealed class EventTransformationResult
    {
        public string BeforeId { get; set; }
        public string AfterId { get; set; }
        public int Copies { get; set; }
    }

    public static class DemoRelicCatalog
    {
        private static readonly IReadOnlyList<RelicDefinition> relics = TalismanRelicCatalog.Definitions.Concat(new[]
        {
            new RelicDefinition("kings_conscription", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"recruitment:recruit_plus_reinforce_minus"),
            new RelicDefinition("pioneers_compass", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"recruitment:off_synergy_candidate"),
            new RelicDefinition("royal_contract", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"recruitment:reservation_discount"),
            new RelicDefinition("blacksmiths_crown", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"recruitment:reinforcement_amount"),
            new RelicDefinition("obsession_hammer", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 2, 0, RelicCategory.Boss, effectKey:"recruitment:repeat_weight"),
            new RelicDefinition("future_blueprint", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"recruitment:normal_level_offset"),
            new RelicDefinition("golden_display", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"economy:shop_slot_reroll_cost"),
            new RelicDefinition("lock_of_fate", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"economy:first_reroll_free"),
            new RelicDefinition("merchants_crown", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"economy:first_purchase_discount"),
            new RelicDefinition("royal_crest", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"combat:virtual_synergy"),
            new RelicDefinition("empty_throne", RelicRarity.Boss, RelicEffectKind.BossRewardRule, 1, 0, RelicCategory.Boss, effectKey:"combat:deployment_health"),
            new RelicDefinition("greed_vault", RelicRarity.Boss, RelicEffectKind.GoldOnAcquire, 15, 0, RelicCategory.Boss, effectKey:"economy:unit_price"),

            Equipment("vitality_belt", RelicRarity.Common, 3, new EquipmentStats(health:250)),
            Equipment("duelist_blade", RelicRarity.Common, 4, new EquipmentStats(attack:20, criticalChance:.10f)),
            Equipment("apprentice_orb", RelicRarity.Common, 4, new EquipmentStats(startingMana:10, magicAttack:20)),
            Equipment("falcon_gloves", RelicRarity.Common, 4, new EquipmentStats(criticalChance:.15f, attackSpeed:.10f)),
            Equipment("windup_axe", RelicRarity.Common, 5, new EquipmentStats(attack:10, attackSpeed:.30f)),
            Equipment("plate_vest", RelicRarity.Common, 4, new EquipmentStats(health:100, physicalDefense:20)),
            Equipment("warded_cloak", RelicRarity.Common, 4, new EquipmentStats(health:100, magicDefense:20)),
            Equipment("ember_focus", RelicRarity.Common, 4, new EquipmentStats(magicAttack:20, attackSpeed:.10f)),
            Equipment("keen_lens", RelicRarity.Common, 3, new EquipmentStats(criticalChance:.30f)),
            Equipment("giants_greatsword", RelicRarity.Common, 5, new EquipmentStats(attack:35)),
            Equipment("crystal_staff", RelicRarity.Common, 5, new EquipmentStats(magicAttack:35)),
            Equipment("overflowing_mana_stone", RelicRarity.Common, 5, new EquipmentStats(startingMana:25)),
            Equipment("twin_guard_emblem", RelicRarity.Common, 3, new EquipmentStats(physicalDefense:15, magicDefense:15)),
            Equipment("vanguard_helm", RelicRarity.Common, 4, new EquipmentStats(health:150, startingMana:10)),
            Equipment("twin_pole_runeblade", RelicRarity.Common, 4, new EquipmentStats(attack:15, magicAttack:15)),
            Equipment("berserker_gauntlet", RelicRarity.Common, 4, new EquipmentStats(attack:15, attackSpeed:.15f)),
            Equipment("oracles_ring", RelicRarity.Common, 4, new EquipmentStats(magicAttack:15, criticalChance:.15f)),
            Equipment("knight_order_insignia", RelicRarity.Common, 5, new EquipmentStats(health:100, attack:10, physicalDefense:15)),
            Equipment("sages_insignia", RelicRarity.Common, 5, new EquipmentStats(health:100, magicAttack:10, magicDefense:15)),
            Equipment("prism_barrier", RelicRarity.Common, 5, new EquipmentStats(startingMana:10, physicalDefense:15, magicDefense:15)),

            Equipment("second_wind_heart", RelicRarity.Rare, 7, new EquipmentStats(health:400), EquipmentEffectKind.MissingHealthRegen),
            Equipment("giants_core", RelicRarity.Rare, 9, new EquipmentStats(health:600), EquipmentEffectKind.BonusMaxHealth),
            Equipment("mana_spring", RelicRarity.Rare, 7, new EquipmentStats(startingMana:30), EquipmentEffectKind.ManaPerSecond),
            Equipment("echoing_codex", RelicRarity.Rare, 8, new EquipmentStats(startingMana:10, magicAttack:30), EquipmentEffectKind.BasicAttackMana),
            Equipment("executioners_cleaver", RelicRarity.Rare, 9, new EquipmentStats(attack:50), EquipmentEffectKind.AttackPerKill),
            Equipment("bloodscript_edge", RelicRarity.Rare, 9, new EquipmentStats(attack:30, criticalChance:.30f), EquipmentEffectKind.AbilityCanCrit),
            Equipment("surge_staff", RelicRarity.Rare, 8, new EquipmentStats(magicAttack:50, attackSpeed:.10f), EquipmentEffectKind.AttackSpeedAfterCast),
            Equipment("starscript_grimoire", RelicRarity.Rare, 9, new EquipmentStats(magicAttack:30, criticalChance:.30f), EquipmentEffectKind.AbilityCanCrit),
            Equipment("adaptive_bulwark", RelicRarity.Rare, 8, new EquipmentStats(physicalDefense:30, magicDefense:30), EquipmentEffectKind.DefenseOnBasicHit),
            Equipment("thornplate", RelicRarity.Rare, 8, new EquipmentStats(health:100, physicalDefense:50), EquipmentEffectKind.BasicReflectTrue),
            Equipment("nullwave_mantle", RelicRarity.Rare, 8, new EquipmentStats(startingMana:10, magicDefense:50), EquipmentEffectKind.MagicDefensePulseOnSkillHit),
            Equipment("plague_quiver", RelicRarity.Rare, 7, new EquipmentStats(attackSpeed:.30f), EquipmentEffectKind.HealingReductionOnDamage),
            Equipment("sunder_scope", RelicRarity.Rare, 9, new EquipmentStats(criticalChance:.20f, attackSpeed:.15f), EquipmentEffectKind.PhysicalShredOnDamage),

            Equipment("wrathbound_aegis", RelicRarity.Legendary, 14, new EquipmentStats(health:600, physicalDefense:30, magicDefense:30), EquipmentEffectKind.LegendaryBasicReflectShred),
            Equipment("blight_colossus_heart", RelicRarity.Legendary, 14, new EquipmentStats(health:800, startingMana:10, physicalDefense:10, magicDefense:10), EquipmentEffectKind.HealingReductionAura),
            Equipment("archmages_reliquary", RelicRarity.Legendary, 14, new EquipmentStats(startingMana:50, magicAttack:30), EquipmentEffectKind.SpellPowerOnCastManaRefund),
            Equipment("everhungry_blade", RelicRarity.Legendary, 15, new EquipmentStats(attack:70, criticalChance:.50f), EquipmentEffectKind.PermanentAttackOnKill),
            Equipment("predators_hour", RelicRarity.Legendary, 13, new EquipmentStats(attack:50, criticalChance:.10f, attackSpeed:.30f), EquipmentEffectKind.KillFrenzy),
            Equipment("everburning_tome", RelicRarity.Legendary, 15, new EquipmentStats(magicAttack:70, criticalChance:.50f), EquipmentEffectKind.PermanentMagicOnKill),
            Equipment("kings_guard", RelicRarity.Legendary, 13, new EquipmentStats(health:150, physicalDefense:60), EquipmentEffectKind.BasicDamageReductionShred),
            Equipment("vanishing_fortress", RelicRarity.Legendary, 15, new EquipmentStats(startingMana:10, physicalDefense:80, criticalChance:.10f), EquipmentEffectKind.EmergencyShieldStealth),
            Equipment("spellbreak_bastion", RelicRarity.Legendary, 13, new EquipmentStats(health:150, magicDefense:60), EquipmentEffectKind.SkillDamageReductionShred),
            Equipment("hourglass_ward", RelicRarity.Legendary, 14, new EquipmentStats(startingMana:10, magicDefense:80, criticalChance:.10f), EquipmentEffectKind.TimedShieldOnCast),
            Equipment("limitless_repeater", RelicRarity.Legendary, 14, new EquipmentStats(attack:30, criticalChance:.25f, attackSpeed:.30f), EquipmentEffectKind.InfiniteAttackSpeed),
            Equipment("voidbrand_scepter", RelicRarity.Legendary, 14, new EquipmentStats(startingMana:10, magicAttack:40, criticalChance:.10f, attackSpeed:.25f), EquipmentEffectKind.MagicShredOnDamage),
            Equipment("horizon_hunter", RelicRarity.Legendary, 12, new EquipmentStats(attackSpeed:.70f), EquipmentEffectKind.RangeOnKill),
            Equipment("last_judgment", RelicRarity.Legendary, 15, new EquipmentStats(health:100, startingMana:20, attack:35, magicAttack:35, physicalDefense:25, magicDefense:25, criticalChance:.25f, attackSpeed:.30f), EquipmentEffectKind.Execute)
        }).ToArray();

        public static IReadOnlyList<RelicDefinition> All => relics;
        public static IReadOnlyList<RelicDefinition> EquipmentRelics => relics.Where(relic => relic.Category == RelicCategory.Equipment).ToList();
        public static IReadOnlyList<RelicDefinition> TalismanRelics => TalismanRelicCatalog.Definitions;
        public static RelicDefinition ItemRemover { get; } = new RelicDefinition(
            "item_remover", RelicRarity.Common, RelicEffectKind.Equipment, 0, 0, RelicCategory.Consumable);

        private static RelicDefinition Equipment(string id, RelicRarity rarity, int price, EquipmentStats stats,
            EquipmentEffectKind effect = EquipmentEffectKind.None) =>
            new RelicDefinition(id, rarity, RelicEffectKind.Equipment, 0, price, RelicCategory.Equipment, stats, effect);
    }
}
