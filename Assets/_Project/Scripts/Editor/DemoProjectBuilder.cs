using System.Collections.Generic;
using Vassalia.Content;
using Vassalia.Core;
using Vassalia.Run;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace Vassalia.Editor
{
    public static class DemoProjectBuilder
    {
        private const string DataPath = "Assets/_Project/Data";
        private const string LocalizationPath = "Assets/_Project/Localization";
        private const string ScenePath = "Assets/_Project/Scenes/Demo.unity";

        private static readonly string[] KoreanUnitNames =
        {
            "잿뿔 신병 레카", "오래된 송곳니 나루", "빠른칼 피피", "돌눈 토카", "이끼등 새싹병", "말랑방패 포요",
            "불씨뿔 베이라", "창백한 불꽃 루메", "무덤 견습생 이렌", "마력방울 미루", "깃방울 치리", "황혼검 카이엔",
            "젤검 겔다", "검은꼬리 닉스", "달시위 세린", "꿀방패 보룬", "부러진 날개 헬가", "뿌리젤 늪꼬마",
            "잎불 솔라", "혼령젤 모르비", "휘파람 대장 노크", "백골창 모르칸", "밤걸음 벨리스", "붉은활 카엘",
            "긴수염 미리야", "맹세갑 가로스", "돌엄니 토르가", "성채 메이드 A-17", "돌격장 도키", "장막대장 리트라",
            "뿌리노래 네무", "검은깃발 로웬", "태양갈기 라그나", "잔상 세이블", "철궁 브라카", "문뿔 드로마크",
            "방책파괴 바르쿨드", "예언의 날개 에렐", "묘지젤 라크리모사", "룬손 베르단트", "피향로 말파", "가시예언 닉사라",
            "줄무늬 장군 사이라", "붉은군주 발라쿠스", "황혼망토 세라피나", "만피갑 아이기라", "빈날개 보드레이크",
            "반인반마 멀린", "고룡 조언가 오르페온", "식월맹세 브륀힐드"
        };

        private static readonly string[] EnglishUnitNames =
        {
            "Rekka, Ash-Horn Recruit", "Naru of the Old Fang", "Pipi Quickknife", "Ttokka Sling-Eye", "Mossback Sapling",
            "Pudding Wall", "Veyra Emberhorn", "Lume, Pale Spark", "Iren, Grave Apprentice", "Sizzle Droplet",
            "Chiri Featherbell", "Kaien Duskblade", "Gelda Splitblade", "Nix Blacktail", "Serin Moonstring",
            "Borun Honeyshield", "Helga Brokenwing", "Rootgel Mireling", "Sola Leaf-Flame", "Ooze Mortician",
            "Captain Nokk", "Marrow Halberd", "Velis Nightstep", "Kael Crimson Bow", "Miriya Longwhisker",
            "Gharos Oathplate", "Torga Rush-Tusk", "Astral Core A-17", "Dokki Bone-Sorter", "Lythra Veil-Captain",
            "Nemu Root-Chanter", "Rowen Black Banner", "Ragna Sunmane", "Sable Afterimage", "Brakka Ironbow",
            "Dromak Gate-Horn", "Barkhuld Linebreaker", "Erel Ashwing", "Lacrimosa Gravegel", "Verdant Runehand",
            "Malpha Blood-Censer", "Nyxara Thorn-Seer", "Saira Stripe-General", "Valakus Red Sovereign", "Seraphina Duskmantle",
            "Aegira Manyhide", "Vordrake, Hollow Wing", "Merlin, Crown of Cinders", "Orpheon Star-Forged", "Brynhild Eclipse Vow"
        };

        [MenuItem("VASSALIA/Build Demo Project")]
        public static void BuildAll()
        {
            EnsureFolder("Assets", "_Project");
            EnsureFolder("Assets/_Project", "Data");
            EnsureFolder("Assets/_Project", "Localization");
            EnsureFolder("Assets/_Project", "Scenes");
            EnsureFolder("Assets/_Project", "Resources");
            BuildRuntimeMaterial();
            BuildPanelSettings();
            BuildShopBalance();
            BuildLocalization();
            BuildContentAssets();
            BuildScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("VASSALIA demo project generated successfully.");
        }

        [MenuItem("VASSALIA/Build Windows Demo")]
        public static void BuildWindowsDemo()
        {
            BuildAll();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Vassalia/Vassalia.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            });
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.InvalidOperationException($"Windows demo build failed: {report.summary.result}");
            Debug.Log($"WINDOWS_DEMO_BUILD_OK: {report.summary.outputPath}");
        }

        private static void BuildLocalization()
        {
            var settings = AssetDatabase.LoadAssetAtPath<LocalizationSettings>($"{LocalizationPath}/LocalizationSettings.asset");
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<LocalizationSettings>();
                settings.name = "VASSALIA Localization";
                AssetDatabase.CreateAsset(settings, $"{LocalizationPath}/LocalizationSettings.asset");
            }

            LocalizationEditorSettings.ActiveLocalizationSettings = settings;
            var ko = EnsureLocale("ko", "Korean");
            var en = EnsureLocale("en", "English");
            LocalizationSettings.ProjectLocale = en;
            UpsertCollection("UI", ko, en, UiKorean(), UiEnglish());
            UpsertCollection("System", ko, en, SystemKorean(), SystemEnglish());
            UpsertCollection("Curses", ko, en, CurseKorean(), CurseEnglish());

            var koUnits = new Dictionary<string, string>();
            var enUnits = new Dictionary<string, string>();
            for (var i = 0; i < KoreanUnitNames.Length; i++)
            {
                var key = $"unit.char_{i + 1:000}.name";
                koUnits[key] = KoreanUnitNames[i];
                enUnits[key] = EnglishUnitNames[i];
            }
            UpsertCollection("Units", ko, en, koUnits, enUnits);
        }

        private static Locale EnsureLocale(string code, string assetName)
        {
            var locale = LocalizationEditorSettings.GetLocale(code);
            if (locale != null) return locale;
            locale = Locale.CreateLocale(new LocaleIdentifier(code));
            AssetDatabase.CreateAsset(locale, $"{LocalizationPath}/{assetName}.asset");
            LocalizationEditorSettings.AddLocale(locale);
            return locale;
        }

        private static void UpsertCollection(string name, Locale ko, Locale en,
            IReadOnlyDictionary<string, string> korean, IReadOnlyDictionary<string, string> english)
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(name)
                ?? LocalizationEditorSettings.CreateStringTableCollection(name, LocalizationPath, new List<Locale> { ko, en });
            UpsertTable(collection.GetTable(ko.Identifier) as StringTable, korean);
            UpsertTable(collection.GetTable(en.Identifier) as StringTable, english);
        }

        private static void UpsertTable(StringTable table, IReadOnlyDictionary<string, string> values)
        {
            foreach (var pair in values)
            {
                var entry = (StringTableEntry)(table.GetEntry(pair.Key) ?? table.AddEntry(pair.Key, pair.Value));
                entry.Value = pair.Value;
            }
            EditorUtility.SetDirty(table);
            EditorUtility.SetDirty(table.SharedData);
        }

        private static void BuildContentAssets()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<GameContentCatalog>($"{DataPath}/GameContentCatalog.asset");
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<GameContentCatalog>();
                AssetDatabase.CreateAsset(catalog, $"{DataPath}/GameContentCatalog.asset");
            }
            catalog.SetUnits(DemoContentSeeds.CreateUnits());
            EditorUtility.SetDirty(catalog);

            var character = AssetDatabase.LoadAssetAtPath<CharacterDefinition>($"{DataPath}/Character_Demo.asset");
            if (character == null)
            {
                character = ScriptableObject.CreateInstance<CharacterDefinition>();
                AssetDatabase.CreateAsset(character, $"{DataPath}/Character_Demo.asset");
            }
            character.SetDemoData(DemoContentSeeds.StartingUnitIds, DemoContentSeeds.ExtraUnitIds);
            EditorUtility.SetDirty(character);
        }

        private static void BuildRuntimeMaterial()
        {
            const string path = "Assets/_Project/Resources/BaseRuntimeMaterial.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new System.InvalidOperationException("URP Lit shader is unavailable.");
            if (material == null)
            {
                material = new Material(shader) { name = "BaseRuntimeMaterial" };
                AssetDatabase.CreateAsset(material, path);
            }
            else material.shader = shader;
            EditorUtility.SetDirty(material);
        }

        private static void BuildPanelSettings()
        {
            const string path = "Assets/_Project/Resources/DemoPanelSettings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.PanelSettings>(path);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<UnityEngine.UIElements.PanelSettings>();
                settings.name = "DemoPanelSettings";
                AssetDatabase.CreateAsset(settings, path);
            }
            settings.scaleMode = UnityEngine.UIElements.PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.screenMatchMode = UnityEngine.UIElements.PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f;
            EditorUtility.SetDirty(settings);
        }

        private static void BuildShopBalance()
        {
            const string path = "Assets/_Project/Resources/ShopBalanceConfig.asset";
            var balance = AssetDatabase.LoadAssetAtPath<ShopBalanceConfig>(path);
            if (balance != null) return;
            balance = ScriptableObject.CreateInstance<ShopBalanceConfig>();
            AssetDatabase.CreateAsset(balance, path);
            EditorUtility.SetDirty(balance);
        }

        private static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("DemoGame");
            root.AddComponent<DemoGameController>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void EnsureFolder(string parent, string child)
        {
            var path = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
        }

        private static Dictionary<string, string> UiKorean() => new Dictionary<string, string>
        {
            ["ui.unit.none_selected"] = "기물을 선택하세요", ["ui.unit.selected"] = "{0}  |  {1}성",
            ["ui.status"] = "챕터 {0}  노드 {1} ({7})   골드 {2}   레벨 {3}   출전 {4}/{5}   목숨 {6}",
            ["ui.action.reroll"] = "새로고침  {0}골드", ["ui.action.level_up"] = "레벨업  4골드",
            ["ui.action.unlock"] = "잠금 해제", ["ui.action.lock"] = "상점 잠금", ["ui.action.start_battle"] = "전투 시작", ["ui.action.continue"] = "계속", ["ui.action.sell"] = "판매",
            ["ui.shop.sold"] = "판매 완료", ["ui.shop.offer"] = "{0}골드  {1}\n{2}  |  {3}", ["ui.shop.curse"] = "{0}골드  저주\n{1}",
            ["character.character_demo.name"] = "데모 캐릭터", ["ui.node.combat"] = "전투", ["ui.node.elite"] = "엘리트",
            ["ui.node.boss"] = "보스", ["ui.node.shop"] = "상점", ["ui.node.regroup"] = "재정비", ["ui.node.event"] = "이벤트",
            ["ui.result.demo_clear"] = "데모 클리어", ["ui.result.game_over"] = "게임 오버"
        };

        private static Dictionary<string, string> UiEnglish() => new Dictionary<string, string>
        {
            ["ui.unit.none_selected"] = "Select a unit", ["ui.unit.selected"] = "{0}  |  {1}-star",
            ["ui.status"] = "Chapter {0}  Node {1} ({7})   Gold {2}   Level {3}   Field {4}/{5}   Lives {6}",
            ["ui.action.reroll"] = "Reroll  {0} Gold", ["ui.action.level_up"] = "Level Up  4 Gold",
            ["ui.action.unlock"] = "Unlock", ["ui.action.lock"] = "Lock Shop", ["ui.action.start_battle"] = "Start Battle", ["ui.action.continue"] = "Continue", ["ui.action.sell"] = "Sell",
            ["ui.shop.sold"] = "Sold", ["ui.shop.offer"] = "{0} Gold  {1}\n{2}  |  {3}", ["ui.shop.curse"] = "{0} Gold  Curse\n{1}",
            ["character.character_demo.name"] = "Demo Character", ["ui.node.combat"] = "Combat", ["ui.node.elite"] = "Elite",
            ["ui.node.boss"] = "Boss", ["ui.node.shop"] = "Shop", ["ui.node.regroup"] = "Regroup", ["ui.node.event"] = "Event",
            ["ui.result.demo_clear"] = "Demo Clear", ["ui.result.game_over"] = "Game Over"
        };

        private static Dictionary<string, string> SystemKorean() => new Dictionary<string, string>
        {
            ["system.offer_unavailable"] = "구매할 수 없는 상품입니다.", ["system.not_enough_gold"] = "골드가 부족합니다!",
            ["system.bench_full"] = "대기석이 가득 찼습니다!", ["system.max_level"] = "최대 레벨입니다.",
            ["system.unit_missing"] = "기물을 찾을 수 없습니다.", ["system.invalid_position"] = "배치할 수 없는 위치입니다.",
            ["system.board_full"] = "전장이 가득 찼습니다!", ["system.no_deployed_units"] = "출전한 기물이 없습니다.",
            ["system.combat_not_ready"] = "전투 시스템을 준비 중입니다.", ["system.combat_victory"] = "승리했습니다!",
            ["system.combat_defeat"] = "패배했습니다.", ["system.combat_stalemate"] = "교착 상태로 패배했습니다.",
            ["system.game_over"] = "게임 오버", ["system.demo_clear"] = "데모 클리어!", ["system.shop_departed"] = "방랑자 상점을 떠났습니다.",
            ["system.regroup_resolved"] = "골드와 아이템 제거기 2개를 획득했습니다.", ["system.invalid_node_action"] = "진행할 수 없습니다.",
            ["system.event_1"] = "마법 공연단을 지나쳤습니다.", ["system.event_2"] = "변화의 샘을 지나쳤습니다.",
            ["system.event_3"] = "정화 제단에서 기도했습니다.", ["system.event_4"] = "버려진 무기고를 조사했습니다.",
            ["system.event_5"] = "저주 받은 석상을 지나쳤습니다.", ["system.curse_unpurchasable"] = "환영 저주는 구매할 수 없습니다.",
            ["system.reroll_sealed"] = "봉인되어 이번 노드에서는 새로고침할 수 없습니다.", ["system.placement_petrified"] = "석화되어 이번 노드에서는 기물을 이동할 수 없습니다."
        };

        private static Dictionary<string, string> SystemEnglish() => new Dictionary<string, string>
        {
            ["system.offer_unavailable"] = "This offer is unavailable.", ["system.not_enough_gold"] = "Not enough gold!",
            ["system.bench_full"] = "The bench is full!", ["system.max_level"] = "Maximum level reached.",
            ["system.unit_missing"] = "Unit not found.", ["system.invalid_position"] = "That position is unavailable.",
            ["system.board_full"] = "The board is full!", ["system.no_deployed_units"] = "Deploy at least one unit.",
            ["system.combat_not_ready"] = "Combat is being prepared.", ["system.combat_victory"] = "Victory!",
            ["system.combat_defeat"] = "Defeat.", ["system.combat_stalemate"] = "Stalemate. The battle is lost.",
            ["system.game_over"] = "Game Over", ["system.demo_clear"] = "Demo Clear!", ["system.shop_departed"] = "You leave the Wanderer Shop.",
            ["system.regroup_resolved"] = "You gain gold and two Item Removers.", ["system.invalid_node_action"] = "This node cannot advance.",
            ["system.event_1"] = "You pass the Magic Troupe.", ["system.event_2"] = "You pass the Fountain of Change.",
            ["system.event_3"] = "You pray at the Purification Altar.", ["system.event_4"] = "You search the Abandoned Armory.",
            ["system.event_5"] = "You pass the Cursed Statue.", ["system.curse_unpurchasable"] = "Phantom Curses cannot be purchased.",
            ["system.reroll_sealed"] = "Rerolls are sealed for this node.", ["system.placement_petrified"] = "Unit placement is petrified for this node."
        };

        private static Dictionary<string, string> CurseKorean() => new Dictionary<string, string>
        {
            ["curse.phantom.name"] = "환영", ["curse.selfharm.name"] = "자해", ["curse.weighted.name"] = "가중",
            ["curse.seal.name"] = "봉인", ["curse.proliferation.name"] = "증식", ["curse.petrification.name"] = "석화",
            ["curse.saturation.name"] = "포화"
        };

        private static Dictionary<string, string> CurseEnglish() => new Dictionary<string, string>
        {
            ["curse.phantom.name"] = "Phantom", ["curse.selfharm.name"] = "Self-Harm", ["curse.weighted.name"] = "Weighted",
            ["curse.seal.name"] = "Seal", ["curse.proliferation.name"] = "Proliferation", ["curse.petrification.name"] = "Petrification",
            ["curse.saturation.name"] = "Saturation"
        };
    }
}
