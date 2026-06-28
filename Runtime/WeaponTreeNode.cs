using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One node in the smithy's <see cref="WeaponTreeView"/> — a single weapon's icon + button.
/// The view instantiates and positions these; this just renders the weapon and reports clicks.
/// Drop on a button prefab and assign the icon / optional selected-frame + owned-mark.
/// </summary>
public class WeaponTreeNode : MonoBehaviour {
    [SerializeField] private Image _icon;
    [SerializeField] private Button _button;
    [Tooltip("Optional highlight shown when this node is the selected one.")]
    [SerializeField] private GameObject _selectedFrame;
    [Tooltip("Optional — shown when the player already owns/crafted this weapon.")]
    [SerializeField] private GameObject _ownedMark;
    [Tooltip("Optional — the locked/mystery state (a '?' + dark tint). Shown when the node is " +
             "locked: the player hasn't built its prerequisite yet, so the weapon stays hidden.")]
    [SerializeField] private GameObject _lockedOverlay;

    public WeaponData Data { get; private set; }
    /// <summary>True while this node is a locked '?' — the view ignores clicks on it.</summary>
    public bool Locked { get; private set; }
    private Action<WeaponTreeNode> _onClick;

    private void Awake() {
        // The lambda reads _onClick at click time, so it's fine that Set() runs after Awake.
        if (_button != null) _button.onClick.AddListener(() => _onClick?.Invoke(this));
    }

    public void Set(WeaponData data, bool owned, bool locked, Action<WeaponTreeNode> onClick) {
        Data = data;
        Locked = locked;
        _onClick = onClick;
        var item = data != null ? data._weaponItem : null;
        if (_icon != null) {
            // Locked nodes hide the weapon entirely — it's a mystery until unlocked.
            _icon.sprite = item != null ? item.Icon : null;
            _icon.enabled = !locked && _icon.sprite != null;
        }
        if (_ownedMark != null) _ownedMark.SetActive(owned && !locked);
        if (_lockedOverlay != null) _lockedOverlay.SetActive(locked);
        if (_button != null) _button.interactable = !locked; // can't inspect a mystery
        SetSelected(false);
    }

    public void SetSelected(bool selected) {
        if (_selectedFrame != null) _selectedFrame.SetActive(selected);
    }
}
