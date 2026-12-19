using System.Numerics;
using FoxesAndDogs;
using Xunit;

namespace FoxesAndDogs.Tests;

public sealed class FoxesAndDogsHabitatTests
{
    [Fact]
    public void Fox_reaches_far_endpoint_then_returns_on_same_axis()
    {
        var fox = new FoxPatrol("fox-1", PatrolAxis.X, new Vector3(1, 4, 7), 0, 3);

        fox.Step();
        Assert.Equal(new Vector3(2, 4, 7), fox.Position);
        fox.Step();
        Assert.Equal(new Vector3(3, 4, 7), fox.Position);
        Assert.Equal(PatrolDirection.Negative, fox.Direction);
        fox.Step();
        Assert.Equal(new Vector3(2, 4, 7), fox.Position);
        fox.Step();
        Assert.Equal(new Vector3(1, 4, 7), fox.Position);
    }

    [Theory]
    [InlineData(PatrolAxis.X)]
    [InlineData(PatrolAxis.Y)]
    [InlineData(PatrolAxis.Z)]
    public void Patrol_preserves_the_two_non_patrol_coordinates(PatrolAxis axis)
    {
        var fox = new FoxPatrol("fox-axis", axis, new Vector3(2, 5, 8), 0, 10);
        Vector3 before = fox.Position;

        fox.Step();

        int changedCoordinates =
            (before.X == fox.Position.X ? 0 : 1) +
            (before.Y == fox.Position.Y ? 0 : 1) +
            (before.Z == fox.Position.Z ? 0 : 1);
        Assert.Equal(1, changedCoordinates);
    }

    [Fact]
    public void Oversized_step_reflects_without_leaving_the_interval()
    {
        var fox = new FoxPatrol("fox-fast", PatrolAxis.Z, new Vector3(2, 3, 1), 0, 3, speed: 8);

        fox.Step();

        Assert.InRange(fox.Position.Z, 0f, 3f);
        Assert.Equal(new Vector3(2, 3, 3), fox.Position);
        Assert.Equal(PatrolDirection.Negative, fox.Direction);
    }

    [Fact]
    public void Patrol_uses_double_precision_when_finite_float_bounds_have_an_unrepresentable_float_span()
    {
        var fox = new FoxPatrol("fox-wide", PatrolAxis.X, Vector3.Zero,
            -float.MaxValue, float.MaxValue, speed: float.MaxValue);

        fox.Step();

        Assert.True(float.IsFinite(fox.Position.X));
        Assert.InRange(fox.Position.X, -float.MaxValue, float.MaxValue);
    }

    [Fact]
    public void Patrol_rejects_undefined_axis_and_direction_values()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FoxPatrol("fox-axis", (PatrolAxis)99, Vector3.Zero, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FoxPatrol("fox-direction", PatrolAxis.X, Vector3.Zero, 0, 1,
                direction: (PatrolDirection)99));
    }

    [Fact]
    public void Habitat_keeps_dogs_stationary_and_advances_deterministic_ticks()
    {
        var dog = new SleepingDog("dog-1", new Vector3(2, 0, 4));
        var fox = new FoxPatrol("fox-1", PatrolAxis.X, Vector3.Zero, 0, 2);
        var habitat = new FoxesAndDogsHabitat([dog], [fox]);

        habitat.Step();
        habitat.Step();
        habitat.Step();

        Assert.Equal(3, habitat.Tick);
        Assert.Equal(new Vector3(2, 0, 4), habitat.Dogs[0].Position);
        Assert.Equal(new Vector3(1, 0, 0), habitat.Foxes[0].Position);
    }

    [Fact]
    public void Habitat_rejects_duplicate_animal_ids()
    {
        var dog = new SleepingDog("same", Vector3.Zero);
        var fox = new FoxPatrol("same", PatrolAxis.X, Vector3.Zero, 0, 1);

        Assert.Throws<ArgumentException>(() => new FoxesAndDogsHabitat([dog], [fox]));
    }
}
