namespace Vassalia.Content
{
    public enum CombatDistance
    {
        Melee,
        Ranged
    }

    public enum CombatTempo
    {
        Heavy,
        Swift
    }

    public enum DamageType
    {
        Physical,
        Magic
    }

    public enum CombatRole
    {
        Mage,
        Warrior,
        Assassin,
        Tank,
        Support,
        RangedDealer
    }

    public enum RelicCategory
    {
        NonEquipment, // Player-facing name: Talisman Relic / 부적 유물
        Equipment,
        Boss,
        Consumable
    }
}
