using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureActionProcedureTests
{
    [Fact]
    public void Preserves_ordered_phases_and_host_defined_synchronization_contract()
    {
        var phases = new[]
        {
            new GestureActionPhase("left", 0, "left-hand", "panel.left", 0.2, 0.8, "host.left-contact"),
            new GestureActionPhase("right", 1, "right-hand", "panel.right", 0.2, 0.8, "host.right-contact")
        };
        var group = new GestureActionSynchronizationGroup("both-hands", ["left", "right"], 16_666_667);

        var procedure = new GestureActionProcedure("panel.push", "1.0", phases, [group]);

        Assert.Equal("panel.push", procedure.Id);
        Assert.Equal("1.0", procedure.Version);
        Assert.Equal(new[] { "left", "right" }, procedure.Phases.Select(phase => phase.Id));
        Assert.Equal(new[] { "left-hand", "right-hand" }, procedure.Phases.Select(phase => phase.EffectorId));
        Assert.Equal(16_666_667L, procedure.SynchronizationGroups[0].MaximumTriggerSkewNanoseconds);
        Assert.Equal(new[] { "left", "right" }, procedure.SynchronizationGroups[0].PhaseIds);
    }

    [Fact]
    public void Copies_phase_and_synchronization_inputs()
    {
        var phases = new List<GestureActionPhase>
        {
            new("grip-a", 0, "left-hand", "lever.left", 0, 1, "host.grip-a"),
            new("grip-b", 1, "right-hand", "lever.right", 0, 1, "host.grip-b")
        };
        var phaseIds = new List<string> { "grip-a", "grip-b" };
        var groups = new List<GestureActionSynchronizationGroup>
        {
            new("grip-window", phaseIds, 50_000_000)
        };

        var procedure = new GestureActionProcedure("lever.pull", "1.0", phases, groups);
        phases.Clear();
        phaseIds.Clear();
        groups.Clear();

        Assert.Equal(2, procedure.Phases.Count);
        Assert.Equal(1, procedure.SynchronizationGroups.Count);
        Assert.Equal(2, procedure.SynchronizationGroups[0].PhaseIds.Count);
    }

    [Fact]
    public void Rejects_non_contiguous_phase_order_and_duplicate_phase_ids()
    {
        var outOfOrder = new[]
        {
            new GestureActionPhase("first", 1, "left-hand", "a", 0, 1, "host.a")
        };
        Assert.Throws<ArgumentException>(() => new GestureActionProcedure("invalid.order", "1", outOfOrder));

        var duplicate = new[]
        {
            new GestureActionPhase("same", 0, "left-hand", "a", 0, 1, "host.a"),
            new GestureActionPhase("same", 1, "right-hand", "b", 0, 1, "host.b")
        };
        Assert.Throws<ArgumentException>(() => new GestureActionProcedure("invalid.duplicate", "1", duplicate));
    }

    [Fact]
    public void Rejects_synchronization_groups_with_unknown_or_shared_phase_members()
    {
        var phases = new[]
        {
            new GestureActionPhase("a", 0, "left-hand", "a", 0, 1, "host.a"),
            new GestureActionPhase("b", 1, "right-hand", "b", 0, 1, "host.b"),
            new GestureActionPhase("c", 2, "left-foot", "c", 0, 1, "host.c")
        };

        var unknown = new GestureActionSynchronizationGroup("unknown", ["a", "missing"], 10);
        Assert.Throws<ArgumentException>(() => new GestureActionProcedure("invalid.unknown", "1", phases, [unknown]));

        var first = new GestureActionSynchronizationGroup("first", ["a", "b"], 10);
        var second = new GestureActionSynchronizationGroup("second", ["b", "c"], 10);
        Assert.Throws<ArgumentException>(() => new GestureActionProcedure("invalid.overlap", "1", phases, [first, second]));
    }

    [Fact]
    public void Rejects_single_member_and_negative_skew_synchronization_groups()
    {
        Assert.Throws<ArgumentException>(() =>
            new GestureActionSynchronizationGroup("single", ["left"], 10));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GestureActionSynchronizationGroup("negative", ["left", "right"], -1));
    }

    [Fact]
    public void Rejects_invalid_phase_windows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GestureActionPhase("invalid", 0, "left-hand", "anchor", 0.8, 0.2, "host.done"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GestureActionPhase("invalid", 0, "left-hand", "anchor", double.NaN, 1, "host.done"));
    }
}
