using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Small, reusable canid procedure examples for quadruped consumers.
/// Channel names are provisional procedure-local identities, not a canonical skeleton.
/// </summary>
public static class CanidGestureCatalog
{
    /// <summary>
    /// A closed, five-keyframe stylized fox stride cycle. Root translation is deliberately
    /// unchanged: locomotion distance and endpoint reversal belong to the consumer/world owner.
    /// </summary>
    public static GestureDefinition FoxWalk { get; } = new(
        "fox.walk.reference",
        [
            Frame(0d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .32f, -.18f)),
                ("spine", P(0, .42f, 0)), ("neck", P(0, .48f, .20f)),
                ("head", P(0, .54f, .34f, -.02f)),
                ("forelimb_left", P(-.15f, .18f, .20f, .08f)),
                ("forelimb_right", P(.15f, .18f, .20f, -.08f)),
                ("forepaw_left", P(-.15f, .02f, .34f)),
                ("forepaw_right", P(.15f, .02f, .02f)),
                ("hindlimb_left", P(-.13f, .18f, -.22f, -.08f)),
                ("hindlimb_right", P(.13f, .18f, -.22f, .08f)),
                ("hindpaw_left", P(-.13f, .02f, -.36f)),
                ("hindpaw_right", P(.13f, .02f, -.12f)),
                ("tail_01", P(0, .42f, -.34f, .12f)),
                ("tail_02", P(0, .52f, -.56f, .22f))),
            Frame(.25d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .34f, -.10f, -.03f)),
                ("spine", P(0, .44f, .06f, -.02f)), ("neck", P(0, .50f, .25f)),
                ("head", P(0, .56f, .39f, -.02f)),
                ("forelimb_left", P(-.15f, .18f, .38f, -.18f)),
                ("forelimb_right", P(.15f, .18f, .04f, .12f)),
                ("forepaw_left", P(-.15f, .10f, .54f)),
                ("forepaw_right", P(.15f, .02f, .16f)),
                ("hindlimb_left", P(-.13f, .18f, -.38f, .16f)),
                ("hindlimb_right", P(.13f, .18f, -.06f, -.12f)),
                ("hindpaw_left", P(-.13f, .02f, -.52f)),
                ("hindpaw_right", P(.13f, .02f, .04f)),
                ("tail_01", P(0, .44f, -.26f, .16f)),
                ("tail_02", P(0, .54f, -.48f, .28f))),
            Frame(.5d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .32f, -.18f)),
                ("spine", P(0, .42f, 0)), ("neck", P(0, .48f, .20f)),
                ("head", P(0, .54f, .34f, .02f)),
                ("forelimb_left", P(-.15f, .18f, .20f, -.08f)),
                ("forelimb_right", P(.15f, .18f, .20f, .08f)),
                ("forepaw_left", P(-.15f, .02f, .02f)),
                ("forepaw_right", P(.15f, .02f, .34f)),
                ("hindlimb_left", P(-.13f, .18f, -.22f, .08f)),
                ("hindlimb_right", P(.13f, .18f, -.22f, -.08f)),
                ("hindpaw_left", P(-.13f, .02f, -.12f)),
                ("hindpaw_right", P(.13f, .02f, -.36f)),
                ("tail_01", P(0, .42f, -.34f, -.12f)),
                ("tail_02", P(0, .52f, -.56f, -.22f))),
            Frame(.75d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .34f, -.10f, .03f)),
                ("spine", P(0, .44f, .06f, .02f)), ("neck", P(0, .50f, .25f)),
                ("head", P(0, .56f, .39f, .02f)),
                ("forelimb_left", P(-.15f, .18f, .04f, .12f)),
                ("forelimb_right", P(.15f, .18f, .38f, -.18f)),
                ("forepaw_left", P(-.15f, .02f, .16f)),
                ("forepaw_right", P(.15f, .10f, .54f)),
                ("hindlimb_left", P(-.13f, .18f, -.06f, -.12f)),
                ("hindlimb_right", P(.13f, .18f, -.38f, .16f)),
                ("hindpaw_left", P(-.13f, .02f, .04f)),
                ("hindpaw_right", P(.13f, .02f, -.52f)),
                ("tail_01", P(0, .44f, -.26f, -.16f)),
                ("tail_02", P(0, .54f, -.48f, -.28f))),
            Frame(1d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .32f, -.18f)),
                ("spine", P(0, .42f, 0)), ("neck", P(0, .48f, .20f)),
                ("head", P(0, .54f, .34f, -.02f)),
                ("forelimb_left", P(-.15f, .18f, .20f, .08f)),
                ("forelimb_right", P(.15f, .18f, .20f, -.08f)),
                ("forepaw_left", P(-.15f, .02f, .34f)),
                ("forepaw_right", P(.15f, .02f, .02f)),
                ("hindlimb_left", P(-.13f, .18f, -.22f, -.08f)),
                ("hindlimb_right", P(.13f, .18f, -.22f, .08f)),
                ("hindpaw_left", P(-.13f, .02f, -.36f)),
                ("hindpaw_right", P(.13f, .02f, -.12f)),
                ("tail_01", P(0, .42f, -.34f, .12f)),
                ("tail_02", P(0, .52f, -.56f, .22f)))
        ]);

    /// <summary>
    /// A reusable stylized fox leap request with crouch, airborne tuck, landing reach,
    /// and recovery phases. Root translation remains fixed; the consumer owns trajectory,
    /// obstacle clearance, contact, and achieved landing.
    /// </summary>
    public static GestureDefinition FoxLeap { get; } = new(
        "fox.leap.reference",
        [
            // 0.00 — crouch and load the hindquarters.
            Frame(0d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .27f, -.20f, .12f)),
                ("spine", P(0, .38f, -.02f, .06f)), ("neck", P(0, .45f, .18f, -.04f)),
                ("head", P(0, .51f, .32f, -.06f)),
                ("forelimb_left", P(-.15f, .16f, .18f, .22f)),
                ("forelimb_right", P(.15f, .16f, .18f, .22f)),
                ("forepaw_left", P(-.15f, .02f, .28f)),
                ("forepaw_right", P(.15f, .02f, .28f)),
                ("hindlimb_left", P(-.13f, .15f, -.20f, -.32f)),
                ("hindlimb_right", P(.13f, .15f, -.20f, -.32f)),
                ("hindpaw_left", P(-.13f, .02f, -.34f)),
                ("hindpaw_right", P(.13f, .02f, -.34f)),
                ("tail_01", P(0, .38f, -.34f, -.12f)),
                ("tail_02", P(0, .48f, -.56f, -.22f))),
            // 0.25 — tuck the limbs during the airborne presentation interval.
            Frame(.25d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .42f, -.16f, -.08f)),
                ("spine", P(0, .54f, .02f, -.04f)), ("neck", P(0, .62f, .22f, .06f)),
                ("head", P(0, .68f, .36f, .02f)),
                ("forelimb_left", P(-.15f, .34f, .16f, .72f)),
                ("forelimb_right", P(.15f, .34f, .16f, .72f)),
                ("forepaw_left", P(-.15f, .22f, .30f)),
                ("forepaw_right", P(.15f, .22f, .30f)),
                ("hindlimb_left", P(-.13f, .32f, -.18f, .88f)),
                ("hindlimb_right", P(.13f, .32f, -.18f, .88f)),
                ("hindpaw_left", P(-.13f, .20f, -.30f)),
                ("hindpaw_right", P(.13f, .20f, -.30f)),
                ("tail_01", P(0, .56f, -.30f, .22f)),
                ("tail_02", P(0, .66f, -.52f, .34f))),
            // 0.65 — extend forepaws toward the consumer-defined landing region.
            Frame(.65d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .34f, -.14f, -.02f)),
                ("spine", P(0, .46f, .02f, -.02f)), ("neck", P(0, .54f, .22f, -.10f)),
                ("head", P(0, .60f, .36f, -.08f)),
                ("forelimb_left", P(-.15f, .24f, .32f, -.28f)),
                ("forelimb_right", P(.15f, .24f, .32f, -.28f)),
                ("forepaw_left", P(-.15f, .08f, .50f)),
                ("forepaw_right", P(.15f, .08f, .50f)),
                ("hindlimb_left", P(-.13f, .22f, -.22f, .42f)),
                ("hindlimb_right", P(.13f, .22f, -.22f, .42f)),
                ("hindpaw_left", P(-.13f, .06f, -.38f)),
                ("hindpaw_right", P(.13f, .06f, -.38f)),
                ("tail_01", P(0, .48f, -.30f, -.10f)),
                ("tail_02", P(0, .58f, -.52f, -.18f))),
            // 1.00 — recover to the closed stride reference pose.
            Frame(1d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .32f, -.18f)),
                ("spine", P(0, .42f, 0)), ("neck", P(0, .48f, .20f)),
                ("head", P(0, .54f, .34f, -.02f)),
                ("forelimb_left", P(-.15f, .18f, .20f, .08f)),
                ("forelimb_right", P(.15f, .18f, .20f, -.08f)),
                ("forepaw_left", P(-.15f, .02f, .34f)),
                ("forepaw_right", P(.15f, .02f, .02f)),
                ("hindlimb_left", P(-.13f, .18f, -.22f, -.08f)),
                ("hindlimb_right", P(.13f, .18f, -.22f, .08f)),
                ("hindpaw_left", P(-.13f, .02f, -.36f)),
                ("hindpaw_right", P(.13f, .02f, -.12f)),
                ("tail_01", P(0, .42f, -.34f, .12f)),
                ("tail_02", P(0, .52f, -.56f, .22f)))
        ]);

    /// <summary>A quiet resting pose with no implied wake-up or behavior transition.</summary>
    public static GestureDefinition DogRest { get; } = new(
        "dog.rest.reference",
        [
            Frame(0d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .18f, -.22f)),
                ("spine", P(0, .30f, -.02f)), ("neck", P(0, .34f, .20f, .10f)),
                ("head", P(0, .38f, .34f, .14f)),
                ("forelimb_left", P(-.16f, .10f, .20f, .55f)),
                ("forelimb_right", P(.16f, .10f, .20f, .55f)),
                ("forepaw_left", P(-.16f, .02f, .30f)),
                ("forepaw_right", P(.16f, .02f, .30f)),
                ("hindlimb_left", P(-.14f, .10f, -.24f, .45f)),
                ("hindlimb_right", P(.14f, .10f, -.24f, .45f)),
                ("hindpaw_left", P(-.14f, .02f, -.30f)),
                ("hindpaw_right", P(.14f, .02f, -.30f)),
                ("tail_01", P(0, .24f, -.36f)),
                ("tail_02", P(0, .22f, -.52f))),
            Frame(1d,
                ("root", P(0, 0, 0)), ("pelvis", P(0, .18f, -.22f)),
                ("spine", P(0, .30f, -.02f)), ("neck", P(0, .34f, .20f, .10f)),
                ("head", P(0, .38f, .34f, .14f)),
                ("forelimb_left", P(-.16f, .10f, .20f, .55f)),
                ("forelimb_right", P(.16f, .10f, .20f, .55f)),
                ("forepaw_left", P(-.16f, .02f, .30f)),
                ("forepaw_right", P(.16f, .02f, .30f)),
                ("hindlimb_left", P(-.14f, .10f, -.24f, .45f)),
                ("hindlimb_right", P(.14f, .10f, -.24f, .45f)),
                ("hindpaw_left", P(-.14f, .02f, -.30f)),
                ("hindpaw_right", P(.14f, .02f, -.30f)),
                ("tail_01", P(0, .24f, -.36f)),
                ("tail_02", P(0, .22f, -.52f)))
        ]);

    private static GestureKeyframe Frame(
        double time,
        params (string Name, PoseTransform Pose)[] transforms) =>
        new(time, transforms.ToDictionary(item => item.Name, item => item.Pose, StringComparer.Ordinal));

    private static PoseTransform P(float x, float y, float z, float pitch = 0f) =>
        new(new Vector3(x, y, z),
            Quaternion.CreateFromAxisAngle(Vector3.UnitX, pitch),
            Vector3.One);
}
