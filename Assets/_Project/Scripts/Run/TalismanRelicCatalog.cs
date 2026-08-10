using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;

namespace Vassalia.Run
{
    /// <summary>Single authored source for the 100 Talisman Relics. IDs are append-only.</summary>
    public sealed class TalismanRelicContent
    {
        internal TalismanRelicContent(int number, string id, RelicRarity rarity, string koName, string enName,
            string koEffect, string enEffect)
        {
            DesignId = $"TA-{number:000}";
            RuntimeId = id; Rarity = rarity; KoreanName = koName; EnglishName = ConfirmedEnglishName(id, enName);
            KoreanEffect = koEffect; EnglishEffect = enEffect;
            Price = ConfirmedCombatPrice(number, rarity);
        }

        private static int ConfirmedCombatPrice(int number, RelicRarity rarity)
        {
            var prices = new[]
            {
                6,7,6,8,5,11,12,12,10,16,6,7,6,5,13,6,12,19,11,10,
                7,11,12,13,6,6,12,5,11,18,7,7,6,6,11,11,12,13,18,10,
                6,6,7,12,11,7,12,11,8,17,20,12,6,13,19,7,11,12,13,20,
                12,11,12,10,17,11,12,11,13,18,11,11,12,12,11,13,12,17,12,13,
                10,10,16,18,13,12,5,19,10,11,20,13,12,19,18,8,6,12,13,20
            };
            return number >= 1 && number <= prices.Length ? prices[number - 1] : 0;
        }

        private static string ConfirmedEnglishName(string id, string fallback) => id switch
        {
            "loners_badge" => "Loner's Badge", "shieldwall_blueprint" => "Shieldwall Blueprint",
            "heart_of_formation" => "Heart of the Formation", "open_lane_map" => "Open Lane Map",
            "feather_of_vengeance" => "Feather of Vengeance", "cracked_guardstone" => "Cracked Guardstone",
            "chime_of_cleansing" => "Chime of Cleansing", "black_flame_seal" => "Black Flame Seal",
            "demonic_ashtray" => "Demonic Ashtray", "slime_coin_pouch" => "Slime Coin Pouch",
            "beastkin_sachet" => "Beastkin Sachet", "worldtree_dew_vial" => "Worldtree Dew Vial",
            "minor_demon_lord_decree" => "Minor Demon Lord Decree", "guardian_crest" => "Guardian Crest",
            "gravekeepers_nail" => "Gravekeeper's Nail", _ => fallback
        };

        public string DesignId { get; }
        public string RuntimeId { get; }
        public RelicRarity Rarity { get; }
        public int Price { get; }
        public string KoreanName { get; }
        public string EnglishName { get; }
        public string KoreanEffect { get; }
        public string EnglishEffect { get; }
        public RelicDefinition Definition => new RelicDefinition(RuntimeId, Rarity,
            RelicEffectKind.AuthoredTalisman, 0, Price, RelicCategory.NonEquipment,
            designId: DesignId, effectKey: RuntimeId);
    }

