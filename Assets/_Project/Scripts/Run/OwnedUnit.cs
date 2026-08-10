using System.Collections.Generic;
using System;
using Vassalia.Content;

namespace Vassalia.Run
{
    public enum PlacementZone
    {
        Bench,
        Board
    }

    public sealed class OwnedUnit
    {
        public OwnedUnit(int instanceId, UnitDefinition definition, int slot)
        {
            InstanceId = instanceId;
            Definition = definition;
            Star = 1;
            Zone = PlacementZone.Bench;
            Slot = slot;
        }

        public int InstanceId { get; }
        public UnitDefinition Definition { get; }
        public int Star { get; set; }
        public PlacementZone Zone { get; set; }
        public int Slot { get; set; }
        public List<EquipmentInstance> Equipment { get; } = new List<EquipmentInstance>();
        public int EquipmentCount => Equipment.Count;
        public int Char004PersistentAttackBonus { get; private set; }

        public bool TryGainChar004PersistentAttack()
        {
            if (!string.Equals(Definition.Id, "char_004", StringComparison.OrdinalIgnoreCase) ||
                Char004PersistentAttackBonus >= 30) return false;
            Char004PersistentAttackBonus++;
            return true;
        }

        public void PreserveHighestChar004PersistentAttack(int value)
        {
            if (!string.Equals(Definition.Id, "char_004", StringComparison.OrdinalIgnoreCase)) return;
            Char004PersistentAttackBonus = Math.Max(Char004PersistentAttackBonus, Math.Min(30, Math.Max(0, value)));
        }
    }
}
