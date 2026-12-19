using System.Collections.ObjectModel;
using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Immutable state for one participant in a deterministic crowd traversal step.
/// Position is the host-supplied/current world observation in the scenario's planar coordinates;
/// the returned position is a requested next position, not an authoritative physical outcome.
/// </summary>
public sealed record CrowdTraversalAgent
{
    public CrowdTraversalAgent(
        string id,
        string routeId,
        Vector2 position,
        float baselineSpeed,
        CrowdTraversalProfile profile,
        string? groupId = null,
        int nextWaypointIndex = 0,
        CrowdTraversalState state = CrowdTraversalState.WaitingForEntry)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Agent id must not be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(routeId))
            throw new ArgumentException("Route id must not be empty.", nameof(routeId));
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y))
            throw new ArgumentOutOfRangeException(nameof(position), "Agent position must be finite.");
        if (!float.IsFinite(baselineSpeed) || baselineSpeed <= 0f)
            throw new ArgumentOutOfRangeException(nameof(baselineSpeed), "Baseline speed must be finite and positive.");
        ArgumentNullException.ThrowIfNull(profile);
        if (nextWaypointIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(nextWaypointIndex));
        if (!Enum.IsDefined(state))
            throw new ArgumentOutOfRangeException(nameof(state));

        var isGroupMode = profile.Mode is CrowdTraversalMode.GroupUnhurried or CrowdTraversalMode.GroupHurried;
        if (isGroupMode && string.IsNullOrWhiteSpace(groupId))
            throw new ArgumentException("Group traversal requires a stable group id.", nameof(groupId));
        if (!isGroupMode && groupId is not null)
            throw new ArgumentException("Individual traversal cannot declare a group id.", nameof(groupId));

        Id = id;
        RouteId = routeId;
        Position = position;
        BaselineSpeed = baselineSpeed;
        Profile = profile;
        GroupId = groupId;
        NextWaypointIndex = nextWaypointIndex;
        State = state;
    }

    public string Id { get; }
    public string RouteId { get; }
    public Vector2 Position { get; }
    /// <summary>Host/entity baseline speed in scenario coordinate units per second.</summary>
    public float BaselineSpeed { get; }
    public CrowdTraversalProfile Profile { get; }
    public string? GroupId { get; }
    /// <summary>Zero-based index of the next host-authored intermediate route waypoint.</summary>
    public int NextWaypointIndex { get; }
    public CrowdTraversalState State { get; }
}

/// <summary>
/// Host-owned deterministic query for whether a proposed segment may be traversed.
/// Implementations must be side-effect-free and return the same answer for the same inputs.
/// This is an occupancy/permission query, not a collision or physics solver.
/// </summary>
public interface ICrowdTraversalEnvironment
{
    bool IsSegmentClear(string agentId, Vector2 from, Vector2 to, float personalSpaceRadius);
}

/// <summary>Immutable result of one explicit fixed-duration CPU traversal step.</summary>
public sealed class CrowdTraversalStepResult
{
    public CrowdTraversalStepResult(double fixedDeltaSeconds, IEnumerable<CrowdTraversalAgent> agents)
    {
        if (!double.IsFinite(fixedDeltaSeconds) || fixedDeltaSeconds <= 0d)
            throw new ArgumentOutOfRangeException(nameof(fixedDeltaSeconds));
        ArgumentNullException.ThrowIfNull(agents);

        FixedDeltaSeconds = fixedDeltaSeconds;
        Agents = new ReadOnlyCollection<CrowdTraversalAgent>(agents.ToArray());
    }

    public double FixedDeltaSeconds { get; }
    public IReadOnlyList<CrowdTraversalAgent> Agents { get; }
}

/// <summary>
/// Deterministic CPU reference stepper for route-following crowd intent.
/// It follows authored waypoints, exposes yielding/rejoining, and applies bounded group-centering
/// bias. It does not own world geometry, collision, forces, spawn timing, or achieved movement.
/// </summary>
public static class CrowdTraversalStepper
{
    private const float ArrivalTolerance = 1e-4f;

