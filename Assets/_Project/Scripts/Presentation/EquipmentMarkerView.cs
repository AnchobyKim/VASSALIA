using Vassalia.Run;
using UnityEngine;

namespace Vassalia.Presentation
{
    public sealed class EquipmentMarkerView : MonoBehaviour
    {
        public EquipmentInstance Equipment { get; private set; }

        public void Configure(EquipmentInstance equipment)
        {
            Equipment = equipment;
        }
    }
}
