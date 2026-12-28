using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using TheSingularityWorkshop.Gestures;

const double durationSeconds = 1d;
const int sampleCount = 121;
const ulong identitySeed = 0xC0FFEEUL;
var procedures = new[]
{
    new ProcedureInput(SoccerGestureCatalog.Pass, CreateProfile("striking_foot", 0.015d, 0.97f, 1.03f, 0.98d, 1.02d)),
    new ProcedureInput(SoccerGestureCatalog.Shot, CreateProfile("striking_foot", 0.025d, 0.94f, 1.06f, 0.95d, 1.05d)),
    new ProcedureInput(SoccerGestureCatalog.KungFuKick, CreateProfile("striking_foot", 0.04d, 0.92f, 1.08f, 0.94d, 1.06d)),
    new ProcedureInput(SoccerGestureCatalog.FaceProtection, GestureVariation.None),
    new ProcedureInput(SoccerGestureCatalog.HandsUpGuard, GestureVariation.None),
    new ProcedureInput(SoccerGestureCatalog.ThrowIn, new GestureVariation
    {
        TrackProfile = new GestureTrackVariationProfile(
        [
            new GestureTrackVariationRange("left_hand"),
            new GestureTrackVariationRange("right_hand")
        ])
    }),
    new ProcedureInput(SoccerGestureCatalog.Recoil, GestureVariation.None),
    new ProcedureInput(SoccerGestureCatalog.StumbleRecovery, GestureVariation.None),
    new ProcedureInput(SoccerGestureCatalog.BallGroundPassIntent, GestureVariation.None),
    new ProcedureInput(SoccerGestureCatalog.BallLoftedShotIntent, GestureVariation.None),
    // Soldier traces are sampled from the same production evaluator and catalog as the
    // external .NET consumer. They are requested local motion, never world/Physics outcomes.
    new ProcedureInput(SoldierGestureCatalog.March, CreateSoldierMarchProfile()),
    new ProcedureInput(SoldierGestureCatalog.ControlledHalt, GestureVariation.None),
    new ProcedureInput(SoldierGestureCatalog.TacticalAdvance, GestureVariation.None),
    new ProcedureInput(SoldierGestureCatalog.Salute, GestureVariation.None)
}
.Concat(MotionStudioMimeGestureCatalog.All.Select(procedure =>
    new ProcedureInput(procedure.Gesture, GestureVariation.None, procedure.Phases)))
.ToArray();

var outputPath = "docs/assets/gesture-motion-trace.json";
var sourceRevision = Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "local-uncommitted";
for (var index = 0; index < args.Length; index++)
{
    if (args[index] == "--output" && index + 1 < args.Length)
        outputPath = args[++index];
    else if (args[index] == "--source-revision" && index + 1 < args.Length)
        sourceRevision = args[++index];
    else
        throw new ArgumentException($"Unknown or incomplete argument: {args[index]}");
}

var procedureTraces = procedures.Select(input =>
{
    var trace = GestureMotionTraceSampler.Sample(
        input.Definition, durationSeconds, sampleCount, input.Variation, identitySeed);
    var poses = trace.Poses.Select((pose, sampleIndex) =>
    {
        var elapsedSeconds = durationSeconds * sampleIndex / (sampleCount - 1);
        var transforms = pose.LocalTransforms.ToDictionary(
            pair => pair.Key,
            pair => ToTransformDto(pair.Value, pose.TransformProgress[pair.Key]),
            StringComparer.Ordinal);
        return new PoseDto(elapsedSeconds, pose.NormalizedProgress, pose.IsComplete, transforms);
    }).ToArray();
    var tracks = trace.Tracks.Select(track => new TrackDto(
        track.TransformName,
        track.Points.Select(point => new TrackPointDto(
            point.ElapsedSeconds,
            point.GestureProgress,
            point.TrackProgress,
            ToVector(point.LocalTransform.Position),
            ToQuaternion(point.LocalTransform.Rotation),
            ToVector(point.LocalTransform.Scale))).ToArray())).ToArray();
    var anchors = input.Definition.Anchors.Select(anchor =>
        new AnchorDto(anchor.Name, anchor.ParentJoint)).ToArray();

    return new ProcedureTraceDto(
        input.Definition.Id,
        durationSeconds,
        sampleCount,
        identitySeed.ToString("X16"),
        anchors,
        input.Phases?.Select(static phase =>
            new PhaseDto(phase.Id, phase.StartProgression, phase.EndProgression)).ToArray() ?? [],
        poses,
        tracks);
}).ToArray();

