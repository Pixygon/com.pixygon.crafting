using Pixygon.InventorySystem;
using UnityEngine;

namespace Pixygon.Micro.Construct {
    public class RequirementList : MonoBehaviour {
        [SerializeField] private RequirementSlot[] _slots;
        
        public void SetRequirements(InventorySlot[] slots, Inventory inventory) {
            for (var i = 0; i < _slots.Length; i++) {
                InventorySlot slot = null;
                if (slots.Length-1 >= i) slot = slots[i];
                if (slot != null && inventory != null)
                    _slots[i].SetSlot(slot, inventory.GetAmount(slot), inventory.CheckAvailability(slot));
                else
                    _slots[i].Clear();
            }
        }
        public void ClearRequirements() {
            for (var i = 0; i < _slots.Length; i++) {
                _slots[i].Clear();
            }
        }
    }
}