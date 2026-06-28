using Pixygon.InventorySystem;
using UnityEngine;

/// <summary>
/// Design data for one decoration — pairs a craftable/ownable
/// <see cref="InventoryItem"/> with the <see cref="SocketShape"/> it slots into.
/// A decoration fits a weapon socket only when their shapes match exactly
/// (see GameManager.DecorationFitsSocket).
///
/// Mirrors <see cref="WeaponData"/>: the decoration the player owns is a plain
/// InventoryItem (carrying its stat Effect); this SO hangs the socket shape off
/// that item without editing the shared inventory package. Author one
/// DecorationData per decoration item and list it in GameManager's decoration
/// database. Adding a new decoration = make the item + one of these.
/// </summary>
[CreateAssetMenu(fileName = "New DecorationData", menuName = "Pixygon/Dreadwager/Decoration Data")]
public class DecorationData : ScriptableObject {
    [Tooltip("The ownable InventoryItem this decoration corresponds to. Must be the same asset the player crafts/holds in the bag.")]
    public InventoryItem _decorationItem;

    [Tooltip("The socket shape this decoration plugs into. It fits only weapon sockets of the same shape.")]
    public SocketShape _shape;
}