var document = new MotionTraceDocument(
    "gestures.motion-trace.v1",
    new SourceDto("TrentBest/TheSingularityWorkshop.Gestures", sourceRevision),
    new CoordinateSpaceDto(
        "gesture.local",
        "provider-defined",
        "Transforms are local requested pose values. No rig hierarchy or world transform has been composed.",
        "requested-motion-only"),
    procedureTraces);

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never
};
var fullOutputPath = Path.GetFullPath(outputPath);
Directory.CreateDirectory(Path.GetDirectoryName(fullOutputPath)!);
File.WriteAllText(fullOutputPath, JsonSerializer.Serialize(document, options));
Console.WriteLine($"Generated {fullOutputPath}");
Console.WriteLine($"Procedures: {procedureTraces.Length}; samples/procedure: {sampleCount}; source revision: {sourceRevision}");

static GestureVariation CreateProfile(
    string transformName,
    double phaseRange,
    float minimumAmplitude,
    float maximumAmplitude,
    double minimumSpeed,
    double maximumSpeed) =>
    new()
    {
        MaximumSpeedDeviation = 0.02d,
        TrackProfile = new GestureTrackVariationProfile(
        [
            new GestureTrackVariationRange(
                transformName,
                -phaseRange,
                phaseRange,
                minimumAmplitude,
                maximumAmplitude,
                minimumSpeed,
                maximumSpeed)
        ])
    };

static GestureVariation CreateSoldierMarchProfile() =>
    new()
    {
        MaximumSpeedDeviation = 0.025d,
        TrackProfile = new GestureTrackVariationProfile(
        [
            new GestureTrackVariationRange("left_foot", -0.018d, 0.018d, 0.97f, 1.03f, 0.98d, 1.02d),
            new GestureTrackVariationRange("right_foot", -0.018d, 0.018d, 0.97f, 1.03f, 0.98d, 1.02d),
            new GestureTrackVariationRange("left_hand", -0.012d, 0.012d, 0.98f, 1.02f, 0.99d, 1.01d),
            new GestureTrackVariationRange("right_hand", -0.012d, 0.012d, 0.98f, 1.02f, 0.99d, 1.01d)
        ])
    };

static TransformDto ToTransformDto(PoseTransform transform, double trackProgress) =>
    new(
        ToVector(transform.Position),
        ToQuaternion(transform.Rotation),
        ToVector(transform.Scale),
        trackProgress);

static float[] ToVector(Vector3 value) => [value.X, value.Y, value.Z];

static float[] ToQuaternion(Quaternion value) => [value.X, value.Y, value.Z, value.W];

internal sealed record ProcedureInput(
    GestureDefinition Definition,
    GestureVariation Variation,
    IReadOnlyList<MotionStudioMimePhase>? Phases = null);
internal sealed record MotionTraceDocument(
    string Schema,
    SourceDto Source,
    CoordinateSpaceDto CoordinateSpace,
    IReadOnlyList<ProcedureTraceDto> Procedures);
internal sealed record SourceDto(string Repository, string Revision);
internal sealed record CoordinateSpaceDto(string FrameId, string Units, string Semantics, string PhysicalStatus);
internal sealed record ProcedureTraceDto(
    string GestureId,
    double DurationSeconds,
    int SampleCount,
    string IdentitySeed,
    IReadOnlyList<AnchorDto> Anchors,
    IReadOnlyList<PhaseDto> Phases,
    IReadOnlyList<PoseDto> Poses,
    IReadOnlyList<TrackDto> Tracks);
internal sealed record AnchorDto(string Name, string ParentJoint);
internal sealed record PhaseDto(string Id, double StartProgression, double EndProgression);
internal sealed record PoseDto(
    double ElapsedSeconds,
    double GestureProgress,
    bool IsComplete,
    IReadOnlyDictionary<string, TransformDto> Transforms);
internal sealed record TransformDto(float[] Position, float[] Rotation, float[] Scale, double TrackProgress);
internal sealed record TrackDto(string TransformName, IReadOnlyList<TrackPointDto> Points);
internal sealed record TrackPointDto(
    double ElapsedSeconds,
    double GestureProgress,
    double TrackProgress,
    float[] Position,
    float[] Rotation,
    float[] Scale);
