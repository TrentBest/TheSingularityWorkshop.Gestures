using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// A named interval in a Motion Studio mime procedure. Intervals use normalized
/// Gesture progression and describe authored performance beats, not host lifecycle.
/// </summary>
public sealed record MotionStudioMimePhase(string Id, double StartProgression, double EndProgression);

/// <summary>
/// One reusable, rig-neutral mime procedure plus its authored performance phases.
/// </summary>
public sealed class MotionStudioMimeProcedure
{
    internal MotionStudioMimeProcedure(GestureDefinition gesture, params MotionStudioMimePhase[] phases)
    {
        ArgumentNullException.ThrowIfNull(gesture);
        ArgumentNullException.ThrowIfNull(phases);
        if (phases.Length == 0 || phases.Any(static phase => phase is null))
            throw new ArgumentException("A mime procedure requires non-null phases.", nameof(phases));

        Gesture = gesture;
        Phases = Array.AsReadOnly(phases.ToArray());
    }

    /// <summary>The deterministic local-pose procedure evaluated by the Gestures CPU reference.</summary>
    public GestureDefinition Gesture { get; }

    /// <summary>Ordered authored beats spanning normalized progression zero through one.</summary>
    public IReadOnlyList<MotionStudioMimePhase> Phases { get; }
}

