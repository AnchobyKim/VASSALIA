using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using Vassalia.Content;
using Vassalia.Run;

namespace Vassalia.Localization
{
    public static class DemoLocalization
    {
        private const string PreferenceKey = "settings.locale";
        private static readonly IReadOnlyDictionary<string, string> KoreanFallback = BuildKoreanFallback();
        private static readonly IReadOnlyDictionary<string, string> EnglishFallback = BuildEnglishFallback();

        public static event Action LocaleChanged;

        public static string CurrentCode => LocalizationSettings.SelectedLocale?.Identifier.Code ?? "en";

        public static void Initialize()
        {
            LocalizationSettings.InitializationOperation.WaitForCompletion();
            var requested = PlayerPrefs.GetString(PreferenceKey,
                Application.systemLanguage == SystemLanguage.Korean ? "ko" : "en");
            SetLocale(requested);
        }

        public static void SetLocale(string code)
        {
            LocalizationSettings.InitializationOperation.WaitForCompletion();
            var locale = LocalizationSettings.AvailableLocales.Locales
                .FirstOrDefault(candidate => string.Equals(candidate.Identifier.Code, code, StringComparison.OrdinalIgnoreCase))
                ?? LocalizationSettings.AvailableLocales.Locales.FirstOrDefault(candidate => candidate.Identifier.Code == "en");
            if (locale == null)
            {
                return;
            }

            LocalizationSettings.SelectedLocale = locale;
            PlayerPrefs.SetString(PreferenceKey, locale.Identifier.Code);
            PlayerPrefs.Save();
            LocaleChanged?.Invoke();
        }

        public static string Get(string table, string key, params object[] arguments)
        {
            var fallback = CurrentCode.StartsWith("ko", StringComparison.OrdinalIgnoreCase) ? KoreanFallback : EnglishFallback;
            if (fallback.TryGetValue($"{table}.{key}", out var text))
            {
                return arguments == null || arguments.Length == 0 ? text : string.Format(text, arguments);
            }
            if (LocalizationSettings.ProjectLocale == null)
            {
                return key;
            }

            var localized = LocalizationSettings.StringDatabase.GetLocalizedString(table, key, arguments: arguments);
            return string.IsNullOrEmpty(localized) ? key : localized;
        }

        public static string UnitName(string unitId) => Get("Units", $"unit.{unitId}.name");
        public static string RelicName(string relicId)
        {
            if (TalismanRelicCatalog.TryGet(relicId, out var talisman))
                return CurrentCode.StartsWith("ko") ? talisman.KoreanName : talisman.EnglishName;
            if (EquipmentNames.TryGetValue(relicId, out var names)) return CurrentCode.StartsWith("ko") ? names.ko : names.en;
            return Get("UI", $"ui.relic.{relicId}.name");
        }

        public static string RelicDescription(string relicId)
        {
            var korean = CurrentCode.StartsWith("ko");
            if (TalismanRelicCatalog.TryGet(relicId, out var talisman))
                return korean
                    ? $"등급: {RelicRarityText(talisman.Rarity, true)}\n효과: {talisman.KoreanEffect}"
                    : $"Rarity: {RelicRarityText(talisman.Rarity, false)}\nEffect: {talisman.EnglishEffect}";
            var relic = DemoRelicCatalog.EquipmentRelics.FirstOrDefault(value => value.Id == relicId);
            return relic != null ? BuildEquipmentDescription(relic, korean)
                : Get("UI", $"ui.relic.{relicId}.description");
        }

