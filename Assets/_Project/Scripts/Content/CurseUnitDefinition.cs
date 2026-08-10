namespace Vassalia.Content
{
    public enum CurseKind { Phantom, SelfHarm, Weighted, Seal, Proliferation, Petrification, Saturation }

    public sealed class CurseUnitDefinition
    {
        public CurseUnitDefinition(CurseKind kind, int cost)
        {
            Kind = kind;
            Cost = cost;
            Id = $"curse_{kind.ToString().ToLowerInvariant()}_{cost}";
        }
        public string Id { get; }
        public CurseKind Kind { get; }
        public int Cost { get; }
        public bool Purchasable => Kind != CurseKind.Phantom;
    }
}
