using System;
using System.Collections.Generic;
using Vassalia.Content;

namespace Vassalia.Run
{
    public sealed class UnitPoolState
    {
        private readonly Dictionary<string, PoolEntry> entries =
            new Dictionary<string, PoolEntry>(StringComparer.OrdinalIgnoreCase);

        public UnitPoolState(IReadOnlyList<UnitDefinition> units, IReadOnlyList<string> startingIds,
            ShopBalanceData balance = null)
        {
            balance ??= ShopBalanceData.CreateDefault();
            var active = new HashSet<string>(startingIds, StringComparer.OrdinalIgnoreCase);
            foreach (var unit in units)
            {
                var copies = balance.RecruitmentCopyCount(unit.Cost);
                var startsActive = active.Contains(unit.Id);
                entries.Add(unit.Id, new PoolEntry(unit.Id, copies, startsActive, startsActive));
            }
        }

        public IEnumerable<PoolEntry> Entries => entries.Values;

        public bool TryGet(string unitId, out PoolEntry entry) => entries.TryGetValue(unitId, out entry);

        public bool TryTake(string unitId)
        {
            if (!entries.TryGetValue(unitId, out var entry) || !entry.ShopEligible)
            {
                return false;
            }

            entry.RemainingCopies--;
            return true;
        }

        public bool TryTakeGrantedCopy(string unitId)
        {
            if (!entries.TryGetValue(unitId, out var entry) || entry.PermanentlyRemoved || entry.RemainingCopies <= 0)
            {
                return false;
            }

            entry.RemainingCopies--;
            return true;
        }

        public void Return(string unitId, int count = 1)
        {
            if (!entries.TryGetValue(unitId, out var entry) || entry.PermanentlyRemoved)
            {
                return;
            }

            entry.RemainingCopies = Math.Min(entry.TotalCopies, entry.RemainingCopies + Math.Max(0, count));
        }

        public bool AddCopies(string unitId, int count)
        {
            if (!entries.TryGetValue(unitId, out var entry) || count <= 0)
            {
                return false;
            }

            entry.PermanentlyRemoved = false;
            entry.Active = true;
            entry.EverRecruited = true;
            entry.TotalCopies += count;
            entry.RemainingCopies += count;
            return true;
        }

        public bool Reinforce(string unitId, int count)
        {
            if (!entries.TryGetValue(unitId, out var entry) || count <= 0 || !entry.Active ||
                entry.PermanentlyRemoved || entry.ThreeStarDisabled)
            {
                return false;
            }

            entry.TotalCopies += count;
            entry.RemainingCopies += count;
            return true;
        }

        public bool Recruit(string unitId, int totalCopies, int alreadyOwnedCopies = 0)
        {
            if (!entries.TryGetValue(unitId, out var entry) || totalCopies <= 1 ||
                alreadyOwnedCopies < 0 || entry.Active && !entry.PermanentlyRemoved)
            {
                return false;
            }

            entry.PermanentlyRemoved = false;
            entry.Active = true;
            entry.EverRecruited = true;
            entry.ThreeStarDisabled = false;
            entry.TotalCopies = Math.Max(totalCopies, alreadyOwnedCopies + 1);
            entry.RemainingCopies = entry.TotalCopies - alreadyOwnedCopies - 1;
            return true;
        }

        public bool Activate(string unitId, int copies)
        {
            if (!entries.TryGetValue(unitId, out var entry) || copies <= 0) return false;
            if (entry.Active && !entry.PermanentlyRemoved) return AddCopies(unitId, copies);
            entry.PermanentlyRemoved = false;
            entry.Active = true;
            entry.EverRecruited = true;
            entry.TotalCopies = copies;
            entry.RemainingCopies = copies;
            entry.ThreeStarDisabled = false;
            return true;
        }

        public bool RemoveType(string unitId)
        {
            if (!entries.TryGetValue(unitId, out var entry))
            {
                return false;
            }

            entry.PermanentlyRemoved = true;
            entry.Active = false;
            entry.RemainingCopies = 0;
            return true;
        }

        public int RemoveCopies(string unitId, int count)
        {
            if (!entries.TryGetValue(unitId, out var entry) || count <= 0)
            {
                return 0;
            }

            var removed = Math.Min(entry.RemainingCopies, count);
            entry.RemainingCopies -= removed;
            entry.TotalCopies = Math.Max(0, entry.TotalCopies - removed);
            if (entry.TotalCopies == 0) entry.Active = false;
            return removed;
        }

        public void SetThreeStarOwned(string unitId, bool owned)
        {
            if (entries.TryGetValue(unitId, out var entry))
            {
                entry.ThreeStarDisabled = owned;
            }
        }

        public static int BaseCopies(int cost)
        {
            return cost <= 2 ? 20 : cost == 3 ? 15 : cost == 4 ? 8 : 5;
        }
    }

    public sealed class PoolEntry
    {
        public PoolEntry(string unitId, int copies, bool active, bool everRecruited = false)
        {
            UnitId = unitId;
            TotalCopies = copies;
            RemainingCopies = copies;
            Active = active;
            EverRecruited = everRecruited;
        }

        public string UnitId { get; }
        public int TotalCopies { get; set; }
        public int RemainingCopies { get; set; }
        public bool Active { get; set; }
        public bool EverRecruited { get; set; }
        public bool ThreeStarDisabled { get; set; }
        public bool PermanentlyRemoved { get; set; }
        public bool ShopEligible => Active && !ThreeStarDisabled && !PermanentlyRemoved && RemainingCopies > 0;
    }
}