        private static readonly IReadOnlyDictionary<string, (string ko, string en)> EquipmentNames =
            new Dictionary<string, (string ko, string en)>
            {
                ["vitality_belt"]=("생명의 허리띠","Vitality Belt"), ["duelist_blade"]=("결투가의 검","Duelist Blade"),
                ["apprentice_orb"]=("수습 마도사의 구슬","Apprentice Orb"), ["falcon_gloves"]=("매눈 장갑","Falcon Gloves"),
                ["windup_axe"]=("질풍 태엽도끼","Gale-Wound Axe"), ["plate_vest"]=("판금 조끼","Plate Vest"),
                ["warded_cloak"]=("결계 망토","Warded Cloak"), ["ember_focus"]=("잿불 촉매","Ember Focus"),
                ["keen_lens"]=("예리한 렌즈","Keen Lens"), ["second_wind_heart"]=("재기의 심장","Second-Wind Heart"),
                ["giants_greatsword"]=("거인의 대검","Giant's Greatsword"), ["crystal_staff"]=("수정 마도봉","Crystal Staff"),
                ["overflowing_mana_stone"]=("넘치는 마나석","Overflowing Mana Stone"), ["twin_guard_emblem"]=("쌍수호 문장","Twin-Guard Emblem"),
                ["vanguard_helm"]=("선봉의 투구","Vanguard Helm"), ["twin_pole_runeblade"]=("쌍극 룬검","Twin-Pole Runeblade"),
                ["berserker_gauntlet"]=("광전사 건틀릿","Berserker Gauntlet"), ["oracles_ring"]=("예언자의 반지","Oracle's Ring"),
                ["knight_order_insignia"]=("기사단 휘장","Knight Order Insignia"), ["sages_insignia"]=("현자의 휘장","Sage's Insignia"),
                ["prism_barrier"]=("프리즘 방벽","Prism Barrier"),
                ["giants_core"]=("거인의 핵","Giant's Core"), ["mana_spring"]=("마나 샘","Mana Spring"),
                ["echoing_codex"]=("메아리 마도서","Echoing Codex"), ["executioners_cleaver"]=("집행자의 대도","Executioner's Cleaver"),
                ["bloodscript_edge"]=("혈서의 칼날","Bloodscript Edge"), ["surge_staff"]=("쇄도 지팡이","Surge Staff"),
                ["starscript_grimoire"]=("성문 마도서","Starscript Grimoire"), ["adaptive_bulwark"]=("적응형 방벽","Adaptive Bulwark"),
                ["thornplate"]=("가시 갑주","Thornplate"), ["nullwave_mantle"]=("무효파 망토","Nullwave Mantle"),
                ["plague_quiver"]=("역병 화살통","Plague Quiver"), ["sunder_scope"]=("파쇄 조준경","Sunder Scope"),
                ["wrathbound_aegis"]=("격노의 반사방패","Wrathbound Aegis"), ["blight_colossus_heart"]=("역병 거신의 심장","Blight Colossus Heart"),
                ["archmages_reliquary"]=("대마도사의 성유물","Archmage's Reliquary"), ["everhungry_blade"]=("끝없는 탐식검","Ever-Hungry Blade"),
                ["predators_hour"]=("포식자의 시간","Predator's Hour"), ["everburning_tome"]=("꺼지지 않는 마도서","Everburning Tome"),
                ["kings_guard"]=("왕의 철벽","King's Guard"), ["vanishing_fortress"]=("사라지는 요새","Vanishing Fortress"),
                ["spellbreak_bastion"]=("주문파괴 성채","Spellbreak Bastion"), ["hourglass_ward"]=("모래시계 결계","Hourglass Ward"),
                ["limitless_repeater"]=("무한 연사기","Limitless Repeater"), ["voidbrand_scepter"]=("공허낙인 홀","Voidbrand Scepter"),
                ["horizon_hunter"]=("지평선 추적자","Horizon Hunter"), ["last_judgment"]=("최후의 심판","Last Judgment")
            };

        private static string BuildEquipmentDescription(RelicDefinition relic, bool ko)
        {
            var stats = relic.EquipmentStats;
            var parts = new List<string>();
            void Add(float value, string korean, string english, bool percent = false)
            {
                if (Mathf.Abs(value) < .0001f) return;
                parts.Add($"{(ko ? korean : english)} +{(percent ? value * 100f : value):0}{(percent ? "%" : string.Empty)}");
            }
            Add(stats.Health,"체력","Health"); Add(stats.StartingMana,"시작 마나","Starting Mana");
            Add(stats.Attack,"물리 공격력","Physical Attack"); Add(stats.MagicAttack,"마법 공격력","Magic Attack");
            Add(stats.PhysicalDefense,"물리 방어력","Physical Defense"); Add(stats.MagicDefense,"마법 방어력","Magic Defense");
            Add(stats.CriticalChance,"치명타 확률","Critical Chance",true); Add(stats.AttackSpeed,"공격 속도","Attack Speed",true);
            var effect = EquipmentEffectText(relic.EquipmentEffect, ko);
            var authoredEffect = string.Join(" · ", parts) + (string.IsNullOrEmpty(effect) ? string.Empty :
                (parts.Count == 0 ? string.Empty : "\n") + effect);
            return ko
                ? $"등급: {RelicRarityText(relic.Rarity, true)}\n효과: {authoredEffect}"
                : $"Rarity: {RelicRarityText(relic.Rarity, false)}\nEffect: {authoredEffect}";
        }

        private static string RelicRarityText(RelicRarity rarity, bool ko) => ko
            ? rarity == RelicRarity.Common ? "일반" : rarity == RelicRarity.Rare ? "희귀" : "전설"
            : rarity.ToString();

