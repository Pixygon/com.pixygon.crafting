using Pixygon.InventorySystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pixygon.Micro.Construct
{
    public class RequirementSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private TextMeshProUGUI _requiredQuantityTexts;
        [SerializeField] private GameObject _requiredNotAvailable;
        [SerializeField] private Image _requiredItemSlots;
        [SerializeField] private GameObject _titleBox;

        public void SetSlot(InventorySlot slot, int currentAmount, bool canUse) {
            if (slot == null) { Clear(); return; }
            if (_requiredQuantityTexts != null) _requiredQuantityTexts.text = currentAmount + "/" + slot._quantity;
            if (_requiredNotAvailable != null) _requiredNotAvailable.SetActive(!canUse);
            if (_requiredItemSlots != null) _requiredItemSlots.sprite = slot._item != null ? slot._item.Icon : null;
            gameObject.SetActive(true);
        }
        public void Clear() {
            if (_requiredQuantityTexts != null) _requiredQuantityTexts.text = "";
            if (_requiredNotAvailable != null) _requiredNotAvailable.SetActive(false);
            if (_requiredItemSlots != null) _requiredItemSlots.sprite = null;
            gameObject.SetActive(false);
        }
        
        public void OnPointerEnter(PointerEventData eventData) {
            ShowRewardName(true);
        }

        public void OnPointerExit(PointerEventData eventData) {
            ShowRewardName(false);
        }
        private void ShowRewardName(bool show) {
            if (_titleBox != null) _titleBox.SetActive(show);
        }
    }
}
