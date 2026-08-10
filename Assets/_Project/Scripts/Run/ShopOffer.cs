using Vassalia.Content;

namespace Vassalia.Run
{
    public sealed class ShopOffer
    {
        public UnitDefinition Unit { get; set; }
        public CurseUnitDefinition Curse { get; set; }
        public bool Sold { get; set; }
        public int PriceAdjustment { get; set; }
        public bool IsCurse => Curse != null;
        public int Cost => System.Math.Max(0, (IsCurse ? Curse.Cost : Unit?.Cost ?? 0) + PriceAdjustment);
        public bool IsEmpty => (Unit == null && Curse == null) || Sold;
    }

    public sealed class ShopPurchasePlan
    {
        internal ShopPurchasePlan(int offerIndex, int[] offerIndices, bool canUpgrade, int resultStar,
            int requiredShopCopies, int totalCost, bool canPurchaseWithFullBench, bool canAfford)
        {
            OfferIndex = offerIndex;
            OfferIndices = offerIndices ?? System.Array.Empty<int>();
            CanUpgrade = canUpgrade;
            ResultStar = resultStar;
            RequiredShopCopies = requiredShopCopies;
            TotalCost = totalCost;
            CanPurchaseWithFullBench = canPurchaseWithFullBench;
            CanAfford = canAfford;
        }

        public int OfferIndex { get; }
        internal int[] OfferIndices { get; }
        public bool CanUpgrade { get; }
        public int ResultStar { get; }
        public int RequiredShopCopies { get; }
        public int TotalCost { get; }
        public bool CanPurchaseWithFullBench { get; }
        public bool CanAfford { get; }
    }
}
