using UnityEngine;

namespace ProjectX.UI
{
    // Authored on the equipment cultivation prefab. Slot zero is reserved for an empty line.
    public sealed class EquipmentAffixIcons : MonoBehaviour
    {
        [SerializeField] private Sprite[] icons;
        public Sprite Get(int id) => id > 0 && id < icons.Length ? icons[id] : null;
    }
}
