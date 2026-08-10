using System;
using System.Collections.Generic;
using System.Text;
using Vassalia.Content;
using UnityEngine;

namespace Vassalia.Combat
{
    public enum SkillTargetMode { Current, Farthest, LowestHealth, DenseEnemies, Frontline, HighestAttack, NearbyEnemies, Self, LowestAlly, DenseAllies, StrongestAllyTarget, AllUnits }
    public enum SkillDelivery { Direct, Projectile, Charge, Line, Area }
    public enum CombatEffectType
    {
        Stun, Airborne, Root, Silence, Taunt, Disarm, Blind, ManaBurn,
        MagicBreak, ArmorBreak, Freeze, Slow, Wound, Vulnerable,
        DamageReduction, AttackUp, AttackDown, Mark, CommandMark,
        Invulnerable, Untargetable, Stealth, Bleed, Poison, Burn, MoveSpeedUp,
        AttackSpeedUp, FlatAttackUp, MagicAttackUp, HealingReduction, FlatArmorDown, FlatMagicDefenseDown
    }

    public sealed class SkillSpec
    {
        public string UnitId, KoreanName, EnglishName;
        public SkillTargetMode Target;
        public SkillDelivery Delivery;
        public float[] BaseDamage, HealBase, ShieldBase, ShieldMaxHealthCoefficients, EffectDurations;
        public float AttackCoefficient, MagicCoefficient;
        public float HealAttackCoefficient, HealMagicCoefficient;
        public float ShieldMagicCoefficient, ShieldMaxHealthCoefficient;
        public CombatEffectType? Effect;
        public float EffectValue, EffectDuration, Secondary, SelfShield, AllyShield, HealPercent, HealFlat;
        public float AllyAttackBuff, SelfAttackBuff;
        public float Windup = 0.25f;
        public string AuthoredTarget, AuthoredRange, AuthoredTiming, AuthoredDamage, AuthoredHealing, AuthoredShield;
        public string AuthoredControl, AuthoredMovement, SpecialRules;

        public float Damage(int star, float attack, float magicAttack) =>
            StarValue(BaseDamage, star) + attack * AttackCoefficient + magicAttack * MagicCoefficient;
        public float Healing(int star, float attack, float magicAttack) =>
            StarValue(HealBase, star) + attack * HealAttackCoefficient + magicAttack * HealMagicCoefficient;
        public float Shielding(int star, float magicAttack, float maxHealth) =>
            StarValue(ShieldBase, star) + magicAttack * ShieldMagicCoefficient +
            maxHealth * (ShieldMaxHealthCoefficient + StarValue(ShieldMaxHealthCoefficients, star));
        public float ResolveEffectDuration(int star) =>
            EffectDurations == null || EffectDurations.Length == 0 ? EffectDuration : StarValue(EffectDurations, star);
        public static float StarValue(float[] values, int star) =>
            values == null || values.Length == 0 ? 0f : values[Mathf.Clamp(star - 1, 0, values.Length - 1)];
    }

    public static class CombatSkillCatalog
    {
        private static readonly Dictionary<string, SkillSpec> Specs = Build();
        public static SkillSpec Get(string unitId) => Specs.TryGetValue(unitId, out var value) ? value : null;
        public static IReadOnlyCollection<SkillSpec> All => Specs.Values;
        public static string Name(string unitId, bool korean)
        {
            var spec = Get(unitId);
            return spec == null ? "skill_" + unitId : korean ? spec.KoreanName : spec.EnglishName;
        }
        public static string Description(UnitDefinition unit, bool korean)
        {
            var spec = Get(unit.Id);
            if (spec == null) return korean ? "스킬 정보가 없습니다." : "No skill information.";
            if (korean) return spec.AuthoredTarget + " · " + spec.AuthoredRange + " · 피해 " + spec.AuthoredDamage + " · 회복 " + spec.AuthoredHealing + " · 방어막 " + spec.AuthoredShield;
            return spec.EnglishName + ": " + spec.AuthoredTarget + "; " + spec.AuthoredRange + "; damage " + spec.AuthoredDamage + "; healing " + spec.AuthoredHealing + "; shield " + spec.AuthoredShield + ".";
        }

        public static string RuntimeTooltip(UnitDefinition unit, int star, Combatant live, bool korean)
        {
            var description = RuntimeDescription(unit, star, live, korean);
            var details = RuntimeDetails(unit, star, live, korean);
            return string.IsNullOrWhiteSpace(details) ? description : description + "\n\n" + details;
        }

        public static string RuntimeDescription(UnitDefinition unit, int star, Combatant live, bool korean)
        {
            var spec = unit == null ? null : Get(unit.Id);
            if (spec == null) return korean ? "스킬 구현 정보가 없습니다." : "No implemented skill data.";

            star = Mathf.Clamp(star, 1, 3);
            var multiplier = Mathf.Pow(1.8f, star - 1);
            var attack = live?.EffectiveAttack ?? unit.BaseStats.physicalAttack * multiplier;
            var magicAttack = live?.EffectiveMagicAttack ?? unit.BaseStats.magicAttack;
            var maxHealth = live?.MaxHealth ?? unit.BaseStats.maxHealth * multiplier;
            var builder = new StringBuilder(384);
            var hasDamage = HasValues(spec.BaseDamage) || spec.AttackCoefficient != 0f || spec.MagicCoefficient != 0f;
            var hasHealing = HasValues(spec.HealBase) || spec.HealAttackCoefficient != 0f ||
                             spec.HealMagicCoefficient != 0f || spec.HealPercent != 0f || spec.HealFlat != 0f;
            var hasShield = HasValues(spec.ShieldBase) || HasValues(spec.ShieldMaxHealthCoefficients) ||
                            spec.ShieldMagicCoefficient != 0f || spec.ShieldMaxHealthCoefficient != 0f ||
                            spec.SelfShield != 0f || spec.AllyShield != 0f;

            if (hasDamage)
            {
                var total = spec.Damage(star, attack, magicAttack);
                if (korean)
                    builder.Append($"{KoreanSkillOpening(unit.Id, spec)} {total:0.#}의 {DamageTypeName(unit.AbilityDamageType, true)} 피해를 입힙니다.");
                else
                    builder.Append($"{EnglishSkillOpening(spec)} deals {total:0.#} {DamageTypeName(unit.AbilityDamageType, false).ToLowerInvariant()} damage.");
            }
            if (hasHealing)
            {
                var total = spec.Healing(star, attack, magicAttack) + spec.HealFlat + maxHealth * spec.HealPercent;
                AppendSentence(builder, korean
                    ? $"{HealingTarget(spec)} {total:0.#}의 체력을 회복합니다."
                    : $"Restores {total:0.#} Health to {EnglishHealingTarget(spec)}.");
            }
            if (hasShield)
            {
                var total = spec.Shielding(star, magicAttack, maxHealth);
                AppendSentence(builder, korean
                    ? $"{ShieldTarget(spec)} {total:0.#}의 보호막을 부여합니다."
                    : $"Grants {total:0.#} Shield to {EnglishShieldTarget(spec)}.");
            }
            if (builder.Length == 0 && !string.IsNullOrWhiteSpace(spec.SpecialRules) && spec.SpecialRules != "-")
                builder.Append(spec.SpecialRules);
            return builder.ToString();
        }