    public static class TalismanRelicCatalog
    {
        private static TalismanRelicContent S(int n, string id, RelicRarity r, string kn, string en, string ke, string ee) =>
            new TalismanRelicContent(n, id, r, kn, en, ke, ee);
        private static readonly IReadOnlyList<TalismanRelicContent> entries = new[]
        {
            S(1,"dusty_piggy_bank",RelicRarity.Common,"먼지 낀 저금통","Dusty Piggy Bank","전투 준비 중 골드를 쓰지 않고 승리하면 2골드를 얻는다.","Gain 2 Gold after winning without spending Gold during preparation."),
            S(2,"bottled_change_fairy",RelicRarity.Common,"잔돈 요정의 병","Bottled Change Fairy","각 노드에서 처음으로 한 번에 3골드 이상을 구매에 쓰면 1골드를 환급받는다.","The first time each node that one purchase costs at least 3 Gold, refund 1 Gold."),
            S(3,"pawnshop_seal",RelicRarity.Common,"전당포 인장","Pawnshop Seal","각 노드에서 처음 판매한 기물의 판매 가격이 1골드 증가한다.","The first unit sold each node sells for 1 additional Gold."),
            S(4,"victory_wallet",RelicRarity.Common,"승전보 지갑","Victory Wallet","아군이 한 명도 사망하지 않고 승리하면 2골드를 얻는다.","Gain 2 Gold after winning with no allied deaths."),
            S(5,"defeat_receipt",RelicRarity.Common,"패전 영수증","Defeat Receipt","패배하면 다음 기물 구매 가격이 2골드 감소한다. 구매하거나 다음 노드로 이동하면 사라진다.","After a defeat, the next unit purchased costs 2 less Gold. This expires after that purchase or upon entering the next node."),
            S(6,"early_investment_note",RelicRarity.Rare,"조기 투자 증서","Early Investment Note","각 전투 노드의 첫 경험치 구매는 4골드를 소모하고 경험치 6을 얻는다.","The first XP purchase at each combat node costs 4 Gold and grants 6 XP."),
            S(7,"compound_calculator",RelicRarity.Rare,"복리 계산자","Compound Calculator","전투 종료 시 30골드 이상을 보유했다면 1골드를 추가로 얻는다.","If at least 30 Gold is held when combat ends, gain 1 additional Gold."),
            S(8,"bounty_register",RelicRarity.Rare,"현상금 명부","Bounty Register","전투 시작 시 무작위 적 하나를 현상금 대상으로 지정한다. 그 적을 처치하면 2골드를 얻으며, 보스라면 4골드를 얻는다.","At combat start, mark one random enemy as the bounty. Gain 2 Gold when it is killed, or 4 Gold if it is a boss."),
            S(9,"triple_ledger",RelicRarity.Rare,"삼중 장부","Triple Ledger","상점에서 구매를 세 번 완료할 때마다 2골드를 환급받는다. 노드가 바뀌어도 구매 횟수는 유지한다.","Refund 2 Gold after every third shop purchase. Purchase count persists between nodes."),
            S(10,"empty_purse_courage",RelicRarity.Legendary,"빈 주머니의 용기","Courage of an Empty Purse","전투 시작 시 보유 골드가 5 이하라면 모든 아군이 8초 동안 최대 체력의 12%만큼 방어막을 얻는다.","At combat start, if no more than 5 Gold is held, all allies gain a Shield equal to 12% of maximum Health for 8 seconds."),
            S(11,"restock_stamp",RelicRarity.Common,"재입고 도장","Restock Stamp","기물을 3개 구매하면 다음 리롤 비용이 0골드가 된다. 노드당 1회 발동한다.","After buying three units, the next reroll costs 0 Gold. Triggers once per node."),
            S(12,"regulars_pushpin",RelicRarity.Common,"단골의 압정","Regular's Pushpin","기물 상점의 상품 한 칸을 고정하여 리롤 대상에서 제외할 수 있다.","Pin one Unit Shop product so rerolls do not replace it."),
            S(13,"bundle_purchase_string",RelicRarity.Common,"묶음 구매 끈","Bundle Purchase String","한 번의 리롤 이후 기물을 3개 구매하면 세 번째 기물의 가격이 1골드 감소한다.","After one reroll, if three units are purchased, the third costs 1 less Gold."),
            S(14,"comparison_sheet",RelicRarity.Common,"가격 비교표","Comparison Sheet","기물 상점에 1~5코스트 기물이 각각 하나 이상 있다면 다음 리롤 비용이 0골드가 된다. 노드당 1회 발동한다.","If the Unit Shop contains at least one unit of every cost from 1 through 5, the next reroll costs 0 Gold. Triggers once per node."),
            S(15,"synergy_compass",RelicRarity.Rare,"시너지 나침반","Synergy Compass","노드의 첫 리롤에는 현재 활성 시너지와 Lineage 또는 Job이 같은 기물이 최소 1개 등장한다.","The first reroll of a node contains at least one unit that shares a Lineage or Job with a current Active Synergy."),
            S(16,"recruitment_poster",RelicRarity.Common,"신입 모집 포스터","Recruitment Poster","패배 후 다음 기물 상점에는 1코스트 또는 2코스트 기물이 최소 2개 등장한다.","After a defeat, the next Unit Shop contains at least two units that cost 1 or 2."),
            S(17,"appraisal_loupe",RelicRarity.Rare,"고급 감정 돋보기","Appraisal Loupe","플레이어 레벨이 7 이상이면 노드의 첫 기물 상점에 4코스트 이상 기물이 최소 1개 등장한다.","At player level 7 or higher, the first Unit Shop of a node contains at least one unit that costs 4 or more."),
            S(18,"twin_price_tag",RelicRarity.Legendary,"쌍둥이 가격표","Twin Price Tag","노드에서 처음 기물을 구매할 때 20% 확률로 기물 풀의 복사본 하나를 추가 소모하여 같은 기물 1개를 무료로 얻는다.","The first unit purchased each node has a 20% chance to consume one additional Unit Pool copy and grant one free copy of that unit."),
            S(19,"after_hours_auction_ticket",RelicRarity.Rare,"폐점 후 경매표","After-Hours Auction Ticket","기물 상점을 잠근 채 다음 노드로 이동하면 고정된 각 상품의 가격이 1골드 감소한다.","If the Unit Shop remains locked when entering the next node, every pinned product costs 1 less Gold."),
            S(20,"sellout_bell",RelicRarity.Rare,"완판 종","Sellout Bell","같은 기물 상점의 상품 5개를 모두 구매하면 즉시 무료로 리롤한다. 노드당 1회 발동한다.","After buying all five products from the same Unit Shop, reroll it immediately for free. Triggers once per node."),
            S(21,"pruning_shears",RelicRarity.Common,"가지치기 가위","Pruning Shears","각 방랑자 상점에서 처음 사용하는 풀 제거 비용이 3골드 감소한다.","The first pool removal at each Wanderer Shop costs 3 less Gold."),
            S(22,"small_copy_mold",RelicRarity.Rare,"소형 복사 주형","Small Copy Mold","1코스트 또는 2코스트 기물을 기물 풀에 추가할 때 복사본을 4개 더 추가한다.","When adding a unit that costs 1 or 2 to the Unit Pool, add four additional copies."),
            S(23,"large_copy_mold",RelicRarity.Rare,"대형 복사 주형","Large Copy Mold","4코스트 또는 5코스트 기물을 기물 풀에 추가할 때 복사본을 2개 더 추가한다.","When adding a unit that costs 4 or 5 to the Unit Pool, add two additional copies."),
            S(24,"newcomer_welcome_sign",RelicRarity.Rare,"새 얼굴 환영패","Newcomer Welcome Sign","비활성 Extra Deck 기물을 처음 활성화하면 해당 기물 1개를 얻고, 그만큼 기물 풀의 남은 복사본이 감소한다.","When an inactive Extra Deck unit is activated for the first time, gain one copy of it and reduce its remaining Unit Pool copies accordingly."),
            S(25,"lineage_registry",RelicRarity.Common,"혈통 조사서","Lineage Registry","현재 활성 Lineage와 같은 기물을 기물 풀에 추가하면 복사본을 2개 더 추가한다.","When adding a unit that matches a current Active Lineage to the Unit Pool, add two additional copies."),
            S(26,"job_union_card",RelicRarity.Common,"직업 조합 등록증","Job Union Card","현재 활성 Job과 같은 기물을 기물 풀에 추가하면 복사본을 2개 더 추가한다.","When adding a unit that matches a current Active Job to the Unit Pool, add two additional copies."),
            S(27,"constellation_certificate",RelicRarity.Rare,"별자리 인증서","Constellation Certificate","챕터마다 처음으로 3성 기물을 완성하면 5골드를 얻는다.","The first time each chapter that a 3-star unit is completed, gain 5 Gold."),
            S(28,"storage_tag",RelicRarity.Common,"보관소 꼬리표","Storage Tag","3성 완성으로 해당 기물이 비활성화되면 다음 리롤 2회의 비용이 각각 1골드 감소한다.","When completing a 3-star unit deactivates that unit type, the next two rerolls each cost 1 less Gold."),
            S(29,"selective_invitation",RelicRarity.Rare,"선택적 초대장","Selective Invitation","전투 후 기물 보상 후보 전체를 한 번 다시 추첨할 수 있다.","Redraw the complete post-combat unit reward set once."),
            S(30,"crooked_portal",RelicRarity.Legendary,"비뚤어진 차원문","Crooked Portal","무작위 비활성 Extra Deck 기물 하나를 기본 복사본 수만큼 기물 풀에 추가하고 환영 저주 기물 2개를 추가한다.","Add one random inactive Extra Deck unit to the Unit Pool with its base copy count, then add two Illusion Curse Units."),
            S(31,"frontline_banner",RelicRarity.Common,"전열 방진 깃발","Frontline Banner","대기석에서 가장 먼 플레이어 배치 구역 1행의 아군은 전투 시작 시 8초 동안 최대 체력의 10%만큼 방어막을 얻는다.","Allies in row 1 of the player deployment zone, the row farthest from the bench, gain a Shield equal to 10% of maximum Health for 8 seconds at combat start."),
            S(32,"backline_mana_lantern",RelicRarity.Common,"후열 마나 등불","Backline Mana Lantern","대기석에서 가장 가까운 플레이어 배치 구역 4행의 아군은 시작 마나가 15 증가한다.","Allies in row 4 of the player deployment zone, the row closest to the bench, gain 15 starting Mana."),
            S(33,"loners_badge",RelicRarity.Common,"외톨이 배지","Loner's Badge","전투 시작 시 인접한 아군이 없는 기물은 공격 속도가 20% 증가한다.","A unit with no adjacent ally at combat start gains 20% Attack Speed."),
            S(34,"paired_knot",RelicRarity.Common,"한 쌍의 매듭","Paired Knot","전투 시작 시 정확히 한 명의 아군과 인접한 기물은 받는 피해가 10% 감소한다.","A unit adjacent to exactly one ally at combat start takes 10% less damage."),
            S(35,"shieldwall_blueprint",RelicRarity.Rare,"방패벽 설계도","Shieldwall Blueprint","전투 시작 시 각 가로행을 빈칸으로 나누어 판정한다. 빈칸 없이 3칸 이상 연속된 구간의 모든 기물은 물리 방어력이 15 증가하며, 여러 3칸 조합에 포함되어도 기물마다 한 번만 적용된다.","At combat start, empty cells divide each horizontal row into contiguous segments. Every unit in a segment of at least three occupied cells gains 15 Physical Defense, applied once per unit even when multiple three-unit combinations overlap."),
            S(36,"arcane_chorus_score",RelicRarity.Rare,"마력 합창 악보","Arcane Chorus Score","전투 시작 시 같은 열에 3명 이상 배치된 기물은 마법 공격력이 15% 증가한다.","If at least three units occupy the same column at combat start, those units gain 15% Magic Attack."),
            S(37,"corner_scope",RelicRarity.Rare,"모서리 조준경","Corner Scope","대기석에서 가장 가까운 플레이어 배치 구역 4행의 양쪽 모서리에서 전투를 시작한 기물은 공격 사거리가 1칸 증가하고 주는 피해가 8% 증가한다.","A unit that starts combat in either corner of row 4 of the player deployment zone, the row closest to the bench, gains 1 Attack Range and deals 8% more damage."),
            S(38,"heart_of_formation",RelicRarity.Rare,"진형의 심장","Heart of the Formation","플레이어 배치 구역의 중앙 4칸에서 전투를 시작한 기물은 2초마다 마나를 4 얻는다.","A unit that starts combat in one of the four central cells of the player deployment zone gains 4 Mana every 2 seconds."),
            S(39,"wedge_formation_crest",RelicRarity.Legendary,"쐐기 진형 휘장","Wedge Formation Crest","전투 시작 시 가장 앞선 아군은 최대 체력의 20%만큼 방어막을 얻고, 바로 뒤에서 인접한 아군 최대 2명은 공격 속도가 20% 증가한다.","At combat start, the foremost ally gains a Shield equal to 20% of maximum Health, and up to two adjacent allies directly behind it gain 20% Attack Speed."),
            S(40,"open_lane_map",RelicRarity.Rare,"빈 통로 지도","Open Lane Map","전투 시작 시 같은 열에 다른 아군이 없는 기물은 이동 속도가 25%, 치명타 확률이 10% 증가한다.","A unit with no other ally in its column at combat start gains 25% Movement Speed and 10% Critical Strike Chance."),
            S(41,"first_funeral_bell",RelicRarity.Common,"첫 장례의 종","First Funeral Bell","전투에서 첫 아군이 사망하면 생존한 모든 아군이 최대 체력의 8%만큼 방어막을 얻는다.","When the first ally dies in combat, all surviving allies gain a Shield equal to 8% of maximum Health."),
            S(42,"first_victory_bell",RelicRarity.Common,"첫 승리의 종","First Victory Bell","전투에서 첫 적이 사망하면 모든 아군이 마나를 10 얻는다.","When the first enemy dies in combat, all allies gain 10 Mana."),
            S(43,"opening_drumstick",RelicRarity.Common,"개전 북채","Opening Drumstick","전투 시작 후 5초 동안 모든 아군의 공격 속도가 15% 증가한다.","All allies gain 15% Attack Speed for the first 5 seconds of combat."),
            S(44,"long_battle_hourglass",RelicRarity.Rare,"장기전 모래시계","Long-Battle Hourglass","전투 시작 15초 후부터 모든 아군이 주는 피해가 15% 증가한다.","Beginning 15 seconds after combat starts, all allies deal 15% more damage."),
            S(45,"feather_of_vengeance",RelicRarity.Rare,"복수의 깃털","Feather of Vengeance","아군이 사망하면 가장 가까운 생존 아군 1명의 물리 공격력과 마법 공격력이 6초 동안 20% 증가한다.","When an ally dies, the nearest surviving ally gains 20% Physical Attack and Magic Attack for 6 seconds."),
            S(46,"execution_drum",RelicRarity.Common,"처형 북","Execution Drum","각 아군은 전투에서 처음 적을 처치하면 마나를 20 얻는다.","Each ally gains 20 Mana after its first kill each combat."),
            S(47,"tenth_beat",RelicRarity.Rare,"열 번째 박자","Tenth Beat","아군의 기본 공격이 누적 10회 적중할 때마다 모든 아군이 마나를 3 얻는다.","Whenever allied basic attacks reach 10 cumulative hits, all allies gain 3 Mana."),
            S(48,"emergency_flare",RelicRarity.Rare,"비상 신호탄","Emergency Flare","각 아군은 처음으로 체력이 30% 이하가 되면 최대 체력의 15%만큼 방어막을 얻는다.","The first time each ally reaches 30% Health or lower, it gains a Shield equal to 15% of maximum Health."),
            S(49,"starlight_sample_board",RelicRarity.Common,"별빛 견본판","Starlight Sample Board","전투 시작 시 출전 중인 서로 다른 성급 하나당 모든 아군이 주는 피해가 4% 증가한다.","At combat start, all allies deal 4% more damage for each distinct star level among deployed units."),
            S(50,"underdog_pennant",RelicRarity.Legendary,"열세의 페넌트","Underdog Pennant","전투 시작 시 아군 출전 수가 적보다 적다면 부족한 수 하나당 모든 아군의 최대 체력이 10% 증가한다. 최대 20%까지 증가한다.","At combat start, if fewer allies than enemies are deployed, all allies gain 10% maximum Health per missing unit, up to 20%."),
            S(51,"mages_ink",RelicRarity.Legendary,"마도사의 먹물","Mage's Ink","전투에서 처음 발동한 아군 스킬을 원래 위력의 40%로 즉시 한 번 더 발동한다. 추가 발동은 이 효과를 다시 발동하지 않는다.","The first allied skill cast each combat immediately casts again at 40% of its original power. The additional cast cannot trigger this effect."),
            S(52,"surplus_mana_battery",RelicRarity.Rare,"잉여 마나 축전지","Surplus Mana Battery","스킬 사용 시 최대 마나를 초과한 마나 5당 최대 체력의 1%만큼 방어막을 얻는다. 한 번에 최대 10%까지 얻는다.","When casting a skill, gain a Shield equal to 1% of maximum Health per 5 Mana over maximum Mana, up to 10% per cast."),
            S(53,"cracked_guardstone",RelicRarity.Common,"깨진 수호석","Cracked Guardstone","각 아군은 방어막이 처음 파괴되면 마나를 15 얻는다.","Each ally gains 15 Mana the first time its Shield breaks."),
            S(54,"precision_gear",RelicRarity.Rare,"정밀한 태엽","Precision Gear","전투에서 가장 먼저 스킬을 사용하는 아군은 그 스킬의 필요 마나가 10 감소한다. 최소 필요 마나는 0이다.","The first allied unit to cast a skill each combat reduces that skill's required Mana by 10, to a minimum of 0."),
            S(55,"spellward_talisman",RelicRarity.Legendary,"주문 방지 부적","Spellward Talisman","각 아군이 처음 받는 적 스킬의 피해를 50% 감소시키고 그 스킬의 시전자에게 1초 동안 침묵을 부여한다.","The first enemy skill to damage each ally deals 50% less damage and Silences its caster for 1 second."),
            S(56,"loose_shackle",RelicRarity.Common,"늘어진 족쇄","Loose Shackle","전투에서 아군이 처음 부여하는 지속시간이 있는 약화 효과의 지속시간이 1.5초 증가한다.","The first timed Debuff applied by an ally each combat lasts 1.5 seconds longer."),
            S(57,"chime_of_cleansing",RelicRarity.Rare,"정화의 풍경","Chime of Cleansing","각 아군이 처음 받는 기절, 침묵 또는 속박의 지속시간이 50% 감소한다.","The first Stun, Silence, or Root received by each ally has 50% shorter duration."),
            S(58,"cruel_needle",RelicRarity.Rare,"잔혹한 바늘","Cruel Needle","약화 효과가 있는 적이 아군에게 받는 직접 피해가 8% 증가한다.","Enemies with a Debuff take 8% more Direct Damage from allies."),
            S(59,"healers_thread",RelicRarity.Rare,"치유사의 실타래","Healer's Thread","아군의 초과 회복량 50%를 방어막으로 전환한다. 이 효과로 얻는 방어막은 기물마다 최대 체력의 12%를 넘을 수 없다.","Convert 50% of allied overhealing into a Shield. Shield granted by this effect cannot exceed 12% of each unit's maximum Health."),
            S(60,"black_flame_seal",RelicRarity.Legendary,"검은 불꽃 인장","Black Flame Seal","아군 스킬 피해가 해당 기물 치명타 확률의 60%에 해당하는 확률로 치명타가 될 수 있다.","Allied skill damage can critically strike at 60% of that unit's Critical Strike Chance."),
            S(61,"demonic_ashtray",RelicRarity.Rare,"악마의 재받침","Demonic Ashtray","Demon 시너지의 아군 사망 시 물리 공격력 증가 효과의 최대 중첩이 2 증가한다. Demon이 기물 풀에 있을 때만 등장한다.","Increase the Demon synergy's maximum Physical Attack stacks from allied deaths by 2. Offered only while Demon exists in the Unit Pool."),
            S(62,"slime_coin_pouch",RelicRarity.Rare,"점액 동전주머니","Slime Coin Pouch","엘리트 또는 보스 전투에서 승리하면 Slime Fragment를 1개 더 얻는다. Slime이 기물 풀에 있을 때만 등장한다.","Gain 1 additional Slime Fragment after winning an Elite or Boss combat. Offered only while Slime exists in the Unit Pool."),
            S(63,"undead_shroud",RelicRarity.Rare,"망자의 수의","Undead Shroud","Undead의 흡혈로 발생한 초과 회복량을 최대 체력의 10%까지 방어막으로 전환한다. Undead가 기물 풀에 있을 때만 등장한다.","Convert overhealing caused by Undead lifesteal into a Shield, up to 10% of maximum Health. Offered only while Undead exists in the Unit Pool."),
            S(64,"gobl_stopwatch",RelicRarity.Rare,"고블의 초시계","Gobl Stopwatch","Gobl 시너지의 처치 시 물리 공격력 및 이동 속도 증가 지속시간이 2초 증가한다. Gobl이 기물 풀에 있을 때만 등장한다.","Increase the duration of the Gobl synergy's on-kill Physical Attack and Movement Speed bonus by 2 seconds. Offered only while Gobl exists in the Unit Pool."),
            S(65,"darkmoon_wax_seal",RelicRarity.Legendary,"흑월 밀랍인장","Darkmoon Wax Seal","Dark Elf 시너지가 전투 시작 시 지정하는 표식 대상이 1명 증가한다. Dark Elf가 기물 풀에 있을 때만 등장한다.","The Dark Elf synergy marks one additional target at combat start. Offered only while Dark Elf exists in the Unit Pool."),
            S(66,"beastkin_sachet",RelicRarity.Rare,"야수의 향낭","Beastkin Sachet","다른 Beastkin과 인접한 Beastkin이 받는 피해가 10% 감소한다. Beastkin이 기물 풀에 있을 때만 등장한다.","A Beastkin adjacent to another Beastkin takes 10% less damage. Offered only while Beastkin exists in the Unit Pool."),
            S(67,"broken_black_feather",RelicRarity.Rare,"부러진 검은 깃","Broken Black Feather","Fallen 시너지로 적의 체력을 감소시키면 모든 아군 Fallen이 마나를 15 얻는다. 전투당 1회 발동하며 Fallen이 기물 풀에 있을 때만 등장한다.","When the Fallen synergy reduces enemy Health, all allied Fallen gain 15 Mana. Triggers once per combat and is offered only while Fallen exists in the Unit Pool."),
            S(68,"worldtree_dew_vial",RelicRarity.Rare,"세계수의 이슬병","Worldtree Dew Vial","최대 체력일 때 발동하는 Treant 시너지의 마나 회복량이 2 증가한다. Treant가 기물 풀에 있을 때만 등장한다.","Increase Mana recovery from the Treant synergy while at maximum Health by 2. Offered only while Treant exists in the Unit Pool."),
            S(69,"ancient_gearplate",RelicRarity.Rare,"고대의 톱니판","Ancient Gearplate","각 Ancient는 전투에서 처음 스킬을 사용한 뒤 마나를 15 얻는다. Ancient가 기물 풀에 있을 때만 등장한다.","Each Ancient gains 15 Mana after its first skill cast each combat. Offered only while Ancient exists in the Unit Pool."),
            S(70,"minor_demon_lord_decree",RelicRarity.Legendary,"마왕의 작은 칙령","Minor Demon Lord Decree","아군 Demon Lord가 생존한 동안 체력 비율이 가장 낮은 아군 Demon이 받는 피해가 15% 감소한다. Demon Lord가 기물 풀에 있을 때만 등장한다.","While an allied Demon Lord lives, the allied Demon with the lowest Health percentage takes 15% less damage. Offered only while Demon Lord exists in the Unit Pool."),
            S(71,"guardian_crest",RelicRarity.Rare,"수호대의 문장","Guardian Crest","전투 시작 시 Guardian은 인접한 비Guardian 아군에게 최대 체력의 8%만큼 방어막을 부여한다. Guardian이 기물 풀에 있을 때만 등장한다.","At combat start, each Guardian grants adjacent non-Guardian allies a Shield equal to 8% of maximum Health. Offered only while Guardian exists in the Unit Pool."),
            S(72,"broken_vanguard_spear",RelicRarity.Rare,"부러진 선봉창","Broken Vanguard Spear","Vanguard의 전투 시작 방어막이 파괴되면 해당 Vanguard의 공격 속도가 전투 종료까지 20% 증가한다. Vanguard가 기물 풀에 있을 때만 등장한다.","When a Vanguard's combat-start Shield breaks, that Vanguard gains 20% Attack Speed until combat ends. Offered only while Vanguard exists in the Unit Pool."),
            S(73,"warriors_second_grip",RelicRarity.Rare,"전사의 두 번째 손잡이","Warrior's Second Grip","Warrior 시너지의 추가 기본 공격이 3회 발동할 때마다 해당 Warrior가 마나를 10 얻는다. Warrior가 기물 풀에 있을 때만 등장한다.","Whenever the Warrior synergy's additional basic attack triggers three times, that Warrior gains 10 Mana. Offered only while Warrior exists in the Unit Pool."),
            S(74,"hunters_windfeather",RelicRarity.Rare,"사냥꾼의 바람깃","Hunter's Windfeather","Hunter 시너지의 거리 비례 피해 증가가 적용되는 최대 거리가 1칸 증가한다. Hunter가 기물 풀에 있을 때만 등장한다.","Increase the maximum distance used by the Hunter synergy's distance-based damage bonus by 1 cell. Offered only while Hunter exists in the Unit Pool."),
            S(75,"assassins_black_coin",RelicRarity.Rare,"암살자의 검은 동전","Assassin's Black Coin","각 Assassin의 첫 치명타는 마나를 8 추가로 얻는다. Assassin이 기물 풀에 있을 때만 등장한다.","Each Assassin's first critical strike grants 8 additional Mana. Offered only while Assassin exists in the Unit Pool."),
            S(76,"elemental_prism",RelicRarity.Rare,"원소 프리즘","Elemental Prism","Elementalist가 첫 스킬로 얻는 방어막의 50%를 체력 비율이 가장 낮은 다른 아군에게도 부여한다. Elementalist가 기물 풀에 있을 때만 등장한다.","Also grant 50% of the Shield gained from an Elementalist's first skill to the other ally with the lowest Health percentage. Offered only while Elementalist exists in the Unit Pool."),
            S(77,"gravekeepers_nail",RelicRarity.Rare,"묘지기 못","Gravekeeper's Nail","Necromancer 효과로 부활한 기물은 5초 동안 물리 공격력과 마법 공격력이 20% 증가한다. Necromancer가 기물 풀에 있을 때만 등장한다.","A unit revived by a Necromancer effect gains 20% Physical Attack and Magic Attack for 5 seconds. Offered only while Necromancer exists in the Unit Pool."),
            S(78,"battlemage_lightning_ring",RelicRarity.Legendary,"전투마도사의 번개고리","Battle Mage's Lightning Ring","Battle Mage 시너지의 기절 지속시간이 0.25초 증가한다. Battle Mage가 기물 풀에 있을 때만 등장한다.","Increase the Battle Mage synergy's Stun duration by 0.25 seconds. Offered only while Battle Mage exists in the Unit Pool."),
            S(79,"shamans_tuning_fork",RelicRarity.Rare,"주술사의 소리굽쇠","Shaman's Tuning Fork","Shaman 시너지의 마법 공격력 증가 효과의 최대 중첩이 2 증가한다. Shaman이 기물 풀에 있을 때만 등장한다.","Increase the Shaman synergy's maximum Magic Attack stacks by 2. Offered only while Shaman exists in the Unit Pool."),
            S(80,"commanders_field_flag",RelicRarity.Rare,"지휘관의 야전기","Commander's Field Flag","Commander와 인접한 아군의 최대 체력이 8% 증가한다. 같은 기물에게 여러 번 적용되지 않으며 Commander가 기물 풀에 있을 때만 등장한다.","Allies adjacent to a Commander gain 8% maximum Health. This does not stack on the same unit and is offered only while Commander exists in the Unit Pool."),
            S(81,"forbidden_vault",RelicRarity.Rare,"금단의 금고","Forbidden Vault","획득 즉시 12골드를 얻고 환영 저주 기물 2개를 추가한다.","Immediately gain 12 Gold and add two Illusion Curse Units."),
            S(82,"attribute_primer",RelicRarity.Rare,"속성 교본","Attribute Primer","획득 즉시 경험치를 12 얻고 가중 저주 기물 1개를 추가한다.","Immediately gain 12 XP and add one Weight Curse Unit."),
            S(83,"smugglers_license",RelicRarity.Legendary,"밀수업자 허가증","Smuggler's License","모든 부적 유물의 상점 가격이 2골드 감소한다. 방랑자 상점에 진입할 때마다 무작위 저주 기물 1개를 추가한다. 가격은 0골드 미만이 되지 않는다.","All Talisman Shop prices are reduced by 2 Gold. Add one random Curse Unit whenever a Wanderer Shop is entered. Prices cannot fall below 0 Gold."),
            S(84,"cracked_oracle_mirror",RelicRarity.Legendary,"금 간 예언 거울","Cracked Oracle Mirror","다음 유물 보상의 등급이 한 단계 상승하고 무작위 저주 기물 2개를 추가한다. 전설 등급은 더 올라가지 않는다.","Increase the rarity of the next relic reward by one tier, then add two random Curse Units. Legendary cannot be upgraded further."),
            S(85,"lead_lined_glove",RelicRarity.Rare,"납을 댄 장갑","Lead-Lined Glove","각 노드에서 리롤로 처음 발동할 저주 기물 효과 하나를 무효화한다.","Negate the first Curse Unit effect that would trigger from a reroll at each node."),
            S(86,"exorcists_tongs",RelicRarity.Rare,"퇴마 집게","Exorcist's Tongs","구매 가능한 저주 기물의 가격이 1골드 증가하지만, 구매한 저주 기물은 기물 풀로 돌아가지 않고 제거된다.","Purchasable Curse Units cost 1 additional Gold, but a purchased Curse Unit is removed instead of returning to the Unit Pool."),
            S(87,"illusion_turnstile",RelicRarity.Common,"환영 개찰구","Illusion Turnstile","각 노드에서 환영 저주 기물이 처음 기물 상점에 등장하면 2골드를 얻는다.","Gain 2 Gold the first time an Illusion Curse Unit appears in the Unit Shop each node."),
            S(88,"penitents_prayer_beads",RelicRarity.Legendary,"참회의 염주","Penitent's Prayer Beads","저주 기물 효과가 누적 5회 발동할 때마다 무작위 저주 기물 복사본 1개를 제거한다. 누적 횟수는 런 동안 유지한다.","Whenever Curse Unit effects have triggered five cumulative times, remove one random Curse Unit copy. Trigger count persists throughout the run."),
            S(89,"black_blood_contract",RelicRarity.Rare,"검은 피 계약서","Black Blood Contract","보유한 저주 기물 복사본 하나당 모든 아군이 주는 피해가 2% 증가한다. 최대 16%까지 증가한다. 패배하면 무작위 저주 기물 1개를 추가한다.","All allies deal 2% more damage per owned Curse Unit copy, up to 16%. After a defeat, add one random Curse Unit."),
            S(90,"curse_dividend_note",RelicRarity.Rare,"저주 배당 증서","Curse Dividend Note","승리하면 보유한 서로 다른 저주 기물 종류 하나당 1골드를 얻는다. 최대 3골드까지 얻는다.","After a victory, gain 1 Gold per distinct owned Curse Unit type, up to 3 Gold."),
            S(91,"crossroads_compass",RelicRarity.Legendary,"갈림길 나침반","Crossroads Compass","챕터당 1회, 현재 위치에 연결된 일반 전투 노드 하나를 이벤트 또는 재정비 노드 중 하나로 변경할 수 있다.","Once per chapter, change one connected Normal Combat node into either an Event or Regroup node."),
            S(92,"red_challenge_seal",RelicRarity.Rare,"붉은 도전 인장","Red Challenge Seal","챕터당 1회, 현재 위치에 연결된 일반 전투 노드 하나를 엘리트 노드로 변경할 수 있다. 변경한 노드는 정상적인 엘리트 보상을 제공한다.","Once per chapter, change one connected Normal Combat node into an Elite node. The changed node grants normal Elite rewards."),
            S(93,"wanderers_detailed_map",RelicRarity.Rare,"방랑자의 상세 지도","Wanderer's Detailed Map","방랑자 상점의 부적 유물 상품이 1개 증가한다.","Add one Talisman product to each Wanderer Shop."),
            S(94,"collectors_showcase",RelicRarity.Legendary,"수집가의 진열장","Collector's Showcase","유물 보상의 선택지가 1개 증가한다.","Relic rewards offer one additional choice."),
            S(95,"quality_certificate",RelicRarity.Legendary,"품질 보증서","Quality Certificate","각 챕터에서 처음 등장하는 유물 보상은 최소 희귀 등급이 된다.","The first relic reward in each chapter is at least Rare."),
            S(96,"relic_salvage_hammer",RelicRarity.Common,"유물 분해 망치","Relic Salvage Hammer","유물 보상을 선택하지 않고 분해하여 챕터 1/2/3에서 각각 8/12/18골드를 얻을 수 있다.","A relic reward may be salvaged instead of selected to gain 8/12/18 Gold in Chapter 1/2/3 respectively."),
            S(97,"survivors_ribbon",RelicRarity.Common,"생존자의 리본","Survivor's Ribbon","패배 후 다음 전투의 기물 보상 선택지가 1개 증가한다.","After a defeat, the next combat's unit reward offers one additional choice."),
            S(98,"storytellers_invitation",RelicRarity.Rare,"이야기꾼의 초대장","Storyteller's Invitation","각 챕터의 첫 이벤트에 `이야기를 듣는다` 선택지가 추가된다. 선택하면 해당 이벤트의 다른 결과를 적용하지 않고 8골드를 얻는다.","Add `Listen to the story` to the first Event of each chapter. Choosing it grants 8 Gold instead of resolving any other result from that Event."),
            S(99,"pilgrims_lunchbox",RelicRarity.Rare,"순례자의 도시락","Pilgrim's Lunchbox","재정비 노드에서 `4골드 획득`, `저주 기물 복사본 1개 제거`, `다음 풀 제거 비용 0골드` 중 하나를 추가로 선택할 수 있다.","At a Regroup node, add a choice of `Gain 4 Gold`, `Remove one Curse Unit copy`, or `Next pool removal costs 0 Gold`."),
            S(100,"museum_catalogue",RelicRarity.Legendary,"박물관 목록표","Museum Catalogue","서로 다른 부적 유물을 누적 5개 획득할 때마다 다음 부적 유물 상점 상품 하나의 등급이 한 단계 상승한다. 전설 등급은 더 올라가지 않는다.","Whenever five distinct Talismans have been acquired cumulatively, increase one product's rarity in the next Talisman Shop by one tier. Legendary cannot be upgraded further.")
        };

        private static readonly IReadOnlyDictionary<string, TalismanRelicContent> byId =
            entries.ToDictionary(entry => entry.RuntimeId, StringComparer.Ordinal);

        public static IReadOnlyList<TalismanRelicContent> Entries => entries;
        public static IReadOnlyList<RelicDefinition> Definitions { get; } = entries.Select(entry => entry.Definition).ToArray();
        public static bool TryGet(string runtimeId, out TalismanRelicContent content) => byId.TryGetValue(runtimeId, out content);
    }
}
