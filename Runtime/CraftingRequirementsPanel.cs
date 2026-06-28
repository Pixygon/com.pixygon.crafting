using Pixygon.Micro;
using Pixygon.Micro.Construct;
using Pixygon.InventorySystem;
using TMPro;
using UnityEngine;

public class CraftingRequirementsPanel : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private RequirementList _requirementList;
    
    public void SetCraftingRequirements(Constructable construct, Inventory inventory) {
        _requirementList.SetRequirements(construct._requiredItemSlots, inventory);
        _costText.text = construct._price.ToString();
    }
    public void ClearCraftingRequirements() {
        _requirementList.ClearRequirements();
        _costText.text = "???";
    }
}