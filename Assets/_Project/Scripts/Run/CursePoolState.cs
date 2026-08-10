using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;

namespace Vassalia.Run
{
    public sealed class CursePoolState
    {
        private readonly Dictionary<string, CurseEntry> entries = new Dictionary<string, CurseEntry>(StringComparer.OrdinalIgnoreCase);
        public IEnumerable<CurseEntry> Entries => entries.Values;

        public void Add(CurseKind kind, int cost, int count = 1)
        {
            cost = Math.Max(1, Math.Min(5, cost));
            var definition = new CurseUnitDefinition(kind, cost);
            if (!entries.TryGetValue(definition.Id, out var entry))
            {
                entry = new CurseEntry(definition);
                entries.Add(definition.Id, entry);
            }
            entry.Copies += Math.Max(1, count);
        }

        public int CopiesAtCost(int cost) => entries.Where(pair => pair.Value.Definition.Cost == cost).Sum(pair => pair.Value.Copies);

        public CurseUnitDefinition PickAtCost(int cost, int roll)
        {
            foreach (var entry in entries.Values.Where(entry => entry.Definition.Cost == cost).OrderBy(entry => entry.Definition.Id))
            {
                if (roll < entry.Copies) return entry.Definition;
                roll -= entry.Copies;
            }
            return null;
        }

        public int RemoveAll()
        {
            var count = entries.Values.Sum(entry => entry.Copies);
            entries.Clear();
            return count;
        }

        public bool RemoveOne()
        {
            var entry = entries.Values.OrderBy(value => value.Definition.Cost).FirstOrDefault();
            if (entry == null) return false;
            if (--entry.Copies <= 0) entries.Remove(entry.Definition.Id);
            return true;
        }

        public bool Remove(string id)
        {
            if (!entries.TryGetValue(id, out var entry)) return false;
            if (--entry.Copies <= 0) entries.Remove(id);
            return true;
        }

        public int RemoveAll(string id)
        {
            if (!entries.TryGetValue(id, out var entry)) return 0;
            entries.Remove(id);
            return entry.Copies;
        }
    }

    public sealed class CurseEntry
    {
        public CurseEntry(CurseUnitDefinition definition) => Definition = definition;
        public CurseUnitDefinition Definition { get; }
        public int Copies { get; set; }
    }
}
