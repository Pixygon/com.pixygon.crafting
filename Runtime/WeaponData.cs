using Pixygon.InventorySystem;
using Pixygon.Micro;
using UnityEngine;

/// <summary>
/// Design data for one weapon NODE — the Monster-Hunter-style home for a
/// weapon's decoration sockets now, and its upgrade-tree edges later (Phase 2).
///
/// A weapon the player equips is an <see cref="InventoryItem"/> (carrying the
/// firing-pattern Effect). This SO hangs extra gameplay metadata off that item
/// without editing the shared inventory package: which decoration sockets it
/// exposes, and (reserved) which weapons it can be forged into. Resolved from
/// the equipped weapon item via GameManager's weapon database.
/// </summary>
[CreateAssetMenu(fileName = "New WeaponData", menuName = "Pixygon/Dreadwager/Weapon Data")]
public class WeaponData : ScriptableObject {
    [Tooltip("The equippable InventoryItem this node corresponds to. Must be the same asset crafted at the weaponsmith.")]
    public InventoryItem _weaponItem;

    [Tooltip("The Recipe to forge/upgrade INTO this weapon — its _result holds the materials, funds cost, " +
             "and result item. For an upgrade, include the previous weapon in the recipe's required items.")]
    public Recipe _recipe;

    [Tooltip("Decoration sockets this weapon exposes — one entry per socket (0–3 typically, more allowed). " +
             "Each entry is that socket's SHAPE; a decoration fits only a socket of its own shape. " +
             "Leave the array empty for a weapon with no sockets.")]
    public SocketShape[] _socketShapes;

    [Header("Phase 2 — weapon upgrade tree (reserved)")]
    [Tooltip("Weapon nodes this one can be forged into. Each edge will carry a material/corruption cost. Unused for now.")]
    public WeaponData[] _upgradesTo;

    public int SocketCount => _socketShapes != null ? _socketShapes.Length : 0;

    /// <summary>Authored shape of socket <paramref name="index"/> (Circle if out of range).</summary>
    public SocketShape SocketShapeAt(int index) =>
        _socketShapes != null && index >= 0 && index < _socketShapes.Length ? _socketShapes[index] : SocketShape.Circle;
}
