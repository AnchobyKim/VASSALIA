using System.Collections.Generic;
using UnityEngine;

namespace Vassalia.Content
{
    [CreateAssetMenu(menuName = "VASSALIA/Character Definition", fileName = "CharacterDefinition")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        [SerializeField] private string id = "character_demo";
        [SerializeField] private LocalizedTextKey nameKey = new LocalizedTextKey("UI", "character.character_demo.name");
        [SerializeField, Min(0)] private int startingGold;
        [SerializeField] private string startingRelicId;
        [SerializeField] private List<string> startingUnitIds = new List<string>();
        [SerializeField] private List<string> extraUnitIds = new List<string>();

        public string Id => id;
        public LocalizedTextKey NameKey => nameKey;
        public int StartingGold => startingGold;
        public string StartingRelicId => startingRelicId;
        public IReadOnlyList<string> StartingUnitIds => startingUnitIds;
        public IReadOnlyList<string> ExtraUnitIds => extraUnitIds;

        public void SetDemoData(IEnumerable<string> startingIds, IEnumerable<string> extraIds)
        {
            id = "character_demo";
            nameKey = new LocalizedTextKey("UI", "character.character_demo.name");
            startingGold = 5;
            startingRelicId = string.Empty;
            startingUnitIds = new List<string>(startingIds);
            extraUnitIds = new List<string>(extraIds);
        }
    }
}