    /// <summary>
    /// Advances every participant by exactly <paramref name="fixedDeltaSeconds"/>.
    /// Input order is normalized by ordinal agent id before group aggregates or outputs are formed.
    /// A null environment means every proposed segment is accepted.
    /// </summary>
    public static CrowdTraversalStepResult Step(
        CrowdFlowScenario scenario,
        IEnumerable<CrowdTraversalAgent> agents,
        double fixedDeltaSeconds,
        ICrowdTraversalEnvironment? environment = null)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(agents);
        if (!double.IsFinite(fixedDeltaSeconds) || fixedDeltaSeconds <= 0d)
            throw new ArgumentOutOfRangeException(nameof(fixedDeltaSeconds));

        var ordered = agents
            .Select(agent => agent ?? throw new ArgumentException("Agent collection cannot contain null entries.", nameof(agents)))
            .OrderBy(agent => agent.Id, StringComparer.Ordinal)
            .ToArray();

        for (var index = 1; index < ordered.Length; index++)
        {
            if (StringComparer.Ordinal.Equals(ordered[index - 1].Id, ordered[index].Id))
                throw new ArgumentException($"Duplicate crowd agent id '{ordered[index].Id}'.", nameof(agents));
        }

        var routes = new Dictionary<string, CrowdFlowRoute>(StringComparer.Ordinal);
        foreach (var agent in ordered)
        {
            var route = scenario.GetRoute(agent.RouteId);
            if (agent.NextWaypointIndex > route.Waypoints.Count)
                throw new ArgumentOutOfRangeException(nameof(agents),
                    $"Agent '{agent.Id}' waypoint index exceeds route '{route.Id}' waypoint count.");
            routes.Add(agent.Id, route);
        }

        var groupCenters = BuildGroupCenters(ordered);
        var next = new CrowdTraversalAgent[ordered.Length];
        for (var index = 0; index < ordered.Length; index++)
        {
            var agent = ordered[index];
            next[index] = Advance(
                scenario,
                agent,
                routes[agent.Id],
                fixedDeltaSeconds,
                environment,
                groupCenters);
        }

