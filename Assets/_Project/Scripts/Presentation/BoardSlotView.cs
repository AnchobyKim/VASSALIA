using Vassalia.Run;
using UnityEngine;

namespace Vassalia.Presentation
{
    public sealed class BoardSlotView : MonoBehaviour
    {
        private Renderer cachedRenderer;
        private Color baseColor;

        public PlacementZone Zone { get; private set; }
        public int Slot { get; private set; }
        public Vector3 UnitPosition => transform.position + Vector3.up * 0.48f;

        public void Configure(PlacementZone zone, int slot, Color color)
        {
            Zone = zone;
            Slot = slot;
            cachedRenderer = GetComponent<Renderer>();
            baseColor = color;
            cachedRenderer.sharedMaterial = MaterialFactory.Create(color, 0.15f);
        }

        public void SetHighlighted(bool highlighted)
        {
            if (cachedRenderer == null)
            {
                return;
            }

            cachedRenderer.sharedMaterial = MaterialFactory.Create(
                highlighted ? Color.Lerp(baseColor, Color.white, 0.55f) : baseColor,
                highlighted ? 0.45f : 0.15f);
        }
    }
}
