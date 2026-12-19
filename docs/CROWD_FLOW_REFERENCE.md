# Crowd Flow Reference

## The intended division of responsibility

An experience owns *where traffic enters and leaves*. Gestures owns the reusable crowd-traversal intent and its deterministic CPU reference stepper. The host/world remains authoritative for geometry, access, collision, and actual movement.

For example, a shop experience defines a sidewalk entrance gate, a shop exit gate, and a route through the doorway. A city experience can define other gates linking a sidewalk to a parking garage, transit concourse, plaza, or storefront. The same crowd behavior model can serve each route without hardcoding any particular city's topology.

## Contract and executable reference

- `CrowdFlowGate`: stable ID and experience-local planar position.
- `CrowdFlowRoute`: stable route ID, named entrance and exit gates, and optional intermediate waypoints.
- `CrowdFlowScenario`: validates unique gate/route IDs and that each route references existing gates.
- `CrowdTraversalMode`: individual unhurried, individual hurried, group unhurried, and group hurried.
- `CrowdTraversalProfile`: baseline-speed multiplier, desired personal-space radius, and group-cohesion tuning.
- `CrowdTraversalState`: lifecycle vocabulary for waiting, joining, traversing, yielding, rejoining, exiting, completion, and replanning. A host can map these to FSM_API state groups.
- `CrowdTraversalAgent`: immutable per-agent route, current position, baseline speed, profile, optional group identity, next-waypoint index, and lifecycle state.
- `ICrowdTraversalEnvironment`: host-supplied deterministic segment-clear/occupancy query. It answers whether a proposed segment is acceptable; it does not perform collision resolution.
- `CrowdTraversalStepper.Step`: advances one explicit fixed-duration CPU step and returns a stable-ID-ordered immutable result.

A minimal consumer flow is:

```csharp
var profile = new CrowdTraversalProfile(
    CrowdTraversalMode.IndividualUnhurried,
    speedMultiplier: 1f,
    personalSpaceRadius: 0.3f,
    groupCohesion: 0f);

var agent = new CrowdTraversalAgent(
    id: "visitor-001",
    routeId: "enter-shop",
    position: scenario.Gates["sidewalk-west"].Position,
    baselineSpeed: 1.4f,
    profile);

var result = CrowdTraversalStepper.Step(
    scenario,
    [agent],
    fixedDeltaSeconds: 1d / 60d,
    environment: hostOccupancyQuery);
```

The returned position is the reference stepper's requested next position. A host may reconcile it with authoritative world/Physics results before constructing the next input state. The stepper never claims that a proposed move was physically achieved.

## Lifecycle and deterministic semantics

- An agent in `WaitingForEntry` moves toward its route's entrance gate using its baseline speed and profile multiplier. Reaching the gate changes the state to `JoiningFlow`.
- `JoiningFlow` and `RejoiningFlow` transition to `Traversing` on the next explicit step.
- `Traversing` follows the next intermediate waypoint, then the route's exit gate. The final leg is labelled `ApproachingExit`; reaching the exit produces `Completed`.
- A rejected host segment query changes a moving route agent to `Yielding` without changing its position. A later accepted query changes it to `RejoiningFlow`; movement resumes on the following step.
- `Completed` remains stable. `Replanning` is a host handoff state: the stepper leaves it unchanged until the host supplies a revised route/state.
- Every call advances by exactly the supplied finite positive delta. The stepper reads no wall clock and uses no global random state.
- Agents are sorted by ordinal ID before group aggregates and outputs are formed. Group-centering uses a stable snapshot of the input positions, so output does not depend on input enumeration order.
- Group profiles require a stable group ID. Their cohesion value applies a bounded lateral steering bias toward the current group center; it does not synchronize gait, change group membership, or erase individual baseline speeds.

## Example scenario

A busy shop can author these gates and routes:

- `sidewalk-west` -> `shop-interior`: customers enter.
- `shop-interior` -> `sidewalk-east`: customers leave.
- `sidewalk-north` -> `garage-ramp`: pedestrians head to the parking garage.
- `garage-lobby` -> `sidewalk-south`: pedestrians emerge from the garage.

These are experience-authored topology, not fixed assumptions inside Gestures. Routes can include intermediate points where a host knows the path must bend around a display, queue, column, or curb.

## What the four intents mean

| Intent | Expected policy |
| --- | --- |
| Individual, unhurried | Comfortable pace; allow natural route choice and yielding. |
| Individual, hurried | Higher desired speed; still respect obstacles and right-of-way rules. |
| Group, unhurried | Shared destination and pace with loose cohesion; members need not march in lockstep. |
| Group, hurried | Higher desired speed while preserving group awareness and avoiding teleport-like convergence. |

These are intent profiles, not four canned animations. The same person can transition between them as their context changes. Stable per-identity variation should prevent the crowd from looking synchronized; the current stepper preserves per-agent baseline speed but does not yet provide a seeded per-agent gait variation profile.

## Important boundary: what this reference does not claim

The first executable CPU stepper now provides route progression over authored waypoints, entrance joining, exit completion, a deterministic host-supplied segment-clear query, yielding/rejoining, and bounded group-centering steering. Tests cover route progression, blocked-route recovery, group steering, malformed inputs, and enumeration-order-independent replay.

It does **not** implement pathfinding, geometric local avoidance, queues, bottleneck/deadlock resolution, spawn scheduling, group membership changes/splitting, dynamic shared destinations, collision response, Physics authority, GPU evaluation, or a large-population performance benchmark. A host query can reject a proposed segment; Gestures does not decide how to navigate around the obstacle. No 1k/10k/100k throughput claim follows from this reference implementation.

The next executable increments are local avoidance and queue/bottleneck behavior over richer host queries, group lifecycle/intent updates, adversarial crossing scenarios, and measured population workloads. Only after the CPU reference behavior is tested should packed/GPU layouts or event-driven update rates be selected.
