using System.Numerics;
using System.Text;
using System.Text.Json;
using TheSingularityWorkshop.Gestures;

var definition = new SpatialAffordanceDefinition(
    id: "lab.right-hand.target",
    effectorId: "right-hand",
    coordinateFrame: "player",
    target: SpatialTargetRegion.Sphere(Vector3.Zero, 0.25f),
    toleranceMeters: 0.05f,
    minimumTrackingConfidence: 0.7d,
    availableFromNanoseconds: 100,
    expiresAtNanoseconds: 1000,
    maximumObservationAgeNanoseconds: 50);

var scenarios = new[]
{
    new Scenario("Inside target", "right-hand", "player", 200, 250, new Vector3(0.10f, 0.08f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Inside tolerance shell", "right-hand", "player", 200, 250, new Vector3(0.29f, 0f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Outside target", "right-hand", "player", 200, 250, new Vector3(0.42f, 0.10f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Wrong coordinate frame", "right-hand", "world", 200, 250, new Vector3(0.05f, 0f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Wrong effector", "left-hand", "player", 200, 250, new Vector3(0.05f, 0f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Low confidence", "right-hand", "player", 200, 250, new Vector3(0.05f, 0f, 0f), 0.42d, GestureTrackingState.Tracked),
    new Scenario("Tracking lost", "right-hand", "player", 200, 250, new Vector3(0.05f, 0f, 0f), 0d, GestureTrackingState.Lost),
    new Scenario("Stale observation", "right-hand", "player", 100, 250, new Vector3(0.05f, 0f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Observation from future", "right-hand", "player", 300, 250, new Vector3(0.05f, 0f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Not yet available", "right-hand", "player", 50, 50, new Vector3(0.05f, 0f, 0f), 0.95d, GestureTrackingState.Tracked),
    new Scenario("Expired opportunity", "right-hand", "player", 1000, 1000, new Vector3(0.05f, 0f, 0f), 0.95d, GestureTrackingState.Tracked)
};

var samples = scenarios.Select((scenario, index) =>
{
    var observation = new GestureSpatialObservation(
        scenario.EffectorId,
        scenario.TimestampNanoseconds,
        scenario.CoordinateFrame,
        scenario.PositionMeters,
        scenario.TrackingConfidence,
        scenario.TrackingState);
    var result = SpatialAffordanceEvaluator.Evaluate(
        definition,
        observation,
        scenario.EvaluatedAtNanoseconds);

    return new
    {
        index,
        scenario.Label,
        scenario.EffectorId,
        scenario.CoordinateFrame,
        scenario.TimestampNanoseconds,
        scenario.EvaluatedAtNanoseconds,
        PositionMeters = new
        {
            x = scenario.PositionMeters.X,
            y = scenario.PositionMeters.Y,
            z = scenario.PositionMeters.Z
        },
        scenario.TrackingConfidence,
        TrackingState = scenario.TrackingState.ToString(),
        Status = result.Status.ToString(),
        result.IsAccepted
    };
}).ToArray();

var fixture = new
{
    SchemaVersion = 1,
    CaptureKind = "generated-from-real-csharp-spatial-affordance-evaluator",
    Generator = "SpatialAffordanceEvaluator.Evaluate",
    SourceRevision = Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "local-working-tree",
    Definition = new
    {
        definition.Id,
        definition.EffectorId,
        definition.CoordinateFrame,
        TargetShape = definition.Target.Shape.ToString(),
        CenterMeters = new { x = definition.Target.CenterMeters.X, y = definition.Target.CenterMeters.Y, z = definition.Target.CenterMeters.Z },
        definition.Target.RadiusMeters,
        definition.ToleranceMeters,
        definition.MinimumTrackingConfidence,
        definition.AvailableFromNanoseconds,
        definition.ExpiresAtNanoseconds,
        definition.MaximumObservationAgeNanoseconds
    },
    InputProvenance = "Synthetic deterministic test observations; no device, user, or headset data.",
    Samples = samples
};

var output = GetOutputPath(args);
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
var json = JsonSerializer.Serialize(
    fixture,
    new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
File.WriteAllText(output, json + Environment.NewLine, new UTF8Encoding(false));

Console.WriteLine($"Generated {samples.Length} evaluator-backed spatial affordance cases: {output}");
Console.WriteLine(string.Join(Environment.NewLine, samples.Select(s => $"{s.index + 1,2}. {s.Label,-26} {s.Status}")));
if (!samples.Any(s => s.IsAccepted) || samples.Any(s => s.IsAccepted != (s.Status == nameof(SpatialAffordanceStatus.Accepted))))
    throw new InvalidOperationException("Spatial affordance evidence did not contain a valid accepted result or status parity.");

static string GetOutputPath(string[] args)
{
    for (var i = 0; i < args.Length; i++)
        if (args[i] == "--output" && i + 1 < args.Length)
            return args[i + 1];
    return Path.Combine("docs", "assets", "spatial-affordance-trace.json");
}

sealed record Scenario(
    string Label,
    string EffectorId,
    string CoordinateFrame,
    long TimestampNanoseconds,
    long EvaluatedAtNanoseconds,
    Vector3 PositionMeters,
    double TrackingConfidence,
    GestureTrackingState TrackingState);