/// <summary>
/// Source-backed Motion Studio mime procedures. Transform names and anchors are provider-local
/// vocabulary, not a universal humanoid rig. Physics/host systems own achieved outcomes.
/// </summary>
public static class MotionStudioMimeGestureCatalog
{
    /// <summary>Palms discover an invisible plane, compress against it, recoil, and inspect the boundary.</summary>
    public static MotionStudioMimeProcedure WallResistance { get; } = new(
        new GestureDefinition("mime.wall-resistance",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("spine", At(0, 1.38f, 0)),
                ("head", At(0, 1.82f, .02f)), ("left_elbow", At(-.34f, 1.22f, -.18f)),
                ("right_elbow", At(.34f, 1.22f, -.18f)), ("left_hand", At(-.42f, 1.18f, -.42f)),
                ("right_hand", At(.42f, 1.18f, -.42f))),
            Frame(.2d,
                ("root", At(0, 0, .12f)), ("pelvis", At(0, .94f, .12f)), ("spine", At(0, 1.38f, .12f)),
                ("head", At(0, 1.82f, .14f)), ("left_elbow", At(-.38f, 1.24f, .02f)),
                ("right_elbow", At(.38f, 1.24f, .02f)), ("left_hand", At(-.48f, 1.20f, .18f)),
                ("right_hand", At(.48f, 1.20f, .18f))),
            Frame(.4d,
                ("root", At(0, 0, .18f)), ("pelvis", At(0, .94f, .18f)), ("spine", At(0, 1.36f, .16f)),
                ("head", At(0, 1.78f, .14f)), ("left_elbow", At(-.46f, 1.28f, .08f)),
                ("right_elbow", At(.46f, 1.28f, .08f)), ("left_hand", At(-.52f, 1.20f, .20f)),
                ("right_hand", At(.52f, 1.20f, .20f))),
            Frame(.65d,
                ("root", At(0, 0, .10f)), ("pelvis", At(0, .90f, .02f)), ("spine", At(0, 1.30f, -.08f)),
                ("head", At(0, 1.74f, -.16f)), ("left_elbow", At(-.52f, 1.22f, .12f)),
                ("right_elbow", At(.52f, 1.22f, .12f)), ("left_hand", At(-.54f, 1.16f, .22f)),
                ("right_hand", At(.54f, 1.16f, .22f))),
            Frame(.82d,
                ("root", At(0, 0, -.02f)), ("pelvis", At(0, .94f, -.04f)), ("spine", At(0, 1.38f, -.02f)),
                ("head", At(0, 1.82f, .02f)), ("left_elbow", At(-.40f, 1.30f, -.12f)),
                ("right_elbow", At(.40f, 1.30f, -.12f)), ("left_hand", At(-.50f, 1.22f, -.28f)),
                ("right_hand", At(.50f, 1.22f, -.28f))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("spine", At(0, 1.38f, 0)),
                ("head", At(0, 1.82f, .02f)), ("left_elbow", At(-.34f, 1.22f, -.18f)),
                ("right_elbow", At(.34f, 1.22f, -.18f)), ("left_hand", At(-.42f, 1.18f, -.42f)),
                ("right_hand", At(.42f, 1.18f, -.42f)))
        ],
        [
            new GestureAnchor("wall.surface", "root", At(0, 1.1f, .2f)),
            new GestureAnchor("wall.contact-left", "left_hand", PoseTransform.Identity),
            new GestureAnchor("wall.contact-right", "right_hand", PoseTransform.Identity)
        ]),
        new MotionStudioMimePhase("approach", 0d, .2d),
        new MotionStudioMimePhase("palms-find-plane", .2d, .4d),
        new MotionStudioMimePhase("compress", .4d, .65d),
        new MotionStudioMimePhase("recoil", .65d, .82d),
        new MotionStudioMimePhase("inspect", .82d, 1d));

    /// <summary>Enters and braces for a lift; the host must move the platform for any real elevation.</summary>
    public static MotionStudioMimeProcedure ElevatorRide { get; } = new(
        new GestureDefinition("mime.elevator-ride",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("spine", At(0, 1.38f, 0)),
                ("head", At(0, 1.82f, 0)), ("left_hand", At(-.42f, 1.18f, 0)),
                ("right_hand", At(.42f, 1.18f, 0)), ("left_foot", At(-.16f, .02f, 0)),
                ("right_foot", At(.16f, .02f, 0))),
            Frame(.2d,
                ("root", At(0, 0, .10f)), ("pelvis", At(0, .94f, .10f)), ("spine", At(0, 1.38f, .10f)),
                ("head", At(0, 1.82f, .10f)), ("left_hand", At(-.42f, 1.18f, .10f)),
                ("right_hand", At(.42f, 1.18f, .10f)), ("left_foot", At(-.16f, .02f, .10f)),
                ("right_foot", At(.16f, .02f, .10f))),
            Frame(.4d,
                ("root", At(0, 0, .10f)), ("pelvis", At(0, .88f, .10f)), ("spine", At(0, 1.34f, .08f)),
                ("head", At(0, 1.78f, .08f)), ("left_hand", At(-.48f, 1.30f, .10f)),
                ("right_hand", At(.48f, 1.30f, .10f)), ("left_foot", At(-.16f, .02f, .10f)),
                ("right_foot", At(.16f, .02f, .10f))),
            Frame(.7d,
                ("root", At(0, 0, .10f)), ("pelvis", At(0, .98f, .10f)), ("spine", At(0, 1.44f, .10f)),
                ("head", At(0, 1.88f, .10f)), ("left_hand", At(-.48f, 1.32f, .10f)),
                ("right_hand", At(.48f, 1.32f, .10f)), ("left_foot", At(-.16f, .02f, .10f)),
                ("right_foot", At(.16f, .02f, .10f))),
            Frame(.85d,
                ("root", At(0, 0, .10f)), ("pelvis", At(0, .94f, .10f)), ("spine", At(0, 1.38f, .10f)),
                ("head", At(0, 1.82f, .10f)), ("left_hand", At(-.42f, 1.18f, .10f)),
                ("right_hand", At(.42f, 1.18f, .10f)), ("left_foot", At(-.16f, .02f, .10f)),
                ("right_foot", At(.16f, .02f, .10f))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("spine", At(0, 1.38f, 0)),
                ("head", At(0, 1.82f, 0)), ("left_hand", At(-.42f, 1.18f, 0)),
                ("right_hand", At(.42f, 1.18f, 0)), ("left_foot", At(-.16f, .02f, 0)),
                ("right_foot", At(.16f, .02f, 0)))
        ],
        [
            new GestureAnchor("lift.platform", "root", PoseTransform.Identity),
            new GestureAnchor("lift.threshold", "root", At(0, 0, .18f)),
            new GestureAnchor("lift.stop", "root", At(0, 0, .10f))
        ]),
        new MotionStudioMimePhase("enter", 0d, .2d),
        new MotionStudioMimePhase("brace", .2d, .4d),
        new MotionStudioMimePhase("rise", .4d, .7d),
        new MotionStudioMimePhase("float-at-stop", .7d, .85d),
        new MotionStudioMimePhase("exit", .85d, 1d));

    /// <summary>Traces a box's extent, tests its lid, folds inside, then theatrically escapes.</summary>
    public static MotionStudioMimeProcedure InvisibleBox { get; } = new(
        new GestureDefinition("mime.invisible-box",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.18f, -.20f)), ("right_hand", At(.42f, 1.18f, -.20f)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0))),
            Frame(.16d,
                ("root", At(0, 0, .04f)), ("spine", At(0, 1.38f, .04f)), ("head", At(0, 1.82f, .04f)),
                ("left_hand", At(-.62f, 1.10f, .08f)), ("right_hand", At(.62f, 1.10f, .08f)),
                ("left_foot", At(-.16f, .02f, .04f)), ("right_foot", At(.16f, .02f, .04f))),
            Frame(.32d,
                ("root", At(0, 0, .08f)), ("spine", At(0, 1.38f, .08f)), ("head", At(0, 1.82f, .08f)),
                ("left_hand", At(-.72f, 1.42f, .08f)), ("right_hand", At(.72f, 1.42f, .08f)),
                ("left_foot", At(-.16f, .02f, .08f)), ("right_foot", At(.16f, .02f, .08f))),
            Frame(.48d,
                ("root", At(0, 0, .08f)), ("spine", At(0, 1.18f, .08f)), ("head", At(0, 1.58f, .08f)),
                ("left_hand", At(-.52f, 1.48f, .10f)), ("right_hand", At(.52f, 1.48f, .10f)),
                ("left_foot", At(-.16f, .02f, .08f)), ("right_foot", At(.16f, .02f, .08f))),
            Frame(.66d,
                ("root", At(0, 0, .12f)), ("spine", At(0, .92f, .12f)), ("head", At(0, 1.36f, .12f)),
                ("left_hand", At(-.48f, .92f, .12f)), ("right_hand", At(.48f, .92f, .12f)),
                ("left_foot", At(-.16f, .02f, .12f)), ("right_foot", At(.16f, .02f, .12f))),
            Frame(.84d,
                ("root", At(0, 0, .02f)), ("spine", At(0, 1.20f, -.08f)), ("head", At(0, 1.62f, -.12f)),
                ("left_hand", At(-.58f, 1.32f, -.14f)), ("right_hand", At(.58f, 1.32f, -.14f)),
                ("left_foot", At(-.16f, .02f, -.04f)), ("right_foot", At(.16f, .02f, -.04f))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.18f, -.20f)), ("right_hand", At(.42f, 1.18f, -.20f)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0)))
        ],
        [
            new GestureAnchor("box.corner-a", "root", At(-.6f, 0, -.6f)),
            new GestureAnchor("box.corner-b", "root", At(.6f, 0, -.6f)),
            new GestureAnchor("box.corner-c", "root", At(.6f, 0, .6f)),
            new GestureAnchor("box.corner-d", "root", At(-.6f, 0, .6f)),
            new GestureAnchor("box.top", "root", At(0, 1.6f, 0)),
            new GestureAnchor("box.interior", "root", At(0, .8f, 0))
        ]),
        new MotionStudioMimePhase("discover-corner", 0d, .16d),
        new MotionStudioMimePhase("trace-edge", .16d, .32d),
        new MotionStudioMimePhase("test-lid", .32d, .48d),
        new MotionStudioMimePhase("climb-in", .48d, .66d),
        new MotionStudioMimePhase("trapped-look", .66d, .84d),
        new MotionStudioMimePhase("escape", .84d, 1d));

    /// <summary>Grips a provider-supplied rope and performs a stylized balance sequence; no balance is solved here.</summary>
    public static MotionStudioMimeProcedure RopeBalance { get; } = new(
        new GestureDefinition("mime.rope-balance",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("spine", At(0, 1.38f, 0)),
                ("head", At(0, 1.82f, 0)), ("left_hand", At(-.42f, 1.18f, -.18f)),
                ("right_hand", At(.42f, 1.18f, -.18f)), ("left_foot", At(-.16f, .02f, 0)),
                ("right_foot", At(.16f, .02f, .12f))),
            Frame(.16d,
                ("root", At(0, 0, .02f)), ("pelvis", At(0, .94f, .02f)), ("spine", At(0, 1.38f, .02f)),
                ("head", At(0, 1.82f, .02f)), ("left_hand", At(-.62f, 1.32f, .08f)),
                ("right_hand", At(.62f, 1.32f, .08f)), ("left_foot", At(-.16f, .02f, .02f)),
                ("right_foot", At(.16f, .02f, .14f))),
            Frame(.32d,
                ("root", At(0, 0, .04f)), ("pelvis", At(0, .94f, .04f)), ("spine", At(0, 1.38f, .04f)),
                ("head", At(0, 1.82f, .04f)), ("left_hand", At(-.66f, 1.36f, .10f)),
                ("right_hand", At(.66f, 1.36f, .10f)), ("left_foot", At(-.16f, .02f, .04f)),
                ("right_foot", At(.16f, .02f, .16f))),
            Frame(.52d,
                ("root", At(0, 0, .04f)), ("pelvis", At(0, .96f, .04f)), ("spine", At(0, 1.38f, .02f)),
                ("head", At(0, 1.82f, 0)), ("left_hand", At(-.78f, 1.28f, .08f)),
                ("right_hand", At(.78f, 1.44f, -.02f)), ("left_foot", At(-.10f, .02f, .08f)),
                ("right_foot", At(.10f, .02f, .12f))),
            Frame(.76d,
                ("root", At(0, 0, -.02f)), ("pelvis", At(0, .88f, -.02f)), ("spine", At(0, 1.28f, -.06f)),
                ("head", At(0, 1.72f, -.10f)), ("left_hand", At(-.58f, 1.32f, -.08f)),
                ("right_hand", At(.58f, 1.32f, -.08f)), ("left_foot", At(-.16f, .02f, -.02f)),
                ("right_foot", At(.16f, .02f, .10f))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("spine", At(0, 1.38f, 0)),
                ("head", At(0, 1.82f, 0)), ("left_hand", At(-.42f, 1.18f, -.18f)),
                ("right_hand", At(.42f, 1.18f, -.18f)), ("left_foot", At(-.16f, .02f, 0)),
                ("right_foot", At(.16f, .02f, .12f)))
        ],
        [
            new GestureAnchor("rope.anchor-a", "root", At(-1.5f, 1.2f, 0)),
            new GestureAnchor("rope.anchor-b", "root", At(1.5f, 1.2f, 0)),
            new GestureAnchor("rope.hand-grip-left", "left_hand", PoseTransform.Identity),
            new GestureAnchor("rope.hand-grip-right", "right_hand", PoseTransform.Identity),
            new GestureAnchor("rope.support-path", "root", At(0, .04f, .06f))
        ]),
        new MotionStudioMimePhase("reach-for-rope", 0d, .16d),
        new MotionStudioMimePhase("grip", .16d, .32d),
        new MotionStudioMimePhase("tension-test", .32d, .52d),
        new MotionStudioMimePhase("balance", .52d, .76d),
        new MotionStudioMimePhase("recover", .76d, .88d),
        new MotionStudioMimePhase("release", .88d, 1d));

    /// <summary>An intentionally absurd observer-frame gag; it is theatrical data, not a coordinate-system bug.</summary>
    public static MotionStudioMimeProcedure DigitalElevatorGlitch { get; } = new(
        new GestureDefinition("mime.digital-elevator-glitch",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.18f, 0)), ("right_hand", At(.42f, 1.18f, 0)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0))),
            Frame(.2d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.18f, .12f)), ("right_hand", At(.42f, 1.18f, .12f)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0))),
            Frame(.4d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.48f, .12f)), ("right_hand", At(.42f, 1.48f, .12f)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0))),
            Frame(.65d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.18f, -.12f)), ("right_hand", At(.42f, 1.18f, -.12f)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0))),
            Frame(.85d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.18f, .12f)), ("right_hand", At(.42f, 1.18f, .12f)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("spine", At(0, 1.38f, 0)), ("head", At(0, 1.82f, 0)),
                ("left_hand", At(-.42f, 1.18f, 0)), ("right_hand", At(.42f, 1.18f, 0)),
                ("left_foot", At(-.16f, .02f, 0)), ("right_foot", At(.16f, .02f, 0)))
        ],
        [
            new GestureAnchor("lift.platform", "root", PoseTransform.Identity),
            new GestureAnchor("lift.frame", "root", At(0, 1.2f, 0)),
            new GestureAnchor("observer.up", "root", At(0, 1f, 0))
        ]),
        new MotionStudioMimePhase("call-lift", 0d, .2d),
        new MotionStudioMimePhase("doors-open-sideways", .2d, .4d),
        new MotionStudioMimePhase("step-through", .4d, .65d),
        new MotionStudioMimePhase("rise-without-moving", .65d, .85d),
        new MotionStudioMimePhase("arrive-upside-down", .85d, .95d),
        new MotionStudioMimePhase("politely-reset", .95d, 1d));

    /// <summary>All source-backed procedures in stable ordinal ID order.</summary>
    public static IReadOnlyList<MotionStudioMimeProcedure> All { get; } =
        Array.AsReadOnly(new[]
        {
            WallResistance, ElevatorRide, InvisibleBox, RopeBalance, DigitalElevatorGlitch
        }.OrderBy(static procedure => procedure.Gesture.Id, StringComparer.Ordinal).ToArray());

    private static GestureKeyframe Frame(
        double time,
        params (string Name, PoseTransform Transform)[] transforms) =>
        new(time, transforms.ToDictionary(static item => item.Name, static item => item.Transform, StringComparer.Ordinal));

    private static PoseTransform At(float x, float y, float z) =>
        new(new Vector3(x, y, z), Quaternion.Identity, Vector3.One);
}