        private static string EquipmentEffectText(EquipmentEffectKind effect, bool ko)
        {
            if (effect == EquipmentEffectKind.None) return ko ? "추가 효과 없음." : "No additional effect.";
            var koText = effect switch
            {
                EquipmentEffectKind.MissingHealthRegen => "장착 기물은 1초마다 잃은 체력의 3%를 회복합니다.",
                EquipmentEffectKind.BonusMaxHealth => "장착 기물의 고정 체력을 모두 더한 뒤 최대 체력이 15% 증가합니다. 이 비율 증가는 한 번만 계산됩니다.",
                EquipmentEffectKind.ManaPerSecond => "장착 기물은 1초마다 마나를 2 얻습니다.",
                EquipmentEffectKind.BasicAttackMana => "장착 기물이 기본 공격으로 얻는 마나가 5 증가합니다.",
                EquipmentEffectKind.AttackPerKill => "장착 기물이 적을 처치할 때마다 물리 공격력이 전투 종료까지 10 증가합니다.",
                EquipmentEffectKind.AbilityCanCrit => "장착 기물의 스킬 피해에 치명타가 적용될 수 있습니다.",
                EquipmentEffectKind.AttackSpeedAfterCast => "장착 기물이 스킬을 사용하면 공격 속도가 3초 동안 20% 증가합니다.",
                EquipmentEffectKind.DefenseOnBasicHit => "장착 기물이 기본 공격을 받을 때마다 물리 방어력과 마법 방어력이 전투 종료까지 각각 2 증가합니다. 장비 복사본 하나당 최대 25회 중첩됩니다.",
                EquipmentEffectKind.BasicReflectTrue => "장착 기물이 기본 공격을 받으면 공격자에게 고정 피해 50을 줍니다. 재사용 대기시간은 0.5초입니다.",
                EquipmentEffectKind.MagicDefensePulseOnSkillHit => "장착 기물이 스킬 피해를 받으면 장착 기물로부터 2칸 이내에 있는 모든 적의 마법 방어력이 3초 동안 20% 감소합니다. 이 효과는 중첩되지 않으며 다시 적용되면 지속시간이 갱신됩니다.",
                EquipmentEffectKind.HealingReductionOnDamage => "장착 기물이 기본 공격 또는 스킬로 피해를 주면 대상이 받는 치유량이 3초 동안 50% 감소합니다.",
                EquipmentEffectKind.PhysicalShredOnDamage => "장착 기물이 기본 공격 또는 스킬로 물리 피해를 주면 대상의 물리 방어력이 3초 동안 30% 감소합니다. 이 효과는 중첩되지 않으며 다시 적용되면 지속시간이 갱신됩니다.",
                EquipmentEffectKind.LegendaryBasicReflectShred => "장착 기물이 기본 공격을 받으면 공격자에게 고정 피해 100을 줍니다. 고정 피해를 반사할 때마다 공격자의 물리 방어력을 3초 동안 50% 감소시킵니다. 이 효과는 중첩되지 않으며 다시 적용되면 지속시간이 갱신됩니다. 재사용 대기시간은 0.5초입니다.",
                EquipmentEffectKind.HealingReductionAura => "장착 기물의 고정 체력을 모두 더한 뒤 최대 체력이 20% 증가합니다. 0.5초마다 장착 기물로부터 2칸 이내에 있는 모든 적이 받는 치유량을 1초 동안 50% 감소시킵니다.",
                EquipmentEffectKind.SpellPowerOnCastManaRefund => "장착 기물이 스킬을 사용할 때마다 마법 공격력이 전투 종료까지 10 증가하고, 스킬 사용 후 마나를 10 돌려받습니다.",
                EquipmentEffectKind.PermanentAttackOnKill => "장착 기물의 스킬 피해에 치명타가 적용될 수 있습니다. 장착 기물이 적을 처치할 때마다 이 장비 인스턴스의 물리 공격력이 영구적으로 1 증가합니다.",
                EquipmentEffectKind.KillFrenzy => "장착 기물이 적을 처치하면 물리 공격력 +10, 공격 속도 +25%, 이동 속도 +50%를 5초 동안 얻습니다.",
                EquipmentEffectKind.PermanentMagicOnKill => "장착 기물의 스킬 피해에 치명타가 적용될 수 있습니다. 장착 기물이 적을 처치할 때마다 이 장비 인스턴스의 마법 공격력이 영구적으로 1 증가합니다.",
                EquipmentEffectKind.BasicDamageReductionShred => "장착 기물이 받는 기본 공격 피해가 10% 감소합니다. 장착 기물을 기본 공격한 적의 물리 방어력이 3초 동안 40% 감소합니다. 방어력 감소는 중첩되지 않으며 다시 적용되면 지속시간이 갱신됩니다.",
                EquipmentEffectKind.EmergencyShieldStealth => "전투마다 장착 기물의 체력이 처음으로 최대 체력의 50% 이하가 되면 최대 체력의 25%만큼 방어막을 얻고 3초 동안 은신합니다.",
                EquipmentEffectKind.SkillDamageReductionShred => "장착 기물이 받는 스킬 피해가 5% 감소합니다. 장착 기물에게 스킬 피해를 준 적의 마법 방어력이 3초 동안 40% 감소합니다. 방어력 감소는 중첩되지 않으며 다시 적용되면 지속시간이 갱신됩니다.",
                EquipmentEffectKind.TimedShieldOnCast => "장착 기물이 스킬을 사용할 때마다 최대 체력의 10%만큼 방어막을 얻습니다. 이 방어막은 남은 양과 관계없이 생성된 지 2초 후 사라집니다.",
                EquipmentEffectKind.InfiniteAttackSpeed => "장착 기물이 기본 공격할 때마다 공격 속도가 전투 종료까지 8% 증가합니다. 중첩 상한은 없습니다.",
                EquipmentEffectKind.MagicShredOnDamage => "장착 기물이 기본 공격 또는 스킬로 마법 피해를 주면 대상의 마법 방어력이 3초 동안 50% 감소합니다. 이 효과는 중첩되지 않으며 다시 적용되면 지속시간이 갱신됩니다.",
                EquipmentEffectKind.RangeOnKill => "장착 기물이 적을 처치할 때마다 공격 사거리가 전투 종료까지 1칸 증가합니다.",
                EquipmentEffectKind.Execute => "장착 기물이 최대 체력의 10% 이하인 적에게 피해를 주면 그 적을 즉시 처형합니다.",
                _ => string.Empty
            };
            if (ko) return koText;
            return effect switch
            {
                EquipmentEffectKind.MissingHealthRegen => "Every 1 second, the equipped unit restores 3% of its missing Health.",
                EquipmentEffectKind.BonusMaxHealth => "After all flat Health bonuses are added, the equipped unit gains 15% Max Health. This percentage bonus is calculated only once.",
                EquipmentEffectKind.ManaPerSecond => "Every 1 second, the equipped unit gains 2 Mana.",
                EquipmentEffectKind.BasicAttackMana => "The equipped unit gains 5 additional Mana from each Basic Attack.",
                EquipmentEffectKind.AttackPerKill => "Whenever the equipped unit kills an enemy, it gains 10 Physical Attack for the rest of combat.",
                EquipmentEffectKind.AbilityCanCrit => "The equipped unit's Skill damage can critically strike.",
                EquipmentEffectKind.AttackSpeedAfterCast => "When the equipped unit casts a Skill, it gains 20% Attack Speed for 3 seconds.",
                EquipmentEffectKind.DefenseOnBasicHit => "Whenever the equipped unit is hit by a Basic Attack, it gains 2 Physical Defense and 2 Magic Defense for the rest of combat, stacking up to 25 times per item copy.",
                EquipmentEffectKind.BasicReflectTrue => "When the equipped unit is hit by a Basic Attack, it deals 50 True Damage to the attacker. Cooldown: 0.5 seconds.",
                EquipmentEffectKind.MagicDefensePulseOnSkillHit => "When the equipped unit takes Skill damage, all enemies within 2 tiles of it lose 20% Magic Defense for 3 seconds. This effect does not stack; applying it again refreshes its duration.",
                EquipmentEffectKind.HealingReductionOnDamage => "When the equipped unit deals damage with a Basic Attack or Skill, the target receives 50% less healing for 3 seconds.",
                EquipmentEffectKind.PhysicalShredOnDamage => "When the equipped unit deals Physical Damage with a Basic Attack or Skill, the target loses 30% Physical Defense for 3 seconds. This effect does not stack; applying it again refreshes its duration.",
                EquipmentEffectKind.LegendaryBasicReflectShred => "When the equipped unit is hit by a Basic Attack, it deals 100 True Damage to the attacker. Whenever it reflects this True Damage, the attacker's Physical Defense is reduced by 50% for 3 seconds. This effect does not stack; applying it again refreshes its duration. Cooldown: 0.5 seconds.",
                EquipmentEffectKind.HealingReductionAura => "After all flat Health bonuses are added, the equipped unit gains 20% Max Health. Every 0.5 seconds, all enemies within 2 tiles of it receive 50% less healing for 1 second.",
                EquipmentEffectKind.SpellPowerOnCastManaRefund => "Whenever the equipped unit casts a Skill, it gains 10 Magic Attack for the rest of combat and restores 10 Mana after the cast.",
                EquipmentEffectKind.PermanentAttackOnKill => "The equipped unit's Skill damage can critically strike. Whenever it kills an enemy, this item instance permanently gains 1 Physical Attack.",
                EquipmentEffectKind.KillFrenzy => "When the equipped unit kills an enemy, it gains 10 Physical Attack, 25% Attack Speed, and 50% Movement Speed for 5 seconds.",
                EquipmentEffectKind.PermanentMagicOnKill => "The equipped unit's Skill damage can critically strike. Whenever it kills an enemy, this item instance permanently gains 1 Magic Attack.",
                EquipmentEffectKind.BasicDamageReductionShred => "The equipped unit takes 10% less damage from Basic Attacks. An enemy that hits it with a Basic Attack loses 40% Physical Defense for 3 seconds. The defense reduction does not stack; applying it again refreshes its duration.",
                EquipmentEffectKind.EmergencyShieldStealth => "Once per combat, when the equipped unit's Health first falls to 50% of Max Health or lower, it gains a Shield equal to 25% of Max Health and Stealth for 3 seconds.",
                EquipmentEffectKind.SkillDamageReductionShred => "The equipped unit takes 5% less Skill damage. An enemy that deals Skill damage to it loses 40% Magic Defense for 3 seconds. The defense reduction does not stack; applying it again refreshes its duration.",
                EquipmentEffectKind.TimedShieldOnCast => "Whenever the equipped unit casts a Skill, it gains a Shield equal to 10% of Max Health. The Shield expires 2 seconds after it is created, regardless of its remaining amount.",
                EquipmentEffectKind.InfiniteAttackSpeed => "Whenever the equipped unit makes a Basic Attack, it gains 8% Attack Speed for the rest of combat. This effect has no stack limit.",
                EquipmentEffectKind.MagicShredOnDamage => "When the equipped unit deals Magic Damage with a Basic Attack or Skill, the target loses 50% Magic Defense for 3 seconds. This effect does not stack; applying it again refreshes its duration.",
                EquipmentEffectKind.RangeOnKill => "Whenever the equipped unit kills an enemy, it gains 1 Attack Range for the rest of combat.",
                EquipmentEffectKind.Execute => "When the equipped unit damages an enemy at or below 10% of Max Health, it immediately executes that enemy.",
                _ => string.Empty
            };
        }

