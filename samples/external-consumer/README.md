# External Gestures consumer proof

This .NET 10 console application is intentionally outside the library and test
assemblies. Its only project dependency is
`TheSingularityWorkshop.Gestures.csproj`.

It proves that a separate consumer can:

1. Define an immutable procedure with named local transforms and a semantic anchor.
2. Start and advance caller-driven playback using host-supplied elapsed time.
3. Pause, resume, and cancel the playback lifecycle.
4. Sample the same definition into named local-transform motion tracks.

Run from the repository root:

```bash
dotnet run --project samples/external-consumer/ExternalConsumer.csproj --configuration Release
```

The executable throws on a failed contract assertion and prints a concise
success line otherwise. It does not claim rig mapping, world-space hierarchy
composition, live input capture, renderer integration, or Physics outcomes.
