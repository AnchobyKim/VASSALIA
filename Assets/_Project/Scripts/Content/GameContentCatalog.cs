using System;
using System.Collections.Generic;
using UnityEngine;

namespace Vassalia.Content
{
    [CreateAssetMenu(menuName = "VASSALIA/Game Content Catalog", fileName = "GameContentCatalog")]
    public sealed class GameContentCatalog : ScriptableObject
    {
        [SerializeField] private List<UnitDefinition> units = new List<UnitDefinition>();

        private Dictionary<string, UnitDefinition> unitLookup;

        public IReadOnlyList<UnitDefinition> Units => units;

        public bool TryGetUnit(string id, out UnitDefinition unit)
        {
            EnsureLookup();
            return unitLookup.TryGetValue(id, out unit);
        }

        public void SetUnits(IEnumerable<UnitDefinition> definitions)
        {
            units = new List<UnitDefinition>(definitions);
            unitLookup = null;
        }

        private void EnsureLookup()
        {
            if (unitLookup != null)
            {
                return;
            }

            unitLookup = new Dictionary<string, UnitDefinition>(StringComparer.OrdinalIgnoreCase);
            foreach (var unit in units)
            {
                if (unit != null && !string.IsNullOrWhiteSpace(unit.Id))
                {
                    if (!unitLookup.ContainsKey(unit.Id))
                    {
                        unitLookup.Add(unit.Id, unit);
                    }
                }
            }
        }
    }
}