        return new CrowdTraversalStepResult(fixedDeltaSeconds, next);
    }

    private static Dictionary<string, Vector2> BuildGroupCenters(IReadOnlyList<CrowdTraversalAgent> agents)
    {
        var sums = new Dictionary<string, (double X, double Y, int Count)>(StringComparer.Ordinal);
        foreach (var agent in agents)
        {
            if (agent.GroupId is not { } groupId || agent.State == CrowdTraversalState.Completed)
                continue;

            sums.TryGetValue(groupId, out var sum);
            sums[groupId] = (sum.X + agent.Position.X, sum.Y + agent.Position.Y, sum.Count + 1);
        }

        return sums.ToDictionary(
            pair => pair.Key,
            pair => new Vector2(
                (float)(pair.Value.X / pair.Value.Count),
                (float)(pair.Value.Y / pair.Value.Count)),
            StringComparer.Ordinal);
    }

    private static CrowdTraversalAgent Advance(
        CrowdFlowScenario scenario,
        CrowdTraversalAgent agent,
        CrowdFlowRoute route,
        double deltaSeconds,
        ICrowdTraversalEnvironment? environment,
        IReadOnlyDictionary<string, Vector2> groupCenters)
    {
        if (agent.State is CrowdTraversalState.Completed or CrowdTraversalState.Replanning)
            return agent;

        if (agent.State == CrowdTraversalState.JoiningFlow)
            return Copy(agent, state: CrowdTraversalState.Traversing);

        if (agent.State == CrowdTraversalState.RejoiningFlow)
            return Copy(agent, state: CrowdTraversalState.Traversing);

        if (agent.State == CrowdTraversalState.Yielding)
        {
            var resumeTarget = GetRouteTarget(scenario, route, agent.NextWaypointIndex);
            return IsClear(environment, agent, agent.Position, resumeTarget)
                ? Copy(agent, state: CrowdTraversalState.RejoiningFlow)
                : agent;
        }

        if (agent.State == CrowdTraversalState.WaitingForEntry)
        {
            var entrance = scenario.Gates[route.EntranceGateId].Position;
            var distanceToEntrance = Vector2.Distance(agent.Position, entrance);
            if (distanceToEntrance <= ArrivalTolerance)
                return Copy(agent, position: entrance, state: CrowdTraversalState.JoiningFlow);

            var entryDistance = agent.BaselineSpeed * agent.Profile.SpeedMultiplier * (float)deltaSeconds;
            if (!float.IsFinite(entryDistance) || entryDistance <= 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "Step distance must remain finite and positive.");
            var entryCandidate = entryDistance >= distanceToEntrance
                ? entrance
                : agent.Position + (Vector2.Normalize(entrance - agent.Position) * entryDistance);
            if (!IsClear(environment, agent, agent.Position, entryCandidate))
                return agent;
            return entryDistance >= distanceToEntrance
                ? Copy(agent, position: entrance, state: CrowdTraversalState.JoiningFlow)
                : Copy(agent, position: entryCandidate);
        }

        var target = GetRouteTarget(scenario, route, agent.NextWaypointIndex);
        var isExit = agent.NextWaypointIndex == route.Waypoints.Count;
        var currentState = isExit ? CrowdTraversalState.ApproachingExit : CrowdTraversalState.Traversing;
        var distance = Vector2.Distance(agent.Position, target);
        if (distance <= ArrivalTolerance)
        {
            if (isExit)
                return Copy(agent, position: target, state: CrowdTraversalState.Completed);
            return Copy(agent, position: target, nextWaypointIndex: agent.NextWaypointIndex + 1,
                state: CrowdTraversalState.Traversing);
        }

        var direction = GetSteeringDirection(agent, target, groupCenters);
        var requestedDistance = agent.BaselineSpeed * agent.Profile.SpeedMultiplier * (float)deltaSeconds;
        if (!float.IsFinite(requestedDistance) || requestedDistance <= 0f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "Step distance must remain finite and positive.");

        var reachesTarget = requestedDistance >= distance;
        var candidate = reachesTarget
            ? target
            : agent.Position + (direction * requestedDistance);

        if (!IsClear(environment, agent, agent.Position, candidate))
            return Copy(agent, state: CrowdTraversalState.Yielding);

        if (reachesTarget)
        {
            if (isExit)
                return Copy(agent, position: target, state: CrowdTraversalState.Completed);
            return Copy(agent, position: target, nextWaypointIndex: agent.NextWaypointIndex + 1,
                state: CrowdTraversalState.Traversing);
        }

        return Copy(agent, position: candidate, state: currentState);
    }

    private static Vector2 GetRouteTarget(
        CrowdFlowScenario scenario,
        CrowdFlowRoute route,
        int waypointIndex) =>
        waypointIndex < route.Waypoints.Count
            ? route.Waypoints[waypointIndex]
            : scenario.Gates[route.ExitGateId].Position;

    private static Vector2 GetSteeringDirection(
        CrowdTraversalAgent agent,
        Vector2 target,
        IReadOnlyDictionary<string, Vector2> groupCenters)
    {
        var routeVector = target - agent.Position;
        var routeDistance = routeVector.Length();
        if (routeDistance <= ArrivalTolerance)
            return Vector2.Zero;

        var routeDirection = routeVector / routeDistance;
        if (agent.GroupId is not { } groupId || agent.Profile.GroupCohesion <= 0f ||
            !groupCenters.TryGetValue(groupId, out var center))
            return routeDirection;

        var perpendicular = new Vector2(-routeDirection.Y, routeDirection.X);
        var lateralOffset = Vector2.Dot(center - agent.Position, perpendicular);
        var boundedOffset = Math.Clamp(lateralOffset, -1f, 1f);
        var cohesionBias = boundedOffset * agent.Profile.GroupCohesion;
        var steered = routeDirection + (perpendicular * cohesionBias);
        return steered.LengthSquared() <= 1e-12f ? routeDirection : Vector2.Normalize(steered);
    }

    private static bool IsClear(
        ICrowdTraversalEnvironment? environment,
        CrowdTraversalAgent agent,
        Vector2 from,
        Vector2 to) =>
        environment is null || environment.IsSegmentClear(
            agent.Id, from, to, agent.Profile.PersonalSpaceRadius);

    private static CrowdTraversalAgent Copy(
        CrowdTraversalAgent agent,
        Vector2? position = null,
        int? nextWaypointIndex = null,
        CrowdTraversalState? state = null) =>
        new(
            agent.Id,
            agent.RouteId,
            position ?? agent.Position,
            agent.BaselineSpeed,
            agent.Profile,
            agent.GroupId,
            nextWaypointIndex ?? agent.NextWaypointIndex,
            state ?? agent.State);
}