        public static string RuntimeDetails(UnitDefinition unit, int star, Combatant live, bool korean)
        {
            var spec = unit == null ? null : Get(unit.Id);
            if (spec == null) return string.Empty;
            star = Mathf.Clamp(star, 1, 3);
            var manaThreshold = live?.RequiredManaForNextCast ?? unit.BaseStats.maxMana;
            var builder = new StringBuilder(512);

            if (HasValues(spec.BaseDamage) || spec.AttackCoefficient != 0f || spec.MagicCoefficient != 0f)
                builder.AppendLine(korean
                    ? $"피해량 : {RankFormula(spec.BaseDamage, spec.AttackCoefficient, spec.MagicCoefficient, 0f, true)}"
                    : $"Damage : {RankFormula(spec.BaseDamage, spec.AttackCoefficient, spec.MagicCoefficient, 0f, false)}");
            if (HasValues(spec.HealBase) || spec.HealAttackCoefficient != 0f || spec.HealMagicCoefficient != 0f ||
                spec.HealPercent != 0f || spec.HealFlat != 0f)
                builder.AppendLine(korean
                    ? $"회복량 : {RankFormula(spec.HealBase, spec.HealAttackCoefficient, spec.HealMagicCoefficient, spec.HealPercent, true)}"
                    : $"Healing : {RankFormula(spec.HealBase, spec.HealAttackCoefficient, spec.HealMagicCoefficient, spec.HealPercent, false)}");
            if (HasValues(spec.ShieldBase) || HasValues(spec.ShieldMaxHealthCoefficients) ||
                spec.ShieldMagicCoefficient != 0f || spec.ShieldMaxHealthCoefficient != 0f)
            {
                var healthCoefficient = spec.ShieldMaxHealthCoefficient +
                                        SkillSpec.StarValue(spec.ShieldMaxHealthCoefficients, star);
                builder.AppendLine(korean
                    ? $"보호막 : {RankFormula(spec.ShieldBase, 0f, spec.ShieldMagicCoefficient, healthCoefficient, true, true)}"
                    : $"Shield : {RankFormula(spec.ShieldBase, 0f, spec.ShieldMagicCoefficient, healthCoefficient, false, true)}");
            }
            builder.AppendLine(korean
                ? $"대상/범위 : {spec.AuthoredTarget} / {spec.AuthoredRange}"
                : $"Target/Range : {spec.AuthoredTarget} / {spec.AuthoredRange}");
            builder.AppendLine(korean
                ? $"마나 : {manaThreshold:0.#}   시전 : {spec.Windup:0.##}초   쿨다운 : 없음"
                : $"Mana : {manaThreshold:0.#}   Cast : {spec.Windup:0.##}s   Cooldown : None");
            if (!string.IsNullOrWhiteSpace(spec.SpecialRules) && spec.SpecialRules != "-")
                builder.Append(korean ? $"기타 : {spec.SpecialRules}" : $"Other : {spec.SpecialRules}");
            return builder.ToString().TrimEnd();
        }

        private static void AppendSentence(StringBuilder builder, string sentence)
        {
            if (builder.Length > 0) builder.Append(' ');
            builder.Append(sentence);
        }

        private static string KoreanSkillOpening(string unitId, SkillSpec spec)
        {
            if (string.Equals(unitId, "char_001", StringComparison.OrdinalIgnoreCase))
                return "현재 공격 대상을 베어";
            return spec.Delivery switch
            {
                SkillDelivery.Line => $"{spec.AuthoredTarget} 방향의 {spec.AuthoredRange}에 있는 적들에게",
                SkillDelivery.Area => $"{spec.AuthoredRange}의 적들에게",
                SkillDelivery.Projectile => $"{spec.AuthoredTarget}에게 투사체를 날려",
                SkillDelivery.Charge => $"{spec.AuthoredTarget}에게 돌진해",
                _ => $"{spec.AuthoredTarget}에게"
            };
        }

        private static string EnglishSkillOpening(SkillSpec spec) => spec.Delivery switch
        {
            SkillDelivery.Line => $"Enemies in {spec.AuthoredRange}",
            SkillDelivery.Area => $"Enemies in {spec.AuthoredRange}",
            _ => spec.AuthoredTarget
        };

        private static string HealingTarget(SkillSpec spec) =>
            spec.Target == SkillTargetMode.Self || (spec.SpecialRules?.Contains("자신") ?? false)
                ? "자신이"
                : spec.Target == SkillTargetMode.LowestAlly ? "체력이 가장 낮은 아군이" : "대상이";

        private static string ShieldTarget(SkillSpec spec) =>
            spec.Target == SkillTargetMode.Self || (spec.SpecialRules?.Contains("자신") ?? false)
                ? "자신에게"
                : spec.Target == SkillTargetMode.LowestAlly ? "체력이 가장 낮은 아군에게" : "대상에게";

        private static string EnglishHealingTarget(SkillSpec spec) =>
            spec.Target == SkillTargetMode.Self ? "self" : "the target";

        private static string EnglishShieldTarget(SkillSpec spec) =>
            spec.Target == SkillTargetMode.Self ? "self" : "the target";

