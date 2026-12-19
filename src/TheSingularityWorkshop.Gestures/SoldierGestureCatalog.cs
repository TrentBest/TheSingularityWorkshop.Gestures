using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Reusable, rig-independent soldier movement procedures. The catalog describes
/// desired local motion only; tactical authority and physical outcomes remain with
/// the consuming simulation and Physics.
/// </summary>
public static class SoldierGestureCatalog
{
    /// <summary>Controlled forward advance with provider-defined weapon support/control anchors.</summary>
    public static GestureDefinition TacticalAdvance { get; } = new(
        "soldier.tactical-advance",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .9f, 0)),
                ("left_foot", At(-.12f, 0, 0)), ("right_foot", At(.12f, 0, 0)),
                ("left_hand", At(-.25f, 1.15f, .25f)), ("right_hand", At(.25f, 1.15f, .25f))),
            Frame(.5d,
                ("root", At(0, 0, .45f)), ("pelvis", At(0, .88f, .45f)),
                ("left_foot", At(-.12f, 0, .62f)), ("right_foot", At(.12f, 0, .28f)),
                ("left_hand", At(-.25f, 1.13f, .7f)), ("right_hand", At(.25f, 1.13f, .7f))),
            Frame(1d,
                ("root", At(0, 0, .9f)), ("pelvis", At(0, .9f, .9f)),
                ("left_foot", At(-.12f, 0, .78f)), ("right_foot", At(.12f, 0, 1.02f)),
                ("left_hand", At(-.25f, 1.15f, 1.15f)), ("right_hand", At(.25f, 1.15f, 1.15f)))
        ],
        [
            new GestureAnchor("weapon-support", "left_hand", At(0, 0, 0)),
            new GestureAnchor("weapon-control", "right_hand", At(0, 0, 0))
        ]);

    /// <summary>One normalized alternating-foot march cycle with reciprocal arm swing.</summary>
    public static GestureDefinition March { get; } = new(
        "soldier.march",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .9f, 0)),
                ("left_foot", At(-.12f, 0, 0)), ("right_foot", At(.12f, 0, .22f)),
                ("left_hand", At(-.25f, .72f, .18f)), ("right_hand", At(.25f, 1.18f, .18f))),
            Frame(.25d,
                ("root", At(0, 0, .22f)), ("pelvis", At(0, .92f, .22f)),
                ("left_foot", At(-.12f, .10f, .42f)), ("right_foot", At(.12f, 0, .22f)),
                ("left_hand", At(-.25f, 1.18f, .40f)), ("right_hand", At(.25f, .72f, .40f))),
            Frame(.5d,
                ("root", At(0, 0, .5f)), ("pelvis", At(0, .9f, .5f)),
                ("left_foot", At(-.12f, 0, .42f)), ("right_foot", At(.12f, .10f, .82f)),
                ("left_hand", At(-.25f, .72f, .68f)), ("right_hand", At(.25f, 1.18f, .68f))),
            Frame(.75d,
                ("root", At(0, 0, .76f)), ("pelvis", At(0, .92f, .76f)),
                ("left_foot", At(-.12f, 0, .82f)), ("right_foot", At(.12f, .10f, 1.02f)),
                ("left_hand", At(-.25f, 1.18f, .92f)), ("right_hand", At(.25f, .72f, .92f))),
            Frame(1d,
                ("root", At(0, 0, 1f)), ("pelvis", At(0, .9f, 1f)),
                ("left_foot", At(-.12f, 0, .82f)), ("right_foot", At(.12f, 0, 1.22f)),
                ("left_hand", At(-.25f, .72f, 1.18f)), ("right_hand", At(.25f, 1.18f, 1.18f)))
        ]);

    /// <summary>Decelerates into a stable halt without owning the caller's world velocity.</summary>
    public static GestureDefinition ControlledHalt { get; } = new(
        "soldier.controlled-halt",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .9f, 0)),
                ("left_foot", At(-.12f, 0, .10f)), ("right_foot", At(.12f, 0, .34f)),
                ("left_hand", At(-.25f, .8f, .25f)), ("right_hand", At(.25f, .8f, .25f))),
            Frame(.5d,
                ("root", At(0, 0, .18f)), ("pelvis", At(0, .9f, .18f)),
                ("left_foot", At(-.12f, 0, .18f)), ("right_foot", At(.12f, 0, .44f)),
                ("left_hand", At(-.25f, .78f, .28f)), ("right_hand", At(.25f, .78f, .28f))),
            Frame(1d,
                ("root", At(0, 0, .18f)), ("pelvis", At(0, .9f, .18f)),
                ("left_foot", At(-.12f, 0, .18f)), ("right_foot", At(.12f, 0, .18f)),
                ("left_hand", At(-.25f, .78f, .18f)), ("right_hand", At(.25f, .78f, .18f)))
        ]);

    /// <summary>Raises the right hand to a salute, holds briefly, then returns it to rest.</summary>
    public static GestureDefinition Salute { get; } = new(
        "soldier.salute",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .9f, 0)),
                ("head", At(0, 1.55f, .08f)),
                ("left_hand", At(-.25f, .78f, .12f)), ("right_hand", At(.25f, .78f, .12f))),
            Frame(.5d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .9f, 0)),
                ("head", At(0, 1.55f, .08f)),
                ("left_hand", At(-.25f, .78f, .12f)), ("right_hand", At(.20f, 1.62f, .18f))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .9f, 0)),
                ("head", At(0, 1.55f, .08f)),
                ("left_hand", At(-.25f, .78f, .12f)), ("right_hand", At(.25f, .78f, .12f)))
        ]);

    private static GestureKeyframe Frame(
        double time,
        params (string Name, PoseTransform Transform)[] transforms) =>
        new(time, transforms.ToDictionary(item => item.Name, item => item.Transform, StringComparer.Ordinal));

    private static PoseTransform At(float x, float y, float z) =>
        new(new Vector3(x, y, z), Quaternion.Identity, Vector3.One);
}
