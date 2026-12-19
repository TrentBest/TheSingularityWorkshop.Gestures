using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class CrowdTraversalStepperTests
{
    private static readonly CrowdTraversalProfile Individual =
        new(CrowdTraversalMode.IndividualUnhurried, 1f, 0.3f, 0f);

    private static CrowdFlowScenario CreateScenario() =>
        new("test-route",
        [
            new CrowdFlowGate("entry", Vector2.Zero),
            new CrowdFlowGate("exit", new Vector2(4f, 0f))
        ],
        [
            new CrowdFlowRoute("main", "entry", "exit", [new Vector2(2f, 0f)])
        ]);

    [Fact]
    public void AgentJoinsTraversesWaypointsAndCompletesAtExit()
    {
        var scenario = CreateScenario();
        var agent = new CrowdTraversalAgent("agent-a", "main", Vector2.Zero, 1f, Individual);

        var joining = CrowdTraversalStepper.Step(scenario, [agent], 1d).Agents[0];
        Assert.Equal(CrowdTraversalState.JoiningFlow, joining.State);
        Assert.Equal(Vector2.Zero, joining.Position);

        var traversing = CrowdTraversalStepper.Step(scenario, [joining], 1d).Agents[0];
        Assert.Equal(CrowdTraversalState.Traversing, traversing.State);

        var firstMove = CrowdTraversalStepper.Step(scenario, [traversing], 1d).Agents[0];
        Assert.Equal(new Vector2(1f, 0f), firstMove.Position);
        Assert.Equal(0, firstMove.NextWaypointIndex);

        var waypoint = CrowdTraversalStepper.Step(scenario, [firstMove], 1d).Agents[0];
        Assert.Equal(new Vector2(2f, 0f), waypoint.Position);
        Assert.Equal(1, waypoint.NextWaypointIndex);

        var approaching = CrowdTraversalStepper.Step(scenario, [waypoint], 1d).Agents[0];
        Assert.Equal(new Vector2(3f, 0f), approaching.Position);
        Assert.Equal(CrowdTraversalState.ApproachingExit, approaching.State);

        var completed = CrowdTraversalStepper.Step(scenario, [approaching], 1d).Agents[0];
        Assert.Equal(new Vector2(4f, 0f), completed.Position);
        Assert.Equal(CrowdTraversalState.Completed, completed.State);

        var stable = CrowdTraversalStepper.Step(scenario, [completed], 1d).Agents[0];
        Assert.Equal(completed, stable);
    }

    [Fact]
    public void BlockedAgentYieldsAndRejoinsWhenHostQueryAllowsProgress()
    {
        var scenario = CreateScenario();
        var agent = new CrowdTraversalAgent("agent-a", "main", Vector2.Zero, 1f, Individual);
        agent = CrowdTraversalStepper.Step(scenario, [agent], 1d).Agents[0];
        agent = CrowdTraversalStepper.Step(scenario, [agent], 1d).Agents[0];

        var blocked = CrowdTraversalStepper.Step(scenario, [agent], 1d, new SegmentPolicy(false)).Agents[0];
        Assert.Equal(CrowdTraversalState.Yielding, blocked.State);
        Assert.Equal(Vector2.Zero, blocked.Position);

        var stillBlocked = CrowdTraversalStepper.Step(scenario, [blocked], 1d, new SegmentPolicy(false)).Agents[0];
        Assert.Equal(CrowdTraversalState.Yielding, stillBlocked.State);

        var rejoining = CrowdTraversalStepper.Step(scenario, [stillBlocked], 1d, new SegmentPolicy(true)).Agents[0];
        Assert.Equal(CrowdTraversalState.RejoiningFlow, rejoining.State);
        Assert.Equal(Vector2.Zero, rejoining.Position);

        var resumed = CrowdTraversalStepper.Step(scenario, [rejoining], 1d).Agents[0];
        Assert.Equal(CrowdTraversalState.Traversing, resumed.State);
        var moving = CrowdTraversalStepper.Step(scenario, [resumed], 1d).Agents[0];
        Assert.Equal(new Vector2(1f, 0f), moving.Position);
    }

    [Fact]
    public void GroupCohesionBiasesMembersTowardTheirGroupCenterWithoutRemovingRouteProgress()
    {
        var scenario = CreateScenario();
        var profile = new CrowdTraversalProfile(CrowdTraversalMode.GroupUnhurried, 1f, 0.3f, 0.8f);
        var north = new CrowdTraversalAgent("north", "main", new Vector2(0f, 1f), 1f,
            profile, "group-a", state: CrowdTraversalState.Traversing);
        var south = new CrowdTraversalAgent("south", "main", new Vector2(0f, -1f), 1f,
            profile, "group-a", state: CrowdTraversalState.Traversing);

        var result = CrowdTraversalStepper.Step(scenario, [south, north], 0.5d);
        var northAfter = result.Agents.Single(agent => agent.Id == "north");
        var southAfter = result.Agents.Single(agent => agent.Id == "south");

        Assert.True(northAfter.Position.X > north.Position.X);
        Assert.True(northAfter.Position.Y < north.Position.Y);
        Assert.True(southAfter.Position.X > south.Position.X);
        Assert.True(southAfter.Position.Y > south.Position.Y);
    }

    [Fact]
    public void ResultsAreIndependentOfInputEnumerationOrder()
    {
        var scenario = CreateScenario();
        var first = new CrowdTraversalAgent("a", "main", Vector2.Zero, 1f, Individual);
        var second = new CrowdTraversalAgent("b", "main", new Vector2(0f, 1f), 1.2f, Individual);

        var forward = CrowdTraversalStepper.Step(scenario, [first, second], 0.25d);
        var reverse = CrowdTraversalStepper.Step(scenario, [second, first], 0.25d);

        Assert.Equal(forward.Agents, reverse.Agents);
        Assert.Equal(new[] { "a", "b" }, forward.Agents.Select(agent => agent.Id));
    }

    [Fact]
    public void InvalidAgentInputsAndDuplicateIdentitiesAreRejected()
    {
        var scenario = CreateScenario();
        Assert.Throws<ArgumentException>(() =>
            new CrowdTraversalAgent(" ", "main", Vector2.Zero, 1f, Individual));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CrowdTraversalAgent("agent", "main", Vector2.Zero, float.NaN, Individual));
        Assert.Throws<ArgumentException>(() =>
            new CrowdTraversalAgent("agent", "main", Vector2.Zero, 1f,
                new CrowdTraversalProfile(CrowdTraversalMode.GroupUnhurried, 1f, 0.3f, 0.5f)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CrowdTraversalStepper.Step(scenario,
                [new CrowdTraversalAgent("agent", "main", Vector2.Zero, 1f, Individual, nextWaypointIndex: 2)],
                0.1d));
        Assert.Throws<ArgumentException>(() =>
            CrowdTraversalStepper.Step(scenario,
                [
                    new CrowdTraversalAgent("same", "main", Vector2.Zero, 1f, Individual),
                    new CrowdTraversalAgent("same", "main", Vector2.One, 1f, Individual)
                ],
                0.1d));
    }

    [Fact]
    public void FixedDeltaMustBeFiniteAndPositive()
    {
        var scenario = CreateScenario();
        Assert.Throws<ArgumentOutOfRangeException>(() => CrowdTraversalStepper.Step(scenario, [], 0d));
        Assert.Throws<ArgumentOutOfRangeException>(() => CrowdTraversalStepper.Step(scenario, [], double.NaN));
    }

    private sealed class SegmentPolicy(bool clear) : ICrowdTraversalEnvironment
    {
        public bool IsSegmentClear(string agentId, Vector2 from, Vector2 to, float personalSpaceRadius) => clear;
    }
}