        private static string RankFormula(float[] values, float attackCoefficient, float magicCoefficient,
            float maxHealthCoefficient, bool korean, bool shield = false)
        {
            var builder = new StringBuilder();
            if (values != null && values.Length > 0)
            {
                for (var i = 0; i < values.Length; i++)
                {
                    if (i > 0) builder.Append('/');
                    builder.Append(values[i].ToString("0.#"));
                }
            }
            else builder.Append('0');
            var coefficients = new List<string>(3);
            if (attackCoefficient != 0f)
                coefficients.Add(korean ? $"물공 {attackCoefficient * 100f:0.#}%" : $"ATK {attackCoefficient * 100f:0.#}%");
            if (magicCoefficient != 0f)
                coefficients.Add(korean ? $"마공 {magicCoefficient * 100f:0.#}%" : $"MAG {magicCoefficient * 100f:0.#}%");
            if (maxHealthCoefficient != 0f)
                coefficients.Add(korean ? $"최대 체력 {maxHealthCoefficient * 100f:0.#}%" : $"Max HP {maxHealthCoefficient * 100f:0.#}%");
            if (coefficients.Count > 0) builder.Append("(+").Append(string.Join(" + ", coefficients)).Append(')');
            return builder.ToString();
        }

        private static bool HasValues(float[] values)
        {
            if (values == null) return false;
            foreach (var value in values) if (Mathf.Abs(value) > .0001f) return true;
            return false;
        }

        private static string Formula(float baseValue, float attackCoefficient, float magicCoefficient, float total,
            bool korean, float maxHealthCoefficient = 0f)
        {
            var builder = new StringBuilder();
            builder.Append(baseValue.ToString("0.#"));
            if (attackCoefficient != 0f) builder.Append(korean ? $" + 물공 {attackCoefficient * 100f:0.#}%" : $" + ATK {attackCoefficient * 100f:0.#}%");
            if (magicCoefficient != 0f) builder.Append(korean ? $" + 마공 {magicCoefficient * 100f:0.#}%" : $" + MAG {magicCoefficient * 100f:0.#}%");
            if (maxHealthCoefficient != 0f) builder.Append(korean ? $" + 최대 체력 {maxHealthCoefficient * 100f:0.#}%" : $" + Max HP {maxHealthCoefficient * 100f:0.#}%");
            builder.Append(korean ? $" = 현재 {total:0.#}" : $" = current {total:0.#}");
            return builder.ToString();
        }

        private static string ShieldFormula(float baseValue, float magicCoefficient, float maxHealthCoefficient,
            float total, bool korean) => Formula(baseValue, 0f, magicCoefficient, total, korean, maxHealthCoefficient);

        private static string DeliveryName(SkillDelivery delivery, bool korean)
        {
            if (!korean) return delivery.ToString();
            return delivery switch
            {
                SkillDelivery.Direct => "직접",
                SkillDelivery.Projectile => "투사체",
                SkillDelivery.Charge => "돌진",
                SkillDelivery.Line => "직선",
                _ => "범위"
            };
        }

