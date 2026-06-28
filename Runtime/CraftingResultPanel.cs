using Pixygon.InventorySystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingResultPanel : MonoBehaviour {
    [SerializeField] private Sprite _noResultIcon;
    [SerializeField] private TextMeshProUGUI _resultTitle;
    [SerializeField] private TextMeshProUGUI _resultDescription;
    [SerializeField] private TextMeshProUGUI _resultEffect;
    [SerializeField] private Image _resultIcon;
    
    public void SetCraftingResult(InventoryItem item) {
        _resultTitle.text = item.Title;
        _resultDescription.text = item.Description;
        _resultIcon.sprite = item.Icon;
        _resultEffect.text = item.HasEffect ? item.Effect.Description : "No effect";
    }

    public void ClearCraftingResult() {
        _resultTitle.text = "Missing Recipe";
        _resultDescription.text = "Find the recipe to use it!";
        _resultIcon.sprite = _noResultIcon;
        _resultEffect.text = "???";
    }
}