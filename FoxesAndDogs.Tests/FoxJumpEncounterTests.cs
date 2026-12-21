using FoxesAndDogs;
using Xunit;

namespace FoxesAndDogs.Tests;

public sealed class FoxJumpEncounterTests
{
    [Fact]
    public void Encounter_has_distinct_approach_jump_land_and_depart_beats()
    {
        Assert.Equal(FoxEncounterBeat.Approach, FoxJumpEncounter.Evaluate(0).Beat);
        Assert.Equal(FoxEncounterBeat.Jump, FoxJumpEncounter.Evaluate(FoxJumpEncounter.ApproachEndTick + 1).Beat);
        Assert.Equal(FoxEncounterBeat.Land, FoxJumpEncounter.Evaluate(FoxJumpEncounter.JumpEndTick + 1).Beat);
        Assert.Equal(FoxEncounterBeat.Depart, FoxJumpEncounter.Evaluate(FoxJumpEncounter.DepartEndTick + 1).Beat);
    }

    [Fact]
    public void Fox_clears_the_dog_with_a_deterministic_visible_arc()
    {
        var launch = FoxJumpEncounter.Evaluate(FoxJumpEncounter.ApproachEndTick);
        var apex = FoxJumpEncounter.Evaluate((FoxJumpEncounter.ApproachEndTick + FoxJumpEncounter.JumpEndTick) / 2);
        var landing = FoxJumpEncounter.Evaluate(FoxJumpEncounter.JumpEndTick);

        Assert.Equal(0f, launch.Height);
        Assert.True(apex.Height >= FoxJumpEncounter.JumpApex - 0.001f);
        Assert.Equal(0f, landing.Height);
        Assert.True(launch.X < 0f);
        Assert.True(landing.X > 0f);
    }

    [Fact]
    public void Encounter_replay_is_deterministic_and_rejects_negative_ticks()
    {
        Assert.Equal(FoxJumpEncounter.Evaluate(32), FoxJumpEncounter.Evaluate(32));
        Assert.Throws<ArgumentOutOfRangeException>(() => FoxJumpEncounter.Evaluate(-1));
    }
}
