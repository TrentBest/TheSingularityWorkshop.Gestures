using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Reusable rabbit motion procedures expressed with a provisional quadruped transform vocabulary.
/// These definitions describe requested motion; they do not define a canonical rabbit skeleton or
/// claim physical contact, excavation, balance, or achieved root movement.
/// </summary>
public static class RabbitGestureCatalog
{
    /// <summary>Settled body with independently expressive ears.</summary>
    public static GestureDefinition Listen { get; } = new("rabbit.listen",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.26f,-.12f)), ("head", P(0,.48f,.22f)),
            ("left_ear", P(-.08f,.68f,.18f,-.12f)), ("right_ear", P(.08f,.66f,.16f,.08f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.26f,-.12f)), ("head", P(0,.50f,.24f)),
            ("left_ear", P(-.08f,.76f,.25f,-.34f)), ("right_ear", P(.08f,.72f,.21f,.22f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)))
    ]);

    /// <summary>Gather, hindlimb launch, airborne tuck, forepaw-first contact request, and settle.</summary>
    public static GestureDefinition Hop { get; } = new("rabbit.hop",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.20f,-.18f,.10f)),
            ("hindlimb_left", P(-.12f,.12f,-.18f,.65f)), ("hindlimb_right", P(.12f,.12f,-.18f,.65f)),
            ("hindpaw_left", P(-.12f,.02f,-.22f)), ("hindpaw_right", P(.12f,.02f,-.22f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)), ("tail", P(0,.32f,-.38f))),
        Frame(.25d, ("root", P(0,.08f,.04f)), ("pelvis", P(0,.30f,-.30f,-.20f)),
            ("hindlimb_left", P(-.12f,.12f,-.48f,-.75f)), ("hindlimb_right", P(.12f,.12f,-.48f,-.75f)),
            ("hindpaw_left", P(-.12f,.03f,-.56f)), ("hindpaw_right", P(.12f,.03f,-.56f)),
            ("forepaw_left", P(-.12f,.08f,.26f,.45f)), ("forepaw_right", P(.12f,.08f,.26f,.45f)), ("tail", P(0,.42f,-.50f,-.18f))),
        Frame(.5d, ("root", P(0,.34f,.22f)), ("pelvis", P(0,.38f,-.04f,.12f)),
            ("hindlimb_left", P(-.12f,.16f,-.20f,-.30f)), ("hindlimb_right", P(.12f,.16f,-.20f,-.30f)),
            ("hindpaw_left", P(-.12f,.12f,-.28f)), ("hindpaw_right", P(.12f,.12f,-.28f)),
            ("forepaw_left", P(-.12f,.18f,.38f,.25f)), ("forepaw_right", P(.12f,.18f,.38f,.25f)), ("tail", P(0,.48f,-.30f,.10f))),
        Frame(.75d, ("root", P(0,.08f,.48f)), ("pelvis", P(0,.26f,.12f,-.08f)),
            ("hindlimb_left", P(-.12f,.14f,-.02f,.42f)), ("hindlimb_right", P(.12f,.14f,-.02f,.42f)),
            ("hindpaw_left", P(-.12f,.10f,.12f)), ("hindpaw_right", P(.12f,.10f,.12f)),
            ("forepaw_left", P(-.12f,.02f,.62f,.18f)), ("forepaw_right", P(.12f,.02f,.62f,.18f)), ("tail", P(0,.40f,-.12f,.20f))),
        Frame(1d, ("root", P(0,0,.50f)), ("pelvis", P(0,.20f,.34f,.10f)),
            ("hindlimb_left", P(-.12f,.12f,.20f,.60f)), ("hindlimb_right", P(.12f,.12f,.20f,.60f)),
            ("hindpaw_left", P(-.12f,.02f,.18f)), ("hindpaw_right", P(.12f,.02f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.70f)), ("forepaw_right", P(.12f,.02f,.70f)), ("tail", P(0,.32f,.14f)))
    ]);

    /// <summary>
    /// One alternating forepaw dig stroke: brace, reach, rake, release, and reset.
    /// Repeat only while the Bunnies behaviour authority says the rabbit is digging.
    /// Soil displacement and tunnel geometry remain environment/Physics responsibilities.
    /// </summary>
    public static GestureDefinition Dig { get; } = new("rabbit.dig",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f,.08f)),
            ("spine", P(0,.34f,.02f,-.06f)), ("head", P(0,.43f,.30f,.18f)),
            ("shoulder_left", P(-.10f,.34f,.18f)), ("shoulder_right", P(.10f,.34f,.18f)),
            ("forelimb_left", P(-.12f,.18f,.20f,.18f)), ("forelimb_right", P(.12f,.18f,.20f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.28f)), ("forepaw_right", P(.12f,.02f,.28f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)),
            ("left_ear", P(-.08f,.65f,.20f,-.10f)), ("right_ear", P(.08f,.65f,.20f,.10f)), ("tail", P(0,.30f,-.34f))),
        Frame(.25d, ("root", P(0,-.01f,.01f)), ("pelvis", P(0,.21f,-.13f,.10f)),
            ("spine", P(0,.32f,.03f,-.10f)), ("head", P(0,.40f,.34f,.28f)),
            ("shoulder_left", P(-.10f,.34f,.22f,-.18f)), ("shoulder_right", P(.10f,.34f,.18f,.05f)),
            ("forelimb_left", P(-.12f,.16f,.28f,-.42f)), ("forelimb_right", P(.12f,.18f,.20f,.12f)),
            ("forepaw_left", P(-.12f,.015f,.48f,-.22f)), ("forepaw_right", P(.12f,.02f,.28f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)),
            ("left_ear", P(-.08f,.63f,.22f,-.16f)), ("right_ear", P(.08f,.65f,.20f,.10f)), ("tail", P(0,.30f,-.34f))),
        Frame(.5d, ("root", P(0,0,-.01f)), ("pelvis", P(0,.22f,-.12f,.08f)),
            ("spine", P(0,.34f,.02f,-.06f)), ("head", P(0,.42f,.28f,.22f)),
            ("shoulder_left", P(-.10f,.34f,.14f,.28f)), ("shoulder_right", P(.10f,.34f,.22f,-.18f)),
            ("forelimb_left", P(-.12f,.18f,.08f,.62f)), ("forelimb_right", P(.12f,.16f,.28f,-.42f)),
            ("forepaw_left", P(-.12f,.08f,.04f,.32f)), ("forepaw_right", P(.12f,.015f,.48f,-.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)),
            ("left_ear", P(-.08f,.65f,.20f,-.10f)), ("right_ear", P(.08f,.63f,.22f,-.16f)), ("tail", P(0,.32f,-.32f))),
        Frame(.75d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f,.08f)),
            ("spine", P(0,.34f,.02f,-.06f)), ("head", P(0,.43f,.30f,.18f)),
            ("shoulder_left", P(-.10f,.34f,.18f,.08f)), ("shoulder_right", P(.10f,.34f,.18f,.08f)),
            ("forelimb_left", P(-.12f,.18f,.20f,.12f)), ("forelimb_right", P(.12f,.18f,.20f,.12f)),
            ("forepaw_left", P(-.12f,.02f,.28f)), ("forepaw_right", P(.12f,.02f,.28f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)),
            ("left_ear", P(-.08f,.65f,.20f,-.10f)), ("right_ear", P(.08f,.65f,.20f,.10f)), ("tail", P(0,.30f,-.34f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f,.08f)),
            ("spine", P(0,.34f,.02f,-.06f)), ("head", P(0,.43f,.30f,.18f)),
            ("shoulder_left", P(-.10f,.34f,.18f)), ("shoulder_right", P(.10f,.34f,.18f)),
            ("forelimb_left", P(-.12f,.18f,.20f,.18f)), ("forelimb_right", P(.12f,.18f,.20f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.28f)), ("forepaw_right", P(.12f,.02f,.28f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)),
            ("left_ear", P(-.08f,.65f,.20f,-.10f)), ("right_ear", P(.08f,.65f,.20f,.10f)), ("tail", P(0,.30f,-.34f)))
    ]);


    /// <summary>Low, settled rest with subtle breathing and small independent ear adjustments.</summary>
    public static GestureDefinition Rest { get; } = new("rabbit.rest",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("spine", P(0,.34f,.02f)),
            ("chest", P(0,.39f,.16f)), ("head", P(0,.48f,.27f)),
            ("left_ear", P(-.08f,.68f,.18f,-.10f)), ("right_ear", P(.08f,.66f,.18f,.08f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)), ("tail", P(0,.30f,-.34f))),
        Frame(.5d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("spine", P(0,.345f,.02f)),
            ("chest", P(0,.405f,.16f)), ("head", P(0,.485f,.27f)),
            ("left_ear", P(-.08f,.70f,.18f,-.14f)), ("right_ear", P(.08f,.655f,.18f,.12f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)), ("tail", P(0,.30f,-.34f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("spine", P(0,.34f,.02f)),
            ("chest", P(0,.39f,.16f)), ("head", P(0,.48f,.27f)),
            ("left_ear", P(-.08f,.68f,.18f,-.10f)), ("right_ear", P(.08f,.66f,.18f,.08f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)), ("tail", P(0,.30f,-.34f)))
    ]);

    /// <summary>Brief cautious investigation: head and nose lower/extend while the ears keep separate aim.</summary>
    public static GestureDefinition Sniff { get; } = new("rabbit.sniff",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("head", P(0,.48f,.27f)),
            ("nose", P(0,.48f,.40f)), ("left_ear", P(-.08f,.68f,.18f,-.12f)),
            ("right_ear", P(.08f,.66f,.18f,.08f)), ("forepaw_left", P(-.12f,.02f,.22f)),
            ("forepaw_right", P(.12f,.02f,.22f)), ("hindpaw_left", P(-.12f,.02f,-.24f)),
            ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(.45d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("head", P(0,.43f,.34f,.12f)),
            ("nose", P(0,.40f,.51f,.12f)), ("left_ear", P(-.08f,.70f,.18f,-.22f)),
            ("right_ear", P(.08f,.63f,.14f,.18f)), ("forepaw_left", P(-.12f,.02f,.22f)),
            ("forepaw_right", P(.12f,.02f,.22f)), ("hindpaw_left", P(-.12f,.02f,-.24f)),
            ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("head", P(0,.47f,.28f,.02f)),
            ("nose", P(0,.45f,.43f,.02f)), ("left_ear", P(-.08f,.67f,.18f,-.08f)),
            ("right_ear", P(.08f,.67f,.18f,.14f)), ("forepaw_left", P(-.12f,.02f,.22f)),
            ("forepaw_right", P(.12f,.02f,.22f)), ("hindpaw_left", P(-.12f,.02f,-.24f)),
            ("hindpaw_right", P(.12f,.02f,-.24f)))
    ]);

    /// <summary>Head-down grazing with small jaw cycles and independently scanning ears.</summary>
    public static GestureDefinition Graze { get; } = new("rabbit.graze",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("spine", P(0,.34f,.02f)),
            ("head", P(0,.35f,.42f,.28f)), ("jaw", P(0,.31f,.49f)),
            ("left_ear", P(-.08f,.58f,.24f,-.24f)), ("right_ear", P(.08f,.61f,.22f,.12f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(.33d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("spine", P(0,.34f,.02f)),
            ("head", P(0,.33f,.44f,.32f)), ("jaw", P(0,.29f,.51f,.10f)),
            ("left_ear", P(-.08f,.57f,.24f,-.18f)), ("right_ear", P(.08f,.64f,.22f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(.66d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("spine", P(0,.34f,.02f)),
            ("head", P(0,.35f,.42f,.28f)), ("jaw", P(0,.31f,.49f,-.08f)),
            ("left_ear", P(-.08f,.60f,.22f,-.12f)), ("right_ear", P(.08f,.60f,.24f,.08f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("spine", P(0,.34f,.02f)),
            ("head", P(0,.35f,.42f,.28f)), ("jaw", P(0,.31f,.49f)),
            ("left_ear", P(-.08f,.58f,.24f,-.24f)), ("right_ear", P(.08f,.61f,.22f,.12f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)))
    ]);

    /// <summary>Seated self-grooming with alternating forepaw-to-muzzle strokes.</summary>
    public static GestureDefinition Groom { get; } = new("rabbit.groom",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.24f,-.10f)), ("head", P(0,.48f,.22f)),
            ("forelimb_left", P(-.12f,.18f,.18f)), ("forelimb_right", P(.12f,.18f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("left_ear", P(-.08f,.68f,.18f,-.10f)), ("right_ear", P(.08f,.66f,.18f,.08f))),
        Frame(.25d, ("root", P(0,0,0)), ("pelvis", P(0,.24f,-.10f)), ("head", P(0,.50f,.22f,.08f)),
            ("forelimb_left", P(-.12f,.30f,.30f,-.35f)), ("forelimb_right", P(.12f,.18f,.18f)),
            ("forepaw_left", P(-.12f,.40f,.32f,-.30f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("left_ear", P(-.08f,.70f,.18f,-.14f)), ("right_ear", P(.08f,.65f,.18f,.10f))),
        Frame(.5d, ("root", P(0,0,0)), ("pelvis", P(0,.24f,-.10f)), ("head", P(0,.48f,.22f)),
            ("forelimb_left", P(-.12f,.18f,.18f)), ("forelimb_right", P(.12f,.30f,.30f,-.35f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.40f,.32f,-.30f)),
            ("left_ear", P(-.08f,.66f,.18f,-.08f)), ("right_ear", P(.08f,.70f,.18f,.14f))),
        Frame(.75d, ("root", P(0,0,0)), ("pelvis", P(0,.24f,-.10f)), ("head", P(0,.50f,.22f,.06f)),
            ("forelimb_left", P(-.12f,.18f,.18f)), ("forelimb_right", P(.12f,.18f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("left_ear", P(-.08f,.68f,.18f,-.10f)), ("right_ear", P(.08f,.66f,.18f,.08f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.24f,-.10f)), ("head", P(0,.48f,.22f)),
            ("forelimb_left", P(-.12f,.18f,.18f)), ("forelimb_right", P(.12f,.18f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("left_ear", P(-.08f,.68f,.18f,-.10f)), ("right_ear", P(.08f,.66f,.18f,.08f)))
    ]);

    /// <summary>Brief alert response: pause, raise the head, and independently orient both ears.</summary>
    public static GestureDefinition Startle { get; } = new("rabbit.startle",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.22f,-.12f)), ("head", P(0,.48f,.24f)),
            ("left_ear", P(-.08f,.66f,.18f,-.10f)), ("right_ear", P(.08f,.66f,.18f,.10f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(.35d, ("root", P(0,0,0)), ("pelvis", P(0,.24f,-.12f)), ("head", P(0,.58f,.20f,-.12f)),
            ("left_ear", P(-.08f,.82f,.22f,-.42f)), ("right_ear", P(.08f,.76f,.22f,.30f)),
            ("forepaw_left", P(-.12f,.04f,.20f)), ("forepaw_right", P(.12f,.04f,.20f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.24f,-.12f)), ("head", P(0,.56f,.22f,-.06f)),
            ("left_ear", P(-.08f,.80f,.22f,-.36f)), ("right_ear", P(.08f,.72f,.22f,.24f)),
            ("forepaw_left", P(-.12f,.04f,.20f)), ("forepaw_right", P(.12f,.04f,.20f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)))
    ]);

    /// <summary>Fast evasive bound with a stronger hindquarter gather, launch, tuck, and landing request.</summary>
    public static GestureDefinition Flee { get; } = new("rabbit.flee",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.20f,-.18f,.12f)),
            ("hindlimb_left", P(-.12f,.12f,-.20f,.70f)), ("hindlimb_right", P(.12f,.12f,-.20f,.70f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("head", P(0,.48f,.24f)), ("left_ear", P(-.08f,.72f,.18f,-.28f)), ("right_ear", P(.08f,.70f,.18f,.24f))),
        Frame(.28d, ("root", P(0,.12f,.10f)), ("pelvis", P(0,.32f,-.30f,-.24f)),
            ("hindlimb_left", P(-.12f,.14f,-.50f,-.82f)), ("hindlimb_right", P(.12f,.14f,-.50f,-.82f)),
            ("hindpaw_left", P(-.12f,.04f,-.58f)), ("hindpaw_right", P(.12f,.04f,-.58f)),
            ("forepaw_left", P(-.12f,.10f,.30f,.48f)), ("forepaw_right", P(.12f,.10f,.30f,.48f)),
            ("head", P(0,.50f,.28f,.08f)), ("left_ear", P(-.08f,.78f,.20f,-.44f)), ("right_ear", P(.08f,.76f,.20f,.38f))),
        Frame(.62d, ("root", P(0,.38f,.36f)), ("pelvis", P(0,.40f,-.02f,.14f)),
            ("hindlimb_left", P(-.12f,.16f,-.20f,-.30f)), ("hindlimb_right", P(.12f,.16f,-.20f,-.30f)),
            ("hindpaw_left", P(-.12f,.12f,-.28f)), ("hindpaw_right", P(.12f,.12f,-.28f)),
            ("forepaw_left", P(-.12f,.18f,.42f,.28f)), ("forepaw_right", P(.12f,.18f,.42f,.28f)),
            ("head", P(0,.54f,.32f,.02f)), ("left_ear", P(-.08f,.80f,.22f,-.38f)), ("right_ear", P(.08f,.74f,.22f,.28f))),
        Frame(1d, ("root", P(0,0,.68f)), ("pelvis", P(0,.20f,.34f,.10f)),
            ("hindlimb_left", P(-.12f,.12f,.20f,.60f)), ("hindlimb_right", P(.12f,.12f,.20f,.60f)),
            ("hindpaw_left", P(-.12f,.02f,.18f)), ("hindpaw_right", P(.12f,.02f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.70f)), ("forepaw_right", P(.12f,.02f,.70f)),
            ("head", P(0,.48f,.40f,.02f)), ("left_ear", P(-.08f,.68f,.24f,-.22f)), ("right_ear", P(.08f,.66f,.24f,.18f)))
    ]);

    private static GestureKeyframe Frame(double time, params (string Name, PoseTransform Pose)[] values) =>
        new(time, values.ToDictionary(value => value.Name, value => value.Pose, StringComparer.Ordinal));

    private static PoseTransform P(float x, float y, float z, float pitch = 0f) =>
        new(new Vector3(x, y, z), Quaternion.CreateFromAxisAngle(Vector3.UnitX, pitch), Vector3.One);
}
