using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Initial reusable soccer/player-action procedures and ball-flight intent fixtures.
/// These are rig-neutral named local-transform tracks; they do not own match decisions,
/// ball forces, collision, fouls, or achieved physical outcomes.
/// </summary>
public static class SoccerGestureCatalog
{
    /// <summary>Grounded inside-foot pass with a planted support foot and compact follow-through.</summary>
    public static GestureDefinition Pass { get; } = new(
        "soccer.pass",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .92f, 0)), ("torso", At(0, 1.38f, 0)),
                ("head", At(0, 1.82f, .04f)), ("support_foot", At(-.16f, 0, .02f)),
                ("striking_knee", At(.16f, .48f, -.22f)), ("striking_foot", At(.16f, .02f, -.42f)),
                ("left_hand", At(-.48f, 1.28f, .02f)), ("right_hand", At(.48f, 1.28f, .02f))),
            Frame(.25d,
                ("root", At(0, 0, .06f)), ("pelvis", At(0, .93f, .06f)), ("torso", At(0, 1.39f, .08f)),
                ("head", At(0, 1.83f, .10f)), ("support_foot", At(-.16f, 0, .38f)),
                ("striking_knee", At(.16f, .56f, -.32f)), ("striking_foot", At(.16f, .08f, -.62f)),
                ("left_hand", At(-.55f, 1.30f, .12f)), ("right_hand", At(.55f, 1.30f, .12f))),
            Frame(.5d,
                ("root", At(0, 0, .10f)), ("pelvis", At(0, .94f, .10f)), ("torso", At(0, 1.42f, .10f)),
                ("head", At(0, 1.84f, .12f)), ("support_foot", At(-.16f, 0, .46f)),
                ("striking_knee", At(.16f, .48f, .02f)), ("striking_foot", At(.16f, .10f, .16f)),
                ("left_hand", At(-.58f, 1.30f, .18f)), ("right_hand", At(.58f, 1.30f, .18f))),
            Frame(.75d,
                ("root", At(0, 0, .30f)), ("pelvis", At(0, .94f, .30f)), ("torso", At(0, 1.40f, .34f)),
                ("head", At(0, 1.83f, .34f)), ("support_foot", At(-.16f, 0, .46f)),
                ("striking_knee", At(.16f, .42f, .56f)), ("striking_foot", At(.16f, .18f, .82f)),
                ("left_hand", At(-.52f, 1.26f, .36f)), ("right_hand", At(.52f, 1.26f, .36f))),
            Frame(1d,
                ("root", At(0, 0, .38f)), ("pelvis", At(0, .93f, .38f)), ("torso", At(0, 1.39f, .38f)),
                ("head", At(0, 1.83f, .40f)), ("support_foot", At(-.16f, 0, .58f)),
                ("striking_knee", At(.16f, .48f, .58f)), ("striking_foot", At(.16f, .02f, .62f)),
                ("left_hand", At(-.48f, 1.28f, .38f)), ("right_hand", At(.48f, 1.28f, .38f)))
        ],
        [new GestureAnchor("ball-contact", "striking_foot", PoseTransform.Identity)]);

    /// <summary>Longer backswing and stronger whole-body drive for a shot.</summary>
    public static GestureDefinition Shot { get; } = new(
        "soccer.shot",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("torso", At(0, 1.42f, -.08f, .08f)),
                ("head", At(0, 1.86f, -.04f)), ("support_foot", At(-.18f, 0, .02f)),
                ("striking_knee", At(.18f, .52f, -.42f)), ("striking_foot", At(.18f, .04f, -.78f, -.18f)),
                ("left_hand", At(-.58f, 1.32f, -.08f)), ("right_hand", At(.58f, 1.32f, -.08f))),
            Frame(.25d,
                ("root", At(0, 0, .02f)), ("pelvis", At(0, .94f, .02f)), ("torso", At(0, 1.46f, -.16f, .18f)),
                ("head", At(0, 1.88f, -.12f)), ("support_foot", At(-.18f, 0, .48f)),
                ("striking_knee", At(.18f, .72f, -.48f)), ("striking_foot", At(.18f, .06f, -1.02f, -.35f)),
                ("left_hand", At(-.68f, 1.38f, -.12f)), ("right_hand", At(.68f, 1.38f, -.12f))),
            Frame(.5d,
                ("root", At(0, 0, .16f)), ("pelvis", At(0, .98f, .16f)), ("torso", At(0, 1.50f, .12f, -.10f)),
                ("head", At(0, 1.90f, .18f)), ("support_foot", At(-.18f, 0, .56f)),
                ("striking_knee", At(.18f, .60f, .06f)), ("striking_foot", At(.18f, .12f, .22f)),
                ("left_hand", At(-.72f, 1.38f, .24f)), ("right_hand", At(.72f, 1.38f, .24f))),
            Frame(.75d,
                ("root", At(0, 0, .54f)), ("pelvis", At(0, .98f, .54f)), ("torso", At(0, 1.50f, .70f, -.20f)),
                ("head", At(0, 1.90f, .74f)), ("support_foot", At(-.18f, 0, .56f)),
                ("striking_knee", At(.18f, .54f, .92f)), ("striking_foot", At(.18f, .34f, 1.36f, -.12f)),
                ("left_hand", At(-.72f, 1.34f, .78f)), ("right_hand", At(.72f, 1.34f, .78f))),
            Frame(1d,
                ("root", At(0, 0, .68f)), ("pelvis", At(0, .95f, .68f)), ("torso", At(0, 1.42f, .68f)),
                ("head", At(0, 1.86f, .70f)), ("support_foot", At(-.18f, 0, .74f)),
                ("striking_knee", At(.18f, .50f, .78f)), ("striking_foot", At(.18f, .02f, .82f)),
                ("left_hand", At(-.58f, 1.30f, .68f)), ("right_hand", At(.58f, 1.30f, .68f)))
        ],
        [new GestureAnchor("ball-contact", "striking_foot", PoseTransform.Identity)]);

    /// <summary>High chambered martial-arts kick with guard, extension, counterbalance, and retraction.</summary>
    public static GestureDefinition KungFuKick { get; } = new(
        "soccer.kung-fu-kick",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("torso", At(0, 1.42f, 0)),
                ("head", At(0, 1.86f, .02f)), ("support_foot", At(-.18f, 0, 0)),
                ("striking_knee", At(.18f, .52f, -.18f)), ("striking_foot", At(.18f, .02f, -.36f)),
                ("left_hand", At(-.48f, 1.58f, .20f)), ("right_hand", At(.48f, 1.58f, .20f))),
            Frame(.25d,
                ("root", At(0, 0, -.04f)), ("pelvis", At(0, 1.02f, -.06f, .12f)),
                ("torso", At(0, 1.48f, -.12f, -.18f)), ("head", At(0, 1.92f, -.12f)),
                ("support_foot", At(-.18f, 0, .12f)), ("striking_knee", At(.18f, 1.02f, .12f, -.45f)),
                ("striking_foot", At(.18f, .66f, -.10f, -.35f)),
                ("left_hand", At(-.72f, 1.72f, .04f)), ("right_hand", At(.72f, 1.72f, .04f))),
            Frame(.5d,
                ("root", At(0, 0, .02f)), ("pelvis", At(0, 1.08f, .08f, .20f)),
                ("torso", At(0, 1.56f, .12f, -.30f)), ("head", At(0, 1.98f, .20f)),
                ("support_foot", At(-.18f, 0, .28f)), ("striking_knee", At(.18f, 1.28f, .48f, -.90f)),
                ("striking_foot", At(.18f, 1.92f, .92f, -.65f)),
                ("left_hand", At(-.82f, 1.78f, .24f)), ("right_hand", At(.82f, 1.78f, .24f))),
            Frame(.75d,
                ("root", At(0, 0, .04f)), ("pelvis", At(0, 1.02f, .18f, .12f)),
                ("torso", At(0, 1.48f, .20f, -.16f)), ("head", At(0, 1.92f, .26f)),
                ("support_foot", At(-.18f, 0, .32f)), ("striking_knee", At(.18f, .94f, .30f, -.40f)),
                ("striking_foot", At(.18f, 1.28f, .70f, -.25f)),
                ("left_hand", At(-.72f, 1.70f, .24f)), ("right_hand", At(.72f, 1.70f, .24f))),
            Frame(1d,
                ("root", At(0, 0, .10f)), ("pelvis", At(0, .94f, .10f)), ("torso", At(0, 1.42f, .10f)),
                ("head", At(0, 1.86f, .12f)), ("support_foot", At(-.18f, 0, .38f)),
                ("striking_knee", At(.18f, .52f, .12f)), ("striking_foot", At(.18f, .02f, .02f)),
                ("left_hand", At(-.48f, 1.58f, .18f)), ("right_hand", At(.48f, 1.58f, .18f)))
        ],
        [new GestureAnchor("impact-point", "striking_foot", PoseTransform.Identity)]);

    /// <summary>Protective flinch: head ducks while both forearms rise toward the face.</summary>
    public static GestureDefinition FaceProtection { get; } = new(
        "soccer.face-protection",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("torso", At(0, 1.42f, 0)), ("head", At(0, 1.86f, .02f)),
                ("left_hand", At(-.48f, 1.20f, .12f)), ("right_hand", At(.48f, 1.20f, .12f))),
            Frame(.25d,
                ("root", At(0, 0, -.02f)), ("torso", At(0, 1.40f, -.06f, .08f)), ("head", At(0, 1.66f, -.14f, .18f)),
                ("left_hand", At(-.30f, 1.70f, .18f)), ("right_hand", At(.30f, 1.70f, .18f))),
            Frame(.5d,
                ("root", At(0, 0, -.06f)), ("torso", At(0, 1.38f, -.10f, .12f)), ("head", At(0, 1.58f, -.20f, .25f)),
                ("left_hand", At(-.24f, 1.82f, .22f)), ("right_hand", At(.24f, 1.82f, .22f))),
            Frame(1d,
                ("root", At(0, 0, -.02f)), ("torso", At(0, 1.42f, 0)), ("head", At(0, 1.84f, .02f)),
                ("left_hand", At(-.48f, 1.20f, .12f)), ("right_hand", At(.48f, 1.20f, .12f)))
        ]);

    /// <summary>Two-handed raised guard that can be selected after a perceived close-range threat.</summary>
    public static GestureDefinition HandsUpGuard { get; } = new(
        "soccer.hands-up-guard",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("torso", At(0, 1.42f, 0)), ("head", At(0, 1.86f, .02f)),
                ("left_hand", At(-.48f, 1.20f, .12f)), ("right_hand", At(.48f, 1.20f, .12f))),
            Frame(.5d,
                ("root", At(0, 0, 0)), ("torso", At(0, 1.42f, -.02f)), ("head", At(0, 1.86f, 0)),
                ("left_hand", At(-.42f, 1.92f, .16f)), ("right_hand", At(.42f, 1.92f, .16f))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("torso", At(0, 1.42f, -.02f)), ("head", At(0, 1.86f, 0)),
                ("left_hand", At(-.42f, 1.92f, .16f)), ("right_hand", At(.42f, 1.92f, .16f)))
        ]);

    /// <summary>Player throw-in setup, overhead release, and follow-through; Physics resolves the ball.</summary>
    public static GestureDefinition ThrowIn { get; } = new(
        "soccer.throw-in",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("torso", At(0, 1.42f, -.08f, .10f)),
                ("head", At(0, 1.86f, -.04f)), ("left_hand", At(-.30f, 1.92f, -.22f)),
                ("right_hand", At(.30f, 1.92f, -.22f))),
            Frame(.35d,
                ("root", At(0, 0, -.02f)), ("pelvis", At(0, .96f, -.04f)), ("torso", At(0, 1.48f, -.24f, .20f)),
                ("head", At(0, 1.92f, -.18f)), ("left_hand", At(-.24f, 2.12f, -.36f)),
                ("right_hand", At(.24f, 2.12f, -.36f))),
            Frame(.65d,
                ("root", At(0, 0, .12f)), ("pelvis", At(0, .96f, .12f)), ("torso", At(0, 1.50f, .42f, -.22f)),
                ("head", At(0, 1.92f, .46f)), ("left_hand", At(-.22f, 2.02f, .86f)),
                ("right_hand", At(.22f, 2.02f, .86f))),
            Frame(1d,
                ("root", At(0, 0, .18f)), ("pelvis", At(0, .94f, .18f)), ("torso", At(0, 1.42f, .28f)),
                ("head", At(0, 1.86f, .30f)), ("left_hand", At(-.34f, 1.62f, .72f)),
                ("right_hand", At(.34f, 1.62f, .72f)))
        ],
        [
            new GestureAnchor("ball-release-left", "left_hand", PoseTransform.Identity),
            new GestureAnchor("ball-release-right", "right_hand", PoseTransform.Identity)
        ]);

    /// <summary>Brief backward recoil and protective arm response to an unexpected contact.</summary>
    public static GestureDefinition Recoil { get; } = new(
        "soccer.recoil",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("torso", At(0, 1.42f, 0)), ("head", At(0, 1.86f, .02f)),
                ("left_hand", At(-.48f, 1.20f, .12f)), ("right_hand", At(.48f, 1.20f, .12f))),
            Frame(.35d,
                ("root", At(0, 0, -.18f)), ("torso", At(0, 1.42f, -.28f, .18f)),
                ("head", At(0, 1.84f, -.34f, .24f)), ("left_hand", At(-.38f, 1.72f, -.16f)),
                ("right_hand", At(.38f, 1.72f, -.16f))),
            Frame(.7d,
                ("root", At(0, 0, -.24f)), ("torso", At(0, 1.40f, -.34f, .12f)),
                ("head", At(0, 1.82f, -.38f, .18f)), ("left_hand", At(-.52f, 1.58f, -.20f)),
                ("right_hand", At(.52f, 1.58f, -.20f))),
            Frame(1d,
                ("root", At(0, 0, -.08f)), ("torso", At(0, 1.42f, -.08f)),
                ("head", At(0, 1.86f, 0)), ("left_hand", At(-.48f, 1.28f, .02f)),
                ("right_hand", At(.48f, 1.28f, .02f)))
        ]);

    /// <summary>Balance recovery with counter-swinging arms and a corrective step.</summary>
    public static GestureDefinition StumbleRecovery { get; } = new(
        "soccer.stumble-recovery",
        [
            Frame(0d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("torso", At(0, 1.42f, 0)),
                ("head", At(0, 1.86f, .02f)), ("support_foot", At(-.16f, 0, 0)),
                ("striking_foot", At(.16f, 0, .18f)), ("left_hand", At(-.48f, 1.28f, 0)),
                ("right_hand", At(.48f, 1.28f, 0))),
            Frame(.3d,
                ("root", At(.08f, 0, -.18f)), ("pelvis", At(.08f, .86f, -.18f, .12f)),
                ("torso", At(.12f, 1.30f, -.28f, .28f)), ("head", At(.14f, 1.74f, -.34f)),
                ("support_foot", At(-.16f, 0, -.12f)), ("striking_foot", At(.22f, .08f, .54f)),
                ("left_hand", At(-.82f, 1.52f, -.18f)), ("right_hand", At(.72f, 1.70f, -.12f))),
            Frame(.65d,
                ("root", At(-.04f, 0, -.08f)), ("pelvis", At(-.04f, .92f, -.08f)),
                ("torso", At(-.02f, 1.40f, -.02f, -.10f)), ("head", At(0, 1.84f, .02f)),
                ("support_foot", At(-.16f, 0, .02f)), ("striking_foot", At(.16f, 0, .48f)),
                ("left_hand", At(-.64f, 1.44f, .10f)), ("right_hand", At(.64f, 1.48f, .10f))),
            Frame(1d,
                ("root", At(0, 0, 0)), ("pelvis", At(0, .94f, 0)), ("torso", At(0, 1.42f, 0)),
                ("head", At(0, 1.86f, .02f)), ("support_foot", At(-.16f, 0, 0)),
                ("striking_foot", At(.16f, 0, .18f)), ("left_hand", At(-.48f, 1.28f, 0)),
                ("right_hand", At(.48f, 1.28f, 0)))
        ]);

    /// <summary>Ordered pass phases with an explicit striking-foot/ball contact window.</summary>
    public static GestureActionProcedure PassAction { get; } = new(
        "soccer.pass.action",
        "1",
        [
            new GestureActionPhase("backswing", 0, "striking_foot", "ball-contact", 0d, .42d, "pass-backswing-complete"),
            new GestureActionPhase("contact", 1, "striking_foot", "ball-contact", .42d, .58d, "pass-ball-contact-observed"),
            new GestureActionPhase("follow-through", 2, "striking_foot", "ball-contact", .58d, 1d, "pass-follow-through-complete")
        ]);

    /// <summary>Shot phases expose a longer contact window for the consumer's Physics adapter.</summary>
    public static GestureActionProcedure ShotAction { get; } = new(
        "soccer.shot.action",
        "1",
        [
            new GestureActionPhase("backswing", 0, "striking_foot", "ball-contact", 0d, .4d, "shot-backswing-complete"),
            new GestureActionPhase("contact", 1, "striking_foot", "ball-contact", .4d, .62d, "shot-ball-contact-observed"),
            new GestureActionPhase("follow-through", 2, "striking_foot", "ball-contact", .62d, 1d, "shot-follow-through-complete")
        ]);

    /// <summary>Martial-arts kick exposes its own impact effector and timing window.</summary>
    public static GestureActionProcedure KungFuKickAction { get; } = new(
        "soccer.kung-fu-kick.action",
        "1",
        [
            new GestureActionPhase("chamber", 0, "striking_foot", "impact-point", 0d, .42d, "kick-chamber-complete"),
            new GestureActionPhase("impact", 1, "striking_foot", "impact-point", .42d, .66d, "kick-impact-observed"),
            new GestureActionPhase("retraction", 2, "striking_foot", "impact-point", .66d, 1d, "kick-retraction-complete")
        ]);

    /// <summary>Two-hand release phases must be observed within a bounded synchronization skew.</summary>
    public static GestureActionProcedure ThrowInAction { get; } = new(
        "soccer.throw-in.action",
        "1",
        [
            new GestureActionPhase("left-hand-release", 0, "left_hand", "ball-release-left", .35d, .75d, "throw-in-left-release"),
            new GestureActionPhase("right-hand-release", 1, "right_hand", "ball-release-right", .35d, .75d, "throw-in-right-release")
        ],
        [
            new GestureActionSynchronizationGroup(
                "two-hand-ball-release",
                ["left-hand-release", "right-hand-release"],
                maximumTriggerSkewNanoseconds: 50_000_000)
        ]);

    /// <summary>Desired grounded ball path for a pass; Physics resolves the achieved path.</summary>
    public static GestureDefinition BallGroundPassIntent { get; } = new(
        "soccer.ball-ground-pass-intent",
        [
            Frame(0d, ("ball", At(0, .11f, 0))),
            Frame(.25d, ("ball", At(0, .11f, 1.8f))),
            Frame(.5d, ("ball", At(.02f, .11f, 4.2f))),
            Frame(.75d, ("ball", At(.03f, .11f, 6.5f))),
            Frame(1d, ("ball", At(.03f, .11f, 8f)))
        ]);

    /// <summary>Desired lofted ball path for a shot; Physics resolves launch, drag, gravity, and contact.</summary>
    public static GestureDefinition BallLoftedShotIntent { get; } = new(
        "soccer.ball-lofted-shot-intent",
        [
            Frame(0d, ("ball", At(0, .11f, 0))),
            Frame(.25d, ("ball", At(0, .92f, 2.2f))),
            Frame(.5d, ("ball", At(.04f, 1.85f, 5.2f))),
            Frame(.75d, ("ball", At(.08f, 1.48f, 8.6f))),
            Frame(1d, ("ball", At(.12f, .38f, 12f)))
        ]);

    private static GestureKeyframe Frame(
        double time,
        params (string Name, PoseTransform Transform)[] transforms) =>
        new(time, transforms.ToDictionary(item => item.Name, item => item.Transform, StringComparer.Ordinal));

    private static PoseTransform At(
        float x,
        float y,
        float z,
        float pitch = 0f,
        float yaw = 0f,
        float roll = 0f) =>
        new(new Vector3(x, y, z),
            Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll),
            Vector3.One);
}
