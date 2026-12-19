using FoxesAndDogs;
using Xunit;

namespace FoxesAndDogs.Tests;

public sealed class FoxCaptureVignetteTests
{
    [Fact]
    public void Capture_vignette_has_the_authored_showy_beat_order()
    {
        var vignette = new FoxCaptureVignette();

        Assert.Equal(FoxCaptureBeat.DogReachesIntoCloud, vignette.Evaluate(TimeSpan.Zero).Beat);
        Assert.Equal(FoxCaptureBeat.DustCloudScuffle, vignette.Evaluate(FoxCaptureVignette.ReachDuration).Beat);
        Assert.Equal(FoxCaptureBeat.CartoonReveal, vignette.Evaluate(FoxCaptureVignette.ReachDuration + FoxCaptureVignette.ScuffleDuration).Beat);
        Assert.Equal(FoxCaptureBeat.DogReleasesFox, vignette.Evaluate(FoxCaptureVignette.ReachDuration + FoxCaptureVignette.ScuffleDuration + FoxCaptureVignette.RevealDuration).Beat);
        Assert.Equal(FoxCaptureBeat.TombstoneManifests, vignette.Evaluate(FoxCaptureVignette.Duration - FoxCaptureVignette.AngelDuration - TimeSpan.FromTicks(FoxCaptureVignette.TombstoneDuration.Ticks / 2)).Beat);
        Assert.Equal(FoxCaptureBeat.Complete, vignette.Evaluate(FoxCaptureVignette.Duration).Beat);
    }

    [Fact]
    public void Dust_cloud_hides_fox_and_uses_bounded_deterministic_shake()
    {
        var vignette = new FoxCaptureVignette();
        TimeSpan midpoint = FoxCaptureVignette.ReachDuration + TimeSpan.FromTicks(FoxCaptureVignette.ScuffleDuration.Ticks / 2);
        FoxCaptureFrame frame = vignette.Evaluate(midpoint);

        Assert.Equal(FoxCaptureBeat.DustCloudScuffle, frame.Beat);
        Assert.False(frame.FoxVisible);
        Assert.False(frame.FoxHasCartoonXEyes);
        Assert.InRange(frame.DustCloudShake, 0.35f, 1f);
        Assert.Equal(frame, vignette.Evaluate(midpoint));
    }

    [Fact]
    public void Reveal_release_tombstone_and_angel_are_separate_visual_beats()
    {
        var vignette = new FoxCaptureVignette();
        TimeSpan revealAt = FoxCaptureVignette.ReachDuration + FoxCaptureVignette.ScuffleDuration;
        FoxCaptureFrame reveal = vignette.Evaluate(revealAt);
        Assert.True(reveal.FoxVisible);
        Assert.True(reveal.FoxHasCartoonXEyes);

        TimeSpan tombstoneAt = revealAt + FoxCaptureVignette.RevealDuration + FoxCaptureVignette.ReleaseDuration + TimeSpan.FromTicks(FoxCaptureVignette.TombstoneDuration.Ticks / 2);
        FoxCaptureFrame tombstone = vignette.Evaluate(tombstoneAt);
        Assert.InRange(tombstone.TombstoneProgress, 0f, 1f);
        Assert.Equal(0f, tombstone.AngelRiseProgress);

        FoxCaptureFrame finale = vignette.Evaluate(FoxCaptureVignette.Duration);
        Assert.Equal(1f, finale.TombstoneProgress);
        Assert.Equal(1f, finale.AngelRiseProgress);
        Assert.Equal(FoxCaptureBeat.Complete, finale.Beat);
    }

    [Fact]
    public void Evaluation_clamps_after_completion_and_rejects_negative_time()
    {
        var vignette = new FoxCaptureVignette();
        Assert.Equal(vignette.Evaluate(FoxCaptureVignette.Duration), vignette.Evaluate(FoxCaptureVignette.Duration + TimeSpan.FromHours(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => vignette.Evaluate(TimeSpan.FromMilliseconds(-1)));
    }

    [Fact]
    public void Optional_vignette_does_not_mutate_the_baseline_sleeping_habitat()
    {
        var dog = new SleepingDog("dog-1", System.Numerics.Vector3.Zero);
        var fox = new FoxPatrol("fox-1", PatrolAxis.X, System.Numerics.Vector3.Zero, 0, 10);
        var habitat = new FoxesAndDogsHabitat([dog], [fox]);
        var vignette = new FoxCaptureVignette();

        vignette.Evaluate(FoxCaptureVignette.Duration);

        Assert.Equal(0, habitat.Tick);
        Assert.Equal(System.Numerics.Vector3.Zero, habitat.Dogs[0].Position);
        Assert.Equal(System.Numerics.Vector3.Zero, habitat.Foxes[0].Position);
    }
}