        private static IReadOnlyDictionary<string, string> BuildKoreanFallback()
        {
            return new Dictionary<string, string>
            {
                ["UI.ui.action.buy_xp"] = "경험치 +4 (4골드)",
                ["UI.ui.map.title"] = "경로 선택",
                ["UI.ui.shop.odds"] = "레벨 {0} 코스트 확률",
                ["UI.ui.relic.inventory"] = "보유 유물 {0}개\n{1}",
                ["UI.ui.relic.combat_shop"] = "유물",
                ["UI.ui.relic.offer"] = "{0}골드  {1}\n{2}",
                ["UI.ui.action.leave"] = "떠난다",
                ["UI.ui.regroup.title"] = "재정비",
                ["UI.ui.regroup.description"] = "전열을 가다듬고 보급품을 수습합니다. 4~10골드와 아이템 제거기 2개를 획득합니다.",
                ["UI.ui.regroup.claim"] = "재정비한다",
                ["UI.ui.wanderer.title"] = "방랑자 상점",
                ["UI.ui.wanderer.relics"] = "유물",
                ["UI.ui.wanderer.units"] = "덱에 추가할 기물",
                ["UI.ui.wanderer.unit_offer"] = "{0}골드  {1}을(를) 덱에 {2}장 추가",
                ["UI.ui.wanderer.removal"] = "풀 제거권  {0}골드",
                ["UI.ui.wanderer.reroll"] = "전체 새로고침  {0}골드",
                ["UI.ui.reward.title"] = "전투 보상",
                ["UI.ui.reward.gold"] = "획득 골드: {0}",
                ["UI.ui.reward.units"] = "기물 카드 3개 중 하나를 덱에 추가하거나 건너뛸 수 있습니다.",
                ["UI.ui.reward.unit"] = "{0}을(를) 덱에 {1}장 추가",
                ["UI.ui.reward.relics"] = "유물 보상",
                ["UI.ui.reward.relic"] = "{0}\n{1}",
                ["UI.ui.event.magictroupe.title"] = "마법 공연단",
                ["UI.ui.event.magictroupe.description"] = "자신들을 마법 공연단이라고 소개한 이들이 마법을 보여주겠다고 합니다.",
                ["UI.ui.event.magictroupe.participate"] = "공연에 참여한다: 선택한 기물의 남은 복사본 절반을 삭제한다",
                ["UI.ui.event.magictroupe.leave"] = "떠난다",
                ["UI.ui.event.fountainofchange.title"] = "변화의 샘",
                ["UI.ui.event.fountainofchange.description"] = "주의! 무언가 변할지도 모릅니다. 덱에서 뽑힌 20장 가운데 한 종류를 선택합니다.",
                ["UI.ui.event.fountainofchange.drink"] = "물을 마신다: 선택한 종류를 같은 수의 무작위 기물로 변화시킨다",
                ["UI.ui.event.fountainofchange.leave"] = "떠난다",
                ["UI.ui.event.purificationaltar.title"] = "정화 제단",
                ["UI.ui.event.purificationaltar.description"] = "정화의 제단이 놓여 있습니다.",
                ["UI.ui.event.purificationaltar.donate"] = "헌금한다: 20골드를 잃고 모든 저주 기물을 삭제한다",
                ["UI.ui.event.purificationaltar.pray"] = "기도한다: 선택한 저주 기물 1장을 삭제한다",
                ["UI.ui.event.purificationaltar.leave"] = "떠난다",
                ["UI.ui.event.abandonedarmory.title"] = "버려진 무기고",
                ["UI.ui.event.abandonedarmory.description"] = "버려진 무기고를 발견했습니다.",
                ["UI.ui.event.abandonedarmory.weapon"] = "무기를 줍는다: 일반 85%·희귀 15% 장비형 유물을 획득한다",
                ["UI.ui.event.abandonedarmory.relic"] = "저주받은 장비를 찾는다: 희귀 85%·전설 15% 장비형 유물과 환영 저주 2장을 획득한다",
                ["UI.ui.event.abandonedarmory.leave"] = "떠난다",
                ["UI.ui.event.cursedstatue.title"] = "저주받은 석상",
                ["UI.ui.event.cursedstatue.description"] = "저주받은 석상이 길을 내려다보고 있습니다.",
                ["UI.ui.event.cursedstatue.pay"] = "골드를 바친다: 10골드를 잃는다",
                ["UI.ui.event.cursedstatue.leave"] = "떠난다: 무작위 저주 기물 1장을 획득한다",
                ["UI.ui.event.cursedstatue.destroy"] = "무너뜨린다: 다음 노드를 엘리트로 바꾸고 저주 2장을 획득한다",
                ["UI.ui.relic.expanded_summoning_circle.name"] = "확장 소환진", ["UI.ui.relic.expanded_summoning_circle.description"] = "최대 출전 기물 수가 1 증가합니다.",
                ["UI.ui.relic.golden_ledger.name"] = "황금 장부", ["UI.ui.relic.golden_ledger.description"] = "최대 이자가 2골드 증가합니다.",
                ["UI.ui.relic.master_coupon_book.name"] = "최상급 쿠폰북", ["UI.ui.relic.master_coupon_book.description"] = "새로고침 비용이 1 감소합니다.",
                ["UI.ui.relic.kings_conscription.name"] = "왕의 징집령", ["UI.ui.relic.kings_conscription.description"] = "장점: 모든 영입 후보 +1.\n단점: 모든 강화 후보 -1(최소 1).",
                ["UI.ui.relic.pioneers_compass.name"] = "개척자의 나침반", ["UI.ui.relic.pioneers_compass.description"] = "장점: 영입 후보 중 정확히 하나를 현재 전투 시너지와 무관한 비활성 기물로 제시합니다.\n단점: 연결된 후보 한 자리를 대체합니다.",
                ["UI.ui.relic.royal_contract.name"] = "왕실 계약서", ["UI.ui.relic.royal_contract.description"] = "장점: 모든 영입 예약 가격 -1 Gold(최소 1).\n단점: 없음.",
                ["UI.ui.relic.blacksmiths_crown.name"] = "대장장이의 왕관", ["UI.ui.relic.blacksmiths_crown.description"] = "장점: 강화 복사본 지급량이 약 1.5배 증가합니다.\n단점: 강화 후보 -1.",
                ["UI.ui.relic.obsession_hammer.name"] = "집착의 망치", ["UI.ui.relic.obsession_hammer.description"] = "장점: 직전에 강화한 기물의 다음 강화 후보 가중치가 2배가 됩니다.\n단점: 해당 기물에는 복사본 부족 보정을 대신 적용합니다.",
                ["UI.ui.relic.future_blueprint.name"] = "미래의 설계도", ["UI.ui.relic.future_blueprint.description"] = "장점: 일반 강화의 유효 레벨이 Lv+2가 됩니다.\n단점: 일반 강화의 1·2코스트 지급량 -1.",
                ["UI.ui.relic.golden_display.name"] = "황금 진열대", ["UI.ui.relic.golden_display.description"] = "장점: 일반 상점 슬롯이 5칸에서 6칸으로 증가합니다.\n단점: 리롤 비용 +1 Gold.",
                ["UI.ui.relic.lock_of_fate.name"] = "운명의 자물쇠", ["UI.ui.relic.lock_of_fate.description"] = "장점: 상점마다 첫 리롤이 무료입니다.\n단점: 상점 잠금을 사용할 수 없습니다.",
                ["UI.ui.relic.merchants_crown.name"] = "상인의 왕관", ["UI.ui.relic.merchants_crown.description"] = "장점: 상점마다 첫 기물 구매 가격 -1 Gold(최소 1, 예약 포함).\n단점: 모든 기물 판매 가격 -1 Gold(최소 0).",
                ["UI.ui.relic.royal_crest.name"] = "왕실 문장", ["UI.ui.relic.royal_crest.description"] = "장점: 선택한 Lineage 또는 Job의 시너지 카운트가 항상 +1 됩니다.\n단점: 획득 시 하나를 확정해야 합니다.",
                ["UI.ui.relic.empty_throne.name"] = "빈 왕좌", ["UI.ui.relic.empty_throne.description"] = "장점: 최대 배치 수 +1.\n단점: 모든 아군 최대 체력 -10%.",
                ["UI.ui.relic.greed_vault.name"] = "탐욕의 금고", ["UI.ui.relic.greed_vault.description"] = "장점: 획득 즉시 +15 Gold.\n단점: 일반 및 예약 기물 구매 가격 +1 Gold.",
                ["System.system.node_unreachable"] = "현재 경로에서 선택할 수 없는 노드입니다.",
                ["System.system.xp_purchase_locked"] = "1챕터 3노드부터 경험치를 구매할 수 있습니다.",
                ["System.system.reward_unavailable"] = "선택할 수 없는 보상입니다.",
                ["System.system.boss_relic_required"] = "보스 유물을 하나 선택해야 합니다.",
                ["System.system.removal_unavailable"] = "제거할 수 없는 기물입니다.",
                ["System.system.no_card_selected"] = "카드가 선택되지 않았습니다",
                ["System.system.regroup_resolved_amount"] = "{0}골드와 아이템 제거기 2개를 획득했습니다.",
                ["System.system.event_left"] = "아무 일도 일어나지 않았습니다.",
                ["System.system.event_magic_resolved"] = "선택한 기물의 복사본 절반이 사라졌습니다.",
                ["System.system.event_fountain_resolved"] = "기물 풀이 변화했습니다.",
                ["System.system.event_altar_all"] = "모든 저주 기물이 정화되었습니다.",
                ["System.system.event_altar_one"] = "선택한 저주 기물이 정화되었습니다.",
                ["System.system.event_armory_common"] = "장비형 유물을 획득했습니다.",
                ["System.system.event_armory_rare"] = "저주받은 장비형 유물과 환영 저주 2장을 획득했습니다.",
                ["System.system.event_statue_paid"] = "석상은 아무 반응도 하지 않았습니다.",
                ["System.system.event_statue_left"] = "무작위 저주 기물을 획득했습니다.",
                ["System.system.event_statue_broken"] = "다음 길이 엘리트 노드로 변했습니다.",
                ["System.system.event_statue_laughs"] = "석상에서 비웃는 소리가 난다..."
            };
        }

