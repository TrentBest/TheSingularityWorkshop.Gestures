# Motion Trace Exporter

This .NET 10 tool samples the real Gestures CPU evaluator and exports a deterministic JSON fixture for Visualize/Renderer consumers.

Run from the repository root:

~~~bash
dotnet run --project tools/motion-trace-exporter/motion-trace-exporter.csproj --configuration Release -- --output docs/assets/gesture-motion-trace.json
~~~

The build workflow generates this file after building the solution and uploads it with the living visual assets. The document includes source-backed soccer, soldier, and Motion Studio mime procedures. Each mime procedure is sampled from `MotionStudioMimeGestureCatalog` through the same CPU evaluator and trace sampler. The document includes:

- schema identity: gestures.motion-trace.v1;
- source repository and exact source revision;
- explicit provider-local coordinate semantics (no world transform composed);
- solid evaluated pose snapshots;
- per-transform point trajectories with global and per-track progression;
- semantic anchors for soccer, soldier, and Motion Studio mime procedures;
- authored phase IDs and normalized progression bounds for Motion Studio mime procedures (other catalogues currently export an empty phase list).

The export is generated from SoccerGestureCatalog, SoldierGestureCatalog, MotionStudioMimeGestureCatalog, and GestureMotionTraceSampler. It is not manually redrawn or reimplemented in JavaScript. The ball-intent paths are requested trajectories only; Physics remains authoritative for achieved ball motion and contact outcomes.

The JSON is a presentation/inspection fixture, not a canonical ExperienceManifest, a rig schema, or a claim that the browser page is executing the C# assembly.
