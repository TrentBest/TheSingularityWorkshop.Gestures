using System.Numerics;
using TheSingularityWorkshop.Gestures;

// This executable intentionally references only the public Gestures project.
var definition = new GestureDefinition(
    "consumer.reference-step",
    [
        new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
        {
            ["root"] = PoseTransform.Identity,
            ["left-foot"] = new PoseTransform(
                new Vector3(-0.1f, 0f, 0f), Quaternion.Identity, Vector3.One)
        }),
        new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
        {
            ["root"] = PoseTransform.Identity,
            ["left-foot"] = new PoseTransform(
                new Vector3(0.1f, 0f, 0f), Quaternion.Identity, Vector3.One)
        })
    ],
    [new GestureAnchor("ground-contact", "root", PoseTransform.Identity)]);

var playback = new GesturePlayback(
    definition,
    durationSeconds: 1d,
    variation: GestureVariation.None,
    identitySeed: 0xC0FFEEUL);

var initial = playback.Start();
if (playback.State != GesturePlaybackState.Playing ||
    !initial.LocalTransforms.ContainsKey("left-foot"))
{
    throw new InvalidOperationException("The consumer could not start and inspect the procedure.");
}

var advanced = playback.Advance(0.25d);
if (playback.State != GesturePlaybackState.Playing ||
    advanced.NormalizedProgress <= initial.NormalizedProgress)
{
    throw new InvalidOperationException("Host-supplied time did not advance the evaluated pose.");
}

playback.Pause();
if (playback.State != GesturePlaybackState.Paused)
    throw new InvalidOperationException("Pause lifecycle transition failed.");

playback.Resume();
playback.Cancel();
if (playback.State != GesturePlaybackState.Cancelled)
    throw new InvalidOperationException("Cancellation lifecycle transition failed.");

var trace = GestureMotionTraceSampler.Sample(
    definition,
    durationSeconds: 1d,
    sampleCount: 3,
    variation: GestureVariation.None,
    identitySeed: 0xC0FFEEUL);

if (trace.Poses.Count != 3 ||
    trace.TracksByTransform["left-foot"].Points.Count != 3)
{
    throw new InvalidOperationException("The consumer could not sample named transform tracks.");
}

Console.WriteLine(
    $"External Gestures consumer passed: {definition.Id}; " +
    $"{trace.Poses.Count} poses; {trace.Tracks.Count} named tracks; " +
    $"playback={playback.State}.");