        private static IReadOnlyDictionary<string, string> BuildEnglishFallback()
        {
            return new Dictionary<string, string>
            {
                ["UI.ui.action.buy_xp"] = "Buy 4 XP (4 Gold)",
                ["UI.ui.map.title"] = "Choose a Route",
                ["UI.ui.shop.odds"] = "Level {0} Cost Odds",
                ["UI.ui.relic.inventory"] = "Relics: {0}\n{1}",
                ["UI.ui.relic.combat_shop"] = "Relics",
                ["UI.ui.relic.offer"] = "{0} Gold  {1}\n{2}",
                ["UI.ui.action.leave"] = "Leave",
                ["UI.ui.regroup.title"] = "Regroup",
                ["UI.ui.regroup.description"] = "Reorganize and gather supplies. Gain 4-10 Gold and two Item Removers.",
                ["UI.ui.regroup.claim"] = "Regroup",
                ["UI.ui.wanderer.title"] = "Wanderer Shop",
                ["UI.ui.wanderer.relics"] = "Relics",
                ["UI.ui.wanderer.units"] = "Units to Add to the Deck",
                ["UI.ui.wanderer.unit_offer"] = "{0} Gold  Add {2} copies of {1} to the deck",
                ["UI.ui.wanderer.removal"] = "Pool Removal  {0} Gold",
                ["UI.ui.wanderer.reroll"] = "Refresh All  {0} Gold",
                ["UI.ui.reward.title"] = "Battle Rewards",
                ["UI.ui.reward.gold"] = "Gold gained: {0}",
                ["UI.ui.reward.units"] = "Add one of three Unit Cards to the deck, or skip.",
                ["UI.ui.reward.unit"] = "Add {1} copies of {0} to the deck",
                ["UI.ui.reward.relics"] = "Relic Reward",
                ["UI.ui.reward.relic"] = "{0}\n{1}",
                ["UI.ui.event.magictroupe.title"] = "Magic Troupe", ["UI.ui.event.magictroupe.description"] = "A troupe offers to demonstrate its magic.",
                ["UI.ui.event.magictroupe.participate"] = "Join: remove half the remaining copies of the selected unit", ["UI.ui.event.magictroupe.leave"] = "Leave",
                ["UI.ui.event.fountainofchange.title"] = "Fountain of Change", ["UI.ui.event.fountainofchange.description"] = "Warning: something may change. Choose a type from 20 cards drawn from the deck.",
                ["UI.ui.event.fountainofchange.drink"] = "Drink: transform the selected type into the same number of a random unit", ["UI.ui.event.fountainofchange.leave"] = "Leave",
                ["UI.ui.event.purificationaltar.title"] = "Purification Altar", ["UI.ui.event.purificationaltar.description"] = "An altar of purification stands before you.",
                ["UI.ui.event.purificationaltar.donate"] = "Donate: lose 20 Gold and remove every Curse Unit", ["UI.ui.event.purificationaltar.pray"] = "Pray: remove one selected Curse Unit", ["UI.ui.event.purificationaltar.leave"] = "Leave",
                ["UI.ui.event.abandonedarmory.title"] = "Abandoned Armory", ["UI.ui.event.abandonedarmory.description"] = "You discover an abandoned armory.",
                ["UI.ui.event.abandonedarmory.weapon"] = "Take a weapon: gain an 85% Common / 15% Rare Equipment Relic", ["UI.ui.event.abandonedarmory.relic"] = "Search cursed gear: gain an 85% Rare / 15% Legendary Equipment Relic and two Phantom Curses", ["UI.ui.event.abandonedarmory.leave"] = "Leave",
                ["UI.ui.event.cursedstatue.title"] = "Cursed Statue", ["UI.ui.event.cursedstatue.description"] = "A cursed statue watches the road.",
                ["UI.ui.event.cursedstatue.pay"] = "Offer Gold: lose 10 Gold", ["UI.ui.event.cursedstatue.leave"] = "Leave: gain one random Curse Unit", ["UI.ui.event.cursedstatue.destroy"] = "Destroy: turn the next node into an Elite and gain two Curses",
                ["UI.ui.relic.expanded_summoning_circle.name"] = "Expanded Summoning Circle", ["UI.ui.relic.expanded_summoning_circle.description"] = "Deployment cap +1.",
                ["UI.ui.relic.golden_ledger.name"] = "Golden Ledger", ["UI.ui.relic.golden_ledger.description"] = "Maximum interest +2 Gold.",
                ["UI.ui.relic.master_coupon_book.name"] = "Master Coupon Book", ["UI.ui.relic.master_coupon_book.description"] = "Rerolls cost 1 less.",
                ["UI.ui.relic.kings_conscription.name"] = "King's Conscription", ["UI.ui.relic.kings_conscription.description"] = "Benefit: Recruitment candidates +1. Penalty: Reinforcement candidates -1 (minimum 1).",
                ["UI.ui.relic.pioneers_compass.name"] = "Pioneer's Compass", ["UI.ui.relic.pioneers_compass.description"] = "Exactly one recruitment candidate is an off-synergy inactive unit.",
                ["UI.ui.relic.royal_contract.name"] = "Royal Contract", ["UI.ui.relic.royal_contract.description"] = "Reservation price -1 Gold (minimum 1).",
                ["UI.ui.relic.blacksmiths_crown.name"] = "Blacksmith's Crown", ["UI.ui.relic.blacksmiths_crown.description"] = "Higher reinforcement amounts; one fewer candidate.",
                ["UI.ui.relic.obsession_hammer.name"] = "Obsession Hammer", ["UI.ui.relic.obsession_hammer.description"] = "The last reinforced unit has 2x candidate weight when eligible.",
                ["UI.ui.relic.future_blueprint.name"] = "Future Blueprint", ["UI.ui.relic.future_blueprint.description"] = "Normal reinforcement uses Lv+2; 1/2-cost amounts are reduced by 1.",
                ["UI.ui.relic.golden_display.name"] = "Golden Display", ["UI.ui.relic.golden_display.description"] = "Shop slots 5→6; reroll cost +1 Gold.",
                ["UI.ui.relic.lock_of_fate.name"] = "Lock of Fate", ["UI.ui.relic.lock_of_fate.description"] = "First reroll in each shop is free; shop locking is disabled.",
                ["UI.ui.relic.merchants_crown.name"] = "Merchant's Crown", ["UI.ui.relic.merchants_crown.description"] = "First unit purchase -1 Gold; all sale values -1 Gold.",
                ["UI.ui.relic.royal_crest.name"] = "Royal Crest", ["UI.ui.relic.royal_crest.description"] = "Choose a Lineage or Job to receive a permanent virtual +1 count.",
                ["UI.ui.relic.empty_throne.name"] = "Empty Throne", ["UI.ui.relic.empty_throne.description"] = "Deployment cap +1; all allied Max HP -10%.",
                ["UI.ui.relic.greed_vault.name"] = "Greed Vault", ["UI.ui.relic.greed_vault.description"] = "Gain 15 Gold; all unit prices +1 Gold.",
                ["System.system.node_unreachable"] = "That node is not reachable from the current route.",
                ["System.system.xp_purchase_locked"] = "XP purchases unlock at Chapter 1, Node 3.",
                ["System.system.reward_unavailable"] = "That reward is unavailable.",
                ["System.system.boss_relic_required"] = "Choose one Boss Relic.",
                ["System.system.removal_unavailable"] = "That unit cannot be removed.",
                ["System.system.no_card_selected"] = "No card selected.",
                ["System.system.regroup_resolved_amount"] = "You gain {0} Gold and two Item Removers.",
                ["System.system.event_left"] = "Nothing happens.",
                ["System.system.event_magic_resolved"] = "Half of the selected unit's remaining copies vanish.",
                ["System.system.event_fountain_resolved"] = "The unit pool changes.",
                ["System.system.event_altar_all"] = "Every Curse Unit is purified.",
                ["System.system.event_altar_one"] = "The selected Curse Unit is purified.",
                ["System.system.event_armory_common"] = "You gain an Equipment Relic.",
                ["System.system.event_armory_rare"] = "You gain a cursed Equipment Relic and two Phantom Curses.",
                ["System.system.event_statue_paid"] = "The statue does not react.",
                ["System.system.event_statue_left"] = "You gain a random Curse Unit.",
                ["System.system.event_statue_broken"] = "The next path becomes an Elite node.",
                ["System.system.event_statue_laughs"] = "Laughter echoes from the statue..."
            };
        }
    }
}
