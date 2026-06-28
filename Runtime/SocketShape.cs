/// <summary>
/// The geometric "key" shape of a decoration socket. A decoration only fits a
/// socket whose shape matches its own (exact match) — see
/// <see cref="WeaponData"/> (the weapon's socket shapes) and
/// <see cref="DecorationData"/> (a decoration's shape).
///
/// APPEND-ONLY: these are serialized as integers on weapon/decoration assets, so
/// add new shapes at the END and never reorder or remove existing entries, or
/// already-authored sockets/decorations will silently change shape.
/// </summary>
public enum SocketShape {
    Circle = 0,
    Square = 1,
    Triangle = 2,
    Pentagram = 3,
    Diamond = 4,
    Hexagon = 5,
    Star = 6,
    Crescent = 7,
}
