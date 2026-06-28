using UnityEngine;
using UnityEngine.UI;

namespace Pixygon.Micro.Construct {
    public class RecipeSlot : MonoBehaviour {
        [SerializeField] private GameObject _notAvailable;
        [SerializeField] private Image _itemSlot;
        
        public void SetSlot(Recipe recipe, bool available) {
            _notAvailable.SetActive(!available);
            _itemSlot.sprite = recipe._icon;
            _itemSlot.color = available ? Color.white : new Color(1f, 1f, 1f, .5f);
            gameObject.SetActive(true);
        }
        public void Clear() {
            _notAvailable.SetActive(false);
            _itemSlot.sprite = null;
            gameObject.SetActive(false);
        }
    }
}