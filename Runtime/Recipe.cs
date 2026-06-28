using System;
using Pixygon.ID;
using Pixygon.InventorySystem;
using UnityEngine;

namespace Pixygon.Micro {
    [CreateAssetMenu(fileName = "New Recipe", menuName = "Pixygon/Micro/New Recipe")]
    public class Recipe : IdObject {
        public string _title;
        public Sprite _icon;
        [Tooltip("Leave NULL for a recipe that's available from the start (most weapons/armor/decorations). " +
                 "Assign an item to gate it: the player must OWN that item (a discovered/unlocked recipe) to craft this.")]
        public InventoryItem _requiredRecipe;
        public ConstructType _type;
        public Constructable _result;
    }
    
    [Serializable]
    public class Constructable {
        public int _price;
        public int _hp;
        public InventorySlot[] _requiredItemSlots;
        public GameObject _constructPrefab;
        public InventoryItem _item;
    }

    public enum ConstructType {
        Building,
        Crop
    }
}