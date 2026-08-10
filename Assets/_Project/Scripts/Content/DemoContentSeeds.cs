using System.Collections.Generic;

namespace Vassalia.Content
{
    // REQ-DEMO-034 / TASK-DEMO-034-IMPL: generated mapping of the authoritative v2 workbook.
    public static class DemoContentSeeds
    {
        public static readonly string[] StartingUnitIds =
        {
            "char_001", "char_003", "char_004", "char_005", "char_006", "char_008", "char_010", "char_011",
            "char_012", "char_013", "char_014", "char_016", "char_017", "char_018", "char_019", "char_020",
            "char_023", "char_025", "char_027", "char_031", "char_033", "char_034", "char_035", "char_036",
            "char_038", "char_040", "char_044", "char_045", "char_046", "char_050"
        };

        public static readonly string[] ExtraUnitIds =
        {
            "char_002", "char_007", "char_009", "char_015", "char_021", "char_022", "char_024", "char_026",
            "char_028", "char_029", "char_030", "char_032", "char_037", "char_039", "char_041", "char_042",
            "char_043", "char_047", "char_048", "char_049"
        };

        public static List<UnitDefinition> CreateUnits()
        {
            var seeds = new[]
            {
                new UnitSeed("char_001", 1, A("Demon"), A("Warrior"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Physical, CombatRole.Warrior, 750, 60, 10, 40, 25, 30, 30, 0.75f, 1, "잿뿔 신병 레카", "잿불 베기"),
                new UnitSeed("char_002", 1, A("Beastkin", "Ancient"), A("Warrior"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Warrior, 750, 70, 0, 50, 20, 40, 40, 0.6f, 1, "오래된 송곳니 나루", "고대 맹타"),
                new UnitSeed("char_003", 1, A("Gobl"), A("Assassin"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Physical, CombatRole.Assassin, 700, 40, 10, 50, 20, 30, 30, 0.7f, 1, "빠른칼 피피", "피의 난도질"),
                new UnitSeed("char_004", 1, A("Gobl"), A("Hunter"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Physical, CombatRole.RangedDealer, 550, 35, 0, 40, 20, 15, 15, 0.8f, 4, "돌눈 토카", "돌눈 사냥"),
                new UnitSeed("char_005", 1, A("Treant"), A("Guardian"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Magic, CombatRole.Tank, 800, 80, 20, 50, 45, 45, 45, 0.6f, 1, "이끼등 새싹병", "새싹의 수호"),
                new UnitSeed("char_006", 1, A("Slime"), A("Guardian"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Tank, 800, 90, 30, 45, 30, 45, 45, 0.6f, 1, "말랑방패 포요", "말랑 반격"),
                new UnitSeed("char_007", 1, A("Demon"), A("Vanguard", "Battle Mage"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 750, 65, 20, 60, 55, 40, 40, 0.65f, 2, "불씨뿔 베이라", "잔불 방벽"),
                new UnitSeed("char_008", 1, A("Undead"), A("Elementalist"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Mage, 500, 45, 0, 30, 65, 15, 15, 0.7f, 4, "창백한 불꽃 루메", "창백한 연소"),
                new UnitSeed("char_009", 1, A("Fallen"), A("Necromancer"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Support, 500, 60, 20, 30, 60, 15, 15, 0.7f, 4, "무덤 견습생 이렌", "잔여 저주"),
                new UnitSeed("char_010", 1, A("Slime"), A("Battle Mage"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Magic, CombatRole.Mage, 700, 40, 10, 40, 55, 30, 30, 0.75f, 2, "마력방울 미루", "마력 방울"),
                new UnitSeed("char_011", 1, A("Beastkin"), A("Shaman"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Support, 550, 55, 0, 35, 50, 20, 20, 0.7f, 4, "깃방울 치리", "깃바람 축복"),
                new UnitSeed("char_012", 2, A("Dark Elf"), A("Warrior"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Physical, CombatRole.Warrior, 800, 70, 10, 50, 25, 45, 45, 0.8f, 1, "황혼검 카이엔", "황혼 관통"),
                new UnitSeed("char_013", 2, A("Slime"), A("Warrior"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Warrior, 850, 65, 20, 45, 30, 50, 50, 0.65f, 1, "젤검 겔다", "젤리 철벽"),
                new UnitSeed("char_014", 2, A("Demon"), A("Assassin"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Physical, CombatRole.Assassin, 800, 35, 0, 55, 25, 45, 45, 0.7f, 1, "검은꼬리 닉스", "검은꼬리 습격"),
                new UnitSeed("char_015", 2, A("Dark Elf"), A("Hunter", "Elementalist"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 650, 100, 50, 30, 75, 20, 20, 0.75f, 5, "달시위 세린", "달빛 관통화살"),
                new UnitSeed("char_016", 2, A("Beastkin"), A("Guardian"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Tank, 1050, 60, 0, 35, 30, 50, 50, 0.6f, 1, "꿀방패 보룬", "꿀방패 밀치기"),
                new UnitSeed("char_017", 2, A("Fallen"), A("Vanguard"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Warrior, 1000, 75, 20, 40, 30, 45, 45, 0.65f, 1, "부러진 날개 헬가", "추락 돌진"),
                new UnitSeed("char_018", 2, A("Slime", "Treant"), A("Vanguard"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Magic, CombatRole.Tank, 1000, 55, 20, 40, 55, 55, 55, 0.7f, 1, "뿌리젤 늪꼬마", "늪뿌리 박동"),
                new UnitSeed("char_019", 2, A("Treant"), A("Elementalist"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 650, 85, 20, 30, 75, 25, 25, 0.7f, 4, "잎불 솔라", "잎불 씨앗"),
                new UnitSeed("char_020", 2, A("Slime"), A("Necromancer"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Support, 650, 50, 10, 30, 70, 20, 20, 0.75f, 4, "혼령젤 모르비", "혼령 점액"),
                new UnitSeed("char_021", 2, A("Gobl", "Undead"), A("Commander"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Support, 700, 60, 20, 35, 65, 20, 20, 0.7f, 4, "휘파람 대장 노크", "죽은 자의 행진곡"),
                new UnitSeed("char_022", 3, A("Undead"), A("Warrior"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Warrior, 1050, 85, 20, 60, 30, 50, 50, 0.75f, 1, "백골창 모르칸", "백골 파쇄"),
                new UnitSeed("char_023", 3, A("Dark Elf"), A("Assassin"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Physical, CombatRole.Assassin, 950, 45, 10, 45, 30, 40, 40, 0.8f, 1, "밤걸음 벨리스", "밤의 잔상"),
                new UnitSeed("char_024", 3, A("Demon"), A("Hunter"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Physical, CombatRole.RangedDealer, 750, 90, 30, 70, 30, 25, 25, 0.7f, 5, "붉은활 카엘", "붉은 폭발화살"),
                new UnitSeed("char_025", 3, A("Beastkin"), A("Hunter"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Physical, CombatRole.RangedDealer, 800, 60, 30, 30, 25, 25, 25, 0.8f, 4, "긴수염 미리야", "수염비 화살"),
                new UnitSeed("char_026", 3, A("Undead"), A("Guardian"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Tank, 1200, 100, 30, 60, 35, 45, 45, 0.6f, 1, "맹세갑 가로스", "맹세의 골갑"),
                new UnitSeed("char_027", 3, A("Beastkin"), A("Vanguard"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Tank, 1200, 80, 20, 50, 35, 50, 50, 0.65f, 1, "돌엄니 토르가", "돌엄니 돌진"),
                new UnitSeed("char_028", 3, A("Ancient"), A("Elementalist"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Mage, 750, 55, 20, 40, 90, 20, 20, 0.75f, 5, "성채 메이드 A-17", "A-17 마력 연사"),
                new UnitSeed("char_029", 3, A("Gobl"), A("Necromancer"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Support, 750, 50, 10, 35, 85, 20, 20, 0.7f, 4, "돌격장 도키", "돌격 저주"),
                new UnitSeed("char_030", 3, A("Dark Elf"), A("Battle Mage", "Commander"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 1050, 110, 40, 50, 85, 45, 45, 0.6f, 2, "장막대장 리트라", "장막 지휘"),
                new UnitSeed("char_031", 3, A("Treant"), A("Shaman"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Support, 800, 70, 30, 45, 80, 25, 25, 0.7f, 4, "뿌리노래 네무", "뿌리의 치유가"),
                new UnitSeed("char_032", 3, A("Fallen"), A("Commander"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Physical, CombatRole.Support, 800, 60, 20, 40, 50, 25, 25, 0.75f, 4, "검은깃발 로웬", "검은 깃발"),
                new UnitSeed("char_033", 4, A("Beastkin"), A("Warrior"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Warrior, 1200, 100, 30, 60, 35, 65, 65, 0.6f, 1, "태양갈기 라그나", "태양갈기 일격"),
                new UnitSeed("char_034", 4, A("Undead"), A("Assassin"), CombatDistance.Melee, CombatTempo.Swift, DamageType.Magic, CombatRole.Assassin, 1100, 60, 20, 65, 100, 55, 55, 0.85f, 1, "잔상 세이블", "망령 잔상"),
                new UnitSeed("char_035", 4, A("Gobl"), A("Hunter"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Physical, CombatRole.RangedDealer, 950, 110, 40, 50, 30, 30, 30, 0.7f, 6, "철궁 브라카", "철궁 관통포"),
                new UnitSeed("char_036", 4, A("Demon"), A("Guardian"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Tank, 1400, 120, 40, 70, 45, 60, 60, 0.65f, 1, "문뿔 드로마크", "문뿔 요새"),
                new UnitSeed("char_037", 4, A("Treant"), A("Vanguard"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Tank, 1400, 100, 30, 60, 45, 70, 70, 0.6f, 1, "방책파괴 바르쿨드", "방책파괴"),
                new UnitSeed("char_038", 4, A("Fallen"), A("Elementalist"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 950, 120, 50, 55, 115, 30, 30, 0.7f, 5, "예언의 날개 에렐", "검은 예언"),
                new UnitSeed("char_039", 4, A("Slime"), A("Necromancer"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Support, 950, 100, 40, 60, 105, 30, 30, 0.65f, 5, "묘지젤 라크리모사", "라크리모사의 묘지"),
                new UnitSeed("char_040", 4, A("Treant"), A("Battle Mage"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 1200, 90, 30, 65, 105, 45, 45, 0.6f, 2, "룬손 베르단트", "대지 룬강타"),
                new UnitSeed("char_041", 4, A("Demon"), A("Shaman"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Support, 950, 100, 30, 50, 100, 35, 35, 0.7f, 4, "피향로 말파", "피의 향로"),
                new UnitSeed("char_042", 4, A("Dark Elf"), A("Shaman"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Magic, CombatRole.Support, 950, 65, 20, 55, 110, 25, 25, 0.85f, 5, "가시예언 닉사라", "가시 예언"),
                new UnitSeed("char_043", 4, A("Beastkin"), A("Commander"), CombatDistance.Ranged, CombatTempo.Swift, DamageType.Physical, CombatRole.Support, 1200, 70, 30, 50, 60, 40, 40, 0.7f, 4, "줄무늬 장군 사이라", "사냥 지휘"),
                new UnitSeed("char_044", 5, A("Demon"), A("Warrior"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Warrior, 1300, 120, 50, 60, 45, 65, 65, 0.8f, 1, "붉은군주 발라쿠스", "붉은군주의 처형"),
                new UnitSeed("char_045", 5, A("Dark Elf"), A("Hunter"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Physical, CombatRole.RangedDealer, 1000, 140, 70, 20, 50, 40, 40, 0.9f, 6, "황혼망토 세라피나", "황혼선 저격"),
                new UnitSeed("char_046", 5, A("Beastkin"), A("Guardian"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Physical, CombatRole.Tank, 1400, 140, 60, 60, 55, 70, 70, 0.7f, 1, "만피갑 아이기라", "만피갑 수호진"),
                new UnitSeed("char_047", 5, A("Undead"), A("Vanguard"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Magic, CombatRole.Tank, 1400, 120, 50, 60, 125, 70, 70, 0.6f, 1, "빈날개 보드레이크", "공허낙하"),
                new UnitSeed("char_048", 5, A("Demon Lord"), A("Elementalist"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 1100, 140, 60, 40, 150, 45, 45, 0.9f, 5, "반인반마 멀린", "검은 태양"),
                new UnitSeed("char_049", 5, A("Ancient"), A("Battle Mage"), CombatDistance.Melee, CombatTempo.Heavy, DamageType.Magic, CombatRole.Mage, 1300, 110, 40, 30, 135, 55, 55, 0.8f, 2, "고룡 조언가 오르페온", "고룡의 숨결"),
                new UnitSeed("char_050", 5, A("Fallen"), A("Shaman"), CombatDistance.Ranged, CombatTempo.Heavy, DamageType.Magic, CombatRole.Support, 1100, 150, 70, 35, 130, 40, 40, 0.75f, 5, "식월맹세 브륀힐드", "식월의 맹세")
            };
            var units = new List<UnitDefinition>(seeds.Length);
            foreach (var seed in seeds) units.Add(seed.Create());
            return units;
        }

        private static string[] A(params string[] values) => values;

        private readonly struct UnitSeed
        {
            private readonly string id, displayName, skillName;
            private readonly int cost, startingMana;
            private readonly string[] lineages, jobs;
            private readonly CombatDistance distance;
            private readonly CombatTempo tempo;
            private readonly DamageType damageType;
            private readonly CombatRole role;
            private readonly UnitBaseStats stats;

            public UnitSeed(string id, int cost, string[] lineages, string[] jobs, CombatDistance distance,
                CombatTempo tempo, DamageType damageType, CombatRole role, int hp, int maxMana, int startingMana,
                int physicalAttack, int magicAttack, int physicalDefense, int magicDefense, float attackSpeed, int range,
                string displayName, string skillName)
            {
                this.id = id; this.cost = cost; this.lineages = lineages; this.jobs = jobs; this.distance = distance;
                this.tempo = tempo; this.damageType = damageType; this.role = role; this.startingMana = startingMana;
                this.displayName = displayName; this.skillName = skillName;
                stats = new UnitBaseStats(hp, maxMana, startingMana, physicalAttack, magicAttack, physicalDefense,
                    magicDefense, attackSpeed, 0f, range);
            }

            public UnitDefinition Create() => new UnitDefinition(id, cost, lineages, jobs, distance, tempo, damageType,
                role, stats, $"skill_{id}", displayName, skillName);
        }
    }
}