        private static string DamageTypeName(DamageType type, bool korean)
        {
            if (!korean) return type.ToString();
            return type switch
            {
                DamageType.Physical => "물리",
                DamageType.Magic => "마법",
                _ => "고정"
            };
        }
        private static float[] A(float one, float two, float three) => new[] { one, two, three };
        private static Dictionary<string, SkillSpec> Build()
        {
            var d = new Dictionary<string, SkillSpec>(StringComparer.OrdinalIgnoreCase);
            d["char_001"] = new SkillSpec
            {
                UnitId = "char_001", KoreanName = "잿불 베기", EnglishName = "Skill 001",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(320f, 480f, 900f), AttackCoefficient = 1.1f, MagicCoefficient = 0.2f,
                HealBase = A(180f, 300f, 540f), HealAttackCoefficient = 0.5f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "즉시",
                AuthoredDamage = "320/480/900", AuthoredHealing = "180/300/540 + 물공 50%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "물리 피해 후 자신을 회복. 회복은 최대 체력을 초과하지 않음."
            };
            d["char_002"] = new SkillSpec
            {
                UnitId = "char_002", KoreanName = "고대 맹타", EnglishName = "Skill 002",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.35f,
                BaseDamage = A(360f, 540f, 960f), AttackCoefficient = 1.4f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "직선 2칸", AuthoredTiming = "0.35초 시전",
                AuthoredDamage = "360/540/960", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "시전자에서 대상 방향으로 2칸을 관통. 경로 내 각 적은 1회만 피격."
            };
            d["char_003"] = new SkillSpec
            {
                UnitId = "char_003", KoreanName = "피의 난도질", EnglishName = "Skill 003",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(65f, 100f, 170f), AttackCoefficient = 0.25f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Bleed, EffectValue = 1f, EffectDuration = 4f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "0.8초 동안 4회",
                AuthoredDamage = "매 타격 65/100/170", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "처치 시 은신 1.5초", AuthoredMovement = "-", SpecialRules = "4회 공격. 출혈은 1초마다 20/30/50(+물공 10%) 물리 피해. 동일 시전자 출혈은 갱신만 함. 스킬 또는 출혈로 처치 시 은신."
            };
            d["char_004"] = new SkillSpec
            {
                UnitId = "char_004", KoreanName = "돌눈 사냥", EnglishName = "Skill 004",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(180f, 270f, 480f), AttackCoefficient = 1f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "즉시",
                AuthoredDamage = "180/270/480", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "처치 관여 시 런 동안 물공 +1. 누적 상한 +30. 소환물 처치는 제외. 런 종료 시 초기화."
            };
            d["char_005"] = new SkillSpec
            {
                UnitId = "char_005", KoreanName = "새싹의 수호", EnglishName = "Skill 005",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(240f, 360f, 630f), AttackCoefficient = 0f, MagicCoefficient = 1f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 5f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "대상 단일 + 자신 중심 2칸 아군", AuthoredTiming = "즉시",
                AuthoredDamage = "240/360/630", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "자신 포함 2칸 이내 아군 물방 +15/25/45. 동일 스킬 재사용 시 중첩 없이 지속시간 갱신."
            };
            d["char_006"] = new SkillSpec
            {
                UnitId = "char_006", KoreanName = "말랑 반격", EnglishName = "Skill 006",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 0.4f,
                BaseDamage = A(190f, 285f, 500f), AttackCoefficient = 0.9f, MagicCoefficient = 0f,
                HealBase = A(230f, 360f, 640f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0.4f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "자신", AuthoredRange = "자신 중심 1칸", AuthoredTiming = "0.4초 웅크림 후",
                AuthoredDamage = "190/285/500", AuthoredHealing = "230/360/640 + 마공 40%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "회복 후 범위 피해."
            };
            d["char_007"] = new SkillSpec
            {
                UnitId = "char_007", KoreanName = "잔불 방벽", EnglishName = "Skill 007",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 4f,
                BaseDamage = A(300f, 450f, 800f), AttackCoefficient = 0f, MagicCoefficient = 1.4f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(250f, 400f, 700f), ShieldMagicCoefficient = 1.5f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 4f,
                AuthoredTarget = "자신", AuthoredRange = "자신 중심 2칸", AuthoredTiming = "방어막 4초 후 판정",
                AuthoredDamage = "300/450/800", AuthoredHealing = "-", AuthoredShield = "250/400/700 + 마공 150%",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "4초 종료 시 방어막이 1 이상 남아 있을 때만 폭발. 조기 파괴 시 폭발 없음."
            };
            d["char_008"] = new SkillSpec
            {
                UnitId = "char_008", KoreanName = "창백한 연소", EnglishName = "Skill 008",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(110f, 165f, 290f), AttackCoefficient = 0f, MagicCoefficient = 0.8f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Burn, EffectValue = 1f, EffectDuration = 6f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "즉시 + 6초 지속",
                AuthoredDamage = "초기 110/165/290", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "지속 피해는 매 틱 18/27/48(+마공 8%). 틱이 발생할 때마다 이후 틱 피해 +8%, 최대 +80%. 재사용 시 지속시간과 증가 단계 초기화."
            };
            d["char_009"] = new SkillSpec
            {
                UnitId = "char_009", KoreanName = "잔여 저주", EnglishName = "Skill 009",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(300f, 450f, 800f), AttackCoefficient = 0f, MagicCoefficient = 1.3f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 → 연쇄", AuthoredTiming = "즉시",
                AuthoredDamage = "300/450/800", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "대상 체력을 초과한 피해량을 가장 가까운 적에게 그대로 이전. 최대 3회 추가 이전. 이전 피해는 새로 계수 계산하지 않음."
            };
            d["char_010"] = new SkillSpec
            {
                UnitId = "char_010", KoreanName = "마력 방울", EnglishName = "Skill 010",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(155f, 235f, 410f), AttackCoefficient = 0f, MagicCoefficient = 0.9f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(165f, 250f, 440f), ShieldMagicCoefficient = 0.8f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 5f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "즉시",
                AuthoredDamage = "155/235/410", AuthoredHealing = "-", AuthoredShield = "165/250/440 + 마공 80%",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "피해와 동시에 자신에게 방어막."
            };
            d["char_011"] = new SkillSpec
            {
                UnitId = "char_011", KoreanName = "깃바람 축복", EnglishName = "Skill 011",
                Target = SkillTargetMode.DenseAllies, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(0f, 0f, 0f), AttackCoefficient = 0f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 3f,
                AuthoredTarget = "자신 중심 아군", AuthoredRange = "2칸", AuthoredTiming = "즉시",
                AuthoredDamage = "-", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "자신 포함 아군 공격속도 +15/22/35%, 물공/마공 +10/18/30. 같은 스킬은 중첩 없이 갱신."
            };
            d["char_012"] = new SkillSpec
            {
                UnitId = "char_012", KoreanName = "황혼 관통", EnglishName = "Skill 012",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.25f,
                BaseDamage = A(330f, 495f, 850f), AttackCoefficient = 1.2f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "시전자-대상 직선 경로", AuthoredTiming = "0.25초",
                AuthoredDamage = "330/495/850", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "대상 뒤 첫 빈 칸으로 이동", SpecialRules = "경로의 적 모두 1회 피격. 대상 뒤 1칸이 비었으면 그 칸, 아니면 같은 방향의 첫 빈 칸(최대 2칸)으로 이동. 없으면 현재 위치 유지."
            };
            d["char_013"] = new SkillSpec
            {
                UnitId = "char_013", KoreanName = "젤리 철벽", EnglishName = "Skill 013",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(290f, 435f, 750f), AttackCoefficient = 1.3f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 3f,
                AuthoredTarget = "자신 + 현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "방어 강화 후 즉시 공격",
                AuthoredDamage = "290/435/750", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "자신 물방/마방 +25/40/70 후 공격."
            };
            d["char_014"] = new SkillSpec
            {
                UnitId = "char_014", KoreanName = "검은꼬리 습격", EnglishName = "Skill 014",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Charge, Windup = 0f,
                BaseDamage = A(240f, 360f, 620f), AttackCoefficient = 1.4f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "2칸 이내 체력 비율 최저 적", AuthoredRange = "단일 대상", AuthoredTiming = "즉시",
                AuthoredDamage = "240/360/620", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "대상 인접 빈 칸으로 돌진", SpecialRules = "2칸 내 대상이 없으면 현재 공격 대상 사용. 인접 빈 칸 중 현재 위치에서 가장 가까운 칸 우선."
            };
            d["char_015"] = new SkillSpec
            {
                UnitId = "char_015", KoreanName = "달빛 관통화살", EnglishName = "Skill 015",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.5f,
                BaseDamage = A(500f, 750f, 1280f), AttackCoefficient = 0.2f, MagicCoefficient = 1.8f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "전장 끝까지 직선", AuthoredTiming = "0.5초 조준",
                AuthoredDamage = "500/750/1280", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "직선 경로 모든 적에게 동일 피해, 관통 감쇠 없음."
            };
            d["char_016"] = new SkillSpec
            {
                UnitId = "char_016", KoreanName = "꿀방패 밀치기", EnglishName = "Skill 016",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(230f, 345f, 590f), AttackCoefficient = 1f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(260f, 390f, 670f), ShieldMagicCoefficient = 0.8f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Stun, EffectValue = 0.25f, EffectDuration = 5f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "즉시",
                AuthoredDamage = "230/345/590", AuthoredHealing = "-", AuthoredShield = "260/390/670 + 마공 80%",
                AuthoredControl = "밀치기 실패 시 1초 기절", AuthoredMovement = "대상을 시전자 반대 방향 1칸 밀침", SpecialRules = "보드 밖/점유 칸으로 밀 수 없으면 이동 대신 1초 기절."
            };
            d["char_017"] = new SkillSpec
            {
                UnitId = "char_017", KoreanName = "추락 돌진", EnglishName = "Skill 017",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Charge, Windup = 0.35f,
                BaseDamage = A(300f, 450f, 760f), AttackCoefficient = 1.2f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 4f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "최대 3칸 돌진 경로", AuthoredTiming = "0.35초",
                AuthoredDamage = "300/450/760", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "대상 방향 최대 3칸 돌진", SpecialRules = "경로 적 모두 1회 피격. 시전 후 받는 최종 피해 25/30/40% 감소."
            };
            d["char_018"] = new SkillSpec
            {
                UnitId = "char_018", KoreanName = "늪뿌리 박동", EnglishName = "Skill 018",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(130f, 200f, 340f), AttackCoefficient = 0f, MagicCoefficient = 0.7f,
                HealBase = A(45f, 70f, 120f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0.15f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "자신", AuthoredRange = "주변 1칸", AuthoredTiming = "즉시",
                AuthoredDamage = "130/200/340", AuthoredHealing = "적중 적 1명당 45/70/120 + 마공 15%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "회복 계산 대상 최대 4명."
            };
            d["char_019"] = new SkillSpec
            {
                UnitId = "char_019", KoreanName = "잎불 씨앗", EnglishName = "Skill 019",
                Target = SkillTargetMode.DenseEnemies, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(430f, 645f, 1080f), AttackCoefficient = 0f, MagicCoefficient = 1.5f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Burn, EffectValue = 1f, EffectDuration = 4f,
                AuthoredTarget = "적이 가장 많이 모인 칸(동률이면 현재 대상)", AuthoredRange = "대상 중심 1칸", AuthoredTiming = "1.25초 지연",
                AuthoredDamage = "430/645/1080", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "화상: 1초마다 45/70/120(+마공 15%) 마법 피해. 동일 시전자 화상은 갱신만."
            };
            d["char_020"] = new SkillSpec
            {
                UnitId = "char_020", KoreanName = "혼령 점액", EnglishName = "Skill 020",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(70f, 105f, 180f), AttackCoefficient = 0f, MagicCoefficient = 0.3f,
                HealBase = A(35f, 55f, 90f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0.15f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 6f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상 + 아군 1명", AuthoredTiming = "6초 지속, 1초 간격",
                AuthoredDamage = "틱당 70/105/180", AuthoredHealing = "틱당 35/55/90 + 마공 15%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "각 틱마다 체력 비율이 가장 낮은 생존 아군을 회복. 동일 대상 재시전 시 지속시간 갱신."
            };
            d["char_021"] = new SkillSpec
            {
                UnitId = "char_021", KoreanName = "죽은 자의 행진곡", EnglishName = "Skill 021",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(75f, 115f, 195f), AttackCoefficient = 0f, MagicCoefficient = 0.25f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 5f,
                AuthoredTarget = "자신 중심", AuthoredRange = "주변 2칸", AuthoredTiming = "3초 동안 3회 파동",
                AuthoredDamage = "파동당 75/115/195", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "자신 포함 아군 공격속도 +18/27/42%. 적에게 1초 간격 3회 마법 피해."
            };
            d["char_022"] = new SkillSpec
            {
                UnitId = "char_022", KoreanName = "백골 파쇄", EnglishName = "Skill 022",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.4f,
                BaseDamage = A(470f, 705f, 1180f), AttackCoefficient = 1.6f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.ArmorBreak, EffectValue = 0.25f, EffectDuration = 6f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "전방 2칸 부채꼴", AuthoredTiming = "0.4초",
                AuthoredDamage = "470/705/1180", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "적중 적 물방 -20/30/50. 같은 디버프는 갱신."
            };
            d["char_023"] = new SkillSpec
            {
                UnitId = "char_023", KoreanName = "밤의 잔상", EnglishName = "Skill 023",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Charge, Windup = 0f,
                BaseDamage = A(175f, 265f, 445f), AttackCoefficient = 0.7f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 4f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상", AuthoredTiming = "0.6초 동안 2회",
                AuthoredDamage = "타격당 175/265/445", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "대상 뒤 인접 빈 칸으로 순간이동", SpecialRules = "이동 가능한 빈 칸이 없으면 현 위치에서 공격. 시전 후 치명타 확률 +25/35/50%p."
            };
            d["char_024"] = new SkillSpec
            {
                UnitId = "char_024", KoreanName = "붉은 폭발화살", EnglishName = "Skill 024",
                Target = SkillTargetMode.Farthest, Delivery = SkillDelivery.Area, Windup = 0.5f,
                BaseDamage = A(500f, 750f, 1250f), AttackCoefficient = 1.7f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "가장 먼 적", AuthoredRange = "주 대상 + 주변 1칸", AuthoredTiming = "0.5초 조준",
                AuthoredDamage = "주 대상 500/750/1250", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "주변 적은 주 대상 최종 스킬 피해의 60%를 물리 피해로 받음."
            };
            d["char_025"] = new SkillSpec
            {
                UnitId = "char_025", KoreanName = "수염비 화살", EnglishName = "Skill 025",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(75f, 115f, 190f), AttackCoefficient = 0.3f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 2f,
                AuthoredTarget = "현재 대상과 가까운 적들", AuthoredRange = "다중 단일", AuthoredTiming = "2초 동안 8발",
                AuthoredDamage = "화살당 75/115/190", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "8발을 현재 대상과 가까운 적들에게 순차 분배. 한 대상 최대 4발. 적이 1명뿐이면 8발 모두 적중 가능."
            };
            d["char_026"] = new SkillSpec
            {
                UnitId = "char_026", KoreanName = "맹세의 골갑", EnglishName = "Skill 026",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(300f, 450f, 750f), AttackCoefficient = 1f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                ShieldMaxHealthCoefficients = A(.25f, .32f, .45f),
                Effect = CombatEffectType.Taunt, EffectValue = 0.25f, EffectDuration = 3f,
                AuthoredTarget = "자신", AuthoredRange = "주변 2칸", AuthoredTiming = "즉시",
                AuthoredDamage = "300/450/750", AuthoredHealing = "-", AuthoredShield = "최대 체력의 25/32/45%",
                AuthoredControl = "주변 적 3초 도발", AuthoredMovement = "-", SpecialRules = "방어막 획득 후 주변 1칸 적에게 피해. 도발은 2칸."
            };
            d["char_027"] = new SkillSpec
            {
                UnitId = "char_027", KoreanName = "돌엄니 돌진", EnglishName = "Skill 027",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0.4f,
                BaseDamage = A(430f, 645f, 1080f), AttackCoefficient = 1.4f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Stun, EffectValue = 0.25f, EffectDuration = 0f,
                EffectDurations = A(1.5f, 1.75f, 2.25f),
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "최대 3칸 돌진, 주 대상", AuthoredTiming = "0.4초",
                AuthoredDamage = "430/645/1080", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "주 대상 1.5/1.75/2.25초 기절", AuthoredMovement = "대상 방향 최대 3칸", SpecialRules = "주 대상 인접 칸까지 돌진. 도착 불가 시 가능한 가장 가까운 칸."
            };
            d["char_028"] = new SkillSpec
            {
                UnitId = "char_028", KoreanName = "A-17 마력 연사", EnglishName = "Skill 028",
                Target = SkillTargetMode.LowestHealth, Delivery = SkillDelivery.Area, Windup = 1.2f,
                BaseDamage = A(115f, 175f, 290f), AttackCoefficient = 0f, MagicCoefficient = 0.45f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 1.2f,
                AuthoredTarget = "체력 비율 낮은 적 우선", AuthoredRange = "다중 단일", AuthoredTiming = "1.2초 동안 6발",
                AuthoredDamage = "마력탄당 115/175/290", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "각 탄 발사 직전 살아 있는 적 중 체력 비율 최저를 재탐색. 처치 시 다음 탄 자동 재지정."
            };
            d["char_029"] = new SkillSpec
            {
                UnitId = "char_029", KoreanName = "돌격 저주", EnglishName = "Skill 029",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(75f, 115f, 190f), AttackCoefficient = 0f, MagicCoefficient = 0.3f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Poison, EffectValue = 1f, EffectDuration = 5f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 + 폭발 주변 1칸", AuthoredTiming = "5초 지속",
                AuthoredDamage = "지속 틱 75/115/190, 폭발 230/345/580", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "지속시간 종료 또는 대상 사망 즉시 폭발. 동일 대상 재시전 시 지속시간 갱신, 폭발은 중복 없음."
            };
            d["char_030"] = new SkillSpec
            {
                UnitId = "char_030", KoreanName = "장막 지휘", EnglishName = "Skill 030",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(500f, 750f, 1250f), AttackCoefficient = 0f, MagicCoefficient = 1.5f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 5f,
                AuthoredTarget = "자신", AuthoredRange = "주변 2칸", AuthoredTiming = "5초 장막 후 폭발",
                AuthoredDamage = "500/750/1250", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "장막 안 생존 아군 물공/마공 +20/30/45, 물방/마방 +15/25/40. 범위를 벗어나면 버프 즉시 제거. 종료 폭발."
            };
            d["char_031"] = new SkillSpec
            {
                UnitId = "char_031", KoreanName = "뿌리의 치유가", EnglishName = "Skill 031",
                Target = SkillTargetMode.LowestAlly, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(0f, 0f, 0f), AttackCoefficient = 0f, MagicCoefficient = 0f,
                HealBase = A(80f, 120f, 200f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0.3f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 4f,
                AuthoredTarget = "체력 비율 최저 아군 최대 3명", AuthoredRange = "다중 단일", AuthoredTiming = "4초 지속, 1초 간격",
                AuthoredDamage = "-", AuthoredHealing = "틱당 80/120/200 + 마공 30%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "시전 시 각 대상의 해로운 효과 1개 제거. 대상 사망 시 남은 지속 회복은 다른 아군으로 이전되지 않음."
            };
            d["char_032"] = new SkillSpec
            {
                UnitId = "char_032", KoreanName = "검은 깃발", EnglishName = "Skill 032",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(200f, 300f, 500f), AttackCoefficient = 0.8f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 5f,
                AuthoredTarget = "현재 공격 대상 위치", AuthoredRange = "대상 중심 1칸 + 전체 아군", AuthoredTiming = "즉시",
                AuthoredDamage = "200/300/500", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "전체 아군 물공/마공 +15/25/40. 동일 스킬 중첩 없음."
            };
            d["char_033"] = new SkillSpec
            {
                UnitId = "char_033", KoreanName = "태양갈기 일격", EnglishName = "Skill 033",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.6f,
                BaseDamage = A(620f, 930f, 1550f), AttackCoefficient = 1.8f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 6f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "전방 2칸 넓은 부채꼴", AuthoredTiming = "0.6초",
                AuthoredDamage = "620/930/1550", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "적중 적 1명당 물공 +6/9/14%, 최대 4중첩. 중첩 수는 시전 시 적중 수로 결정."
            };
            d["char_034"] = new SkillSpec
            {
                UnitId = "char_034", KoreanName = "망령 잔상", EnglishName = "Skill 034",
                Target = SkillTargetMode.LowestHealth, Delivery = SkillDelivery.Area, Windup = 0.25f,
                BaseDamage = A(160f, 240f, 400f), AttackCoefficient = 0.2f, MagicCoefficient = 0.55f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "체력 비율 낮은 적들", AuthoredRange = "다중 단일", AuthoredTiming = "연속 순간이동 공격",
                AuthoredDamage = "타격당 160/240/400", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "마지막 대상 인접 빈 칸으로 이동", SpecialRules = "1/2/3성에서 서로 다른 적 최대 3/4/6명을 각각 1회 공격. 대상 부족 시 추가 타격 없음."
            };
            d["char_035"] = new SkillSpec
            {
                UnitId = "char_035", KoreanName = "철궁 관통포", EnglishName = "Skill 035",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.7f,
                BaseDamage = A(680f, 1020f, 1700f), AttackCoefficient = 2f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.ArmorBreak, EffectValue = 0.25f, EffectDuration = 6f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "전장 끝까지 직선", AuthoredTiming = "0.7초 조준",
                AuthoredDamage = "680/1020/1700", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "경로 적 모두 물방 -25/40/65. 관통 감쇠 없음."
            };
            d["char_036"] = new SkillSpec
            {
                UnitId = "char_036", KoreanName = "문뿔 요새", EnglishName = "Skill 036",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(430f, 645f, 1080f), AttackCoefficient = 1.3f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(620f, 930f, 1550f), ShieldMagicCoefficient = 1.2f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Taunt, EffectValue = 0.25f, EffectDuration = 5f,
                AuthoredTarget = "자신", AuthoredRange = "도발 2칸 + 공격 1칸", AuthoredTiming = "즉시 + 0.8초 뒤 공격",
                AuthoredDamage = "430/645/1080", AuthoredHealing = "-", AuthoredShield = "620/930/1550 + 마공 120%",
                AuthoredControl = "주변 2칸 4초 도발", AuthoredMovement = "-", SpecialRules = "방어막 획득 후 0.8초 뒤 주변 1칸에 물리 피해."
            };
            d["char_037"] = new SkillSpec
            {
                UnitId = "char_037", KoreanName = "방책파괴", EnglishName = "Skill 037",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Charge, Windup = 0.5f,
                BaseDamage = A(540f, 810f, 1350f), AttackCoefficient = 1.6f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.Stun, EffectValue = 0.25f, EffectDuration = 5f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "최대 3칸 돌진 경로", AuthoredTiming = "0.5초",
                AuthoredDamage = "540/810/1350", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "적 1칸 밀침, 실패 시 1.25초 기절", AuthoredMovement = "최대 3칸 돌진", SpecialRules = "경로 적을 이동 방향으로 1칸 밀침. 이동 불가 대상은 기절. 시전 후 물방/마방 +40/60/100."
            };
            d["char_038"] = new SkillSpec
            {
                UnitId = "char_038", KoreanName = "검은 예언", EnglishName = "Skill 038",
                Target = SkillTargetMode.DenseEnemies, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(780f, 1170f, 1950f), AttackCoefficient = 0f, MagicCoefficient = 2.2f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "적 밀집도가 가장 높은 위치", AuthoredRange = "중심 2칸", AuthoredTiming = "1.5초 지연",
                AuthoredDamage = "780/1170/1950", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "밀집도는 중심 2칸 내 적 수 최대 위치. 동률이면 현재 대상 위치."
            };
            d["char_039"] = new SkillSpec
            {
                UnitId = "char_039", KoreanName = "라크리모사의 묘지", EnglishName = "Skill 039",
                Target = SkillTargetMode.DenseEnemies, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(540f, 810f, 1350f), AttackCoefficient = 0f, MagicCoefficient = 1.6f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.HealingReduction, EffectValue = 0.25f, EffectDuration = 6f,
                AuthoredTarget = "적 밀집도가 가장 높은 위치", AuthoredRange = "중심 2칸", AuthoredTiming = "즉시 + 6초 지대",
                AuthoredDamage = "초기 540/810/1350, 지대 틱 55/85/140", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "지대 내부 적 회복량 -40/55/75%. 지대 피해는 1초마다. 동일 지대 중첩 시 피해는 중첩되지 않고 지속시간만 갱신."
            };
            d["char_040"] = new SkillSpec
            {
                UnitId = "char_040", KoreanName = "대지 룬강타", EnglishName = "Skill 040",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 0.55f,
                BaseDamage = A(590f, 885f, 1480f), AttackCoefficient = 0f, MagicCoefficient = 1.7f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(120f, 180f, 300f), ShieldMagicCoefficient = 0.3f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 5f,
                AuthoredTarget = "자신", AuthoredRange = "주변 2칸", AuthoredTiming = "0.55초",
                AuthoredDamage = "590/885/1480", AuthoredHealing = "-", AuthoredShield = "적중 적 1명당 120/180/300 + 마공 30%",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "방어막 계산 대상 최대 5명."
            };
            d["char_041"] = new SkillSpec
            {
                UnitId = "char_041", KoreanName = "피의 향로", EnglishName = "Skill 041",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(290f, 435f, 730f), AttackCoefficient = 0f, MagicCoefficient = 0.9f,
                HealBase = A(340f, 510f, 850f), HealAttackCoefficient = 0f, HealMagicCoefficient = 1f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 6f,
                AuthoredTarget = "자신 중심", AuthoredRange = "주변 2칸", AuthoredTiming = "즉시",
                AuthoredDamage = "290/435/730", AuthoredHealing = "340/510/850 + 마공 100%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "시전 시 현재 체력의 10% 소모(이 피해로 사망하지 않음, 최소 HP 1). 아군 물공/마공 +20/35/55."
            };
            d["char_042"] = new SkillSpec
            {
                UnitId = "char_042", KoreanName = "가시 예언", EnglishName = "Skill 042",
                Target = SkillTargetMode.LowestAlly, Delivery = SkillDelivery.Direct, Windup = 0f,
                BaseDamage = A(80f, 120f, 200f), AttackCoefficient = 0f, MagicCoefficient = 0.3f,
                HealBase = A(100f, 150f, 250f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0.35f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 5f,
                AuthoredTarget = "체력 비율 최저 아군", AuthoredRange = "아군 1명 + 가장 가까운 적", AuthoredTiming = "5초 지속, 1초 간격",
                AuthoredDamage = "틱당 80/120/200", AuthoredHealing = "틱당 100/150/250 + 마공 35%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "회복 틱마다 표식 대상에게 가장 가까운 적을 재탐색해 가시 발사. 동일 시전자 표식은 1개만 유지."
            };
            d["char_043"] = new SkillSpec
            {
                UnitId = "char_043", KoreanName = "사냥 지휘", EnglishName = "Skill 043",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(340f, 510f, 850f), AttackCoefficient = 1.2f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.CommandMark, EffectValue = 0f, EffectDuration = 6f,
                AuthoredTarget = "현재 공격 대상", AuthoredRange = "단일 대상 + 전체 아군", AuthoredTiming = "즉시",
                AuthoredDamage = "340/510/850", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "대상에 지휘 표식. 모든 아군은 표식 대상이 사거리 내이면 우선 타겟. 표식 동안 모든 아군 이동속도 +25%, 공격속도 +15/22/35%."
            };
            d["char_044"] = new SkillSpec
            {
                UnitId = "char_044", KoreanName = "붉은군주의 처형", EnglishName = "Skill 044",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.7f,
                BaseDamage = A(880f, 1320f, 2200f), AttackCoefficient = 2.2f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "전방 2칸 넓은 부채꼴", AuthoredTiming = "0.7초",
                AuthoredDamage = "880/1320/2200", AuthoredHealing = "처치 시 최대 체력 25/35/50%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "대상별 잃은 체력 비율에 따라 피해 최대 +60%. 잃은 체력 70%에서 최대 보너스 도달. 1회 시전 중 1명 이상 처치하면 회복은 1회만."
            };
            d["char_045"] = new SkillSpec
            {
                UnitId = "char_045", KoreanName = "황혼선 저격", EnglishName = "Skill 045",
                Target = SkillTargetMode.Farthest, Delivery = SkillDelivery.Line, Windup = 0.9f,
                BaseDamage = A(930f, 1395f, 2350f), AttackCoefficient = 3f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "가장 먼 적", AuthoredRange = "대상까지 직선 관통", AuthoredTiming = "0.9초 조준",
                AuthoredDamage = "930/1395/2350", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "시전자와 주 대상 사이 거리 1칸 초과분마다 피해 +12%, 최대 +60%. 경로 모든 적에게 동일 거리 보정값 적용."
            };
            d["char_046"] = new SkillSpec
            {
                UnitId = "char_046", KoreanName = "만피갑 수호진", EnglishName = "Skill 046",
                Target = SkillTargetMode.Self, Delivery = SkillDelivery.Area, Windup = 0f,
                BaseDamage = A(0f, 0f, 0f), AttackCoefficient = 0f, MagicCoefficient = 0f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(900f, 1350f, 2250f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0.25f,
                Effect = CombatEffectType.Taunt, EffectValue = 0.25f, EffectDuration = 6f,
                AuthoredTarget = "자신", AuthoredRange = "도발 3칸, 보호 2칸", AuthoredTiming = "즉시",
                AuthoredDamage = "-", AuthoredHealing = "-", AuthoredShield = "900/1350/2250 + 최대 체력 25%",
                AuthoredControl = "주변 3칸 4초 도발", AuthoredMovement = "-", SpecialRules = "6초간 2칸 내 아군이 받을 최종 피해의 40/50/65%를 아이기라가 대신 받음. 이전된 피해 포함 자신이 받는 최종 피해 35/45/60% 감소. 재귀적 피해 이전 금지."
            };
            d["char_047"] = new SkillSpec
            {
                UnitId = "char_047", KoreanName = "공허낙하", EnglishName = "Skill 047",
                Target = SkillTargetMode.DenseEnemies, Delivery = SkillDelivery.Charge, Windup = 0.6f,
                BaseDamage = A(820f, 1230f, 2050f), AttackCoefficient = 0f, MagicCoefficient = 2f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(150f, 225f, 375f), ShieldMagicCoefficient = 0.5f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 6f,
                AuthoredTarget = "적 밀집도가 가장 높은 위치", AuthoredRange = "중심 2칸", AuthoredTiming = "0.6초 도약",
                AuthoredDamage = "820/1230/2050", AuthoredHealing = "-", AuthoredShield = "적중 적 1명당 150/225/375 + 마공 50%",
                AuthoredControl = "중심 방향으로 1칸 끌어당김", AuthoredMovement = "대상 위치 인접 빈 칸으로 도약", SpecialRules = "2칸 내 적을 중심 방향으로 1칸 이동. 이동 불가면 제자리. 방어막 계산 최대 5명."
            };
            d["char_048"] = new SkillSpec
            {
                UnitId = "char_048", KoreanName = "검은 태양", EnglishName = "Skill 048",
                Target = SkillTargetMode.DenseEnemies, Delivery = SkillDelivery.Area, Windup = 1.0f,
                BaseDamage = A(980f, 1470f, 2450f), AttackCoefficient = 0f, MagicCoefficient = 2.5f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = null, EffectValue = 0f, EffectDuration = 0f,
                AuthoredTarget = "적 밀집도가 가장 높은 위치", AuthoredRange = "중심 2칸", AuthoredTiming = "1.0초 시전",
                AuthoredDamage = "980/1470/2450", AuthoredHealing = "-", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "적중 적 1명당 마공 +12/18/30, 최대 5명분. 전투 종료 시 초기화. Demon Lord Lineage 자기강화와 별도 합산."
            };
            d["char_049"] = new SkillSpec
            {
                UnitId = "char_049", KoreanName = "고룡의 숨결", EnglishName = "Skill 049",
                Target = SkillTargetMode.Current, Delivery = SkillDelivery.Line, Windup = 0.75f,
                BaseDamage = A(880f, 1320f, 2200f), AttackCoefficient = 0f, MagicCoefficient = 2.2f,
                HealBase = A(0f, 0f, 0f), HealAttackCoefficient = 0f, HealMagicCoefficient = 0f,
                ShieldBase = A(680f, 1020f, 1700f), ShieldMagicCoefficient = 1.6f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.MagicBreak, EffectValue = 0.25f, EffectDuration = 6f,
                AuthoredTarget = "현재 공격 대상 방향", AuthoredRange = "전방 3칸 넓은 부채꼴", AuthoredTiming = "0.75초",
                AuthoredDamage = "880/1320/2200", AuthoredHealing = "-", AuthoredShield = "680/1020/1700 + 마공 160%",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "시전 즉시 방어막 획득 후 숨결. 적중 적 마방 -30/45/70."
            };
            d["char_050"] = new SkillSpec
            {
                UnitId = "char_050", KoreanName = "식월의 맹세", EnglishName = "Skill 050",
                Target = SkillTargetMode.AllUnits, Delivery = SkillDelivery.Area, Windup = 1.0f,
                BaseDamage = A(480f, 720f, 1200f), AttackCoefficient = 0f, MagicCoefficient = 1.2f,
                HealBase = A(480f, 720f, 1200f), HealAttackCoefficient = 0f, HealMagicCoefficient = 1.2f,
                ShieldBase = A(0f, 0f, 0f), ShieldMagicCoefficient = 0f, ShieldMaxHealthCoefficient = 0f,
                Effect = CombatEffectType.AttackDown, EffectValue = 0.25f, EffectDuration = 6f,
                AuthoredTarget = "전장 전체", AuthoredRange = "전체 아군/전체 적", AuthoredTiming = "1.0초 시전",
                AuthoredDamage = "480/720/1200", AuthoredHealing = "480/720/1200 + 마공 120%", AuthoredShield = "-",
                AuthoredControl = "-", AuthoredMovement = "-", SpecialRules = "모든 아군 해로운 효과 1/1/2개 제거. 모든 적 물공/마공 -20/30/50%. 디버프 중첩 없이 갱신."
            };
            return d;
        }
    }
}
