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
